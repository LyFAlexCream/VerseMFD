# 更新日志

## v1.1.2 — 2026-12-28

### 修复
- **桥接开着、游戏关闭后再开游戏，桥接长时间连不上（实测等 19s ~ 2 分钟）**：gRPC 通道连接失败后重连退避按指数增长（上限 120s），桥接每 2 秒新建一次 `telemetryStream` 调用但都落在这条已进入长退避的旧通道上，游戏重新启动后要等通道下一次重试才连上
  - `startStream()` 每次（重）连都 `client.close()` 并新建 `GameTelemetryService` 客户端（全新通道，立即可连），新通道同时设置 `initial/min_reconnect_backoff_ms=500`、`max_reconnect_backoff_ms=2000`
  - 隔离复现（假游戏 gRPC，游戏关闭 45s 后再开）：修复前恢复 18.95s，修复后 1.24s；关闭 100s 后开游戏同样约 1~2s 内恢复
  - App 端不需要改：桥接连上后照常广播 `status(gameConnected:true)` + 遥测帧，App 自动回到「遥测在线」

## v1.1.1 — 2026-12-28

### 修复
- **App 触发的物理按键（`{"type":"hotkey","key":"H"|"J"}`）在游戏里不生效**：旧实现用 PowerShell `keybd_event(vk, 0, …)`，扫描码为 0，Star Citizen 收不到按键
  - 改为调用随载荷分发的 `bridge/keyinject.exe`：`SendInput` + `KEYEVENTF_SCANCODE`（真实扫描码，H=0x23 / J=0x24），按住 70ms（可由 `holdMs` 30–3000ms 覆盖）后抬起
  - 注入前校验前台窗口所属进程必须是 `StarCitizen`（游戏在后台时不再乱发键），并如实回执：`ok:false, message:'game window not focused'`
  - 支持 `holdMs` 字段；`keyinject.exe` 为 .NET 8 自包含单文件（源码见 `tools/keyinject/`），不依赖系统安装 .NET 或 PowerShell 编译
- 桥接日志新增每键结果：`[bridge] hotkey:H -> ok=true vk=0x48 scan=0x23 fg=StarCitizen | Star Citizen`

## v1.1.0 — 2026-12-27

### 新增
- **浅色 / 深色双主题**：默认跟随 Windows 系统深浅色（`AppsUseLightTheme`，监听 `WM_SETTINGCHANGE` 实时切换，含轮询兜底），可在设置里固定为浅色或深色
- **设置弹层**（标题栏齿轮按钮）：
  - 外观主题：跟随系统 / 浅色 / 深色
  - 右上角退出按钮 `×`：显示 / 隐藏（**默认隐藏**）
  - 点 `×` 退出时：隐藏到托盘（默认）/ 直接退出
  - 点 `—` 最小化时：最小化到任务栏（默认）/ 隐藏到托盘
  - 退出程序
- **托盘常驻**：隐藏到托盘后桥接继续运行；双击托盘图标恢复窗口，右键「显示主界面 / 退出程序」
- 标题栏徽章改为**透明底**（浅色主题用原色徽章，深色主题用提亮版），不再有白色圆角底块
- 兼容 `--shot` 离屏截图参数扩展（`--light` / `--dark` / `--theme` / `--settings`）

### 变更
- 设置全部自动保存到 `%APPDATA%\VerseMFD\bridge-gui.ini`（新增 `theme` / `showexit` / `closetray` / `mintray`，与原有 `ip/port/pass/token/remember` 兼容）
- 右上角按钮动态布局：隐藏 `×` 时 `⚙ 设置` 与 `— 最小化` 自动靠右排齐

### 工程
- 源码整理入 Git 仓库；`QRCoder` 改用 NuGet 包引用；新增 `scripts/make-payload.py`、`scripts/build.ps1` 与 GitHub Actions CI（`v*` 标签自动发布 Release）

## v1.0.0 — 2026-12-20

- 首个版本：单文件 `VerseMFD-Bridge.exe`（.NET 8 WinForms 自绘界面 + 内嵌 Node.js 桥接引擎）
- 电脑 IP 下拉、端口、游戏遥测口令（明文切换）、Token、记住 IP 和口令
- 配对二维码（`/pair.json` 内容）、`/status` 实时状态轮询、运行日志
- 一键防火墙放行 8765（管理员 UAC）、关闭窗口自动停止桥接
- `--selftest` 自检模式
