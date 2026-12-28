# 和弦 · ChordWeave

[简体中文](README.md) · [English](README.en.md) · [v0.9.0 Alpha](https://github.com/Jeader-39/ChordWeave/releases/tag/v0.9.0) · [Roadmap](ROADMAP.md) · [Issues](https://github.com/Jeader-39/ChordWeave/issues)

**One task, several AI agents.** ChordWeave is a Windows desktop app for comparing independent proposals and coordinating a team. Switch to Solo when one model is enough.

[**Windows x64 installer**](https://github.com/Jeader-39/ChordWeave/releases/download/v0.9.0/ChordWeave-v0.9.0-win-x64-Setup.exe) · [Portable ZIP](https://github.com/Jeader-39/ChordWeave/releases/download/v0.9.0/ChordWeave-v0.9.0-win-x64.zip) · [Setup SHA-256](https://github.com/Jeader-39/ChordWeave/releases/download/v0.9.0/ChordWeave-v0.9.0-win-x64-Setup.exe.sha256) · [ZIP SHA-256](https://github.com/Jeader-39/ChordWeave/releases/download/v0.9.0/ChordWeave-v0.9.0-win-x64.zip.sha256)

> Free for personal, non-commercial use. Unsigned Alpha. Screenshots use isolated demo data and example models.

![Lead, three workers and a reviewer in the workspace](docs/screenshots/v090-team.png)

## From a question to a deliverable

### Compare proposals before committing

Planning a sunset shoot? Bring a storyboard, images and clips to Roundtable. Ask each member to consider cost, location and a rain plan. Question their proposals, pick the strongest ideas and transfer them into an editable team draft. You confirm before anything is sent.

![Roundtable with visual references](docs/screenshots/v090-roundtable.png)

### Stay in control

Choose a model per note or let ChordWeave recommend a team. Follow progress and answer a worker’s question before it proceeds. Use Solo for a single assistant and @ to reference previous conversations.

![A worker pauses to ask about a rain plan](docs/screenshots/v090-decision.png)

### Assign execution to a capable worker

Tools shows local runtimes. Authorized native clients can work in a shared task folder. Basic media checks can sample frames and check resolution and duration. Detection does not verify login or sandbox permissions.

![Native client capabilities and permissions](docs/screenshots/v090-workspace.png)

## Quick start

1. Run Setup or extract the full ZIP and launch ChordWeave.exe. Before upgrading, exit from the tray and back up important data.
2. Try the offline demo or configure an API provider or a signed-in client such as Codex, Antigravity or WorkBuddy. Capabilities vary by channel.
3. Set an output folder. Check members, shared materials and permissions before sending. External calls may cost money. Roundtable API recovery is on by default. Up to two extra calls per submission count toward the session limit. Disable it in the send preview.

## Limits and feedback

- Requires .NET Framework 4.8 and WebView2. Setup asks before downloading missing prerequisites. Codex ACP requires Node.js 24+. Optional tools and accounts are separate.
- Local settings and history stay on your PC. Selected materials, prompts and tool results may be sent to providers. Authorize only trusted tasks. Memory suggestions require confirmation.
- Built-in storyboards are silent 720p still scenes up to 60 seconds. Advanced motion, editing and sound depend on installed tools and clients. Metadata checks do not judge creative quality.
- [Open an issue](https://github.com/Jeader-39/ChordWeave/issues/new) or [email feedback](mailto:chordweave.feedback@outlook.com) with the version, client, reproduction steps and redacted screenshots. Never include secrets. [Previous guide](https://github.com/Jeader-39/ChordWeave/blob/v0.8.7/README.en.md).

### Reuse and licensing

Maintained by Jeader-39 with development and testing assistance from OpenAI Codex. Desktop use is free for personal, non-commercial purposes.

From 0.8.7 this repository publishes guides, screenshots and [MIT components](modules/README.md). Orchestration, recovery, integrations and the desktop UI are maintained privately. Use the Windows Setup / ZIP to run the app. GitHub source archives contain only public files. Older history remains visible and is outside the module grant.

The status classifier adapts [T3 Code](https://github.com/pingdotgg/t3code/blob/d5bda09f5f92fbeaf93527ad1e541a4aa26cf68f/packages/client-runtime/src/state/subagentDisplay.ts#L56-L66) with the original MIT notice. No T3 Code installation is required. See [license scope](LICENSE.md).
