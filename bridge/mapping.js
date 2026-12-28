const FLOAT_SENTINEL = 3.0e38;

function numericValue(value) {
  if (typeof value === 'number') {
    return Number.isFinite(value) && Math.abs(value) < FLOAT_SENTINEL ? value : null;
  }
  if (typeof value === 'string' && value.trim().length > 0) {
    const parsed = Number(value);
    return Number.isFinite(parsed) && Math.abs(parsed) < FLOAT_SENTINEL ? parsed : null;
  }
  return null;
}

function num(value) {
  const parsed = numericValue(value);
  return parsed === null ? 0 : parsed;
}

function maybeNum(value) {
  return numericValue(value);
}

function bool(value) {
  return value === true;
}

function text(value) {
  return typeof value === 'string' ? value.replace(/\s+/g, ' ').trim() : '';
}

function mapGauge(gauge) {
  if (!gauge) {
    return null;
  }
  return { current: num(gauge.current), max: num(gauge.max) };
}

function mapAvailability(value) {
  if (!value) {
    return null;
  }
  return { enabled: bool(value.enabled), active: bool(value.active) };
}

function mapFlightSettings(settings) {
  if (!settings) {
    return null;
  }
  return {
    coupled: mapAvailability(settings.ifcsCoupled),
    esp: mapAvailability(settings.ifcsEsp),
    gravityCompensation: mapAvailability(settings.ifcsGravityCompensation),
    gSafe: mapAvailability(settings.ifcsGSafe),
    cruiseMode: mapAvailability(settings.ifcsCruiseMode),
    speedLimiter: mapAvailability(settings.ifcsSpeedLimiter),
    proximityAssist: mapAvailability(settings.ifcsProximityAssist),
    proximityAssistLanding: mapAvailability(settings.ifcsProximityAssistLanding),
    stability: mapAvailability(settings.ifcsStability),
    core: mapAvailability(settings.ifcsCore),
    windCompensation: mapAvailability(settings.ifcsWindCompensation),
    commandBehaviour: mapAvailability(settings.ifcsCommandBehaviour),
    spacebrakeEnablesBoost: bool(settings.ifcsSpacebreakEnablesBoost),
    gSafeDisabledByBoost: bool(settings.ifcsGSafeDisabledByBoost),
    advancedHudScm: bool(settings.advancedHudEnabledScm),
    advancedHudNav: bool(settings.advancedHudEnabledNav),
    advancedHudLabels: bool(settings.advancedHudLabels),
    coursePrediction: bool(settings.coursePrediction),
    flightLightAmplification: bool(settings.flightLightAmplification)
  };
}

function mapVehicle(state) {
  if (!state) {
    return null;
  }
  const flight = state.flight || {};
  const instruments = flight.instruments || {};
  const flightState = flight.state || {};
  const boost = instruments.boost || {};
  const quantum = state.quantumTravel || null;
  const masterMode = state.masterMode || null;
  const power = state.power || null;
  const annunciators = state.annunciators || null;

  return {
    name: text(state.name),
    className: text(state.className),
    manufacturer: text(state.manufacturer),
    type: text(state.type),
    lightsEnabled: bool(state.lightsEnabled),
    health: maybeNum(state.health),
    shields: state.shields
      ? { level: num(state.shields.level), faces: Array.isArray(state.shields.faces) ? state.shields.faces.map(num) : [] }
      : null,
    speed: num(instruments.speed),
    hydrogenFuel: num(instruments.hydrogenFuel),
    quantumFuel: maybeNum(instruments.quantumFuel),
    altitude: maybeNum(instruments.altitude),
    radarAltitude: num(instruments.radarAltitude),
    verticalSpeed: num(instruments.verticalSpeedIndicator),
    atmosphericDensity: num(instruments.atmosphericDensity),
    heading: num(instruments.heading),
    gMeter: mapGauge(instruments.gMeter),
    boost: {
      engaged: bool(boost.engaged),
      output: num(boost.output),
      reserves: num(boost.reserves),
      critical: bool(boost.critical)
    },
    landed: bool(flightState.isLanded),
    gear: text(flightState.gear),
    vtol: text(flightState.vtol),
    transformation: text(flightState.transformation),
    doors: state.doors
      ? { openState: text(state.doors.openState), lockState: text(state.doors.lockState) }
      : null,
    ifcs: mapFlightSettings(flight.settings),
    masterMode: masterMode ? { mode: text(masterMode.mode), spooled: bool(masterMode.spooled) } : null,
    quantum: quantum
      ? {
          state: text(quantum.state),
          spoolRatio: num(quantum.spoolRatio),
          calibrationRatio: num(quantum.calibrationRatio),
          destination: quantum.destination ? (text(quantum.destination.displayName) || text(quantum.destination.id)) : '',
          destinationId: quantum.destination ? text(quantum.destination.id) : '',
          etaSeconds: maybeNum(quantum.etaSeconds),
          remainingDistanceM: maybeNum(quantum.remainingDistanceM)
        }
      : null,
    power: power
      ? {
          powerplants: bool(power.powerplants),
          engines: bool(power.engines),
          weapons: bool(power.weapons),
          coolers: bool(power.coolers),
          lifeSupport: bool(power.lifeSupport),
          gravityGenerators: bool(power.gravityGenerators),
          sensors: bool(power.sensors),
          shieldGenerators: bool(power.shieldGenerators),
          shieldEmitters: bool(power.shieldEmitters)
        }
      : null,
    annunciators: annunciators
      ? {
          pwr: text(annunciators.pwr),
          wpn: text(annunciators.wpn),
          thr: text(annunciators.thr),
          shld: text(annunciators.shld),
          cool: text(annunciators.cool),
          qdrv: text(annunciators.qdrv),
          radr: text(annunciators.radr),
          prox: text(annunciators.prox),
          hit: text(annunciators.hit),
          misl: text(annunciators.misl)
        }
      : null
  };
}

let cachedContractRevision = -1;
let cachedContractDetails = null;

function resetMappingState() {
  cachedContractRevision = -1;
  cachedContractDetails = null;
}

function resolveTrackedContract(state) {
  const tracked = state && state.trackedContract ? state.trackedContract : null;
  if (!tracked) {
    cachedContractRevision = -1;
    cachedContractDetails = null;
    return null;
  }
  const revision = num(tracked.revision);
  if (tracked.details) {
    cachedContractRevision = revision;
    cachedContractDetails = tracked.details;
  } else if (cachedContractRevision < 0) {
    cachedContractRevision = revision;
  }
  return cachedContractDetails;
}

function mapActor(frame) {
  if (!frame) {
    return null;
  }
  const state = frame.state || {};
  const vitals = frame.vitals || {};
  const contract = resolveTrackedContract(state);
  const location = state.location && Array.isArray(state.location.hierarchy)
    ? state.location.hierarchy.map((item) => text(item && item.displayName)).filter((item) => item.length > 0).join(' / ')
    : '';

  let objective = '';
  if (contract && contract.currentObjective) {
    objective = text(contract.currentObjective.text);
  }

  return {
    playerName: text(state.playerName),
    crimeStat: num(state.crimeStat),
    credits: state.uecBalance ? Number(state.uecBalance) : 0,
    locomotion: text(state.locomotion),
    crewRole: text(state.crewRole),
    operatorMode: text(state.operatorMode),
    seatName: text(state.seatName),
    location: location,
    contractTitle: contract ? text(contract.title) : '',
    contractObjective: objective,
    health: mapGauge(vitals.health),
    oxygen: mapGauge(vitals.oxygen),
    hunger: mapGauge(vitals.hunger),
    thirst: mapGauge(vitals.thirst),
    bodyTemperature: mapGauge(vitals.bodyTemperature),
    heartRate: num(vitals.heartRate),
    gravity: num(vitals.gravity),
    pressure: num(vitals.pressure),
    intoxication: num(vitals.intoxicationLevel),
    jurisdiction: state.location && state.location.jurisdiction ? text(state.location.jurisdiction.displayName) : '',
    armistice: bool(state.location && state.location.armisticeZone),
    contractId: contract ? text(contract.contractId) : '',
    contractGiver: contract ? text(contract.giverName) : '',
    objectivesDone: contract ? num(contract.objectivesCompleted) : 0,
    objectivesTotal: contract ? num(contract.objectivesTotal) : 0,
    contractEndsAt: contract ? num(contract.endsAtUnixMs) : 0,
    environment: frame.environment ? {
      externalTemperature: num(frame.environment.externalTemperature),
      radiation: num(frame.environment.ambientRadiationRate),
      breathable: bool(frame.environment.breathableAtmosphere)
    } : null
  };
}

function mapWeapons(frame) {
  if (!frame) {
    return null;
  }
  return {
    presetName: text(frame.presetName),
    presetIndex: num(frame.presetIndex),
    settings: frame.settings
      ? {
          fallbackConvergence: bool(frame.settings.fallbackConvergenceDistance),
          magnifiedUi: bool(frame.settings.magnifiedUi),
          precisionLines: bool(frame.settings.precisionLines),
          staggeredFire: bool(frame.settings.staggeredFire),
          lagPips: bool(frame.settings.useLagPips),
          singlePips: bool(frame.settings.useSinglePips),
          fadingPips: bool(frame.settings.useFadingPips),
          gimbalsLocked: bool(frame.settings.gimbalsLocked)
        }
      : null,
    list: Array.isArray(frame.weapons)
      ? frame.weapons.map((item) => ({
          name: text(item.name),
          powered: bool(item.isPowered),
          ready: bool(item.readyToFire),
          inPreset: bool(item.containedInPreset)
        }))
      : [],
    countermeasures: Array.isArray(frame.countermeasures)
      ? frame.countermeasures.map((item) => ({ type: text(item.type), amount: num(item.amount) }))
      : []
  };
}

function mapFrame(frame) {
  const game = frame.game || {};
  const debug = game.debug || null;
  return {
    seq: Number(frame.header && frame.header.sequence ? frame.header.sequence : 0),
    gameTime: Number(frame.header && frame.header.gameTimeUnixMs ? frame.header.gameTimeUnixMs : 0),
    gameState: text(game.state),
    menuOpen: bool(game.menuOpen),
    gameMode: text(game.gameMode),
    fps: debug ? num(debug.fps) : null,
    debug: debug ? {
      fps: num(debug.fps),
      frameTimeMs: num(debug.frameTimeMs),
      mainThreadMs: num(debug.mainThreadMs),
      renderThreadMs: num(debug.renderThreadMs),
      gpuMs: num(debug.gpuMs),
      vramUsedMb: debug.vram ? num(debug.vram.usedMb) : 0,
      vramBudgetMb: debug.vram ? num(debug.vram.budgetMb) : 0,
      pingMs: debug.network ? num(debug.network.pingMs) : 0,
      packetLoss: debug.network ? num(debug.network.packetLossPercent) : 0,
      bitsIn: debug.network ? num(debug.network.bitsPerSecondIn) : 0,
      bitsOut: debug.network ? num(debug.network.bitsPerSecondOut) : 0,
      serverFps: debug.server ? num(debug.server.fps) : 0,
      hitchCount: debug.server ? num(debug.server.hitchCount) : 0,
      universeTime: num(debug.universeTimeUnixMs),
      shardId: text(debug.shardId),
      shardName: text(debug.shardName)
    } : null,
    events: Array.isArray(frame.events && frame.events.events) ? frame.events.events.map((item) => ({
      type: text(item.type),
      at: Number(item.timestampUnixMs || item.atUnixMs || 0)
    })) : [],
    forceFeedback: frame.forceFeedback ? {
      angularX: frame.forceFeedback.angular && frame.forceFeedback.angular.x ? num(frame.forceFeedback.angular.x.resistance) : 0,
      angularY: frame.forceFeedback.angular && frame.forceFeedback.angular.y ? num(frame.forceFeedback.angular.y.resistance) : 0,
      angularZ: frame.forceFeedback.angular && frame.forceFeedback.angular.z ? num(frame.forceFeedback.angular.z.resistance) : 0,
      linearX: frame.forceFeedback.linear && frame.forceFeedback.linear.x ? num(frame.forceFeedback.linear.x.resistance) : 0,
      linearY: frame.forceFeedback.linear && frame.forceFeedback.linear.y ? num(frame.forceFeedback.linear.y.resistance) : 0,
      linearZ: frame.forceFeedback.linear && frame.forceFeedback.linear.z ? num(frame.forceFeedback.linear.z.resistance) : 0,
      gunfire: num(frame.forceFeedback.gunfire),
      stickShaker: num(frame.forceFeedback.stickShaker)
    } : null,
    turret: frame.turret ? { lightAmplification: bool(frame.turret.lightAmplification) } : null,
    actor: mapActor(frame.actor),
    vehicle: frame.vehicle ? mapVehicle(frame.vehicle.state) : null,
    weapons: mapWeapons(frame.weapons)
  };
}

module.exports = { mapFrame, mapVehicle, mapWeapons, resetMappingState };
