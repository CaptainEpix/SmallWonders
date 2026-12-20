# Small Wonders engineering operations

Git CaptainEpix/SmallWonders and Unity root C:\GameDev\SpaceProjectPICO\SpaceProgram\SmallWonders. T3 Small Wonders project 3241c586-a6fd-4456-a17f-259a86853962 has a broader workspace root. Keep the Qualification repository and its replay scripts separate.

Project-only server unity-smallwonders, enabled and read back in T3. Exact command

    C:\Users\capta\AppData\Local\Unity\bin\unity.exe mcp --project-path "C:\GameDev\SpaceProjectPICO\SpaceProgram\SmallWonders" --cli-tools

Use the absolute executable even after Enter-SpaceProgram.ps1 changes PATH. Editor 6000.6.12f1, Pipeline 1.1.0. CLI and MCP 1.4.0, Asset Library 0.1.0-beta.1. Codex and Claude plugin caches 0.1.12-beta, skills in C:\Users\capta\.agents\skills under unity-cli, unity-pipeline, unity-package-management and unity-assetlibrary. Read relevant skills and installed package docs before operations. No upgrade needed for these checks.

If tools are absent, start a fresh Codex session in the same T3 Small Wonders project after registration. Check unity-smallwonders tools and editor_status against the exact path/version above. Do not create a global registration. If discovery still fails check the project server entry, open the project and run these commands from its root in PowerShell.

    $u = "$env:LOCALAPPDATA\Unity\bin\unity.exe"
    & $u status --until-ready --project-path $PWD
    & $u command editor status --project-path $PWD --format json
    & $u command scene get_hierarchy --project-path $PWD --format json
    & $u command console get --level warn --project-path $PWD --format json

Use official MCP or targeted CLI commands for inspection, Play Mode, asset work, tests and build diagnostics. Keep one writer. Verify identity, readiness, play/dirty state before changes. Preserve unsaved work, wait out compilation/reloads, resolve fresh handles, explicitly save intended assets/scenes and reopen to verify. Check errors, console, diffs, asynchronous results and actual artifacts. Keep established batch builds and .NET tests, authoritative engine-independent Core, deterministic replays and separate evidence paths. Read-only probes, presentation and audio must never advance state, supply consent, grant benefits or draw simulation RNG. Verify changed policies across .NET, Windows Mono and Android IL2CPP. Physical PICO checks remain necessary for tracking, comfort, interaction and device budgets.

## B2.2 operational results

See Evidence/B22 for the initial untitled hierarchy, Laboratory hierarchy, status, console and Play samples. CLI opened Laboratory, entered Play, read DesktopLab.World via script eval and stopped cleanly. Four residents at ticks 79 and 123, including Moss relaxing with one eligible Chat in the last candidate list. Cached candidates are decision history, not a live invitation. This checked scene wiring and exposed state without an adapter. No compile or console errors. Four relay signature warnings and one account API timeout warrant follow-up if connectivity fails. The initial probe used obsolete FindFirstObjectByType, replaced in the second with FindAnyObjectByType. Official stdio MCP initialize, tools/list and editor_status succeeded directly. The pre-existing T3 session did not dynamically expose the namespace. Fresh-session discovery and live Claude use remain unverified. Keep project-scoped absolute paths and verify direct status separately from host discovery. No scene edits, upgrades or procurement.

## Gate B operational report · December 20, 2026

Production onboarding is configured and usable through the permanent CLI and direct official MCP. The current T3 session still lacks a Unity tool namespace. Host discovery in a new session is the remaining integration check. Start a new Codex session in the same Small Wonders project, check for unity-smallwonders, invoke its editor_status and compare the returned path and version to the configuration above. If absent, check the enabled project entry and restart the agent session after the Editor reports ready. Continue with the absolute CLI while investigating. Do not register globally or change the Qualification Lab. Live Claude verification remains deferred.

This review reconfirmed the enabled project-only command and arguments in T3, CLI and Asset Library versions, four installed skill files, Editor and Pipeline versions. Pipeline 1.1.0 supported the required operations. No upgrade or custom adapter was needed. The [official MCP status](../Evidence/GateB/mcp.json) identified the main Editor and the canonical project. The CLI confirmed four Laboratory roots, temporarily selected a different root and [restored the original selection](../Evidence/GateB/selection.json). Play Mode stayed stopped, the scene remained clean and the Git player tree was unchanged. [Console diagnostics](../Evidence/GateB/console.json) showed no compilation failure or current errors. Captured history retains four relay signature warnings and one account timeout. Escalate recurring connectivity failures to Magic Wand with the affected executable and project scope. No procurement, account changes or headset tests took place.

## Standing policy and continuity

The [owner's operational addendum](Small_Wonders_Unity_Engineering_Operational_Addendum.md) dated 2026-12-19 governs future assignments. It arrived after the B2.2 trials. The production setup above satisfies the configuration requirements we could verify. T3 readback confirmed the project path again at reconciliation. The live host discovery limitation remains. Preserve it as an open check for the next production session. Never force-close a dirty Editor. Report recurring tooling issues in the engineering review for Magic Wand.

Use section 4 of the addendum for procurement and attribution. Prefer authorized project assets, then suitable owned libraries, verified free sources, bespoke generation for signature work, and finally explicitly approved paid acquisition. Defer and report uncertain terms or cost. No assets were acquired for B2.2.

Carry the addendum and the actual production configuration above into the next planned canonical portability handoff revision. Preserve accepted handoffs unchanged. The workspace AGENTS.md points here.
