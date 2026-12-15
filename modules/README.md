# ChordWeave modules · 和弦通用模块

These source files are used by the Windows desktop application and work independently of the private application repository. Copy only the files you need and keep the applicable license notices.

以下文件由桌面版实际使用，可单独复用。保留 [MIT 许可](LICENSE.txt)，使用状态模块时还需保留 [T3 Tools 许可](T3-LICENSE.txt)。

| 文件 / File | 用法 / Usage |
| --- | --- |
| status.js | `countMemberStates(['running','failed'])` 汇总成员状态。The host supplies localized labels. |
| pathFilter.js | `skipFolderEntry('project/.env')` 返回 true。A selection heuristic, not a guarantee that files contain no secrets. |
| TextJoin.cs | `TextJoin.Merge(first, next)` 合并续写正文。Exact boundaries only. Check repeated phrases manually. |
| KeyVault.cs | Windows DPAPI, CurrentUser. 在自有应用的独立可写目录调用 `KeyVault.Update(dir, changes, false)` 和 `KeyVault.Read(dir)`。Do not point tests at a real vault. |

JS uses CommonJS or browser scripts. Run `node test.cjs`. On Windows with .NET Framework 4.8 run `./test.ps1`. The C# files compile into your own assembly with System.Security and System.Web.Extensions.

## Attribution

The state classifier adapts [T3 Code's summarizeSubagentStatuses](https://github.com/pingdotgg/t3code/blob/d5bda09f5f92fbeaf93527ad1e541a4aa26cf68f/packages/client-runtime/src/state/subagentDisplay.ts#L56-L66) to plain JavaScript. Copyright (c) 2026 T3 Tools Inc. It returns counts instead of translated text. The app distinguishes activity from work still queued. No T3 service, account or runtime is required.
