# D08 · Native pointing on PICO OS 6

December 28, 2026 · SW-C02a · engineering record

## Receipt and boundary

The owner exchanged the two scheduled days. D07 engineering is accepted at 851ff2079e8373d22f3ebe2417a9894a89ff465c (PR #7). Human desktop observation and creative review remain open. The old SpaceProgram project path was absent. Verified the workspace checkout at `C:\Magic Wand\Projects\Small Wonders`, its remote CaptainEpix/SmallWonders, local main and remote main before branching. The tracked generated Editor project already had a relocated analyzer path. No simulation files changed. The [desktop playtest](D07-playtest.md) and its Windows build are retained. See the [native supplement](D08-playtest.md) for current paths.

Reviewed the canonical status, Milestone C, Gate B, GDD and TDD, operations and addendum, B12/B21 native evidence, C01g fixtures, interaction contract and owner guide. Rebuilt the accepted .NET baseline in scratch and repeated the Gate B, C01 and replay checks before changing the project. The [verification record](../Evidence/C02a/verification.txt) separates runtime evidence from fixtures.

## Capability audit

* Unity 6000.6.12f1, CLI 1.4.0 and Pipeline 1.1.0. Project MCP status and CLI checked before batch work. No competing interactive project writer. A moved Bee cache still referenced the old checkout. Set it aside and let the Editor regenerate it. No Unity or SDK upgrade.
* PICO XR 6.3.2, XR Management 4.6.1, XR Hands 1.7.3, XRI 3.6.1 and Input System 1.20.1 already installed. Reuse PicoSettlement’s PXR loader, floor rig, tracked camera and video see-through. Read CenterEye position and rotation tracking bits and PXR right-hand joint locations directly. The household geometry already exposes its models and IDs. No additional colliders, XR grab framework, webcam, eye data or camera image access required.
* The distinct development package `com.spaceprogram.smallwonders.c02a` uses the B21 Android scene and settings, Activity entry, GLES3, ARM64 IL2CPP, API 29 minimum / 36 target, ControllersAndHands and video see-through. The existing HandsOnly declaration alone had provided no pointing. The build method enables both inputs for this package only. The emulator's eye_hand mode supports simulated hand sequences. Controller rays were simulated too. Neither path establishes physical device support. The SDK environment doctor also checked tools outside the build path, including a missing API 35 platform and optional performance tools. Used the installed build chain.
* Bedroom placement is still manual, 8.5 cm per cell. No scene scan, surface lock, world anchor recovery or comfort measurement. Kept port reservations and host settings unchanged.

## Provisional input contract

A head-centre-to-palm ray ranks the closest angular match within 0.64 cell of the visible resident or object anchor, breaking ties by identity. This is a selection aid. It does not simulate the resident’s sight. The resident preview gives a name, the object preview gives the selected name and kind. The cursor and selection ring are local. The gesture has no semantic payload. Open to arm, pinch and reopen on the same resident, then repeat on a specific object. Require 180 ms open at 40 mm or more, close at 25 mm or less and release after 80 ms to 2 s. The selection expires after 12 s. These are engineering defaults pending owner trials.

Require foreground app and focused XR session, tracked head, plausible floor height (0.45–3 m), tracked and valid joints, plausible forward reach and continuous sampling. Reject time gaps over 250 ms, head jumps of 15 cm or 25 degrees and palm jumps of 22 cm. Loss, discontinuity, target change during a pinch, changed object version, departure or recalibration clears transient state. A new neutral interval is required. Already submitted commands stay in Core. Pose validity alone cannot authorize submission.

The adapter submits only the next sequence, next tick, Point, resident ID, item ID and observed version. Core sorts and validates, perceives, interprets, weighs and chooses outward communication under the same rules as D07. No resource, intention, action or learning path reads XR data. The shared giant point and resident response views consume the ledger. Silence adds no mark. Clean mode has no private explanation. Inspect is a developer profile.

## Evidence boundaries

The application exports an applied-command replay only when no command is still queued and all commands fit the 128-entry history. After eviction or while waiting, runtime.json reports replayAvailable=false. The full state text is diagnostic. It is not a resumable save. The headless checkpoint serializer remains lab-only. The c02a check reconstructs each input boundary from the Android trace, round-trips the pending queue and the processed state through SaveLab/LoadLab, then requires Android's terminal hash. No checkpoint migration or history fabrication.

## Integrated result

Cold launch first exposed the PICO hand privacy prompt. The head was tracked at 1.65 m and the app reported foreground while the SDK focus query was false. No command passed. The controller path was independently exercised after denial. The owner later authorized Allow for this emulator. After granting access, a no-dialog restart revealed a missed event. PICO entered Focused about five seconds before the scene was ready. Moving subscription to SubsystemRegistration ahead of XR Management fixed the cold path. Both native modes were run again on APK 5. The Home dialog also left tracking live while XR was Visible. Cancel restored Focused and required a new selection.

Both paths used the OS 6 emulator interface. The automated right-hand sequence supplied open, pinch, reopen, move, pinch, reopen and end tracking. A separate test used the simulated right controller's tracked ray and trigger. Selection is explicit per profile to prevent a lost hand handing off a half-finished gesture. The controller uses the SDK pointer pose when available, otherwise its tracked device pose. A trigger press and release use the same two confirmation stages. No actual hands or physical controllers were measured.

At seed 42 paused tick 2, each input method independently designated residents 1–4 in sequence and object 113 version 0. Tick 3 accepted all four and everyone noticed. The [native ledger](../Evidence/C02a/state.txt) and [checkpoint replay](../Evidence/C02a/replay.txt) give this comparison at tick 11.

| Resident | Private willingness | Outward response |
| --- | --- | --- |
| Pip | Not applicable | Acknowledgment |
| Tern | Inclined | Silence |
| Moss | Inclined | Interest |
| Wren | Disinclined | Decline |

Tern and Moss illustrate why an observer cannot infer disposition from an absent response. No semantic content crosses the input boundary. Ticks, versions, point records, decisions and resources match the desktop group. [Hand replay](../Evidence/C02a/hand-replay.json) and [controller replay](../Evidence/C02a/live-replay.json) were byte-identical, as were the event logs. Unity EditMode and .NET reproduced Android's canonical hash. Wall time and ray coordinates differ between input sources. Only the tick-stamped commands are portable. Restart creates a new world, while obscuring the app retains the existing one.

## Presentation and next review

The first spatial group showed a vertical fingertip over two signs and a barely legible desktop label. Perspective presentation now angles the finger, enlarges the preview and point text, faces the acknowledgment ring toward the viewer and raises projected collisions without shifting the resident’s horizontal bearing. The orthographic path is unchanged. See [selection](../Evidence/C02a/selected.png), [clean group](../Evidence/C02a/communication.png), [hand group](../Evidence/C02a/hands.png) and [developer inspection](../Evidence/C02a/inspect.png).

The revised group separates marks, but residents in line with one another or behind furniture remain hard to identify. Interest beads aimed along the viewing axis can read as one dot. White text can lose contrast against pale bedding. The most recent point has the full headline. Other responses rely on their signs. The ray chooses nearby active models by anchor, without mesh occlusion testing. The preview is important where depth is ambiguous. These captures establish rendering and a remaining attribution risk. They cannot establish human readability.

**Recommendation for tomorrow, subject to approval.** Start with the owner's spoiler-free Windows session. Record what the owner thinks happened before inspection. Repeat a short native trial at a second viewing angle, comparing mistaken recipient, missed referent, apparent silence and timing. Prioritize source attribution and preview contrast if the owner encounters the observed problems. Check comfort, hand stability, real occlusion, reach, focus interruptions, tracking loss, passthrough and performance on physical hardware before accepting the provisional thresholds. No D09 work started.
