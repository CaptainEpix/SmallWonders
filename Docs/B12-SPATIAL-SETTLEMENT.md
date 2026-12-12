# B1.2 — First Spatial Settlement

The owner accepted B0/B1 and authorized PICO integration before Gate D. This increment preserves the authoritative B1 rules and desktop laboratory. B1.1 motivational balancing/readability and B2 remain outside scope.

## Implementation boundary

`Core` remains engine independent. `Spatial/SettlementRuntime` advances the same `Simulation` and catalog with seed 42 and fixed 250 ms activity ticks. `Spatial/SettlementPresenter` reads its agents, action stages, food and item ownership. It renders locomotion, resting posture, eating, carried objects, construction and offstage expeditions with primitive geometry. Animation interpolation does not feed back into simulation decisions. There is no player command channel, hand interaction, plane detection, room mesh, semantic recognition, webcam pipeline or production save system.

`Laboratory.unity` and `PicoSettlement.unity` have distinct adapters. `BuildProfiles/DesktopB12.asset` and `PicoB12.asset` override their own scene lists. Android uses the native PICO XR loader; desktop XR initialization is disabled. Explicit build methods use one scene each and assert the desktop Mono backend. No Cup Toss source/configuration is used as a write target.

## Scale and manual calibration

The 16×12 logical grid maps to the habitat's local X/Z plane. Cell centers are `(column−7.5, 0, row−5.5)`. World points apply uniform metres-per-cell scale, yaw, then the anchor translation. Initial scale is 0.085 m/cell: a standing placeholder is 9.18 cm tall and the grid spans 1.36×1.02 m. Four small gold corner markers identify its footprint. The passthrough bed supplies the visible supporting surface; the client does not draw an opaque tabletop or infer the room geometry.

Runtime calibration is a developer presentation setting in Android's app files under `B12/calibration.json`: `x`, `y`, `z`, `yaw`, `metresPerCell`, `activitySpeed`, `labels`, `frame`. Changes are polled without replacing simulation state. Speeds 1–16 advance the same authoritative ticks. They do not change rules or introduce biological aging. Invalid/nonfinite scales are rejected. The manually selected bedroom anchor is **(0, 0.85, 2.6) metres**, yaw 0°. The initial (0, 0.65, 1.6) fixture appeared over the wooden foot of the bed and was rejected. The new placement puts the footprint over the mattress. This calibration is specific to the emulator bedroom and tracking origin; it is not a real-world anchor or physical-device calibration.

## Pinned platform and tooling

- Unity 6000.6.12f1, Unity CLI 1.3.0, Pipeline 1.1.0; PICO CLI 1.0.0 public and emulator 6.3.0 Global.
- PICO XR 6.3.2 / SpatialAdapter 6.3.0 from SDK commit `a4010e79840d27b66e1dc564784217f7a1ea6654`.
- MCP extensions 0.1.2 commit `7c473b1f66052d17d3c0aaf11553de6189e953dd`; AI Assistant 2.21.0-pre.2; XRI 3.6.1, XR Hands 1.7.3, XR Management 4.6.1. There are no hand-input/model/interaction components in this scene.
- The glTF exporter is pinned to Cup Toss's resolved commit `513adabe051d098b5d25b99e840fe9684e135e5e` rather than its moving manifest branch.
- Android ARM64 IL2CPP, GLES3, API 29 minimum / 36 target, standard Activity entry, development/debug signing. Unity's bundled Android SDK/NDK/JDK are used.

The SDK's `handTracking=true, HandsOnly` support declaration matches Cup Toss. This is necessary to avoid PICO OS classifying the observation-only app as controller-only and blocking launch on a controller-pairing dialog. It is not a webcam requirement or a hand interaction implementation. The emulator's existing webcam hand runtime remains disabled, and no hand synthesis is used to drive the inhabitants. The first artifact declared controllers because the SDK defaults to that when its hand support flag is false; its launch timed out at the OS dialog. Selecting the OS's Continue Anyway started that initial artifact, allowing placement/replay verification before rebuilding with the corrected declaration.

The embedded SpatialAdapter began as an exact copy of the verified Cup Toss Unity 6.6 compatibility repair, documented in its `UNITY-6.6-COMPATIBILITY.md`. Two local desktop compatibility differences are described below; vendor DLL bytes remain unchanged. It is excluded from Git because it contains vendor binaries. `Tools/BootstrapPicoB12.py` reconstructs the initial copy from the preserved sibling reference and refuses conflicting files/dependencies; run only for a fresh setup with this Editor closed. Then run `python Tools/ApplyB12DesktopCompatibility.py`. Per-file initial provenance is in `Evidence/B12/spatialadapter-vendor-provenance.json`; final differences are in `vendor-differences.json`. No vendor exporter test pass is claimed. Subsequent package changes should use the installed package-management workflow rather than rerunning first-time bootstrap.

The live Unity CLI was explicitly pinned to Small Wonders. The chat's native Unity MCP entry remains pinned to Cup Toss and exposes only recovery/status; the PICO `pico_xr_*` native tools are absent. No partial MCP mutation chain was attempted. Scene creation/configuration therefore uses verified installed public Unity/PICO APIs via the official CLI/Pipeline. Paid AI entitlements and package-network warnings do not establish a free AI service entitlement; no trial was activated, no firewall/network policy was changed.

## Verification record

**B1.2 functional verification is complete; stopped for owner review.** The emulator is stopped after evidence capture; the APK remains installed. The rebuilt desktop laboratory was left paused at tick 512. B1.1 balancing/readability and B2 have not begun. The existing core identifier `b1.1` is unchanged and does not mean the later B1.1 balancing milestone was implemented.

| Check | Actual result | Retained evidence under `Evidence/B12` |
|---|---|---|
| Android IL2CPP/ARM64 APK | Built, installed, launched without the old controller prompt; version 0.1.2 / code 12 | `android-final.build.json`, `android-final.provenance.json`, `install-final.json`, `launch-final.json`, `app-info-final.json` |
| Original Unity EditMode suite | 10/10 pass, 113.96 s including the 20-seed soak | `editmode-regression.json` |
| Coordinate/scale/calibration tests | 3/3 pass | `mapping-tests-final.json` |
| Original laboratory PlayMode test | 1/1 pass after SDK validator correction | `playmode-regression.json`; initial failure retained separately |
| Headless B0 + B01–B07 | All pass; 20 seeds × 10 cycles × four inhabitants | `headless-all.txt`, `headless-all.json`, `soak.csv`, `cycles.csv` |
| Final Android startup replay, 1200 ticks | Exact accepted hash, 0.2227 s | `Android-final-observation-b/replay-1200.json` |
| Final Android startup replay, 6000 ticks with ordered commands | Exact accepted hash, 0.6254 s | `Android-final-observation-b/replay-6000.json` |
| Actual Android live state → headless | Exact hash at tick 47,476 | `replay-android-live.json`, `headless-replay-android-live.txt` |
| Actual rebuilt Windows Mono player → headless | Exact exported hash at tick 512 | `Desktop-Mono/seed42-tick512-replay.json`, `headless-replay-desktop-mono.txt` |
| Windows build/run/UI | Build succeeds; live activity observed, native Pause holds tick 512, Export writes diagnostics | `desktop-final.build.json`, `desktop-player.log`, `desktop-running.jpg`, `desktop-paused.jpg`, `desktop-export-controls.jpg` |
| Source/reference preservation | Core, Desktop, desktop scene and all Cup Toss Assets/ProjectSettings/Packages unchanged | `preservation-after.json` |

Final Android observations advance from tick 22,797 to 47,476 at **1×** with four inhabitants, an active XR display and zero fallbacks; later logs reach **49,951 ticks** (about 3.47 hours of activity) with the same population and zero fallbacks. Construction reaches stage 3. Retained counters include 41 completed meals, 23 rests, 15 expeditions, delivery, gathering, assembly, maintenance and exploration across the four inhabitants. These are authoritative actions, not a visual playback. The latest bounded trace and canonical state are retained in both `Android-final-observation-a` and `-b`.

Final APK: `Builds/PicoB12/SmallWonders-B12.apk`, **76,745,973 bytes**, SHA-256 `2b4a24fdc5720d45baf5b67014591204ee3e9891023441f7f4cfdadb0c45f01f`. The installed Android `base.apk` has the same hash. Windows executable: `Builds/B12-Desktop/SmallWonders.exe`, SHA-256 `3a9073f129fe258ba3b631b86ffae05a5fdac95dbdfc90289107fd89284b0af2`; distribute its entire adjacent data/DLL folder. The old `Builds/Desktop` B1 reference was not overwritten.

The final cached Android build took 88.29 s (15 warnings, zero build errors); Windows took 117.16 s (11 warnings, zero build errors). Initial cold Android compilation took 679.74 s. These development-build timings depend on caches and host load. The 6000-tick Android proof averages about 104 μs/tick in this emulator, including ARM64 translation; it is not a headset CPU/GPU benchmark. CLI provenance honestly identifies the accepted B1 Git revision plus a dirty working tree at build time; it does not claim the artifacts were built from a later handoff commit.

`HANDOFF.json` binds the artifacts, results, replay hashes and screenshots. Run `python Tools/BuildB12Handoff.py` to audit the retained evidence again; it fails on missing/failed tests, a mismatched installed APK hash, or the forbidden preview DLL appearing in the Windows player.

## Actual bedroom screenshots and viewpoints

All three PNGs were captured from the **actual emulator guest** through PICO CLI, decoded and visually inspected. They are not Editor renders or composites assembled outside the emulator. The fixed habitat remains on the mattress while the view changes.

| View | Unity eye pose near capture | Screenshot / diagnostic |
|---|---|---|
| Default front | (0, 1.65, 0), pitch 0° | [bedroom front](../Evidence/B12/settlement-final-default-front.png), `runtime-default-front.json` |
| Closer front | (0, 1.65, 0.6), pitch 0° | [closer settlement](../Evidence/B12/settlement-final-close-front.png), `runtime-close-front.json` |
| Closer, looking down | (0, 1.65, 0.6), pitch 15° down | [downward view](../Evidence/B12/settlement-final-down.png), `runtime-down.json` |

Capture and diagnostic pulls are sequential, so their ticks can differ slightly. Host HMD forward uses negative Z; Unity camera forward uses positive Z. Pose records are retained rather than assuming the two conventions are identical.

Use the emulator's bottom toolbar: **horizontal pan** (airplane icon) and drag in the room to translate; in the verified 737 px window, dragging down 100 px moved forward about 0.3 m. **Camera pitch** and a downward 150 px drag tilted the view down 15°. These pixel distances are examples for that window size, not guaranteed physical calibration. **Reset Camera**, the rightmost camera icon, restores the default front pose. These controls move the viewer, not the habitat or simulation. Native camera controls require no webcam. The Host Test Server was used to read poses and invoke the observed Reset Camera widget when Windows capture activation was unreliable; guest screenshots/runtime poses confirmed the result.

## Desktop compatibility fixes and platform limits

The copied vendor preview DLL `Scripts/Standalone/ByteDance.PICO.SpatialAdapter.Runtime.dll` references `UnityEditor.CoreModule`. The first Windows build therefore failed the player linker. Project-owned `Spatial/Editor/DesktopPluginPolicy.cs` excludes that DLL from **Win64 players only**, keeping Editor compatibility. Android already uses a separate vendor library. Its importer metadata is the only vendor binary-related change; the DLL bytes are unchanged.

The vendor `SceneValidator.cs` also warned that the desktop Laboratory lacked a SpatialCamera, causing the unchanged PlayMode test to fail. `Tools/ApplyB12DesktopCompatibility.py` limits that Android SDK validator to the Android build target. It refuses unknown source versions and writes only the Small Wonders embedded package. This is an explicit local SDK Editor repair, not a simulation architecture change or a Cup Toss patch. `desktop-compatibility.json` and `vendor-differences.json` record exactly these two differences.

The official performance runner reports **SKIPPED / NOT_RUN: emulator performance measurement is inapplicable**. No fresh FPS samples or physical-headset performance claim is made. Its shipped Markdown parser initially rejected CRLF in its own template. `Tools/PrepareB12PerformanceRunner.py` makes a workspace copy with byte-identical runner scripts and only normalizes that template to LF; installed tooling is unchanged. The successful advisory summary/session are under `performance-advisory-normalized`; provenance records the workaround. Its boilerplate phrase “Debug build measured” does not mean sampling happened: collection is explicitly NOT_RUN.

Emulator native logs repeatedly emit `Passthrough effect data is NULL` and unsupported hand/controller pose diagnostics. These are retained in `runtime-errors-final.txt`; they were not suppressed or treated as a clean native-runtime log. Actual composited bedroom captures, an active XR display, autonomous progress and matching replay hashes establish the tested functionality despite those emulator diagnostics. Webcam hand tracking remains disabled. This does not verify physical passthrough, real hands, headset comfort, device anchoring or Release hardware FPS.

The bed is approximated by one flat manually positioned plane: no bedding collision, room occlusion or spatial persistence is implemented. Labels sometimes overlap; placeholder readability and B1's purpose/leisure imbalance remain for the authorized future B1.1 review. The generic camera gRPC helper timed out; the verified native emulator camera toolbar supplies viewpoint inspection. The native PICO MCP tools remain unavailable in this chat and the Unity MCP entry remains pinned to Cup Toss; project-pinned CLI/Pipeline authoring was verified instead. No global settings or network/firewall policy were changed.

Completion memory readings remained healthy: `MemAvailable=3,981,616 kB`, spatial runtime PSS `456,543 kB`, with no upward PSS trend from the earlier baseline. The emulator was stopped through the official CLI after capture (`emulator-stop.json`) without deleting/resetting the AVD or removing installed apps.

## Runtime diagnostics

Each PICO launch first runs separate seed-42 replay proofs: 1200 ticks without commands, and 6000 ticks with the accepted B1 interrupt/block/unblock command sequence. Expected hashes are the accepted headless/B1 hashes. The records contain actual platform, IL2CPP flag, core/content versions, elapsed time and actual/expected hashes; a mismatch prevents normal startup. These are replay checks, not production saves.

The live habitat then starts a fresh seed-42 simulation. `runtime.json`, `state.txt` and the latest bounded `events.jsonl` are exported every three seconds. They expose tick/hash, population, action stages/offstage flags, completion counters, food, construction stage, fallbacks and XR subsystem state. A screenshot alone is not proof of autonomous activity or replay agreement. Event history is bounded to the core's latest 512 entries; completion counters retain totals for the session.

Source/reference preservation can be checked with `python Tools/VerifyB12Preservation.py`. It compares Core, Desktop, the desktop scene and all Cup Toss Assets/ProjectSettings/Packages against the pre-increment hashes.

Reproduce headless agreement from this project folder:

```powershell
dotnet run --project Headless\SmallWonders.Headless.csproj -c Release -- all
dotnet run --project Headless\SmallWonders.Headless.csproj -c Release -- replay Evidence\B12\replay-android-live.json
dotnet run --project Headless\SmallWonders.Headless.csproj -c Release -- replay Evidence\B12\Desktop-Mono\seed42-tick512-replay.json
```

With this project open, stopped, and targeting StandaloneWindows64, run each Unity test group separately and poll its returned operation ID until completed before submitting the next:

```powershell
. ..\Enter-SpaceProgram.ps1
$project=(Get-Location).Path
unity command test run --project-path $project --mode editor --filter SmallWonders.Tests --async-tests true
unity command test status --project-path $project --detail full
unity command test run --project-path $project --mode editor --filter SmallWonders.Spatial.Tests --async-tests true
unity command test status --project-path $project --detail full
unity command test run --project-path $project --mode playmode --filter LaboratoryAdapterControlsAndLayout --async-tests true
unity command test status --project-path $project --detail full
```

The first `all` command writes the normal headless report paths; copy new results to a new evidence directory when preserving the original handoff. Exported desktop diagnostics are replay inputs, not save files.

## Reproduce builds and inspection

From the Small Wonders folder in PowerShell, with this project's Editor closed (never close an unrelated Editor):

```powershell
. ..\Enter-SpaceProgram.ps1
$project=(Get-Location).Path
$editor=(Resolve-Path '..\6000.6.12f1\Editor\Unity.exe').Path
unity build $project --target Android --execute-method SmallWonders.Spatial.Editor.SettlementBuild.BuildAndroid --output "$project\Builds\PicoB12\SmallWonders-B12.apk" --editor-path $editor --android-debug-key --android-export-type apk --no-tail --log-file "$project\Logs\B12-Android-rebuild.log"
unity build $project --target StandaloneWindows64 --execute-method SmallWonders.Spatial.Editor.SettlementBuild.BuildDesktop --output "$project\Builds\B12-Desktop\SmallWonders.exe" --editor-path $editor --no-tail --log-file "$project\Logs\B12-Desktop-rebuild.log"
```

Use `--allow-dirty-build` only when intentionally building reviewed uncommitted work. Both methods write a build summary beside the output; the CLI writes provenance separately. Build profiles also provide the separate scenes in the Editor Build Profiles UI. Android's standard Activity, XR loader and passthrough settings must remain intact; do not enable XR initialization for Standalone.

```powershell
.\Open-SpatialSettlement.ps1
# Later, after the verified APK is already installed:
.\Open-SpatialSettlement.ps1 -SkipInstall
# Optional developer acceleration, retaining the specified presentation coordinates:
.\Set-SpatialHabitat.ps1 -Speed 16
.\Set-SpatialHabitat.ps1 -Speed 1
```

The calibration helper saves before/after JSON under `Evidence/B12/Calibration` and submits it through PICO CLI. It sets all calibration parameters to its provided/default values; pass explicit coordinates when retaining a custom placement. Speed is a diagnostic observation control, not a player interaction. Do not use it as evidence of real-time performance.

With the APK running and the selected emulator online:

```powershell
pico-cli emulator status --adb-device emulator-5554 --format json
pico-cli files pull /sdcard/Android/data/com.spaceprogram.smallwonders/files/B12 Evidence/B12/my-runtime --device emulator-5554 --format json
pico-cli capture screenshot --device emulator-5554 --out Evidence/B12/my-view.png --format json
pico-cli log --device emulator-5554 --tag Unity --lines 200
Start-Process -FilePath .\Builds\B12-Desktop\SmallWonders.exe -ArgumentList '-screen-width','1280','-screen-height','720','-screen-fullscreen','0'
```

Use unique evidence destinations. Standard emulator screenshots capture the guest view without native Windows dialogs. Inspect the PNG and live runtime diagnostics together. Existing desktop controls and its Export diagnostics remain unchanged; the original `Builds/Desktop` reference executable is preserved.
