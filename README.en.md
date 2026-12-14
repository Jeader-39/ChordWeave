# 和弦 · ChordWeave

**[下载 Windows x64 版 · Download for Windows x64](https://github.com/Jeader-39/ChordWeave/releases/download/v0.7.2/ChordWeave-v0.7.2-win-x64.zip)**　·　v0.7.2 Alpha　·　961 KiB

[简体中文](README.md)　/　[English](README.en.md)　·　[发布说明 · Release notes](https://github.com/Jeader-39/ChordWeave/releases/tag/v0.7.2)　·　[反馈 · Issues](https://github.com/Jeader-39/ChordWeave/issues)

和弦让多个 AI 在同一台电脑上分工协作。点选音符，为主控、执行和复核分别选择模型，也可以让和弦按任务自动编排。团队可以共享你选中的记忆、技能和工具。

ChordWeave is a Windows desktop app for coordinating AI agents. Select a note to assign a model to the lead, a worker or the reviewer, or let ChordWeave suggest a team. Agents share the memories, skills and tools you choose.

### 快速开始 · Quick start

| 简体中文 | English |
| --- | --- |
| 完整解压 ZIP，运行 `ChordWeave.exe`。升级前从系统托盘退出旧版。 | Extract the entire ZIP and run `ChordWeave.exe`. If upgrading, quit the previous version from the system tray first. |
| 在「设置 → 常规」选择产出目录，在「模型设置」验证连接。 | Choose an output folder in Settings → General, then verify a connection in Models. |
| 回到协作台，先用示例材料尝试分工。在线任务会将所选内容发送给对应服务商，可能产生费用。 | Start with sample material in the workspace. Online tasks send selected content to your providers and may incur charges. |

Windows x64 · .NET Framework 4.8 · WebView2 Runtime

> **Alpha preview** · ACP has been tested with short text replies. Multi-turn tool use and file generation over ACP still need verification. [Report issues](https://github.com/Jeader-39/ChordWeave/issues) without including credentials or private data.

[Model setup](MODELS.md)

## Model capabilities and ACP

Capabilities uses editable project estimates, local history and exact model IDs. These are not benchmark results. Pin seats in the note editor. Expand assignment details for base scores and reuse penalties. Enter economy ratings manually.

Settings → General → ACP connections. Native by default. Checks open an empty session without generation. Sign in to agy or use ChatGPT login with Codex CLI and Node.js 24+. Keep the bundled adapter alongside the executable. ACP uses Antigravity plan mode or Codex read-only mode. Extra permission requests are declined. Client-side settings may still apply. Session settings do not prove the final backend. Catalog and quota checks use native clients. Shared tools remain host-mediated, with a new session per request and possible additional charges. Use native clients for direct file editing. Both Low text calls were tested, multi-turn file production was not. Exit the old tray instance before upgrading. Build from source with build.ps1.

## New in 0.7.2

Choose a strategy above the staff, then Auto-assign. Capabilities stores 1–5 ratings by provider and exact requested model ID in capabilities.json beside the workspace. Automatic ratings are local estimates. Quality uses model-name hints, speed uses the median of three or more completed steps or name hints, and unknown ratings are neutral. Set Economy manually, with higher values indicating lower cost. Median time includes tool and queue delays. Successful steps do not measure output quality. No remote benchmark or price feed is used. Roles, context, reliability, usage and reviewer diversity also affect ranking. Custom weights range from 0 to 10.

The built-in Office service now creates editable PowerPoint shapes and PNG posters with up to 80 elements per canvas. A worker may use percentage coordinates, colors, text, shapes and its own visual hierarchy. Auto design leaves these decisions to the model. Fixed layouts are still available. Word and Excel use structured generators.

Choose Visual review beside a task file. PNG and JPEG are shown directly. PPTX previews approximate supported text and shapes in slide-file order. DOCX text and the first XLSX sheet use simplified pagination. Images, charts, master elements and complex formatting in Office files may be absent. Verify final layout in the original application. For supported PPTX files at the root of the current output folder, edit individual elements on the current slide and save a separate copy. The source digest must still match. A changed text box uses one text style. Save a copy before leaving the page. Mark a file approved, save page notes, or draft a revision using notes and the original task. The draft does not attach the original file or automatically send a request.

AI review is optional. Select a previously successful, image-capable API model. Only after confirmation, the current rendered page and review instructions are sent to the selected provider. This may incur API fees. The client subscription route is not used for image review. A model listed here may still reject images. Review notes and model feedback are stored in history locally and appear in task exports.

## Auto-assign

Enter a task and click Auto-assign above the staff. This local action uses successful calls and tests, excluding API providers without keys and models that failed verification this session. Role and task fit, stated strengths, reasoning, context, model name and provider order inform placement. Prior success does not confirm current account status, availability or quota. Reuse is disclosed. The arrangement is saved. Inspect the reasons or undo before editing individual members.

## Creative direction and tool assignment

Tools defaults to Automatic. The lead assigns built-in services to workers. The app falls back to task keywords when it receives no valid assignment. A single worker handles browser and desktop actions with individual approval. Choose Manual for individual tools and trusted external servers. Your choice persists. Model support is required and extra requests may cost money.

Open Style in the workspace. Auto design asks the lead for a common palette, font and layout using your brief and selected skills. Without a valid plan a local match is used. Custom settings take priority. Save a named style for reuse or set a default for new tasks. PNG, JPEG, DOCX, XLSX and PPTX references up to 20 MB are sampled locally for approximate colors and available font names. Only style parameters and the brief enter shared input. Examples show a schematic preview. The built-in generators apply styling to Office documents and PNG charts. Other tools and models decide how to follow it. The three base layouts can be varied by slide when enabled.


## Live team and shared tools

Select a running member for recent output and tool events. Progress counts completed members. Usage depends on provider reports. Stopping dispatch cannot undo earlier actions or charges.

In Manual mode choose a dedicated folder, connect ChordWeave Charts in Tools, select bar_chart, then opt in again in the task preview. Ask a tool-capable worker to chart supplied values as a PNG. Reconnect after changing folders. For local stdio servers select a trusted .exe and supply one unquoted argument per line. Use absolute script paths. Configuration is saved locally in plain text. Keep secrets out. Servers run with your user permissions and can access other files and the network at startup. External actions require individual approval. Tool results may reach models and history. Text results are limited to 12,000 characters.

Select up to 12 tools for workers. Compatible function-calling APIs and Claude can use up to 3 additional paid requests and 6 actions per worker. CLI workers can request up to six actions via a text convention. Each action sends its result in a new request to the same selected provider and model, up to six additional billable requests. The CLI may start fresh sessions and models may ignore this convention. Local stdio only.

### Built-in Windows tools

In Manual mode choose tools, then confirm sharing in the preview. Office creates new sectioned Word reports, single-sheet Excel tables and title-and-body PowerPoint decks in the output folder. Names are unique. Use up to 26 columns and short slides. Strings remain literal. Each call accepts up to 32,000 argument characters.

One selected worker handles interactive actions. The isolated WebView2 InPrivate browser opens HTTPS pages, reads, clicks and fills ordinary text. Downloads and popups are disabled. Windows UI Automation inspects visible control labels, sets plain edit fields and presses standard buttons in one selected window. Custom and elevated interfaces may be unavailable. Check each target and argument before approval. Results go back to the model. Avoid secrets. Shared interactive services disconnect at task end. Existing native CLI permissions are separate.

## Shared output folder
Choose a dedicated local folder once in Settings → General. All future team runs and review retries write directly there. Folder availability is checked before sending. Changing the setting does not move older files. JSON export starts in this folder. Codex and Antigravity use it as their working directory and may read or modify existing files. CLI events and tool reports are on. API and WorkBuddy Code are text routes and ChordWeave saves the final review as Markdown. Concurrent workers share the folder. Use distinct filenames and trusted tasks only. Offline checks and connection tests do not require a folder.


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

## Local clients
Select ChatGPT · Codex or Google · Antigravity in Models or a team slot. OpenAI and Gemini remain API routes. Install official clients on PATH and sign in separately. Run codex login with ChatGPT. Bundled models may vary from account access. Experimental Google support requires agy.exe, personal Google sign-in via agy and a model from agy models. Check billing and disable additional spending first. Google billing cannot be verified. Clients may use tools or retain history. Only send trusted tasks. No automatic API fallback. Active client tasks may continue after stop, with a five-minute wait limit.

## Codex evidence
Codex uses ephemeral app-server sessions. Before sending, ChordWeave checks ChatGPT login, the OpenAI provider, selected sandbox and the exact session model. Reroutes are matched by thread and turn. No notification does not prove the backend revision. Local client configuration and plugins may load. Model metadata retains the last successful test time, model, usage and identifiers. Task exports include per-step evidence. Older runs are not backfilled.
ChordWeave verifies the working directory of Antigravity and Codex before sending team inputs. The Antigravity lead plans in text, workers handle deliverables. No global CLI preferences are changed. Permission-sensitive tools may still be denied.
