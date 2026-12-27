'use strict';

const path = require('path');
const http = require('http');
const os = require('os');
const fs = require('fs');
const qrcode = require('qrcode');
const grpc = require('@grpc/grpc-js');
const protoLoader = require('@grpc/proto-loader');
const { WebSocketServer } = require('ws');

function parseArgs(argv) {
  const options = {
    gameHost: '127.0.0.1',
    gamePort: 2942,
    bind: '0.0.0.0',
    port: 8765,
    passphrase: process.env.SC_TELEMETRY_PASSPHRASE || '',
    token: process.env.STARDECK_BRIDGE_TOKEN || '',
    rate: 10
  };
  for (let i = 0; i < argv.length; i += 1) {
    const key = argv[i];
    const value = argv[i + 1];
    if (key === '--passphrase') { options.passphrase = value || ''; i += 1; }
    else if (key === '--token') { options.token = value || ''; i += 1; }
    else if (key === '--port') { options.port = Number(value) || 8765; i += 1; }
    else if (key === '--bind') { options.bind = value || '0.0.0.0'; i += 1; }
    else if (key === '--game-port') { options.gamePort = Number(value) || 2942; i += 1; }
    else if (key === '--rate') { options.rate = Math.min(Math.max(Number(value) || 10, 1), 20); i += 1; }
    else if (key === '--help' || key === '-h') { options.help = true; }
  }
  return options;
}

function text(value) {
  return typeof value === 'string' ? value.replace(/\s+/g, ' ').trim() : '';
}

function bool(value) {
  return value === true;
}

const options = parseArgs(process.argv.slice(2));

const CONFIG_DIR = process.pkg ? path.dirname(process.execPath) : __dirname;
const CONFIG_PATH = path.join(CONFIG_DIR, 'bridge-config.json');

function loadBridgeConfig() {
  try {
    return JSON.parse(fs.readFileSync(CONFIG_PATH, 'utf8'));
  } catch (error) {
    return {};
  }
}

function saveBridgeConfig() {
  try {
    fs.writeFileSync(CONFIG_PATH, JSON.stringify({
      passphrase: passphrase,
      token: options.token,
      port: options.port
    }, null, 2), 'utf8');
  } catch (error) {
    console.error('[bridge] 保存配置失败: ' + (error.message || error));
  }
}

const savedConfig = loadBridgeConfig();
if (!options.passphrase && typeof savedConfig.passphrase === 'string') {
  options.passphrase = savedConfig.passphrase;
}
if (!options.token && typeof savedConfig.token === 'string') {
  options.token = savedConfig.token;
}

if (options.help) {
  console.log([
    'StarDeck Bridge - Star Citizen telemetry -> WebSocket',
    '',
    'Usage:',
    '  node index.js [options]',
    '',
    'The game passphrase can be entered in the phone app instead of here.',
    '',
    'Options:',
    '  --passphrase <text>   Default passphrase; the app can override it (or env SC_TELEMETRY_PASSPHRASE)',
    '  --token <text>        Optional token the phone must send (or env STARDECK_BRIDGE_TOKEN)',
    '  --port <number>       WebSocket listen port (default 8765)',
    '  --bind <address>      WebSocket bind address (default 0.0.0.0)',
    '  --game-port <number>  Game telemetry gRPC port (default 2942)',
    '  --rate <1-20>         Max telemetry pushes per second (default 10)',
    '',
    'Enable in game: Options > Comms, FOIP, VR & Head Tracking >',
    '  Game Telemetry = Yes, Game Telemetry Actions = Yes'
  ].join('\n'));
  process.exit(0);
}

const protoPackage = grpc.loadPackageDefinition(
  protoLoader.loadSync(path.join(__dirname, 'proto', 'sc', 'game', 'telemetry', 'v1', 'api.proto'), {
    includeDirs: [path.join(__dirname, 'proto')],
    keepCase: false,
    longs: String,
    enums: String,
    defaults: true,
    oneofs: true
  })
).sc.game.telemetry.v1;

let passphrase = (options.passphrase || '').trim();
let metadata = buildMetadata(passphrase);

function buildMetadata(value) {
  const data = new grpc.Metadata();
  data.set('authorization', 'Bearer ' + value);
  return data;
}

const client = new protoPackage.GameTelemetryService(
  options.gameHost + ':' + options.gamePort,
  grpc.credentials.createInsecure()
);

const httpServer = http.createServer((request, response) => {
  const pathname = (request.url || '/').split('?')[0];
  if (pathname === '/pair.json') {
    response.writeHead(200, { 'Content-Type': 'application/json; charset=utf-8', 'Cache-Control': 'no-store' });
    response.end(JSON.stringify(pairingPayload()));
    return;
  }
  if (pathname === '/status') {
    response.writeHead(200, { 'Content-Type': 'application/json; charset=utf-8', 'Cache-Control': 'no-store' });
    response.end(JSON.stringify({
      gameConnected: gameConnected,
      hasPassphrase: passphrase.length > 0,
      port: options.port,
      clients: wss.clients.size
    }));
    return;
  }
  if (pathname === '/pair.png') {
    qrcode.toBuffer(JSON.stringify(pairingPayload()), { width: 560, margin: 2 }, (error, buffer) => {
      if (error) {
        response.writeHead(500, { 'Content-Type': 'text/plain; charset=utf-8' });
        response.end('QR error');
        return;
      }
      response.writeHead(200, { 'Content-Type': 'image/png', 'Cache-Control': 'no-store' });
      response.end(buffer);
    });
    return;
  }
  response.writeHead(200, { 'Content-Type': 'text/html; charset=utf-8', 'Cache-Control': 'no-store' });
  response.end('<!doctype html><html><head><meta charset="utf-8"><title>VerseMFD Bridge</title></head>' +
    '<body style="background:#08111a;color:#e8f3f7;font-family:sans-serif;padding:32px">' +
    '<h1 style="color:#3fe0d0">VerseMFD Bridge 正在运行</h1>' +
    '<p>WebSocket 端口：' + options.port + '</p>' +
    '<p>游戏遥测：' + (gameConnected ? '已连接' : '等待游戏 / 等待口令') + '</p>' +
    '<p>手机访问地址：ws://' + localAddresses().join(':' + options.port + ' 或 ws://') + ':' + options.port + '</p>' +
    '<p><img src="/pair.png" alt="pair" style="width:320px;height:320px;background:#fff;padding:12px;border-radius:12px"></p>' +
    '<p style="color:#7b8e9c">在 App 的连接设置里点「扫码连接」，扫描上面的二维码即可自动填入 IP、端口和口令。</p>' +
    '</body></html>');
});

function pairingPayload() {
  const addresses = localAddresses().filter((item) => !item.startsWith('127.'));
  return {
    v: 1,
    host: addresses.length > 0 ? addresses[0] : '127.0.0.1',
    port: options.port,
    token: options.token,
    pass: passphrase
  };
}
const wss = new WebSocketServer({ server: httpServer });

let latestPayload = null;
let latestRecvAt = 0;
let lastPushAt = 0;
let gameConnected = false;
let lastGameError = '';
let streamCall = null;
let reconnectTimer = null;

const { mapFrame, resetMappingState } = require('./mapping');

function sendTo(ws, payload) {
  if (ws.readyState === ws.OPEN) {
    ws.send(JSON.stringify(payload));
  }
}

function broadcast(payload) {
  const data = JSON.stringify(payload);
  wss.clients.forEach((ws) => {
    if (ws.readyState === ws.OPEN) {
      ws.send(data);
    }
  });
}

function broadcastStatus(message) {
  broadcast({
    type: 'status',
    gameConnected: gameConnected,
    message: message || lastGameError || ''
  });
}

function pushLatest() {
  if (!latestPayload) {
    return;
  }
  const sentAt = Date.now();
  broadcast(Object.assign({
    type: 'telemetry',
    recvAt: latestRecvAt,
    sentAt: sentAt,
    receivedAt: latestRecvAt || sentAt
  }, latestPayload));
}

function scheduleReconnect() {
  if (reconnectTimer) {
    return;
  }
  reconnectTimer = setTimeout(() => {
    reconnectTimer = null;
    startStream();
  }, 2000);
}

function stopStream() {
  if (streamCall) {
    const call = streamCall;
    streamCall = null;
    call.cancel();
  }
}

function startStream() {
  stopStream();
  if (!passphrase) {
    gameConnected = false;
    lastGameError = '等待 App 填写遥测口令';
    broadcastStatus(lastGameError);
    return;
  }
  console.log('[bridge] connecting telemetry stream to ' + options.gameHost + ':' + options.gamePort);
  resetMappingState();
  const call = client.telemetryStream({}, metadata);
  streamCall = call;
  call.on('data', (frame) => {
    if (streamCall !== call) {
      return;
    }
    if (!gameConnected) {
      gameConnected = true;
      lastGameError = '';
      console.log('[bridge] telemetry stream online');
      broadcastStatus('');
    }
    latestPayload = mapFrame(frame);
    latestRecvAt = Date.now();
    const now = Date.now();
    if (now - lastPushAt >= Math.floor(1000 / options.rate)) {
      lastPushAt = now;
      pushLatest();
    }
  });
  call.on('error', (error) => {
    if (streamCall !== call) {
      return;
    }
    streamCall = null;
    gameConnected = false;
    const raw = error && error.message ? error.message : String(error);
    if (raw.includes('UNAUTHENTICATED')) {
      passphrase = '';
      lastGameError = '口令错误或已失效，请在 App 设置中重新填写';
      console.error('[bridge] ' + lastGameError);
      broadcastStatus(lastGameError);
      return;
    }
    lastGameError = raw;
    console.error('[bridge] telemetry stream error: ' + lastGameError);
    broadcastStatus(lastGameError);
    scheduleReconnect();
  });
  call.on('end', () => {
    if (streamCall !== call) {
      return;
    }
    streamCall = null;
    gameConnected = false;
    lastGameError = 'stream closed';
    broadcastStatus(lastGameError);
    scheduleReconnect();
  });
}

wss.on('connection', (ws, request) => {
  const url = new URL(request.url || '/', 'http://localhost');
  if (options.token && url.searchParams.get('token') !== options.token) {
    sendTo(ws, { type: 'error', message: 'invalid token' });
    ws.close(4001, 'invalid token');
    return;
  }
  console.log('[bridge] phone connected (' + wss.clients.size + ' client(s))');
  sendTo(ws, { type: 'status', gameConnected: gameConnected, needsPassphrase: !passphrase, message: lastGameError });
  if (latestPayload) {
    sendTo(ws, Object.assign({
      type: 'telemetry',
      recvAt: latestRecvAt,
      sentAt: Date.now(),
      receivedAt: latestRecvAt || Date.now()
    }, latestPayload));
  }

  ws.on('message', (raw) => {
    let message;
    try {
      message = JSON.parse(raw.toString());
    } catch (error) {
      sendTo(ws, { type: 'error', message: 'malformed json' });
      return;
    }
    if (!message || typeof message.type !== 'string') {
      sendTo(ws, { type: 'error', message: 'missing message type' });
      return;
    }

    if (message.type === 'auth') {
      const value = typeof message.passphrase === 'string' ? message.passphrase.trim() : '';
      if (!value) {
        sendTo(ws, { type: 'error', message: '口令不能为空' });
        return;
      }
      passphrase = value;
      metadata = buildMetadata(passphrase);
      gameConnected = false;
      lastGameError = '正在验证口令…';
      broadcastStatus(lastGameError);
      console.log('[bridge] passphrase received from app, reconnecting');
      saveBridgeConfig();
      startStream();
      return;
    }

    if (message.type === 'ping') {
      sendTo(ws, { type: 'pong', at: Date.now() });
      return;
    }

    if (message.type === 'action') {
      const actionName = typeof message.name === 'string' ? message.name : '';
      if (!actionName) {
        sendTo(ws, { type: 'error', message: 'missing action name' });
        return;
      }
      const request = { actionName: actionName };
      console.log('[bridge] action -> ' + actionName);
      if (typeof message.holdMs === 'number' && message.holdMs > 0) {
        request.holdMs = Math.min(Math.round(message.holdMs), 10000);
      }
      client.triggerGameAction(request, metadata, (error, response) => {
        if (error) {
          sendTo(ws, { type: 'ack', action: actionName, ok: false, status: 'ERROR', message: error.message || String(error) });
          return;
        }
        const status = response && response.status ? response.status : '';
        console.log('[bridge] action result ' + actionName + ' -> ' + status);
        sendTo(ws, {
          type: 'ack',
          action: actionName,
          ok: status === 'TRIGGER_GAME_ACTION_STATUS_OK',
          status: status,
          message: response && response.message ? response.message : ''
        });
      });
      return;
    }

    if (message.type === 'listActions') {
      client.listTriggerableActions({}, metadata, (error, response) => {
        if (error) {
          sendTo(ws, { type: 'error', message: error.message || String(error) });
          return;
        }
        const actions = response && Array.isArray(response.actions)
          ? response.actions.map((item) => ({
              name: text(item.actionName),
              category: text(item.category),
              holdable: bool(item.holdable)
            }))
          : [];
        sendTo(ws, { type: 'actions', actions: actions });
      });
      return;
    }

    sendTo(ws, { type: 'error', message: 'unknown message type: ' + message.type });
  });

  ws.on('close', () => {
    console.log('[bridge] phone disconnected (' + wss.clients.size + ' client(s))');
  });
});

function localAddresses() {
  const result = [];
  const interfaces = os.networkInterfaces();
  Object.keys(interfaces).forEach((name) => {
    (interfaces[name] || []).forEach((item) => {
      if (item && item.family === 'IPv4' && !item.internal) {
        result.push(item.address);
      }
    });
  });
  return result.length > 0 ? result : ['127.0.0.1'];
}

httpServer.on('error', (error) => {
  console.error('[bridge] server error: ' + (error.message || error));
});

httpServer.listen(options.port, options.bind, () => {
  console.log('[bridge] HTTP + WebSocket listening on ' + options.bind + ':' + options.port);
  console.log('[bridge] 手机可访问以下地址（把 IP 填到 App 的电脑地址里）：');
  localAddresses().forEach((address) => {
    console.log('  ws://' + address + ':' + options.port);
    console.log('  http://' + address + ':' + options.port + '  （手机浏览器打开可自检网络）');
  });
  console.log('[bridge] 手机打不开 http 页面时，请运行「允许防火墙 8765.bat」。');
  if (passphrase) {
    saveBridgeConfig();
  }
  const pairing = pairingPayload();
  const pairingText = JSON.stringify(pairing);
  console.log('[bridge] 配对二维码（App → 连接设置 → 扫码连接）：');
  qrcode.toString(pairingText, { type: 'terminal', small: true }, (error, output) => {
    if (!error) {
      console.log(output);
    }
    console.log('[bridge] 配对内容：' + pairingText);
    console.log('[bridge] 二维码图片：' + path.join(CONFIG_DIR, 'verse-pair.png'));
  });
  qrcode.toFile(path.join(CONFIG_DIR, 'verse-pair.png'), pairingText, { width: 560, margin: 2 }, (error) => {
    if (error) {
      console.error('[bridge] 生成二维码图片失败: ' + (error.message || error));
    }
  });
  startStream();
});





