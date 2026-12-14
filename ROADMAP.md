# 和弦后续计划 · ChordWeave roadmap

当前公开版本为 v0.8.2 Alpha。以下是拟定顺序，版本号可能调整。每一步先用离线样例验收，真实客户端测试需单独授权。

These milestones are proposed after v0.8.2 Alpha. Versions may change. Start with offline fixtures and obtain consent for live provider tests.

## 0.8.3 · 思考档位与权限可见性 / Effort and access

- 在协作台按成员读取客户端支持的思考档位，默认跟随客户端。支持单独选择，显示实际确认值。无回传时标明未知。
- 区分角色限制、和弦授权和客户端限制。显示只读原因，允许按任务申请必要的文件读取和工具权限。复核默认不改原件。
- 验收时用同一型号设置两个不同档位，验证会话互不影响。客户端拒绝时给出原因，不能静默降档或提权。

Expose confirmed effort and effective permissions per member. Test independent settings and explicit refusals without silent fallback or escalation.

## 0.8.4 · 智能分配与图像生成 / Capability checks and image generation

- 先判断交付物所需能力，再按质量、成本和历史成功率排序。依据包括模型、接入方式、可用工具、依赖和实际权限。
- 区分看图、撰写提示词和生成图片。接入可选的图像生成工具，检查真实文件能否解码。没有合适执行者时，在调用前提示配置，保留手动改选。
- 验收覆盖纯文本模型、文本模型配生图工具、原生生图和工具不可用四种情况。提示词不能计作图片交付。

Check eligibility before ranking. Test text-only, tool-assisted, native and unavailable image generation. Require a valid image for an image task.

## 0.9.0 · 多任务工作区 / Independent tasks

- 为每个任务隔离草稿、团队、材料快照、会话、审批、事件和停止操作。保留默认产出位置，支持任务子目录和同名冲突提示。
- 用两个任务交叉审批、停止其中一个并重启应用，检查记录和文件归属。

Isolate task state, sessions, approvals and outputs. Verify that stopping one task leaves the other intact and that history survives restart.

## 0.9.1 · 并行调度 / Parallel scheduling

- 区分任务并行数与任务内执行人数。按服务商限制并发，对同一目录写入和桌面控制排队。展示等待原因，支持单独取消。
- 验收两个独立任务能同时推进，争用同一资源时不会相互覆盖。

Run independent tasks concurrently. Queue conflicting writes and desktop operations with visible reasons and per-task cancellation.

## 0.9.2 → 1.0 · 可靠性 / Reliability

在本地按任务类型记录成功率、耗时和失败原因，允许清除统计。稳定版前复测升级保留、权限边界、异常恢复、中英文界面与 Windows 安装包。

Use resettable local performance statistics. Check upgrades, permissions, recovery, localization and Windows packaging before a stable release.
