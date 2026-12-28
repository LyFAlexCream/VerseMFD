# VerseMFD · PC 客户端（VerseMFD Bridge）

[![build](https://github.com/LyFAlexCream/VerseMFD/actions/workflows/build.yml/badge.svg)](https://github.com/LyFAlexCream/VerseMFD/actions/workflows/build.yml)
[![release](https://img.shields.io/github/v/release/LyFAlexCream/VerseMFD?display_name=tag)](https://github.com/LyFAlexCream/VerseMFD/releases/latest)
[![downloads](https://img.shields.io/github/downloads/LyFAlexCream/VerseMFD/total)](https://github.com/LyFAlexCream/VerseMFD/releases)
[![license](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

《星际公民》（Star Citizen）电脑端遥测桥接的**图形界面 + 单文件可执行程序**。
把游戏只监听本机的 gRPC 遥测（`127.0.0.1:2942`）转换成局域网 WebSocket / HTTP，供 HarmonyOS「星控 VerseMFD」平板 HUD 连接使用；同时提供扫码配对、一键防火墙放行、托盘常驻、浅色/深色双主题。

> 只需要一个 `VerseMFD-Bridge.exe`，无需安装 Node.js、.NET 运行时或任何其他文件。

![浅色界面](docs/screenshots/idle-light.png)

| 深色（跟随系统自动切换） | 设置弹层 |
| --- | --- |
| ![深色界面](docs/screenshots/idle-dark.png) | ![设置](docs/screenshots/settings-light.png) |

## 架构

```
┌────────────────────┐   gRPC / Protobuf    ┌──────────────────────────────┐   WebSocket / JSON    ┌────────────────────┐
│  Star Citizen 客户端 │ ───────────────────▶ │      VerseMFD Bridge         │ ────────────────────▶ │  VerseMFD 平板 HUD  │
│   127.0.0.1:2942   │ ◀─────────────────── │  GUI (WinForms) + Node 桥接   │ ◀──────────────────── │   HarmonyOS NEXT   │
└────────────────────┘   遥测流 + 指令回执     │  TCP 0.0.0.0:8765            │   状态 / 指令 / 配对   └────────────────────┘
                                              └──────────────────────────────┘
```

- **GUI 层**：C# WinForms（.NET 8）全自绘界面，图标/标题栏/卡片/主题切换/托盘；负责 IP、端口、口令、二维码、启停桥接、防火墙、日志。
- **桥接层**：内嵌的 Node.js 引擎（`bridge/index.js`：`@grpc/grpc-js` + `@grpc/proto-loader` + `ws` + `qrcode`），首次运行时从 exe 资源解压到
  `%LOCALAPPDATA%\VerseMFD\BridgeEngine`，之后由 GUI 以子进程方式拉起。
- **单文件打包**：`node.exe` + 桥接源码 + `node_modules` 打成一个 `payload.zip` 作为 .NET 嵌入资源，与 .NET 8 自包含运行时一起封进 exe。

## 下载与使用

前往 [Releases](https://github.com/LyFAlexCream/VerseMFD/releases/latest) 下载 `VerseMFD-Bridge-Windows.zip`，解压后运行 `VerseMFD-Bridge.exe`：

1. 确认 **电脑 IP**（下拉选择局域网网卡，右侧 ↻ 刷新）
2. 端口默认 `8765`；填写 **游戏遥测口令**（游戏内 Telemetry 口令，可选）
3. 点击 **生成二维码 · 启动桥接** → 右侧出现配对二维码
4. 平板 App → **连接设置** → 扫码连接
5. 需要时可勾选 **记住 IP 和口令**（保存在 `%APPDATA%\VerseMFD\bridge-gui.ini`）

游戏内设置：`Options → Comms, FOIP, VR & Head Tracking`

```
Game Telemetry = Yes
Game Telemetry Actions = Yes
```

> 平板打不开 / 连不上时，点窗口内 **防火墙放行 8765（管理员）**（UAC 确认即可，等价于放行 TCP 8765 入站）。
> 首次运行会解压桥接引擎到 `%LOCALAPPDATA%\VerseMFD\BridgeEngine`（约 6 秒，之后秒开）。

## 功能

- **配对二维码**：`/pair.json` 内容（IP / 端口 / 口令 / Token）生成二维码，扫码即连
- **实时状态**：桥接服务 ● 运行中·端口 / 游戏遥测 ● 已连接 / 等待游戏 / 等待口令 / 手机客户端数 / 本机 ws 地址
- **运行日志**：桥接输出实时滚动（自动换行、一键清空）
- **双主题**：浅色 / 深色，默认**跟随系统**（`AppsUseLightTheme` + `WM_SETTINGCHANGE` 实时切换），也可在设置里锁定
- **右上角按钮**：`⚙ 设置`、`— 最小化`、`× 退出`（**默认隐藏**，可在设置中打开）
- **设置弹层**（自动保存到 INI）：
  - 外观主题：跟随系统 / 浅色 / 深色
  - 显示退出按钮 ×：默认隐藏（隐藏后可从托盘右键退出程序）
  - 点 × 退出时：**隐藏到托盘（默认）** / 直接退出
  - 点 — 最小化时：最小化到任务栏（默认） / 隐藏到托盘
  - 退出程序
- **托盘常驻**：隐藏到托盘时桥接继续工作；双击托盘图标恢复窗口，右键可「显示主界面 / 退出程序」
- **窗口无边框**：自绘标题栏可拖动，最小化 / 关闭行为按设置执行

### 设置项（`%APPDATA%\VerseMFD\bridge-gui.ini`）

| 键 | 说明 | 默认 |
| --- | --- | --- |
| `ip` / `port` / `pass` / `token` | 记住的连接参数（`pass` 为 Base64，仅 `remember=1` 时写入） | — |
| `remember` | 是否记住连接参数 | `0` |
| `theme` | `auto` / `light` / `dark` | `auto` |
| `showexit` | 是否显示右上角退出按钮 `×` | `0` |
| `closetray` | 点 `×` 隐藏到托盘（`1`）或直接退出（`0`） | `1` |
| `mintray` | 点 `—` 隐藏到托盘（`1`）或最小化到任务栏（`0`） | `0` |

## 仓库结构

```
VerseMFD-Bridge.csproj        .NET 8 WinForms 单文件工程（QRCoder NuGet + 内嵌 payload.zip / 图标）
src/Program.cs                GUI 全部源码（自绘界面、主题、设置、托盘、引擎解压与进程管理、自检）
assets/titlebar_icon*.png     标题栏徽章（浅色=透明底原色 / 深色=透明底提亮）
app.ico                       应用图标（多尺寸）
bridge/                       Node.js 桥接源码
  index.js                    gRPC → WebSocket / HTTP 服务（/status、/pair.json、/pair.png、/）
  mapping.js                  遥测字段 → HUD 数据映射
  package.json                依赖（@grpc/grpc-js、@grpc/proto-loader、ws、qrcode）
  proto/sc/game/telemetry/v1/ Star Citizen Telemetry SDK 5.0 proto（api.proto / types.proto）
scripts/
  make-payload.py             打包运行载荷 payload.zip（node.exe + bridge + node_modules）
  build.ps1                   Windows 一键构建（依赖 → node.exe → payload → publish）
docs/screenshots/             界面截图
.github/workflows/build.yml   CI：自动构建 zip 产物；推送 v* 标签自动发布 Release
```

## 从源码构建

**要求**：Windows x64、[.NET 8 SDK](https://dotnet.microsoft.com/download)、[Node.js](https://nodejs.org/)（含 npm）、Python 3。

```powershell
# 1) 安装桥接生产依赖
cd bridge
npm install --omit=dev
cd ..

# 2) 一键构建（缺少 runtime\node.exe 时会自动下载 Node.js；再打 payload.zip 并 publish 单文件 exe）
powershell -ExecutionPolicy Bypass -File scripts\build.ps1
# 产物：dist\VerseMFD-Bridge.exe
```

手动分步：

```powershell
# 生成 payload.zip（node.exe 可用 --node 指定，或环境变量 NODE_EXE）
python scripts\make-payload.py --node "C:\Program Files\nodejs\node.exe"

# 发布自包含单文件
dotnet publish VerseMFD-Bridge.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -o dist
```

**CI 发布**：push 到 `main` 会自动构建并上传 `VerseMFD-Bridge-Windows.zip` 产物；推送形如 `v1.1.0` 的标签会自动创建 GitHub Release 并附加同名 zip（平板 App 内的下载链接即指向 `releases/latest/download/VerseMFD-Bridge-Windows.zip`）。

## 调试参数与命令行

| 参数 | 说明 |
| --- | --- |
| `--selftest <report.txt>` | 自检：解压引擎 → 启动桥接 → 生成二维码 → 请求 `/status`、`/pair.json`，结果写入报告并退出（不依赖桌面窗口） |
| `--shot <out.png> [--dark\|--light] [--settings] [--run]` | 离屏截图（`DrawToBitmap`），`--settings` 展开设置弹层，`--run` 先启动桥接再截运行态；测试模式不写 INI、不显示托盘 |

桥接引擎本身支持：`--port` `--bind` `--passphrase` `--token` `--rate`；环境变量 `SC_TELEMETRY_PASSPHRASE`、`STARDECK_BRIDGE_TOKEN`。

## 桥接协议速查（局域网 `http://<PC-IP>:8765`）

| 路径 | 说明 |
| --- | --- |
| `GET /status` | `{ gameConnected, hasPassphrase, port, clients }` 运行状态 |
| `GET /pair.json` | 配对信息 `{ v, host, port, token, pass }`（二维码内容） |
| `GET /pair.png` | 配对二维码图片 |
| `GET /` | 浏览器自检页（显示可访问地址 + 二维码） |
| `WS ws://<PC-IP>:8765` | 遥测数据流与指令通道（配置了 Token 时需携带 `?token=`） |

游戏遥测源：`127.0.0.1:2942`（Star Citizen Telemetry SDK 5.0，gRPC）；WebSocket 默认 `0.0.0.0:8765`。

## 致谢

- 遥测协议：[Star Citizen Telemetry SDK 5.0](https://developers.robertsspaceindustries.com/sc/sdk/5.0.0/) · proto 参考 [cig-oss/sc-stardeck-plugin](https://github.com/cig-oss/sc-stardeck-plugin)
- 二维码：[QRCoder](https://github.com/codebude/QRCoder)（MIT）
- 运行时：[.NET 8](https://dotnet.microsoft.com/) · [Node.js](https://nodejs.org/)

## 许可

[MIT](LICENSE)
