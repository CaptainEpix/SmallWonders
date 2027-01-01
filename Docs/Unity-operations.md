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

At Gate B reconciliation the permanent CLI and direct official MCP worked, and the existing T3 session still lacked a Unity tool namespace. The follow-up below records the host discovery result.

This review reconfirmed the enabled project-only command and arguments in T3, CLI and Asset Library versions, four installed skill files, Editor and Pipeline versions. Pipeline 1.1.0 supported the required operations. No upgrade or custom adapter was needed. The [official MCP status](../Evidence/GateB/mcp.json) identified the main Editor and the canonical project. The CLI confirmed four Laboratory roots, temporarily selected a different root and [restored the original selection](../Evidence/GateB/selection.json). Play Mode stayed stopped, the scene remained clean and the Git player tree was unchanged. [Console diagnostics](../Evidence/GateB/console.json) showed no compilation failure or current errors. Captured history retains four relay signature warnings and one account timeout. Escalate recurring connectivity failures to Magic Wand with the affected executable and project scope. No procurement, account changes or headset tests took place.

## Standing policy and continuity

The [owner's operational addendum](Small_Wonders_Unity_Engineering_Operational_Addendum.md) dated 2026-12-19 governs future assignments. It arrived after the B2.2 trials. Never force-close a dirty Editor. Report recurring tooling issues in the engineering review for Magic Wand.

Use section 4 of the addendum for procurement and attribution. Prefer authorized project assets, then suitable owned libraries, verified free sources, bespoke generation for signature work, and finally explicitly approved paid acquisition. Defer and report uncertain terms or cost. No assets were acquired for B2.2.

Carry the addendum and the actual production configuration above into the next planned canonical portability handoff revision. Preserve accepted handoffs unchanged. The workspace AGENTS.md points here.

## Live T3 Codex onboarding check · December 20, 2026

Passed at 14:20 UTC. T3 Codex discovered `unity-smallwonders`, and `editor_status` returned the canonical Small Wonders path above, Main Editor, Unity `6000.6.12f1`, and `ready`. The installed Pipeline package was `1.1.0`.

`scene_get_hierarchy` returned the active `Laboratory` scene with four roots: Lab Camera, Daylight, Habitat and Laboratory. The reversible probe selected Lab Camera, verified it with `gameobject_get_selection`, then cleared it and verified the original empty selection. The hierarchy matched afterward, the scene stayed clean, and Play Mode remained stopped. `console_get` reported zero current errors and no compilation failure. The captured buffer retained five earlier warnings. Git showed a clean `main` tracking `origin/main` immediately before and after the Editor probe.

For repeat verification, use `editor_status` from the discovered project namespace and compare the returned path, version and role to the configuration above. Read the hierarchy, selection and console through the same namespace. Live Claude verification remains deferred.

## SW-C01b operational notes · December 22, 2026

Opened with `unity open .` and `unity status --until-ready`. The Editor-bound `unity-smallwonders` tools appear only while an Editor is connected, and drop during batch `unity test` runs. `editor_status` confirmed the canonical path, 6000.6.12f1 and Main Editor before Play. Batch EditMode and PlayMode runs were made with the Editor closed, and it was quit through MCP with nothing dirty.

* **`runtime_simulate_pointer` depends on Game view focus.** Input System events reach UI Toolkit (`UIElementsRuntimeUtilityNative.UpdatePanels`) only while the Game view holds focus. While the Editor was in the background they were buffered, and three of them were later delivered together. `editor_focus` reports focus, but the host takes it back after each call. Straight after a simulated down, `Mouse.current` read the physical cursor and `pressed False`. Delivery could not be reproduced on demand. For deterministic interaction checks, dispatch OS-style pointer events through the live panel (`PointerDownEvent.GetPooled(Event)` sent to `panel.visualTree`), which still uses UI Toolkit picking and the real handlers. This is a tooling follow-up for Magic Wand, not a game defect.
* **`capture_game_view` needs focus.** It timed out once while the Editor was in the background and succeeded after `editor_focus`.
* **Recompiling during an MCP request** produced one Pipeline `ObjectDisposedException` warning on an HTTP response, and `editor_status` once returned "closed the request without answering". `unity status --until-ready` recovered.
* The Unity AI relay-signature warning did not appear in this session's live console. Test exemptions remain limited to that exact warning.

## SW-C01c operational notes · December 23, 2026

Opened with `unity open .` and `unity status --until-ready`. The Editor started on an untitled scene, so the Laboratory was opened with `scene_open` before Play. `editor_status` confirmed the canonical path, 6000.6.12f1 and Main Editor. Batch EditMode and PlayMode runs were made with the Editor closed. The Editor-bound `unity-smallwonders` tools appeared in the Claude session while an Editor was connected, including briefly during a batch run, and disappeared when it closed.

* **`runtime_simulate_pointer` delivered on demand this time.** It was called straight after `editor_focus` (`gameViewFocused: true`), in screen pixels with the origin at the bottom left (Game view 2558×1153), computed from `Camera.main.WorldToScreenPoint`. Two clicks selected a resident and submitted a point through the runtime UI input path. These are still synthetic Input System events, not physical input. The C01b focus caveat stands.
* **`capture_game_view` with `output-path`** wrote directly into `Evidence/C01c` (outside `Assets/`, so no `.meta`).
* Console: 0 errors; 1 warning, the known Account API timeout. The relay-signature warning was absent. The Editor was quit through MCP with nothing saved or discarded.

## SW-C01d operational notes · December 24, 2026

Opened, identified and quit as for SW-C01c. Batch EditMode and PlayMode runs were made with the Editor closed.

* **`runtime_simulate_pointer`: call `editor_focus` before every click.** With one focus call before two clicks, the second click was not delivered. With one before each, both were. These are synthetic Input System events, not physical input.
* **Wait for compilation before entering Play.** `editor_playmode_start` is refused while scripts compile. Check `editor_status` before running anything that assumes Play has started.
* **Check background CPU load before a full EditMode run.** `B06_Soak` normally takes about 100 s against NUnit's 180 s limit, so a machine running at half speed fails it. That happened twice while a file indexer held 4–5 cores. Rerun quietly; do not raise the limit.
* **One batch run hung at startup.** Its Editor used 19 s of CPU in 26 minutes and wrote nothing past the memory settings in `Editor.log`. Cause unknown. It held no scene and the tree was clean, so it was stopped by process ID, and the next run was normal.
* Console: 0 errors from the project; the known Account API timeout, and a PICO SpatialAdapter Exporter "no scripts" warning on recompile.

## SW-C01e operational notes · December 25, 2026

Opened, identified and quit as for SW-C01c. Batch PlayMode and EditMode runs were made with the Editor closed.

* **B06_Soak ran at normal speed** (87.6 s and 103.0 s) with no competing load seen in a short sample. No process was paused or stopped. The CPU time of the Everything process is not readable from a normal shell.
* **`asset refresh` over the CLI can report a network error** when it triggers a script reload. The reload had completed; `unity status --until-ready` and `editor_status` confirmed it.
* **Scroll the inspector in a second `script_eval`.** Labels have no layout until the frame after `Select`, so an offset computed in the same call is `NaN`.
* Console: 0 errors; the known Account API timeout and PICO SpatialAdapter Exporter warning.

## SW-C01f operational notes · December 26, 2026

Opened, identified and quit as for SW-C01c. Final batch PlayMode and EditMode runs were made one after the other with the Editor closed.

* **Iterate Laboratory tests in the open Editor.** `test_run` with a name filter and `async-tests`, then `test_status`, takes seconds. A batch PlayMode run took up to four minutes when scripts had to be recompiled and imported.
* **Confirm Play before scripting a capture.** One scripted pass ran while Play had not started, because of a wrong CLI command name, and wrote six worthless images. They were overwritten. Start Play with the MCP tool and poll until `DesktopLab.World` exists.
* **Marks near the pointed object need to be drawn in front.** The giant's fingertip hides anything beside the referent. The camera is orthographic, so response cues are moved toward it, which changes what they cover but not where they appear. A perspective or headset view will need another answer.
* Console: 0 errors. Known warnings: the Account API timeout, the PICO SpatialAdapter Exporter "no scripts" warning and the duplicate PICO Hands descriptor. Also seen: an MCP bridge handshake closed during script reload, and UDP port 56190 unavailable for the Visual Studio integration. Neither touches project code.

## SW-C01g · December 27, 2026

Stayed on CLI 1.4.0, Pipeline 1.1.0 and 6000.6.12f1. The project MCP status tool verified the interactive Editor. Project-targeted CLI handled tests, Windows build, console, scene, Play, script evaluation and captures. The [verification record](../Evidence/C01g/verification.txt) distinguishes synthetic panel input, live Editor, native player startup and outstanding human and PICO checks. Magic Wand follow-up candidates include the recurring Account API timeout, a batch AI bridge handshake warning, PICO package shader and controller warnings and the runtime panel ICU fallback. No global registration, procurement, account or SDK changes.

## SW-C02a · December 28, 2026

Use the [native guide](D08-playtest.md) and [qualification commands](../Evidence/C02a/verification.txt). Verify the moved project root before using any older path. Use the scoped CLI and one writer. BuildPointing configures the Android player at build time. Use a new B21 output path and preserve D07. After Android work pass `-- -buildTarget Win64` to the CLI for desktop tests. The Android active target loads XR checks that flag the Laboratory orthographic camera.

On OS 6 the app can report foreground and tracked head while XR is Visible under a dialog. Require the SDK focus query and Focused event. Subscribe before XR Management starts because cached permissions can make the event precede scene load. Check the guest trace after emulator input. The host reports dispatch only. The emulator test scripts address the active local server, so use a single intended emulator. No host port, security or virtualization changes are required here.

## SW-V01 · December 29, 2026

The current project root is `C:\Magic Wand\Projects\Small Wonders`. Earlier paths above are historical. CLI 1.4.0, Editor 6000.6.12f1 and Pipeline 1.1.0, one writer. Check the [private art staging instructions](D09-qualification.md) before a graphical build. Use B21Build.BuildDesktop and B21Build.BuildVelunu with unused B21 paths. For the separate V01 package, pass -Velunu to Set-C02aObservation.ps1. Keep D08 focus and tracking checks. If the Android flat surface is black, capture the actual PICO spatial FOV with the authorized XR capture route. No package upgrades or global configuration changes were needed.

## SW-V02 · December 30, 2026

Use the same relocated project and CLI. Run the [private population stage](D10-qualification.md) after D09. Use BuildDesktop and BuildPopulation in B21Build with new output folders. The development Windows player accepts -appearanceAlbum followed by an unused absolute private folder for automated native camera captures. This mode uses the Laboratory camera, renders to a texture, records frame times and exits. It does not drive the physical desktop. Run it separately from Editor replay exports because both write B21/Desktop. Ordinary launches leave the review controls with the owner. The Android package is com.spaceprogram.smallwonders.v02. Select -Population on the D08 calibration helper. Use only the intended emulator. Confirm focus and guest-side submission separately from virtual ray delivery.


## SW-V03 · December 31, 2026

Continue the D09 and D10 staging process above. Use B21Build.BuildDesktop and BuildLocomotion in new V03 output folders and select -Locomotion on the calibration helper for com.spaceprogram.smallwonders.v03. The profile replaces the previous calibration. Restore ordinary observation after testing. Keep the [measurement probe](../Evidence/V03/verification.txt) outside the delivered player. Its capture clock requires separate instrumentation in both comparison builds. See [qualification](D11-qualification.md) for limits on the Windows and XR measurements.

## SW-V04 · January 1, 2027

Continue the D09 and D10 staging above, then add the recovered mouth shapes from the same authorized v1.9 archive:

```powershell
node Tools/StageVelunu.cjs --face
```

This writes the private, ignored `Assets/SmallWonders/Content/Resources/Velunu/Face.bytes` and nothing else. Without it every other expression still works. Use B21Build.BuildDesktop and BuildExpression with new V04 output folders. Output paths must contain B21. On PICO select -Expressive on the calibration helper for com.spaceprogram.smallwonders.v04, and -HideMarks to judge the body without the floating marks.

Two Editor cautions from this increment. A batch-mode Editor left open for interactive commands once stopped accepting its own import workers and never finished a recompile. It was replaced with one-shot `unity test` and `unity build` runs. Poses written in LateUpdate are undone in the next Update, so tests read them after WaitForFixedUpdate.
