# Small Wonders — implementation status

**SW-V04 · January 1, 2027.** [Expressive characters and body language](D12-qualification.md) drives the recovered eyes, lids, brows, mouth and ears from state Core already holds, and layers them on the D11 pass. Answers to a point use the body, and a silence looks like nothing more than having noticed. Recovered speech shapes are staged and dormant. Needs the D09 and D10 private inputs plus a new private Face.bytes. [Review guide](D12-playtest.md) · [Evidence](../Evidence/V04/verification.txt). Core, RNG, saves, navigation, perception, interpretation, willingness and response rules unchanged. Owner and physical headset review open. Stop at D12.

**SW-V03 · December 31, 2026.** [Locomotion and physical presence](D11-qualification.md) uses the existing Core route, two-tick movement and lab accumulator for bounded presentation. Stride follows fitted scale. The Animator and Generic rig add support, turns, posture and seated contact. The D09 and D10 private inputs remain required. [Review guide](D11-playtest.md) · [Evidence](../Evidence/V03/verification.txt). No change to navigation, time, save format, RNG, pointing or response authority. Close contact and accelerated playback remain approximate. Owner and physical headset review open. Stop at D11.

**SW-V02 · December 30, 2026.** [Population appearance and individuality](D10-qualification.md) adds deterministic visual fitting for the existing IDs, scalp and socket corrections, matched family and growth fixtures, and a Windows comparison stage. [Playtest](D10-playtest.md) · [Evidence](../Evidence/V02/verification.txt). D09 rigs and the new private population table are required. Simulation, RNG, checkpoints, XR guards and household behavior remain unchanged. Creative and physical-headset acceptance are open. Stop at D10.

**SW-V01 · December 29, 2026.** The authorized visual pivot begins with [native adult presentation](D09-qualification.md) for four independent residents. Windows and PICO OS 6 emulator exercised. [Owner playtest](D09-playtest.md) and [engineering evidence](../Evidence/V01/verification.txt). Private v1.9 bake required for textured characters. Primitive diagnostics retained. Core b2.1 and D08 communication unchanged. Human, physical-device and distribution approval remain open. Further communication development deferred. Stop at D09.

**SW-C02a · December 28, 2026.** [Native PICO engineering qualification](D08-qualification.md) and [emulator playtest](D08-playtest.md). PICO OS 6 simulated right-hand joints and a simulated right controller both reached the D07 ledger on Android ARM64 IL2CPP. The matched seed-42 group reproduced the same terminal state in Unity Editor and .NET. Focus, tracking and gesture guards live in the adapter. Core, desktop contracts and willingness rules are unchanged. Physical headset, human readability and creative acceptance remain open. [Verification](../Evidence/C02a/verification.txt). Stop at D08.

**SW-C01g · December 27, 2026.** Integrated communication engineering qualification and [owner playtest](D07-playtest.md). Provisional `c01g-willing-3` distinguishes ordinary follow-ups from need-backed and sponsored plans. Existing activity protection, Core b2.1 and response policy remain in place. No change to action selection or resources. [Daily record, checkpoint limits and proposed next steps](D07-qualification.md) · [Verification](../Evidence/C01g/verification.txt). D07 engineering accepted. Owner usability and creative review pending. The owner subsequently authorized the native qualification first.

**Gate B accepted December 20, 2026.** B2 individual experience, corrected B2.1 OpenIdle and B2.2 diagnostics are complete on main. No B2.3. Review [the final baseline and observation backlog](Gate-B.md) and [Milestone C proposal](Milestone-C.md) before further production work. Earlier handoffs and their next-step language are historical.

**C1 started December 21, 2026 with SW-C01a**, a read-only diagnostic food-need cue in the desktop Laboratory. It is not a request and has no Core effect. See [Milestone C · C1 progress](Milestone-C.md#c1-progress).

**SW-C01b, December 22, 2026:** the first player command. The giant points at a habitat object for an intended resident through the existing tick-stamped command path (additive contract `c01b-point-1`, Core still `b2.1`). Core records validity only: no perception, response, relationship, need, learning or resource effect. No-player state is byte-identical to pre-C01b main. See the same section.

**SW-C01c, December 23, 2026:** resident perception. Core decides whether the intended recipient noticed a valid point, from presence, sleep, threat or emergency, distance (5 cells, or 3 while engaged) and grid line of sight, over a 2 s held gesture (additive contract `c01c-perceive-1`, Core still `b2.1`). Orientation is deferred. Each outcome is recorded once on the point record with its reason. Noticing implies no comprehension, consent or response, and has no need, relationship, learning, resource or RNG effect. No-player state is still byte-identical. See the same section.

**SW-C01d, December 24, 2026:** contextual interpretation. A resident who noticed a point reads it once, in the same tick, from their own activity, open intention, needs, drives, known uses and memories (additive contract `c01d-interpret-1`, Core still `b2.1`). Core gives the interpreter only the resident and the indicated cell, never the player's referent or meaning. The result is one formed reading, several equal readings with none selected, or no reading with its reason. Nothing reads the result: it has no behavioural, need, relationship, learning, resource or RNG effect. Inspect mode shows it; clean observation does not. No-player state is still byte-identical. See the same section.

**SW-C01e, December 25, 2026:** independent willingness. A resident who thinks a point suggests a use weighs it once, in the same tick, from their own needs, drives, values, preferences, temperament, memories and commitments (additive contract `c01e-willing-1`, Core still `b2.1`). They are inclined, disinclined or undecided, with the reasons recorded. Being shown something, ambiguity and not understanding are recorded as not applicable, never as unwillingness. Feasibility and feelings about the giant are not read. Nothing reads the result: it has no behavioural, need, relationship, learning, resource or RNG effect. Inspect mode shows it; clean observation does not. No-player state is still byte-identical. See the same section.

**SW-C01f, December 26, 2026:** communicated response and activity interruptibility. An activity now claims a resident according to what is at stake in it (free, costly, important or critical), not merely because they chose it; leisure no longer counts as being busy (willingness contract now `c01f-willing-2`). A resident who noticed a point then decides once, in the same tick, whether to acknowledge it, show interest, show uncertainty, decline, disengage or deliberately show nothing (additive contract `c01f-respond-1`, Core still `b2.1`). That is kept separate from their private willingness, and silence is recorded with its reason. Nothing reads the result: it has no behavioural, need, relationship, learning, resource or RNG effect. Clean mode shows five small provisional cues without reasons; inspect mode explains them. No-player state is still byte-identical. Open point for the owner: a resident's loose next plan still claims them, and is now the most common reason for hesitation. See the same section.

## Known issues

- **The Windows desktop app sometimes crashes while closing.** Seen once each in the B1, B1.2 and final B1.1 builds (December 11–12, 2026), with the same 41-frame stack each time. Another B1.1 run closed cleanly. The crash comes after Unity's normal shutdown messages, and the stack contains only Unity and Windows window-handling code. The cause is unknown. There is no save data to lose. The reports cover only the desktop app, so they don't show whether the PICO app is affected. Evidence: the end of [the B1.1 player log](../Evidence/B11/desktop-player-final.log).

## Historical B1.2 handoff, December 11, 2026 (Pacific)

**Status at that handoff: B1.2 functional verification is complete; stop for owner review.** B0/B1 were accepted by the owner, who authorized spatial integration ahead of Gate D. The same B1 core now runs in separate desktop/PICO scenes. Android IL2CPP builds/installs/runs in the PICO OS 6 bedroom; Windows builds and runs; 14 Unity tests and the headless acceptance suite pass. Actual Android and Windows Mono states replay exactly in headless. Core, desktop source/scene and Cup Toss hashes are unchanged.

Read [B1.2 implementation, commands, evidence and limitations](B12-SPATIAL-SETTLEMENT.md) and [restart checkpoint](B12-CHECKPOINT.md). `Evidence/B12/HANDOFF.json` audits the artifacts/results. Emulator FPS/hardware claims are outside this emulator-only verification; native SDK diagnostics and the two local desktop compatibility repairs are explicitly recorded. B1.1 motivational balancing/readability and B2 have not begun.

## Historical B1 handoff

The following report records the accepted B1 boundary before the owner changed the sequence. Its earlier restriction on PICO work was superseded only for the completed B1.2 increment above.

**B0 passed before B1 began. B01–B07 and the Unity lab adapter test pass. Stop at B1 for owner review.** The standalone Windows build succeeds; its terminal report is recorded separately in Evidence/build.json.

## Authority, workspace and preservation

The owner's current request authorizes development through B1. The GDD owns design direction; the TDD provides proposed initial technical defaults. Future-phase instructions within those documents do not authorize B2/C/D/E. Both supplied design files were moved from Downloads into `SmallWonders/Docs/Design` with content hashes checked during the move; both documents and the complete feasibility report were read before implementation. The copied feasibility report is historical and still describes Small Wonders as unstarted at its own checkpoint.

Project: `C:\GameDev\SpaceProjectPICO\SpaceProgram\SmallWonders`. Cup Toss, its source and platform evidence were not edited. Its final APK still hashes to `CDBD8242F8297F78F74C32B6828EAE51ADFD7B44910D25E997144343CC190E3A`. No global MCP, network policy, Windows settings, shared SDK/Gradle, camera/emulator configuration, accounts, paid trials or purchases changed. No additional application or toolchain installed. Only this new project's template dependencies and official Pipeline package were resolved.

B0 restore commit: `1bf0774`. B1 is a separate subsequent local commit; use `git log -2 --oneline`. No remote repository or publication was created. Generated Unity caches, builds and IDE files are excluded.

## Implemented

- Plain C# Core assembly with `noEngineReferences=true`; no Unity types, renderer/physics, frame-time queries, filesystem or engine RNG in simulation logic. An optional .NET runner links the same source.
- Validated authored action/profile/rate/weight registry; stable IDs, integer arithmetic and explicit rounding; PCG32 independent streams; 250 ms ticks, ordered/deduplicated developer commands, deterministic BFS, scheduled decisions and acquisition rotation.
- Four provisional adult profiles; six need satisfactions/residuals, drives, values, preferences and skills as initial scoring inputs. Signed utility breakdown, top-five seeded categorical selection, emergency priority/hysteresis, cooldowns and repetition penalty.
- Smart-object availability and known/perceived-use filters; all-or-nothing claims, TTL/heartbeat, version checks, navigation, perform/commit/interrupt paths and safe carried-material reconciliation.
- State-derived food replenishment, shelter maintenance and delivery/assembly task opportunities. One intact cap competes between admiration and a staged communal dish/table; the built dish enables a shared-meal affordance. Food gathering includes explicit carry/deposit stages and a conservation ledger.
- Bounded stored expedition outcomes, offstage/return, finite storage; one individual paperclip-hook experiment with bounded failure protection. No observational learning or generalized research system.
- Actual Unity desktop scene: colored capsule people and object placeholders, walking/working/eating/resting/carrying cues, selection, needs/decision/claim/task/ownership inspector, pause/step/speeds/seed reset, developer fixtures, bounded event ring and diagnostic/replay export.
- Schema/header and clock/RNG contracts as foundations only. Full production persistence is deferred to the specified checkpoints.

## Actual verification

| Environment | Result | Evidence |
|---|---|---|
| B0 .NET + Unity | PCG reference vector, malformed-definition rejection, deterministic smoke; saved/rendered fixture, advancing Play Mode | B0_CHECKPOINT.md, b0-fixture.png |
| Final .NET Release | B01–B07 all pass | headless-all.json |
| Final Unity EditMode | 10/10 pass; total 143.62 s; B06 139.77 s | unity-editmode.json |
| Final Unity PlayMode | 1/1 pass; real UI submit binding, pause/step, seed reset, selection, observation/inspection layout and advancing activity | unity-playmode.json |
| Replay across runtimes | Seed42, 1200 ticks: .NET and Unity Mono equal `423a162fc67cfe4e505506afba5f1dd289bc46aa44c7569ec249dada3ebab296` | unity-crossruntime-replay.json, replay-seed42.json |
| Actual lab rendering | Captured advancing Editor Play Mode, real action/need/project state; no human acceptance claimed | b1-lab-*.png |
| Final Windows build | Succeeded, 0 errors / 0 warnings, 175,145,450 reported bytes; 53.13 s incremental build | build.json, desktop-exe-hash.json |
| Actual Windows application | Responding; native pause, step301→302, scroll to Export/tabs, export and World inspector verified | desktop-final-verification.json, desktop-final-step.png, desktop-sidebar-reachable.png, desktop-final-world.png |
| Native exported replay | Desktop seed42/tick302 JSON reproduces in .NET: `bc67f44ee426d4159f20308782c71a770e23504d88575420d1f17ffd09511204` | desktop-export-replay.json |

The final PlayMode sidebar regression passed (1/1, total1.37 s). The final Editor console has zero current errors/warnings and successful compilation (`unity-final-console.json`). The standalone app is left paused at tick302 for review. Its log contains nonfatal D3D12 optional info-queue and ICU text-segmentation fallback messages; no runtime exceptions were found. Full international text shaping is not established by this English fixture. No OS/driver changes were made.

Final configuration hash: `b5cac89138e0c9db386d9aff816cb5370f1a821a249d93386d9ced30f950dbaa`, core `b1.1`. The published PCG32 seed42/stream54 vector was independently checked against the official PCG documentation. Replay logging and cosmetic RNG do not alter the authoritative simulation hash. Windows .NET/Unity agreement is measured; other OSes and IL2CPP are untested.

B06: **20 seeds × 10 cycles × four inhabitants = 1,152,000 world ticks / 4,608,000 inhabitant ticks**. Every run completes one project, with zero baseline essential fallbacks/path failures and zero critical nourishment/rest time. Every inhabitant completes at least 10 action families (required ≥4). Samples: `soak.csv` (80 final rows), `cycles.csv` (800 cycle samples), interactive offline `soak-charts.html`. No giant input, forced favorable outcome or fixture-name special case is used.

B07 standardized matched opportunities: high adventurous/inventive versus low, **16,683 / 10,124 exploration-or-experiment choices** out of 20,000 per profile; swapping only the tested traits exactly reverses counts for every seed. Mean paired difference 32.795 percentage points; approximate 95% t interval across 20 seed pairs **31.76–33.83 pp**. High/low sociability gives **2,486 / 0 chat choices** in that healthy standardized pool. The zero is specific to that candidate/need fixture and negative-utility filtering; it is not an exclusive job restriction or a claim about all life contexts. This is numerical tendency evidence, not human recognition of personality.

Representative autonomous seed42 trace: cap staged by Moss at tick124; Wren completes it at196; Moss chooses the resulting shared meal at263 and completes at315; Pip returns with a spool at415. No named person is scripted to do these things. `seed42-trace.txt` retains actual score terms and choices. The protected forced-shortage fixture logs one expected fallback; baseline uses none.

## Performance

Windows 10 Home 19045, Intel i9-11900K (8 cores / 16 logical), 63.87 GiB visible RAM. Existing .NET SDK 10.0.402, runtime10.0.14, Release, seed42, verbose decisions off, 1000 warm-up ticks, 57,600 measured ticks. Editor was open. These are CPU/core measurements, not device or renderer FPS.

| Agents | Ten cycles wall time | Wall μs/tick | Process CPU μs/tick | Allocated bytes/tick | Working set | Canonical diagnostic bytes |
|---|---:|---:|---:|---:|---:|---:|
| 4 | 1.236 s | 21.46 | 23.87 | 22,757 | 42,168,320 B | 3,988 |
| 8 | 2.226 s | 38.64 | 39.06 | 67,077 | 46,538,752 B | 6,444 |

Both meet the proposed ≤60 s headless ten-cycle target. Allocation is substantial (about 1.31/3.86 GB total recycled allocations), mainly candidate/path/diagnostic/invariant collections; profile/pool these before increasing population or complexity. Diagnostic text size is **not a measured save size**. B10 as a whole is not claimed complete.

## Material limitations / proposed defaults selected

- This is the B1 laboratory, not Gate C's complete desktop experience. No learned preferences/skills, episodic memories, relationships, emotion, signals, giant manipulation, full saves, offline catch-up, births/deaths, XR, webcam, CV or character-asset production was implemented. B08/B09 and later gates are not passed.
- Purpose and leisure need balancing: cycle samples include purpose reaching 0, while stimulation stays 96.9–100. Food/rest remain healthy. Mean idle/considering fractions: Pip6.35%, Tern41.64%, Moss30.70%, Wren11.73%. The finite B1 repertoire does not yet provide enough satisfying personal ambitions for every profile. Do not interpret the green survival gate as proof that all six needs or emotional appeal are balanced. Owner review should prioritize this before expanding content.
- `K` uses normalized current aptitude directly; challenge enters the authored duration/success context rather than dividing skill by challenge. Values use positive fits in this initial authored set; broader signed value conflicts and learned risk are deferred. These are explicit initial numeric simplifications of the proposed utility mathematics, not a replacement planner.
- Inspect/experiment use a conservative family-level 60 s novelty cooldown rather than independent cooldowns for every prop. No opportunistic checkpoint switching is used; valid actions finish unless emergency, invalidation or explicit developer interruption occurs. This is the TDD's finish-by-default option.
- B1 only generates the four task types with live triggers in its fixture. Birth/rest expansion, companion assistance and multi-recipe/discovered-project tasks await their authorized systems. Returning agents share transit cells; no crowd collision solver is claimed.
- Definitions are validated shared data treated as read-only by adapters; enforcement is by the single-writer boundary rather than a fully immutable public model. The lab reads authoritative state on the same thread between ticks; the immutable snapshot contract is tested separately. Harden those interfaces before asynchronous adapters or production save/load.
- Default Unity/URP template/editor diagnostics are not a measured network-traffic audit. Game simulation code has no network dependency or generative service.
- Visuals are deliberately primitive and some nearby labels overlap. Editor captures rescale a 768×529 Game view to 1280×720 and are not native-resolution art-quality evidence. No owner/unfamiliar-tester session, headset performance, comfort or real-hand tracking claim is made.

## Failures retained and corrections

The initial B1 test report is `headless-initial-failures.json`. An expedition tried to commit one tick before its stored return time, causing repeated cancellation; corrected the boundary and reran affected checks. The first emergency assertion sampled long after recovery and decay, so it was changed to observe actual threshold crossing, not inflate need values. A later seed5 run hit an essential fallback at tick51828 because healthy agents could repeatedly consume meals for value fit; the authored 65% satisfaction precondition for eat/rest/refuge prevents waste. The revised 20-seed soak passes with zero fallback. Staged work and explicit food carrying received interruption/conservation tests, not just visual timers.

Unity's first template import encountered the new scene builder's missing URP assembly reference. A separate Editor assembly fixed it; no existing project was altered. B0's missing UI theme and subsequent new-code warnings were corrected. Current compilation/runtime errors must be checked from the final console record; historical entries were not cleared.

The actual standalone Windows window exposed sidebar clipping that the taller Editor viewport did not. The left sidebar now scrolls, with a targeted presentation regression test. Native mouse input verified the standalone Pause button. One initial Computer Use capture lost its tool continuation; reinitialization and a fresh target binding recovered capture. No stale-window input was used. A later test submission overlapped a Unity domain reload; status showed the old test ID, so the unstarted test was retried after readiness.

A later capture returned unrelated foreground content despite a lab window binding. It was rejected as evidence; refreshing the unique app/window and activating the lab recovered a correct capture before any further input. Automatic approval review also temporarily failed because of a usage limit, not an unsafe-action finding; the pending operation was not executed. After the owner's Continue, the same reviewed action succeeded. No approval or network policy was bypassed.

## Commands and next boundary

Exact reproducible commands and controls are in README.md. Evidence JSON contains actual results and timings; the CSV/charts expose distributions. Run `python Tools/ReportMetrics.py` after regenerating the soak CSV. No external plotting package was installed.

**Next proposed step, only after owner review:** a bounded motivation/readability tuning pass addressing purpose/leisure and idle behavior, then B2 experience/identity foundations and B08–B10. Do not begin B2, C1 or PICO work automatically. The owner should run the lab and judge the behavior before approving that next increment.
