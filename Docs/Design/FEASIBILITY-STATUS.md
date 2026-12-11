# Cup Toss feasibility report — December 11, 2026 (Pacific)

**Webcam acceptance remains blocked. Small Wonders has not been started.**
Available software checks are complete with the limitations below. The final APK is installed,
the emulator and Editor remain open, and all synthetic input leases are released.

## 1. Unity Android APK compilation

Unity **6000.6.12f1** (revision `ab2f669eaf9f`) compiles this C# project for Android
with IL2CPP, ARM64 and GLES3, using the Editor's bundled SDK/NDK/OpenJDK.
The only enabled first scene is `Assets/Scenes/CupToss.unity`.
Package `com.spaceprogram.cuptoss`, product Cup Toss, version 0.1.0/code 1;
min API 29, target API 36; Development build, Unity Personal.

**PASS:** final build succeeded with **0 errors / 9 warnings**.
Artifact: `builds/CupToss-feasibility-final.apk`, **79,231,886 bytes**.
SHA256: `CDBD8242F8297F78F74C32B6828EAE51ADFD7B44910D25E997144343CC190E3A`.

`probe=false`; IL2CPP metadata excludes `CupTossFeasibilityProbe`, `CupTossUIProbe`,
and `CupTossDiagnostics`. Inspection is in `evidence/final-apk-provenance.json`.
Unity's `.build.json` `bytes` is BuildReport.totalSize; the number above is the actual compressed APK.

The first final packaging attempt hit a local Gradle daemon handshake failure. The generated
project passed `help --no-daemon --max-workers=2`; task-owned `cache/gradle/gradle.properties`
now disables daemon reuse and limits workers to two. No global Gradle/OS/firewall changes.
The retry succeeded. Earlier artifacts and failure evidence were retained.

## 2. Installation and execution in the PICO emulator

APK 08 installed and executed in standalone **PICO Emulator 6.3.0 Global**, dedicated
AVD `SpaceProgramCupToss_OS6`, serial `emulator-5554`, Test Server `127.0.0.1:20178`.
The x86_64 guest advertises ARM64 compatibility and actually executes this ARM64 APK.
Guest screenshots show the game and its UI. Earlier APKs 03 and 04 each passed a
65-second crash watch. The final APK also passed its own **65-second no-crash watch**
(`evidence/final-apk-crash-watch.txt`).

ADB and Test Server occasionally time out or return transient protocol/online errors.
Checks retain exact action IDs and query their terminal result; accepted input is
never automatically replayed after an unknown outcome. Targeted same-AVD restarts
preserved data; the shared ADB server was not deliberately reset. Native PICO warnings
include NULL hand-pose and passthrough-effect-data messages. No clean-native-log claim.

## 3. Webcam tracking of both hands

**BLOCKED:** the user confirmed no webcam is available. No camera-observed two-hand,
physical pinch/poke/toss or actual camera occlusion/recovery pass is claimed.
Synthetic hands are a separate feasibility check, not a replacement for this milestone.
Both Unity XR Hands models rendered in the APK and the HUD reported **2/2** with
26-joint synthetic input. The user's choice to retain these models was preserved.

The camera/MediaPipe GPU path crashed without a usable camera. Only the dedicated
AVD's observed `HandTracking/guestEnabled` flag was disabled while stopped, with a
backup at `evidence/controller-settings-before-camera-disable.ini`. Synthetic guest
hand input remains independently enabled. No Windows privacy/security setting changed.
The inspected camera depth config had `num_hands=1`; actual simultaneous camera
tracking must be configured and verified against official instructions when hardware exists.

## 4. Pinch manipulation, release and Cup Toss controls

The following are **automated synthetic input in the actual APK**, with independent
Guest logs/images; they are not human observations or direct calls to UI/game methods.

| Check | Result and evidence |
|---|---|
| Pinch, lift and move ball | PASS: actual native grab/held state and moving Rigidbody; `apk07-twohand-newball.*` |
| Ordinary stationary release | PASS on build 08: `(0,0,0)` release velocity, ball remains on tray at Y≈0.938; `apk08-stationary.*` |
| Throw and score | PASS final normal APK **1/6**, `sampler-final-toss.png`; earlier diagnostic08 independently scored2/6 |
| Six-cup win | PASS on build 08: a separately labelled hand-held ball sweep physically knocked cups down; score advanced 1–6 and `Wonderful! 6 / 6` appeared; `apk08-win.*`. This was not a six-cup toss. |
| Finger poke | PASS: native poke toggled Assist; native Reset cleared scored rounds; `apk05-aligned-poke-*`, `apk08-reset.*` |
| Hand-ray pinch | PASS: native ray toggled Assist; `apk06-handray-assist.*` |
| Hover/pressed feedback | PASS: coral hover `(0.937,0.475,0.365)`, gold pressed `(0.965,0.780,0.365)`; independent UI observer in `apk06-handray-assist.*` |
| Reset after score | PASS: native poke cleared 2/6→0/6 and restacked cups; `apk08-reset.*` |
| New Ball while other hand holds it | PASS on build 07: right hand held ball aloft, left ray selected New Ball, ball safely returned to tray with suppressed throw/v0; `apk07-twohand-newball.*`. Final configuration repeated the UI path; `final2-newball-*` records its exact terminal-result recovery. |
| Lost ball respawn | PASS: native toss left the table and automatic return restored the ball; `apk08-toss1.*` and earlier diagnostic trajectories |

Repairs saved through official Unity Pipeline/public APIs:

- Replaced the flat tray's inherited rounded CapsuleCollider with a convex cylinder
  MeshCollider matching its visible shape; the old collider held the ball 10 cm too high.
- Changed held ball movement to XRI **VelocityTracking**, preserving collisions as a
  pinch opens. Build 08 confirms the ball remains above the tray rather than embedding.
- Estimated throw velocity from the tracked **palm** in XR tracking space instead of
  the opening pinch attachment. Kept the bounded sample window, invalid/stale/spike
  rejection and 6 m/s release clamp. The former stationary finger-opening kick is gone.
- Set poke depth to 0.24 m (XRI's 2.5% activation threshold yields a 6 mm window),
  removed noninteractive ray interception and assigned the explicit XR UI camera.
  The previously failing coarse-step Editor poke now passes.
- Calibrated synthetic coordinates using actual native interactor poses: +32 mm X,
  −50 mm Y correction. No fake button callbacks were used for APK interaction passes.

`evidence/before-controls-repair` preserves the earlier scene/scripts/build method.
Temporary authoring/Editor verification helpers remain outside Assets in `CupToss/AgentScripts`.
Editor-only direct logic checks separately verified score-once, reset, out-of-bounds
return and six-cup celebration. Those are not substituted for native APK input.

The throw sampler now keeps a **time-based** history (minimum sample interval 10 ms),
so twelve very fast rendered frames cannot collapse the estimate below its required
25 ms span. Known-motion tests passed at simulated 30/60/72/90/144/240/500/1000 FPS,
including stale/invalid/spike rejection, stationary zero and the 6 m/s clamp. These
are simulated clock tests, not measured emulator FPS. See `throw-sample-rate-verification-reconnected.json`.

Final normal-APK visual review: `evidence/final-visual-review.json`. The native UI
changed Assist OFF via poke and ON via hand-ray pinch. A normal-APK hand-held ball
sweep reached 6/6 (`final5-win.png`); this is not claimed as a six-cup toss. The
updated final artifact has its own smoke-test artifacts listed in that review.
Earlier scripted normal-build tosses moved cups but ended 0/6; these are retained,
not reported as scored throws. After the time-based sampling fix, the **final normal APK** reproduced a scored pinch
throw **1/6** (`sampler-final-toss.png`). Diagnostic APK 08 separately scored2/6.

Synthetic requests must be grounded to the current emulator HMD pose. A later Host
translation of +0.1575 m X made cached gestures miss; subtracting the observed
translation restored the native UI path. Accepted actions with transport timeouts
were queried by exact ID rather than resent. A targeted restart of the same AVD
restored transport readiness without deleting its data.

## 5. Tracking loss, recovery and app pause/resume

**PASS, synthetic application-side safety:** while the ball was actually held,
a diagnostic build stopped/restarted the public XRHandSubsystem. Tracked hands went
2→0→2, source stopped/restarted, ball released, and release velocity remained zero
both during loss and after recovery. `evidence/loss06_001-result.json`.
This is not webcam occlusion.

**PASS, actual Android pause/resume:** the diagnostic build called Activity.moveTaskToBack
while held; the same process PID 6057 resumed, pause and resume callbacks were observed,
and the ball safely released with zero velocity. `evidence/background06_002-result.json`,
plus before/after app-info evidence. The first attempt expired before pinch and is retained
as NOT_READY; the corrected attempt passed. The final physics configuration repeated these checks successfully:
`loss08_002-result.json` and `background08_001-result.json`; both have `passed=true`.
The background sequence Host receipt failed after resume changed SDK input mode; the
independent Guest pause/resume result passed. Modes were explicitly restored afterward.

The probe never writes ball/cup transforms, invokes buttons or changes score. Its file
polling, subsystem interruption and background trigger exist only in diagnostic artifacts.
The final APK's IL2CPP metadata is checked for their absence.

## 6. Simulated passthrough

**PASS:** the running APK shows Cup Toss over the emulator's bedroom environment,
through the native PICO VST/compositor path. HandsOnly enabled; VST enabled; Spatial mode
and controller/locomotion branches disabled. This is **simulated passthrough**, not real
camera passthrough, room mesh, headset comfort or real-device performance validation.
Guest images are valid game evidence. Earlier Windows host-window captures failed
with crop/geometry errors; one returned unrelated browser content and is explicitly
marked invalid. Host capture remains a historical tooling failure: refreshing the unique PICO target and activating it
produced a valid Host view (`host-capture-final-validation.json`, `cup-toss-host-verified.jpg`).

## 7. Live official development-tool access from Codex

**PASS through supported CLI/shell routes:** live Unity CLI/Pipeline scene reads,
scene mutations, compilation and builds succeeded. Official PICO Unity MCP extension
status/package/VST/grab calls succeeded through MCP SDK stdio after actual tool discovery.
Official PICO knowledge `query_graph` was rediscovered and called successfully from Codex
(`knowledge-controls-discovery.json`, `knowledge-controls-query.json`). No invented tools.

**Native chat MCP access is now PASS after Codex restart.** This chat directly called
PICO knowledge `query_graph`, official Unity MCP `scene.list_open` and console status,
and PICO extension `pico_xr_status`. The correct saved CupToss scene is active, console
errors are zero, and native VST/hand/grab plus the single-camera invariant are verified.
See `evidence/native-after-restart-verification.json` and the individual native-call results.
The older recovery-only limitation is resolved; both supported CLI and native MCP routes work.

## Installed versions, paths and setup record

All newly installed large components, caches and Cup Toss project are under the user-selected
`C:\GameDev\SpaceProjectPICO\SpaceProgram` on C:. Emulator AVD data is under
`C:\Users\capta\.pico\avd` on the same designated drive.

| Component | Version / path relative to the selected root |
|---|---|
| Unity Editor | 6000.6.12f1, `6000.6.12f1\Editor\Unity.exe`; short path avoids Windows path-length package omissions |
| Unity Android tools | `6000.6.12f1\Editor\Data\PlaybackEngines\AndroidPlayer` |
| OpenJDK | 17.0.21.1+2 |
| NDK | 27.2.12479018 / r27c |
| Android build / platform tools | Build tools 36; platform tools 37.0.1; platforms 34/36/37; cmdline tools 21 |
| PICO Unity OS 6 SDK | XR 6.3.2 / SpatialAdapter 6.3.0, official commit `a4010e79840d27b66e1dc564784217f7a1ea6654` |
| PICO MCP Extensions | 0.1.2, commit `7c473b1f66052d17d3c0aaf11553de6189e953dd` |
| Unity AI Assistant / Pipeline | 2.21.0-pre.2 / 1.0.1 |
| XRI / XR Hands / Input System | 3.6.1 / 1.7.3 / 1.20.1 |
| URP / Core / Shader Graph | 17.6.0 |
| Unity CLI | 1.3.0, `tools\unity-cli\bin\unity.exe` |
| PICO CLI | 1.0.0, `tools\pico-cli\node_modules\.bin\pico-cli.cmd` |
| Emulator | 6.3.0 Global, `tools\pico\6.3\emulator` |
| Node | Existing 24.19.0, `C:\Program Files\nodejs\node.exe` |
| Project / first scene | `CupToss` / `Assets\Scenes\CupToss.unity` |
| Repeat environment | Dot-source `Enter-SpaceProgram.ps1`; it scopes tool/cache paths to that PowerShell session |

Native PICO hand bindings are project-owned (`Assets/CupToss/Native PICO Hands.asset`):
38 PicoHandInteraction bindings, 117 rewired references, no controller bindings.
The official hand rig and the user's Unity XR Hands models are preserved.

Unity Personal eligibility, linked terms and free installation were explicitly approved;
Personal activated. No purchases/trials, no Android Studio installation, no legacy PICO
Unity Integration SDK. Existing Android Studio/SDK and other development tools were preserved.
Exact-source Unity package metadata restoration and project-local SpatialAdapter Editor
Unity 6.6 compatibility repairs are documented in `SETUP-UNITY-RESUME.md`; stale vendor
exporter tests are opt-in and are not reported as passing.

The complete official guide is saved as `evidence/official-unity.md`, retrieved from
https://picospaceprogram.com/setup/unity.md, revision 2026-10-08,
SHA256 `B9FBB0FEC135A7273277B93F70C6285ACAC78D8F5AA0A3F105D5C22527E9A12A`.
Machine-readable checkpoints are in `setup-unity-state.json`.

## Remaining limitations

- Webcam and physical-hand acceptance cannot be completed without a webcam.
- No physical PICO headset: real passthrough, comfort, room data and device performance unverified.
- Native MCP availability and Host-window capture are verified; no MCP restart remains pending.
- Emulator native warnings and intermittent transport delays remain; these are recorded.
- Official performance runner returned **SKIPPED / NOT_RUN** because emulator FPS measurement
  is inapplicable (`evidence/performance-emulator-result/summary.md`). No FPS pass is claimed.
- Camera-based throwing feel and repeatability cannot be assessed without a webcam.
  The report distinguishes successful scored diagnostic throws from normal-APK held-ball sweeps.

Small Wonders source and game design implementation are untouched. This project remains the
platform feasibility demonstration.

Final handoff: Computer Use was stopped by physical Escape during final window inventory.
No further app input was sent; foreground arrangement was canceled. The final APK and
Editor were verified running immediately beforehand. Canonical instructions were rechecked
through the web view on December11 (revision2026-10-08); the original saved source/hash
remain authoritative. Raw HTTP recheck failures are retained, with TLS verification enabled.

Native MCP update: the authorized project-pinned official Unity CLI server entry is now added
to Codex. All previous configuration bytes/settings and network policy were preserved; a
profile-local backup and scoped audit were saved. Fresh MCP discovery/read passed (44 tool
groups, active CupToss scene). Direct chat tool availability awaits a full Codex restart
with Unity already open, followed by native knowledge/scene-read verification. No game
source changes or Small Wonders work were performed.

Latest MCP handoff: native chat verification PASSED after restart. Prior pending/recovery
notes describe historical checkpoints. No configuration, network policy or game-source
changes were made during verification. Small Wonders remains untouched. Webcam
acceptance is still blocked by missing hardware.
