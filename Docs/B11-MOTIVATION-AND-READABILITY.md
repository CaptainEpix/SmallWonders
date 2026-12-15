# B1.1 — Motivational Balance and Behavioral Readability

**Accepted by the owner on December 14, 2026.** Owner handoff, December 12, 2026. B1.2 was accepted before this increment. B1.1 is implemented and verified; no B2/C1 or later phase has begun.

## Design and authority

The same pure C# `Simulation` remains authoritative in both clients. The new core/content identifier is `b11.0`; the accepted B1/B1.2 identifier was `b1.1` (a historical naming coincidence, not the new milestone). Accepted source, content and replay fixtures are frozen at Git `bcc48b5` in `Historical/B12`. They are outside Unity's `Assets`, so the application ships only one core. Accepted executable folders and APK are retained.

Diagnosis precedes tuning: the baseline was measured across seeds1–20 for ten cycles each using its frozen source. Full comparison, definitions, source copies, idle decision samples, action distributions and per-seed outcomes are in [the measurement report](../Evidence/B11/MOTIVATION-COMPARISON.md). Trial01 was rejected because purpose flattened near100 for everyone. Later trials were retained with exact source/content. Current mean purpose is still high for three profiles; this is a bounded initial balance, not final motivational realism.

Finite useful communal work, large additive entertainment effects and persistent intrinsic utility left stimulation almost full while some profiles lacked a valued purpose offer. New affordances provide thread/craft practice, a one-time fold of the actual loose card, tidying genuinely used bedding, co-present communal relaxation and solitary quiet sitting. Practice provides no XP or resources. Decoration changes the same card ID only at commit; no input duplication. Tend is generated only for actually untidy beds and yields to food/shelter priorities. Relax requires another real onstage inhabitant nearby at selection and commit; departure interrupts it without social relief. Co-presence is deliberately simpler than invitations, conversational exchanges, learned relationships or forced recipient animations.

Material rule deviations from the initial TDD defaults are explicit:

- Stimulation relief is multiplied by the current deficit using integer arithmetic. Planning and executed relief use the identical function; physical survival relief stays additive. Authored entertainment relief is reduced and some personal actions have a small purpose secondary effect.
- Quiet sitting has a signed solitude fit from sociability. Idle retains its low utility and now lasts12 seconds, with no reward. Neither is a failure by definition. There is no productivity quota or prohibition on inactivity.
- A deterministic grid layout centralizes sleeping, pantry, common seats and work mats, leaving open exploration space. Non-bed/non-seat object interactions approach an adjacent reachable cell with stable tie ordering. This intentionally changes paths/hashes and reduces overlap at interaction endpoints. Transit cells remain shared and abstract; this increment does not provide continuous collision avoidance around prop footprints.
- The48-candidate limit retains all essential Eat/Rest/Refuge offers before optional offers are ranked. This protects survival slots at eight inhabitants/24 items; omitted-candidate diagnostics do not affect canonical state.

Historical replay hashes remain tied to their historical rules. New immutable seed42 fixtures at1,200 ticks and6,000 ticks (interrupt1@100; block70@200; unblock70@500) were generated headlessly and verified in fresh independent processes before inclusion as client resources. No expected hash is computed by the client being tested.

## Shared procedural presentation

`SmallWonders.Presentation` depends on Core and Unity rendering only, with no XR or physics dependency. Both adapters use exactly the same household geometry, articulated rig, pose selection and interpolation. Geometry is original low polygon meshes with shared colored materials; there are no downloaded assets, generated production art, textures or paid services.

Beds are matchbox drawers with pillows/blankets. Actual dirty-bed flags visibly rumple the blanket. Pantry/source serving proxies show available quantities up to eight displayed pieces (they are quantity indicators, not extra simulated inventory). Wooden thread spools serve as stools. Work mats bundle starter practice thread. Shelters/refuge are open cardboard structures. A bent clip, hollow bead, loose card, spool and cap preserve their authoritative identities and ownership. The project installs the same cap as a dish; no unsupported table legs or extra materials are invented. The staged cap's tilt follows actual work progress. Decoration folds the same card into an accordion shape.

The four humanoids share a cheap articulated hierarchy with differentiated shirt colors. Navigation drives walking; authoritative actions drive sleeping, sitting, looking, eating, carrying, gathering, craft practice, tending, decorating and construction poses. Carried materials follow the actor's attachment point; inhabitants on expedition disappear only while actually offstage and reappear when returned. A claimed chat recipient can orient toward the real speaker. Relax orientation uses nearby inhabitants without manufacturing reciprocal activity. Mesh interpolation, gaze motion and work gestures convey an existing action; they do not create new events or change the core/RNG. This is visual approximation rather than hand-object contact solving or physics.

PICO retains the manually calibrated bed surface `(0,0.85,2.6)m`, yaw0, scale0.085m/cell; the1.08-unit standing rig is9.18cm tall. No opaque tabletop covers the simulated bed. Calibration and scale remain configurable. Clean mode is the default: labels, footprint and diagnostic text have independent booleans. Desktop adds oblique settlement/wide/reverse views and retains pause, step, speed, seed, inspector, command injection and export controls. Developer observation controls do not manipulate inhabitants.

## Running

From the project directory in PowerShell:

```powershell
. ../Enter-SpaceProgram.ps1
./Open-Laboratory.ps1
./Open-SpatialSettlement.ps1
```

`Open-Laboratory.ps1 -ReferenceB12` and `-ReferenceB1` select preserved binaries. `Open-SpatialSettlement.ps1 -ReferenceB12` selects the accepted APK/application. B1.1 uses separate `Builds/B11-Desktop` and `Builds/PicoB11` outputs and Android package `com.spaceprogram.smallwonders.b11`, version0.2.0/code110. B1.2 remains `com.spaceprogram.smallwonders`. No networking policy, signing account, SDK pin or Cup Toss setting is changed.

Desktop: **Change observation view** cycles settlement, wide and reverse; **Observe / inspect** hides developer labels/inspector. PICO: use native emulator camera pan/pitch/rotation/reset controls. `Tools/Set-B11Observation.ps1` sets independent overlays and speed, for example:

```powershell
./Tools/Set-B11Observation.ps1                             # clean, real-time
./Tools/Set-B11Observation.ps1 -Labels $true               # labels only
./Tools/Set-B11Observation.ps1 -Footprint $true            # footprint only
./Tools/Set-B11Observation.ps1 -Diagnostics $true -Speed 4 # diagnostics only
```

For nondefault placement, edit the local JSON request before pushing it to `/sdcard/Android/data/com.spaceprogram.smallwonders.b11/files/B11/calibration.json`. The app validates and polls it every0.5s. It does not detect the bed automatically. Changing speed alters wall-clock presentation rate, never tick results. On a fresh installation, the reused PICO platform declaration may show a hand-tracking permission prompt. Choose **Don't allow**: this increment needs no hand input. Verification succeeded with `com.picovr.permission.HAND_TRACKING` denied. No webcam, synthetic hand skeleton or physical headset was used.

## Reproduction and verification

```powershell
./Tools/Verify-B11.ps1 -Measurements
# Historical source must run from its own directory, with its own actions table:
Push-Location Historical/B12
dotnet run --project Headless/SmallWonders.Headless.csproj -c Release -- replay Evidence/replay-seed42.json
dotnet run --project Headless/SmallWonders.Headless.csproj -c Release -- replay Evidence/B12/replay-android-live.json
dotnet run --project Headless/SmallWonders.Headless.csproj -c Release -- replay Evidence/B12/Desktop-Mono/seed42-tick512-replay.json
Pop-Location
```

For an open SmallWonders Editor, use project-pinned Unity CLI Pipeline `script recompile`, wait for successful `script recompile_status`, then `test run --mode editor --filter SmallWonders --async-tests true` and `test status --detail full`. Use `--project-path . --caller plugin --skill unity-pipeline` on every command. Save the completed result before beginning the next test run. Run Play Mode similarly. Do not direct native MCP scene edits at the Cup Toss reference Editor.

Builds use the checked-in B11 build methods (Development + DetailedBuildReport) and B11 profiles, with explicit new output paths. Close a saved Editor first; do not share the project with a batch build:

```powershell
unity build . --target StandaloneWindows64 --execute-method SmallWonders.Spatial.Editor.B11Build.BuildDesktop --output Builds/B11-Desktop/SmallWonders.exe --allow-dirty-build --no-tail --log-file Logs/B11-Desktop.log --timeout 1200 --format json
unity build . --target Android --execute-method SmallWonders.Spatial.Editor.B11Build.BuildAndroid --output Builds/PicoB11/SmallWonders-B11.apk --android-export-type apk --allow-dirty-build --no-tail --log-file Logs/B11-Android.log --timeout 1800 --format json
```

Do not rerun the old B12 handoff builder against new rules. Its old build entry points now refuse rather than overwrite accepted binaries. Restore accepted source using its Git revision or the frozen historical core for historical investigation.

## Actual verification results

The final code passed all20 Unity Edit Mode tests in75.444s and the desktop Play Mode test in2.059s. Machine-readable results are [Edit Mode NUnit](../Evidence/B11/Unity-final-edit.xml) and [Play Mode NUnit](../Evidence/B11/Unity-final-play.xml), with the corresponding CLI results alongside them. The suite includes the original replay, utility, emergency, ownership, ledger,20-seed survival soak and personality tests, the original spatial mapping tests, five new activity tests and two shared-presentation tests. The presentation checks assert no core/RNG mutation, no Collider/Rigidbody components, bounded render geometry, independent overlays, actual pose selection, decoration identity and disappearance of offstage bodies **and labels**. The Play Mode test exercises pause, step, speed, selection, reset, observation and scroll access.

The final headless B01–B07 suites and five new activity checks pass; [results](../Evidence/B11/headless-final.txt), [structured regression report](../Evidence/B11/Regression/headless-all.json). The20-seed ×10-cycle comparison completed with zero protected fallbacks and a completed construction for every seed. Personality differentiation survives the matched trait-swap acceptance test. Purpose-unmet/no-alternative quiet falls to zero in all four profiles, while substantial voluntary quiet and leisure remain. For example, Tern spends43.74% in the explicit quiet-sitting action, and Moss38.22% in communal relaxation; these are action durations including travel, not decision-selection probabilities. Practice occurs naturally in the multi-seed measurements (Tern0.76%, Wren0.10% of time), and decoration/tending/gathering are also selected autonomously. See [all before/after needs and action distributions](../Evidence/B11/MOTIVATION-COMPARISON.md).

Both immutable new fixtures agree independently in headless .NET, the actual Windows Mono player and the installed Android IL2CPP player:

| Seed42 fixture | Canonical SHA-256 |
|---|---|
|1,200 ticks, no commands|`4ce4897f3753e9edc4f7a7afd9d2754c94fa5cc5d0a8680b15e297a41bd8ea62`|
|6,000 ticks, three specified commands|`bec2ccb44175685cdf3a335325d52adcdcde58d792753f4489170e0befcfa568`|

Actual player proofs are in [Windows](../Evidence/B11/Desktop-Mono-final-a/replay-6000.json) and [Android](../Evidence/B11/Android-visible-first/replay-6000.json), including platform/backend flags, exact catalog hash and execution timings. Live exports also reproduce headlessly: Windows ticks43 and the later short observation, Android ticks1,393 and1,634, plus the long-running Android tick50,498 and Windows tick51,681. [Android long replay](../Evidence/B11/android-long-live-replay.txt), [Windows long replay](../Evidence/B11/desktop-long-live-replay.txt). The long Android snapshot reports four inhabitants, completed cap construction,46 consumed servings, zero protected fallbacks and a running XR display. Its completion counters include rest, eating, gathering, delivery, assembly, expeditions, practice, quiet sitting, relaxation, decoration and tending. No input assigned their activities. The owner-review pause extended the run; the live state remained reproducible afterward.

The historical1,200-tick, Android live47,476-tick and Windows512-tick fixtures replay with the frozen historical core/content. They are deliberately rejected by the new version's replay loader. [Preservation verification](../Evidence/B11/preservation-after.json) confirms696 accepted build files,1,386 Cup Toss files and31 frozen source/fixture files unchanged. The preexisting owner-modified B12 desktop log is retained separately and excluded from this increment's commit.

## Build provenance and configuration

|Final artifact|Result|BuildReport warnings|Build time|
|---|---|---:|---:|
|`Builds/B11-Desktop/SmallWonders.exe` plus its complete data/DLL folders|Succeeded,0 errors|11|20.474s|
|`Builds/PicoB11/SmallWonders-B11.apk`|Succeeded,0 errors|15|97.347s|

The final APK is76,836,037 bytes, SHA-256 `916f06bef2d983bb8c05508844aad22b0e195e88a48bdf59335f229e590a3339`. The installed `base.apk` independently has the identical hash: [device-side hash](../Evidence/B11/installed-apk-sha256.txt). [Build manifest](../Evidence/B11/Builds/manifest.json) records the ARM64 IL2CPP library, all desktop build files and project source hashes; [Windows provenance](../Evidence/B11/Builds/SmallWonders.provenance.json) and [Android provenance](../Evidence/B11/Builds/SmallWonders-B11.provenance.json) record CLI, Editor revision, package pins, build method, timestamps and the accepted-base-plus-working-changes state used for compilation. The Windows EXE is Unity's generic launcher; use the complete DLL/data hashes, not its EXE hash alone, to identify application code. The first build attempt/prototype reports are retained under `Trials/Build01`; final evidence explicitly names the later builds.

Preserved platform versions: Unity6000.6.12f1 (`ab2f669eaf9f`), Unity CLI1.3.0, Pipeline1.1.0, PICO CLI1.0.0, PICO XR6.3.2 / SpatialAdapter6.3.0 at `a4010e79840d27b66e1dc564784217f7a1ea6654`, MCP extensions0.1.2 at `7c473b1f66052d17d3c0aaf11553de6189e953dd`, XRI3.6.1, XR Hands1.7.3, XR Management4.6.1, Input1.20.1 and URP17.6.0. Android remains IL2CPP ARM64, API29 minimum/API36 target, standard Activity, GLES3 and PXR loader with XR startup enabled. Desktop remains Windows64 Mono with XR startup disabled. Unity-bundled SDK36/NDKr27c/JDK17 are reused. No Android Studio, legacy PICO Integration SDK, paid asset/service or trial was installed.

The emulator is the existing `SpaceProgramCupToss_OS6` AVD, bundle6.3.0 Global, Android16/API36 x86_64 with ARM64 translation, serial `emulator-5554`. No AVD was reset/deleted. Existing B12 local SDK compatibility repairs remain: exclude the preview DLL from Windows players while retaining its Editor importer, and scope the SDK scene validator to Android. SDK DLL bytes and Cup Toss are unchanged. Generated IDE files and Unity's build-only pruning of unused SSAO resource references were restored afterward; no unrelated rendering configuration change is retained. Native Unity MCP remains pointed at the reference project; live SmallWonders Editor operations used explicit project-pinned official Unity CLI/Pipeline. Built-player Pipeline remains disabled under the existing configuration; no network/firewall policy was changed.

## Actual captures

All PICO images below are real ADB compositor captures of the installed final APK in the emulator bedroom. No image generation or compositing was used. They retain simulated passthrough and the fixed bed calibration.

|View|Measured Unity eye position, metres|Pitch|Evidence|
|---|---|---:|---|
|Default bedroom|`(0,1.65,0)`|0°|[PNG](../Evidence/B11/pico-clean-bedroom-default.png)|
|Closer frontal|`(0,1.65,0.60)`|0°|[PNG](../Evidence/B11/pico-clean-front-close.png)|
|Angled observation|`(0,1.65,0.60)`|15° down|[PNG](../Evidence/B11/pico-clean-pitched.png)|
|Near observation|approximately`(0,1.495,1.180)`|15° down|[PNG](../Evidence/B11/pico-clean-near.png)|

Native pan/rotation controls moved the emulator viewpoint, with app-side pose readback retained beside captures. Pan after pitching also changes eye height; the table uses measured poses rather than assuming a horizontal translation. [Labels only](../Evidence/B11/pico-labels-only.png), [footprint only](../Evidence/B11/pico-footprint-only.png) and [diagnostics only](../Evidence/B11/pico-diagnostics-only.png) were each exercised, visually inspected and confirmed in runtime JSON. [Final clean runtime](../Evidence/B11/Android-final-clean/runtime.json) confirms all three overlays off, speed1, scale0.085 and unchanged anchor.

[Actual clean emulator video](../Evidence/B11/pico-clean-activity.mp4):29.265s, H.264,2160×2158,611 recorded frames, normal1× simulation speed, fixed near viewpoint, no developer overlays. Beginning/end frames were inspected and show changed inhabitant positions and poses (walking/observation/quiet activity); an offstage expedition inhabitant is correctly absent. This short natural observation is not staged to include every activity. [Recorder result](../Evidence/B11/video-capture-result.json), [independent ffprobe](../Evidence/B11/video-probe.json) and extracted frames are retained. The recorder's20.878 effective frames/s is capture throughput, **not** a headset render-FPS measurement. The final desktop application was also visually checked in inspect, clean, wide and reverse views; [desktop clean capture](../Evidence/B11/desktop-final-clean.png).

## Performance, warnings and limits

The pure-core Release benchmark on this i9-11900K PC (.NET10.0.14) measured57,600 ticks in1.834s for four inhabitants (31.84µs wall /28.75µs process CPU per tick) and3.763s for eight (65.33µs wall /60.76µs CPU per tick), zero fallbacks in both. Managed allocations were33,375 and103,539 bytes/tick respectively; these are measured allocations rather than an allocation-free claim. [Benchmark](../Evidence/B11/Regression/performance.json). The shared presentation test enforces fewer than400 active mesh renderers and50,000 triangles during its1,600-tick scenario. These limits are not GPU benchmark results.

The visible Windows Development client sample used653,438,976 bytes working set /1,086,935,040 private bytes (whole Unity process, not core-only memory). Android's sampled total PSS was314,032KB, with132,618KB swap PSS. Guest MemAvailable was3,506,144KB. On resume after the extended run, spatial-runtime PSS was454,590KB and guest MemAvailable4,068,596KB, with no rising-memory recovery trigger. Memory observations and device logs are retained under `Evidence/B11`.

The [official performance advisory](../Evidence/B11/performance-advisory/summary.md) returned **SKIPPED / Collection NOT_RUN** because emulator headset-FPS evaluation is inapplicable. No real-device FPS, thermal, battery or Release-performance claim is made. The official runner's scripts were copied byte-for-byte; only the copied Markdown template had CRLF normalized to work around its parser. [Runner provenance](../Evidence/B11/performance-runner-provenance.json). Installed tooling is unchanged.

Build/runtime warnings are documented rather than suppressed: Unity's unsupported conservative-rasterization chart shader; TextMeshPro native-code split notices; the initial compile's deprecated Editor object-search APIs (including the project builder and vendor scene validator); clang's unused `-x c++` argument; and transient Unity entitlement/validation diagnostics that did not prevent successful licensed builds. Desktop UI Toolkit reports missing ICU data and uses basic text segmentation; current English controls render, while complex-script/emoji layout is unverified. [Final build warning excerpts](../Evidence/B11/build-warning-excerpts-final.txt), [initial compiler warnings](../Evidence/B11/build-warning-excerpts-first.txt), full local logs under `Logs/B11-*-final.log` and the final desktop player log are retained.

The emulator repeatedly logs native `TrackingService_getSpecificHandPoseFromHT/FromCtrl is NULL` and `Passthrough effect data is NULL`, as in the platform reference. [Scoped native errors](../Evidence/B11/android-native-errors.txt) are retained. They coexist with visible simulated passthrough, a running XR display and matching authoritative replays; they are not claimed fixed. The first-launch permission UI had no usable accessibility root; a documented emulator controller-ray tap selected **Don't allow**, with guest permission readback confirming denial. No hand skeleton or webcam tracking was enabled. The CLI emulator-stop route returned a Java `StackOverflowError`; the supported native window close succeeded without resetting the AVD. A Windows firewall alert was left untouched; no access rule was changed.

Placeholder limitations remain visible: no hand-object contact solver, continuous prop collision avoidance, production animation, shadows, final materials, automatic room recognition or persistent spatial anchoring. Abstract shared transit cells can overlap prop footprints; shelters may occlude inhabitants from some viewpoints, and the9.2cm default requires closer observation to read poses. Purpose remains high in three profiles, and social relaxation uses co-presence rather than a relationship system. These are explicit owner-review points, not silently replaced future architecture. This handoff stops at B1.1.
