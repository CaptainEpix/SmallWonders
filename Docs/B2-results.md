# B2 · Identity and experience

Owner review requested. B1.1 remains the accepted reference at 00f8961c5e4ace218d776cbaa34311b39b45d1b4. No C work started.

## Observe

Run `./Open-Laboratory.ps1` and select an inhabitant. The Agent inspector separates base traits, offsets, skill gains, profile tastes and learned tastes. It lists expected outcomes with sample counts, outgoing bonds, current affect, expiry, follow-up intention and episodes ranked by current strength. Scroll below the decision breakdown for memories. The shared rig turns attention toward visible peers, tilts in curiosity, nods for joy, drops the head for sadness and shakes it when irritated. Sleeping and offstage actors suppress these reactions. Social facing and the bilateral chat pose remain. These cues are subtle at the default distance.

Run `./Open-SpatialSettlement.ps1` for clean PICO observation. The emulator recording is [uncropped](../Evidence/B2/pico-clean.mp4) and [cropped for detail](../Evidence/B2/pico-detail.mp4). Both show the same 29.521 seconds of actual 1× activity. The original is 2160 × 2158 H.264 with 835 frames. The second is a fixed 640 × 360 crop at (740,1280), with no timing changes. Sampled frames show movement between the bench, food and bed area. [Runtime at tick 240](../Evidence/B2/Android/runtime.json) identifies Pip offstage, Tern eating, Moss tending and Wren playing. This short clip does not establish all reactions or show a guaranteed conversation. Hand tracking permission was declined. The Device panel screenshot failed twice, so visual checks used the recorded frames. No physical headset or webcam test. Desktop verification used the running Mono player's output and log, without a visual inspector walkthrough.

## Behavior and scope

See [implementation decisions](B2.md) and [simulation TDD §9](Design/Small_Wonders_Behavioral_Simulation_TDD_v0.1.md). Everything that changes behavior runs in Core. Both players and the headless runner use the same files. The separate experience sequence prevents trace verbosity from changing identity. Initial regression B01 exposed this bug and passed after separation.

* Admission starts at 250/1000. The weakest unprotected episode loses on capacity, oldest first on ties. Up to eight project, discovery or contact highlights survive routine churn. Bucketed half-lives are three and thirty cycles. Durable expectations are per authored use, including failures. Preferences are per tag, with separate immutable profile anchors. Quiet sitting now has its own tag so it cannot reinforce thread craft. No utility weights changed.
* Actual relief opportunity, values, risk, repetition, learned tastes and directional social response inform appraisal. Direct updates use 8% or 16%, with half rates on witnessed expectations. Reflection on five related meaningful events changes selected temperament offsets by at most 20/1000 within ±150. Six affect labels use deterministic strongest-signal selection, later wins ties, with linear recovery over 10–60 seconds. No continuing penalty for absence. A failed experiment can prompt a retry after cooldown. Exploring, inspecting and delivering can prompt an expedition, practice or assembly for up to three minutes. Goals stay optional and emergency recovery takes priority.
* Practice uses the authored challenge and remaining headroom. Completed failed attempts get half challenge. Interruptions get nothing. Only successful clip experiments teach a novel use here. Nearby witnesses within three cells roll 30–80% against social or ingenuity skill. Other visible demonstrations at four or five cells can draw attention only. Witnesses get no actor skill. The learned hook removes further unknown-use experiments. There is no separate functional hook recipe or explicit teaching action in the current catalog.
* Each participant appraises a conversation independently. Familiarity grows with exposure, support is estimated from conversational outcomes, and affinity influences partner scoring and willingness. Mere proximity gives no friendship credit. No general help or disagreement dialogue, inherited relationships, or social transmission of arbitrary facts. The giant has four independent fields. Only continuous local calm presence is tested through a lab stimulus. Neither client fabricates presence. Affection and reliability stay at their priors until later interaction work.
* The lab checkpoint is a .NET-only schema 2 JSON envelope over the shared model, with a checksum, references, live actions, active claims, pending commands, locked trips, experience and five RNG streams. Derived candidate lists and the rolling diagnostic log are omitted. This is a tick-boundary verification codec, not a production save feature or a hardened importer. Closing a client ends that session.

## Verification

[B01–B07](../Evidence/B2/headless-all.json) and [five adapted B1.1 checks](../Evidence/B2/b11-activities.json) passed. The practice assertion now requires craft-only improvement on completion. No separate Unity EditMode or PlayMode suite run.

* [Survival](../Evidence/B2/soak.csv) covered seeds 1–20, ten cycles and four inhabitants, 4,608,000 inhabitant-ticks. All 20 projects finished. Critical food/rest time, ordinary fallbacks and path failures were zero. Each inhabitant completed 11–17 families. The ledger is checked each tick. Matched B07 draws gave 17,409 vs 11,501 explore/experiment selections and 2,788 vs 0 social selections out of 20,000 per profile. Swapping the tested exploration traits reversed the counts exactly.
* [B08](../Evidence/B2/identity.txt) used 20 paired seeds and 1,000 repeated draws per standardized opportunity per arm. Identical profiles completed either craft practice or bead play. After matching needs, time, recent history, location and availability, practice was chosen 2,934 vs 2,391 times (14.67% vs 11.96%). All 20 differences were positive. These are categorical probes, not 40,000 independent lives. In the separate line-of-sight experiment a controlled fourth attempt ensured success. A clear view taught 15/20 observers, versus zero behind a blocker. After removing the wall the groups chose further experimentation 1,175 vs 4,552 times. Tests also check 500 memory admissions, highlights, duplicates, decay, 200 synthetic table keys, blocked sight, failure versus success, affect recovery and absence.
* In 20 **unmodified autonomous** two-cycle runs, 51 completed chats produced 34 pair-by-run observations of asymmetric affinity. There were 19 successful observational discoveries. Seed 10 had no chats or witnessed learning in this window. These counts come from live actions and acquired knowledge, independently of the controlled fixtures.
* B09 passed at ticks 0, 4, 175, 1,200, 6,000 and 12,000 for both populations, with immediate hash equality and matching continued hashes and event digests, including a pending threat. Changed checksum, invalid action target, invalid owner and duplicate claims were rejected.
* [B10](../Evidence/B2/performance.json) measured seed 42, .NET 10.0.14 Release, 57,600 ticks after warm-up, with other applications running. Process CPU and managed allocation are headless measurements. Allocation includes simulation construction and excludes checkpoint serialization. Both met the 60-second target. Allocation volume remains substantial despite bounded retained data.

| People | Wall seconds | CPU µs/tick | Allocated bytes/tick | Lab JSON bytes at 10 cycles |
|---:|---:|---:|---:|---:|
|4|1.640|26.04|34,106|72,750|
|8|3.833|55.61|95,288|136,543|

All agents held 32 episodes at ten cycles. The event ring held 512. Growth from tick 12,000 to 57,600 was 68,842 → 72,750 bytes for four and 128,833 → 136,543 for eight. Bounds apply to records, not exact encoded bytes.

## Owner decision

[Matched distributions and uncertainty](../Evidence/B2/comparison.md) compare B1.1, B2 with the original content and B2 with the separate quiet tag. Tern's quiet sitting fell 43.74% → 40.24% and Moss's communal relaxation 38.22% → 35.41%. With the original tags B2 gave 40.50% and 35.37%. The reductions largely persist without the tag change. They cannot be attributed to relationships alone. Voluntary leisure remained 34.60–53.09%.

**Social access is the main open issue.** Moss's chat time fell 2.41% → 1.07%. Tern spent 40.06% of ticks below 25 companionship, up from 24.72%. Mean companionship also fell for Pip and Wren. Visible, unoccupied, willing partners with no active cooldown must coincide. That narrows opportunities, and the current model does not schedule future meetings. This is a plausible contributor, not an isolated cause. No work quota or compensation multiplier was introduced. Review social opportunity and long leisure bouts before approving the next gate.

## Builds and reproduction

Unity 6000.6.12f1, existing manually calibrated PICO XR configuration and scenes. No scene edits, package changes or production assets. The generic PICO doctor flagged missing standalone Android 35 components and environment checks. Unity's embedded Android toolchain built successfully. Both CLI exits were 0. [Windows build](../Evidence/B2/Desktop/SmallWonders.exe.build.json) took 62.78 seconds with 12 warnings. [Android build](../Evidence/B2/Android/SmallWonders-B2.apk.build.json) took 227.56 seconds with 16 warnings. Both had zero build errors. Warnings include Unity skipping the experience field in its serializer (the lab uses its own codec), SDK metadata and obsolete editor lookup. Full local logs are in `Logs/B2-Desktop.log` and `Logs/B2-Android.log`. The development APK is 58,923,810 bytes, SHA-256 `0a8512ee4fbb4f4aabdecd30e99cc176143b273af976ad9f98b102efe9a1a261`, installed separately as `com.spaceprogram.smallwonders.b2` on SpaceProgramCupToss_OS6, PICO 6.3.0. [Preservation](../Evidence/B2/preservation.json) verified 696 older build files, 31 historical files, 376 B1.1 desktop files and the B1.1 APK against existing manifests.

Both [1,200](../Evidence/B2/replay-1200.json) and [6,000](../Evidence/B2/replay-6000.json) tick hashes matched [headless](../Evidence/B2/replay-checks.txt), [Mono](../Evidence/B2/Desktop/replay-6000.json) and [IL2CPP](../Evidence/B2/Android/replay-6000.json) exactly. The longer fixture includes interrupt, block and unblock. Both live exports independently replayed on .NET at ticks 157 and 240.

From the repository root, use new output directories for local reruns. The retained evidence is under Evidence/B2.

```powershell
. ../Enter-SpaceProgram.ps1
$env:SMALL_WONDERS_EVIDENCE='Logs/B2-rerun'
foreach($mode in 'all','b11','b2','bench'){dotnet run --project Headless -c Release -- $mode}
foreach($n in 1200,6000){dotnet run --project Headless -c Release -- replay "Evidence/B2/replay-$n.json"}
dotnet run --project Measurements/Current -c Release -- Assets/SmallWonders/Content/Resources/actions.txt Logs/B2-measures 20 10
dotnet run --project Measurements/Current -c Release -- Evidence/B11/After/definitions.txt Logs/B2-original 20 10
python Tools/CompareB2.py
python Tools/VerifyB2.py
unity build . --target StandaloneWindows64 --execute-method SmallWonders.Spatial.Editor.B2Build.BuildDesktop --output Builds/B2-Desktop/SmallWonders.exe --allow-dirty-build --no-tail --log-file Logs/B2-Desktop.log --timeout 1800 --format json
unity build . --target Android --execute-method SmallWonders.Spatial.Editor.B2Build.BuildAndroid --output Builds/PicoB2/SmallWonders-B2.apk --android-export-type apk --allow-dirty-build --no-tail --log-file Logs/B2-Android.log --timeout 1800 --format json
```
