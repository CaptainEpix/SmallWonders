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

## Asset rules

Prefer suitable project assets, owned libraries, authorized free sources including Unity Asset Library, bespoke generation, then explicitly approved paid acquisition. Preserve art direction. Use the approved account and official CLI on demand. Verify free status, permissions, license, publisher, version, dependencies, size and render pipeline. Dry-run download and import. Pin versions, stage privately outside public repositories and sync roots, preserve originals, metadata and attribution/provenance locally, use the central registry without duplicating it. Never force overwrite. Verify shaders, materials, textures, animation and runtime behavior. Keep third-party files, previews and code away from model services absent established permission. Check transfer rights separately. No new terms, purchases, subscriptions or paid generation without authorization.
