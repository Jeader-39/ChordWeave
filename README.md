# 和弦 · ChordWeave

[简体中文](README.md) · [English](README.en.md) · [v0.9.0 Alpha](https://github.com/Jeader-39/ChordWeave/releases/tag/v0.9.0) · [Roadmap](ROADMAP.md) · [Issues](https://github.com/Jeader-39/ChordWeave/issues)

**多个 AI，一起完成一项任务。** 和弦是一款 Windows 桌面应用。让不同模型各自提案，选中你喜欢的方案，再让团队分工执行。简单问题也可以交给一个 AI 独立完成。

[**下载安装版 · Windows x64**](https://github.com/Jeader-39/ChordWeave/releases/download/v0.9.0/ChordWeave-v0.9.0-win-x64-Setup.exe)　[便携 ZIP](https://github.com/Jeader-39/ChordWeave/releases/download/v0.9.0/ChordWeave-v0.9.0-win-x64.zip)　[安装版校验值](https://github.com/Jeader-39/ChordWeave/releases/download/v0.9.0/ChordWeave-v0.9.0-win-x64-Setup.exe.sha256)　[ZIP 校验值](https://github.com/Jeader-39/ChordWeave/releases/download/v0.9.0/ChordWeave-v0.9.0-win-x64.zip.sha256)

> 个人非商业使用免费。Alpha 暂未签名。下图为隔离测试界面，模型、任务和素材均为示例。

![协作台的五个音符分别代表主控、三位执行成员和复核](docs/screenshots/v090-team.png)

## 从一个问题，走到一份作品

### 先看不同方案，再决定怎么做

比如摄影社要拍一部日落短片。把分镜、图片和视频放上圆桌，请不同成员分别考虑预算、路线和雨天备选。比较提案、追问细节，再把选中的方案带到协作台。导入后仍可编辑，确认才发送。

![圆桌竞案支持图文与视频参考](docs/screenshots/v090-roundtable.png)

### 需要你决定时，团队会等你

选择音符调整模型，或者让和弦按任务推荐成员。执行中可以查看进度，遇到关键取舍时，成员可以暂停提问。只需一位助手时切到独奏台，用 @ 引用已有对话。

![任务遇到雨天备选时暂停征求意见](docs/screenshots/v090-decision.png)

### 让能执行的成员负责交付

工具中心显示本机找到的运行环境。授权后，支持执行的客户端能在本轮目录编写代码和检查文件。和弦会按任务对图片或视频做基础检查，例如抽帧核对分辨率和时长。检测到程序并不保证客户端已登录或拥有运行权限。

![共享创作环境与各客户端权限](docs/screenshots/v090-workspace.png)

## 初次使用

1. 安装 Setup，或完整解压便携 ZIP 后运行 ChordWeave.exe。升级前请从托盘退出旧版并备份重要数据。安装目录和产出目录可分别设置。
2. 可以先体验离线示例。正式任务需要配置 API 或登录对应的客户端。支持接入 Codex、Antigravity、WorkBuddy 等，具体功能随客户端及通道变化。
3. 在设置中选择产出位置，核对成员、共享材料、权限及费用提示，再开始任务。模型和外部工具可能收费。圆桌 API 截断恢复默认勾选，每位每次最多追加两次，计入本场上限，可在发送前关闭。

## 使用边界与反馈

- 桌面程序依赖 .NET Framework 4.8 和 WebView2。缺少组件时安装器会征求确认。Codex ACP 需 Node.js 24+。可选软件与模型账号需自行准备。
- 设置与任务保存在本机。调用在线模型时，选中的材料、提示和工具结果可能传给相应服务。仅给可信任务授权。记忆建议由你确认后保存。
- 内置视频仅支持最长 60 秒的无声 720p 静态分镜。复杂动画、音轨及剪辑取决于客户端和本地软件。媒体检查不评价内容质量。
- [提交问题](https://github.com/Jeader-39/ChordWeave/issues/new) 或 [邮件反馈](mailto:chordweave.feedback@outlook.com)。请附版本、通道、复现步骤及脱敏截图，勿附密钥和私人文件。可查阅 [上一版使用指南](https://github.com/Jeader-39/ChordWeave/blob/v0.8.7/README.md)。

### 复用与许可

桌面版由 Jeader-39 维护，供个人非商业用途免费使用。开发过程中使用了 OpenAI Codex 辅助编程、排查与测试。

从 0.8.7 开始，公开仓库维护文档、示例截图和 [MIT 通用模块](modules/README.md)。桌面版的调度、恢复、模型接入和界面实现在私有仓库维护。公开源码压缩包不包含完整桌面工程，运行请下载 Windows Setup / ZIP。旧版本历史仍可查看，模块授权仅适用于明确标出的文件。

成员状态统计移植自 [T3 Code](https://github.com/pingdotgg/t3code/blob/d5bda09f5f92fbeaf93527ad1e541a4aa26cf68f/packages/client-runtime/src/state/subagentDisplay.ts#L56-L66)，保留 T3 Tools Inc. 的 MIT 许可。无需额外安装 T3 Code。详见 [许可边界](LICENSE.md)。
