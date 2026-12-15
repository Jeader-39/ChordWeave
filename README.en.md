# 和弦 · ChordWeave

**[下载 Windows x64 版 · Download for Windows x64](https://github.com/Jeader-39/ChordWeave/releases/download/v0.8.6/ChordWeave-v0.8.6-win-x64.zip)**　·　v0.8.6 Alpha

[简体中文](README.md)　/　[English](README.en.md)　·　[发布说明 · Release notes](https://github.com/Jeader-39/ChordWeave/releases/tag/v0.8.6)　·　[开发计划 · Roadmap](ROADMAP.md)　·　[反馈 · Issues](https://github.com/Jeader-39/ChordWeave/issues)

和弦让多个 AI 在同一台电脑上分工协作。点选音符，为主控、执行和复核分别选择模型，也可以让和弦按任务自动编排。团队可以共享你选中的记忆、技能和工具。

ChordWeave is a Windows desktop app for coordinating AI agents. Select a note to assign a model to the lead, a worker or the reviewer, or let ChordWeave suggest a team. Agents share the memories, skills and tools you choose.

Start with a slide deck, then ask the team to keep the first slide and turn the second into a timeline. Review files from each turn in the same conversation and reattach the original when needed.

![Follow-up conversation and file actions](docs/screenshots/chat86.png)

| Inspect or retry a worker | Browse a presentation locally |
| --- | --- |
| ![Worker progress](docs/screenshots/parallel83.png) | ![Slide viewer](docs/screenshots/slides86.png) |

*Actual v0.8.6 test windows with demo tasks, simulated replies and usage.*

## Changes since v0.8.2



- **0.8.6** adjusts API output budgets, continues truncated text and saves available fragments. Open dated per-turn folders and preview PPTX, DOCX, XLSX and Markdown locally.
- **0.8.5** puts attachments above the composer and consolidates history under Recent tasks.
- **0.8.4** adds follow-up turns, task management, draggable roles, effort controls, folders and archives.
- **0.8.3** adds parallel melodies, live progress, inactivity warnings and individual worker recovery.

Finish running tasks, quit from the tray, back up your workspace, extract the complete ZIP into a new folder and run `ChordWeave.exe`. This unsigned Windows x64 preview requires .NET Framework 4.8 and WebView2 Runtime.

**Limits and costs.** New tasks select all memories and skills by default. Check what you send to providers. Automatic continuation can add up to two billed requests per API member. Disable it before sending if needed. Native clients control their own limits. Check joins and reattach originals when needed. Follow-ups share excerpts from up to six turns. Office previews simplify layout and show only the first Excel sheet. Tests used local fixtures and simulated models. Live provider coverage is incomplete.

Next priorities are recovery, capability-aware assignment, document viewing and scheduling. Please report problems via [Issues](https://github.com/Jeader-39/ChordWeave/issues/new) or [email](mailto:chordweave.feedback@outlook.com) with the version, connection type, reproduction steps and redacted screenshots. Never include keys or private documents.



See the [roadmap](ROADMAP.md) for proposed milestones. Memories and task records are stored locally in plain text.

### 快速开始 · Quick start

| 简体中文 | English |
| --- | --- |
| 完整解压 ZIP，运行 `ChordWeave.exe`。升级前从系统托盘退出旧版。 | Extract the entire ZIP and run `ChordWeave.exe`. If upgrading, quit the previous version from the system tray first. |
| 在「设置 → 常规」选择产出目录，在「模型设置」验证连接。 | Choose an output folder in Settings → General, then verify a connection in Models. |
| 回到协作台，先用示例材料尝试分工。在线任务会将所选内容发送给对应服务商，可能产生费用。 | Start with sample material in the workspace. Online tasks send selected content to your providers and may incur charges. |

Windows x64 · .NET Framework 4.8 · WebView2 Runtime

Choose Overwrite all or Keep all for conflicts and adjust individual sources before confirming. Bulk overwrite uses the selected source or the first listed one. Close instructions from the bottom right or press Esc.


## Reference

### Outputs and continuations

- Open the output folder during a run or from any completed turn. Each turn has a local date and time folder such as `2026-12-15/113024-a82e913c`. Retries reuse its directory when available. Older records keep their saved locations. External MCP services retain their connected working directories.
- View DOCX, PPTX, XLSX and Markdown locally, up to 30 MB per file. Office previews simplify layout and may omit images or charts. The spreadsheet preview shows up to 1000 rows of the first sheet and 26 cells per row. Markdown formatting can break across pages.
- Text APIs use the output limit from the provider catalog or a manual model entry. Unknown limits default to 8192 tokens for leads and workers and 12000 for reviewers. Requests are capped at 32768 tokens and adjusted using estimated context usage.
- Disable automatic continuation at confirmation if needed. Truncated API text can trigger up to two extra billed requests per member with existing context and no new tool calls. Check joins for repetition. Failed turns retain available text in failure details. The app also attempts to save partial API text to Partial-*.md. No text can be recovered if none arrived. CLI and ACP limits remain client-controlled.

### Continuing a conversation

Use Show more to expand the recent list or All to search history. Attachments appear above the composer heading. Open a recent or pinned team task and enter a revision. Confirming starts a new team run and can incur charges. Each turn retains its own details. Expand the preview to inspect excerpts from up to six preceding turns, including requests, worker and reviewer output and some filenames. Reattach any necessary originals. Check selected memories and skills before sending. Clients can access the output directory. Back up important files. Offline and incompatible legacy records open in detail view.

- Right-click or use the ellipsis to rename, pin, archive or delete a whole conversation. Outputs and local attachment copies remain on disk.
- Select a note to adjust reasoning effort where available. Support varies by model and account. Refresh Antigravity variants first.
- Use Folder next to Open file or drop it onto the window. ZIP previews support up to 512 items. Other archives depend on system tar, with up to 100 attempts. Preview budget is about 12 MB per archive. Hidden, sensitive, large or encrypted entries may be skipped. PDF text requires system PyManager Python and PyMuPDF. No OCR. Unsupported files can appear as metadata. Clients may read or upload optional local copies.

## Parallel melodies

- Create a new melody with Ctrl + N. Expand Workspace to switch between active melodies and recent tasks. Drafts last until exit. Drag any note or press Alt + Left/Right. Moving to or from an end swaps roles. Workers reorder by insertion.
- Each turn writes to its own dated subfolder. Root-bound external services are excluded during parallel dispatch. Folder tracking does not sandbox native clients. Avoid controlling the same desktop window from multiple tasks.
- Select a worker to inspect events, stop, restart or replace it. A 60-second silence warning does not mean that the client stopped. Thinking is shown only when reported. Retry missing workers in history to continue to review. Charges and previously executed actions may persist.
- Open or drop UTF-8 text and code files without a fixed byte limit. Large files stream from disk. Office import extracts at most 8 million characters per file with 128 MB of relevant XML per file. Offline diagnostics still use short text.
- Above the inline threshold, selected text is saved locally in plain text under shared-v1. Each member receives previews and an index and can search or read segments via read_shared, up to 12,000 UTF-16 units per call. Access depends on tool support, call budgets and context. Selection does not guarantee exhaustive reading. Task deletion removes the copies. JSON exports include only previews and indexes for large inputs.

## 0.8.6 guide

- New tasks select all memories and skills. Check private information and context size before confirming. Select all, clear all or change individual groups in Memory & skills.
- Drop UTF-8 text, source code, DOCX, XLSX or PPTX files to attach text. No OCR or original Office files are sent. Drop a single SKILL.md to review imports. Confirmed materials are retained in local task history.
- Manage styles lets you remove or restore presets and edit, rename or delete saved styles. Describe typography and layout in your own words. Agents receive the original directions. Actual rendering depends on fonts, models and tools.

- Workers can use native tools or create HTML, Markdown, CSV, JSON, SVG, plain text and source files through file_create. Existing files are preserved by this tool. No generated code is run by the tool. Reviewers see observed formats and sizes. Missing formats can be drafted as a follow-up. Checks are heuristic.
- Skills imports a local copy of SKILL.md from a file or common skills folders. Scan a specific folder for other locations. Removal preserves source files and historical snapshots. Scripts, dependencies and assets are not installed.
- Automatic memory is enabled by default. Local rules extract up to five stated preferences or personal facts from a task after at least one step. Disable globally or skip per task. Memories are plain text, editable and selected by default for new tasks. Avoid secrets and review inferred entries.
- The separate Feedback button opens a form with up to three images. GitHub issues are public. Paste copied images in the browser before submitting. Email saves a draft with attachments for your mail app. If no recipient is configured in feedback-email.txt next to the executable, provide a verified address. No passwords or tokens are required in this file.

## Connections and permissions

Settings → General → Agent connections. Antigravity and Codex default to ACP. Switch each back to Native as needed. Sign in to agy or Codex CLI. Codex ACP also needs Node.js 24+ and the bundled adapter. Connection checks open an empty session. Catalogs and quotas use native clients.

- Ask each time confirms every shared action. ACP workers use plan or read-only mode.
- Smart authorization is the default. Workers can edit in the workspace. Built-in charts and Office output are automatic. Browser, desktop, external tools and extra client requests need confirmation.
- Full authorization persists until changed. It automatically permits shared tools and ACP single-use requests from workers, including actions that can modify files or send data. Use trusted tasks only.

The policy governs requests received by ChordWeave. Client behavior, OS permissions and sandbox rules still apply. A client and the host can both ask for approval. Leads and reviewers handle text. ACP workers take turns in the same output folder. Sessions last for one member's execution.

## Automatic tools

Describe the goal and the lead assigns services. Built-ins connect as needed. Select a target window before desktop actions. Connect trusted external stdio services in Tools. Each worker receives up to 12 shared tools. Definitions and results may reach models. ACP uses a per-worker MCP bridge with a same-session host fallback if unavailable. Extra turns may incur charges.

Both Low clients wrote a file. Codex also recalled a marker across turns. Test approvals rejected the live chart requests. Offline replay covered both outcomes and generated a real PNG through local MCP. Live mixed teams remain unverified.

Capabilities uses editable project estimates, local history and exact model IDs. These are not benchmark results. Pin seats in the note editor. Expand assignment details for base scores and reuse penalties. Enter economy ratings manually.
## Features

Choose a strategy above the staff, then Auto-assign. Capabilities stores 1–5 ratings by provider and exact requested model ID in capabilities.json beside the workspace. Automatic ratings are local estimates. Quality uses model-name hints, speed uses the median of three or more completed steps or name hints, and unknown ratings are neutral. Set Economy manually, with higher values indicating lower cost. Median time includes tool and queue delays. Successful steps do not measure output quality. No remote benchmark or price feed is used. Roles, context, reliability, usage and reviewer diversity also affect ranking. Custom weights range from 0 to 10.

The built-in Office service now creates editable PowerPoint shapes and PNG posters with up to 80 elements per canvas. A worker may use percentage coordinates, colors, text, shapes and its own visual hierarchy. Auto design leaves these decisions to the model. Fixed layouts are still available. Word and Excel use structured generators.

Choose Visual review beside a task file. PNG and JPEG are shown directly. PPTX previews approximate supported text and shapes in slide-file order. DOCX text and the first XLSX sheet use simplified pagination. Images, charts, master elements and complex formatting in Office files may be absent. Verify final layout in the original application. For supported PPTX files at the root of the current output folder, edit individual elements on the current slide and save a separate copy. The source digest must still match. A changed text box uses one text style. Save a copy before leaving the page. Mark a file approved, save page notes, or draft a revision using notes and the original task. The draft does not attach the original file or automatically send a request.

AI review is optional. Select a previously successful, image-capable API model. Only after confirmation, the current rendered page and review instructions are sent to the selected provider. This may incur API fees. The client subscription route is not used for image review. A model listed here may still reject images. Review notes and model feedback are stored in history locally and appear in task exports.

## Auto-assign

Enter a task and click Auto-assign above the staff. This local action uses successful calls and tests, excluding API providers without keys and models that failed verification this session. Role and task fit, stated strengths, reasoning, context, model name and provider order inform placement. Prior success does not confirm current account status, availability or quota. Reuse is disclosed. The arrangement is saved. Inspect the reasons or undo before editing individual members.

Open Style in the workspace. Auto design asks the lead for a common palette, font and layout using your brief and selected skills. Without a valid plan a local match is used. Custom settings take priority. Save a named style for reuse or set a default for new tasks. PNG, JPEG, DOCX, XLSX and PPTX references up to 20 MB are sampled locally for approximate colors and available font names. Only style parameters and the brief enter shared input. Examples show a schematic preview. The built-in generators apply styling to Office documents and PNG charts. Other tools and models decide how to follow it. The three base layouts can be varied by slide when enabled.


## Shared output folder
Choose a dedicated local folder once in Settings → General. Team runs use dated subfolders. Folder availability is checked before sending. Changing the setting does not move older files. JSON export starts in this folder. Codex and Antigravity use the task subfolder as their working directory and may read or modify existing files. CLI events and tool reports are on. API and WorkBuddy Code are text routes and ChordWeave saves the final review as Markdown. Concurrent workers share the folder. Use distinct filenames and trusted tasks only. Offline checks and connection tests do not require a folder.


Exit any older copy, extract the entire portable ZIP, and open ChordWeave.exe. Keep the DLLs alongside it. Requires .NET Framework 4.8 and the Microsoft Edge WebView2 Runtime.

- Settings → General → Language switches between Simplified Chinese and English. In Chinese choose 设置 → 常规 → 语言 → English. Preferences are per Windows user. Use the same page to choose Quit or Minimize to system tray. Double-click the tray icon to restore.
- Settings → Diagnostics → Offline check runs local document rules without contacting a provider. Choose Use sample or open a UTF-8 Markdown or text file. This does not test API credentials.
- Workspace opens directly in team mode. Its draft is separate from the diagnostic document. Click a note to choose a model and give the member instructions. Add workers as needed. Concurrency defaults to three workers and can be adjusted between one and six. One lead and one reviewer remain fixed.
- Models manages provider API keys and default model IDs. Save before running. Fetching the catalog is separate from a billable test request. Successful catalog fetches, tests and Save settings persist keys with Windows DPAPI for the current user under %LOCALAPPDATA%/ChordWeave/provider-keys.v1.dpapi. Updates reuse this file. Clear key deletes a saved key. Earlier session-only keys must be entered once. No client subscriptions are read.
- Review the shared input before sending. Each worker, the lead and the reviewer each make one text request, API output limit of 2,500 for lead and workers and 12,000 for review. Provider charges apply. Stop prevents further requests and does not cancel requests already sent.
- History and memories are stored locally in plain text. Old task snapshots, user material, model responses and external skill documents retain their original languages. File chooser buttons and operating system prompts follow Windows language settings.
- Ctrl+N starts a task, Ctrl+O opens a file, Ctrl+Enter previews a team or runs the offline check. Ctrl+1 through Ctrl+6 select pages. Ctrl+F searches lists.


The language picker keeps native names. The tray icon is available throughout the session. Right-click to quit or double-click to restore.
Hold and drag a provider, or use Alt + Up/Down. Turn off Success first for unrestricted ordering. Reset restores the original order without deleting success history. Ordering and previously successful model IDs are stored in model-order.json without API keys.


## Model details
In Model settings, fetch or enter a model ID and open Details. Blank fields follow the latest fetched catalog. Local overrides are stored by provider and ID in model-info.json and survive refreshes. Reset overrides clears edits for that model. Strengths can guide task allocation for previously successful workers.
