# 更新日志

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
