# 和弦开发计划 · ChordWeave roadmap

[简体中文](README.md) · [English](README.en.md) · [Issues](https://github.com/Jeader-39/ChordWeave/issues)

v0.8.6 已支持并行旋律、成员重试、思考档位选择和按轮保存产出。下面是拟定优先级，版本号和顺序会根据反馈调整，暂未承诺发布日期。

Parallel melodies, worker retries, effort selection and per-turn output folders shipped in v0.8.6. The following milestones are proposals. Feedback may change their order and scope.

## v0.8.7 · 中断恢复 / Recovery

- 把已收到的正文、失败原因和后续选项放在一起。重试前展示将重发的材料，区分手动续写、重新生成和仅重试复核。
- 用长文、空响应、断线和主动停止验证。重开应用后应能找到已保存的片段，避免重复执行写文件操作。

Show partial text alongside the failure and preview what a retry will resend. Test long responses, empty replies, disconnects and cancellation. Recover saved fragments after restart without repeating file writes.

## v0.8.8 · 按交付能力选人 / Assignment by capability

- 在模型排序前检查接入方式、工具和实际权限，分别显示请求的思考档位与客户端确认的档位。
- 用图片任务验证。能理解图片或编写提示词的模型不一定能生成图片。缺少生成能力时提前提示，完成后检查图片能否打开。

Check available tools and permissions before ranking models. Distinguish requested effort from confirmed effort. For image tasks, check whether the selected worker can actually generate a decodable image and warn before dispatch when no route is available.

## v0.9.x · 文件与并行调度 / Files and scheduling

- 支持更多工作表、跨轮选择上次产出、对比修改前后版本。
- 按平台限制并发，对同一桌面窗口和外部工具的冲突排队。显示等待原因，并允许单独取消。

Add sheet selection, explicit reuse of prior outputs and version comparison. Queue conflicting desktop and tool operations, explain waits and support cancellation per task.

## 走向 1.0 / Toward 1.0

优先验证 Windows 更新、备份恢复、权限边界、中英文界面和安装包签名。其他桌面系统仍在评估中。

Prioritize Windows upgrades, backup and recovery, permission boundaries, localization and signing. Support for other desktop platforms remains under evaluation.
