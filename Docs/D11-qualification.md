# SW-V03 · Locomotion and physical presence

December 31, 2026 · [Owner review](D11-playtest.md) · [Verification](../Evidence/V03/verification.txt)

## Receiving audit

Started on clean local and remote main at 8c2636a9cd8e511e69aea8dae43f37b11b2ea1f8, PR #10 in CaptainEpix/SmallWonders. The relocated root is `C:\Magic Wand\Projects\Small Wonders`. Reviewed the engineering addendum, Unity operations, current implementation status, prototype GDD, behavioral TDD, D09 and D10 import, fit, qualifications and evidence, v1.9 portability contract, December 20 H05, ANIM-01/02, Option C, the earlier walking pilot, sampled joints and native clips. Replayed both D10 traces, checked all 796 private handoff entries, the 38 D09 bake hashes and the D10 population table. Retained the analyzer stash, prior builds and existing private content. See [D09 custody](D09-qualification.md) and [D10 staging](D10-qualification.md). Existing internal project use only. No acquisition, generation, new terms, external asset upload or spend. Prior distribution and attribution questions remain open.

## What moved too fast

The grid advances one 85 mm cell every two 250 ms ticks during uninterrupted navigation. A nominal adult is still 1.08 cells high (91.8 mm). That makes the average 170 mm/s, or 1.85 heights/s. D10 concentrated this into short bursts after the commit. At 30 samples/s the first frame covered 40% of the remaining distance, followed by 40% of what remained, while the Animator kept a fixed cadence. Facing could reverse in one sample. The state followed Navigate even when position was stationary, with the clip reset to an ID offset on every entry. Zero activity delta snapped the root to its target. Entering the appearance viewer bypassed the lab update without explicitly stopping its household Animators.

The private CE source has a 17-sample, one-second in-place Walk and two-second Idle. The neutral-to-extreme ankle sweep spans only about .14 bind units fore and aft. D10 travelled roughly two cells per cycle. A simple playback multiplier large enough to match that sweep would be implausible. The 02E pilot demonstrated arm opposition, leg recovery and foot roll on a different skeleton. No compatible separate adult turn, stop or seated clip was established. Retained the fitted 63-bone Generic rig, shared AnimatorController, skin weights, materials, existing idle and walk. No new avatar or animation assets. The historical loss of walking did not recur as a stopped native clip in the matched sample. Browser cause remains unknown.

## What the players do

* Both players pass the existing tick remainder to the same presentation. It traverses the currently indicated edge, starting on MoveTick 1, crossing halfway on commit and arriving as Perform begins. A start and finish ease only their outer half-edge. Consecutive interior cells share speed. The root anticipates the next heading near a corner, rotates at most 465 degrees per activity second and turns into a reserved route. Stationary targeting and the carry mount still use the same root. A cancellation returns toward the cell. A skipped span over three ticks, offstage return or first draw resynchronizes. There is no independent navigation clock, root motion or write to Core.
* Animator transitions crossfade. Speed follows actual root distance divided by the fitted stride and frame interval. One cycle covers the smaller of .96 times vertical scale and 1.04 times depth scale. The ID offset varies the initial leading side, breathing, idle rate and forward lean. These are stable visual choices, with no personality claim or random draw.
* The Generic rig lacks a Humanoid foot goal. A two-link solve in unscaled model space rotates the existing limbs within their measured reach. For 34% of a cycle per side the ankle retreats one travelled distance with the sole level. Swing lifts and recovers the foot while the hip lowers near extension. This is a brisk gait with a short transfer between supports. Turns, speed ramps, contact handoff and very short walks can still slip. There is no terrain sensing, mesh collision solver or persistent world-space pin.
* The Animator supplies the underlying motion. A late correction adds lean, brief turning steps, subdued breath and intermittent gaze and weight shifts. Each adjusted joint returns to its sampled transform before the next evaluation. A rejected trial accumulated chest rotation where Unity reused a constant curve. Close-up review caught it even though the foot metric improved. Pause holds the current frame. Inspection stops the household and leaves the D10 comparison stage independent.
* Relax and Quiet use the actual stool height (.32 cells), pelvis target (.39) and front flange (.275 radius). Sleep blends about the waist to a raised reclining pose. Eating and carrying reach toward the existing carry anchor within arm length. Inspection and gathering lean in. Fingers, furniture clearance across approaches, bed edges, task-specific grips and cloth are approximate. Transit cells may be shared. No new activity, event, transfer, communication or targeting rule.

## Matched Windows measurement

Seed 42, no commands. Two separate development builds with the same [offline capture component](../Evidence/V03/MotionProbe.cs.txt). The before build uses the PR #10 presentation. Both comparison builds drive the lab from Unity's fixed capture delta (1/30 second). The before build uses that same denominator for animator speed. An initial unequal-clock capture was excluded because unscaled time included image encoding while Unity advanced animation at capture rate. No capture component or clock substitution in the review builds. Existing development album controls retained.

Each run recorded 39,600 actor rows over 9,900 frames. The first 180 seconds at 1× ended at tick 720, 80 seconds at 4× at tick 2,000 and 70 seconds at 16× at tick 6,480. All 33 ten-second canonical hashes matched. All tick, ID, stage, action family, cell, path index, movement substep and offstage columns matched. Ten offstage departures per run. Neither build showed non-advancing or reversed normalized time on consecutive visible Walk samples. This excludes transitions, offstage gaps and aliasing. No claim of eliminating a browser bug.

| At 1×, 30 Hz | D10 | D11 |
| --- | ---: | ---: |
| Adjacent visible navigation intervals | 1,678 | 1,678 |
| Cell changes within them | 113 | 113 |
| Median rendered speed, cells/s | 0.34 | 2.00 |
| 95th percentile rendered speed, cells/s | 12.00 | 2.55 |
| Largest visible frame turn | 180° | 15.5° |
| Mean lower-toe movement, mm/frame | 6.25 | 2.22 |
| Median lower-toe movement, mm/frame | 2.15 | 0.38 |
| 95th percentile lower-toe movement, mm/frame | 31.38 | 7.17 |
| Mean with same lower side both frames, mm/frame | 6.27 | 1.50 |
| Consecutive Walk pairs without phase progress | 0 / 1,678 | 0 / 1,668 |

For each visible Navigate pair choose the toe joint with the lower mean height and measure that joint's horizontal displacement in the habitat, at 85 mm per cell. Includes corners and transfers. The stricter subset keeps the same lower side at both endpoints (1,565 and 1,441 samples). Neither identifies a pressure patch or measures sole penetration. The four residents' means fell from 6.20 / 6.46 / 6.72 / 5.77 to 2.20 / 2.20 / 2.55 / 2.13 mm/frame in ID order. The fitted steady cycles cover about 1.10 / .96 / .97 / .97 cells, roughly 94 / 82 / 82 / 83 mm, measured from displacement and clip phase on straight moving samples. D10 averaged 170 mm per second-long cycle despite a much shorter foot arc. There were 24 versus 25 visible Walk entries at 1×. The stage and rendered motion can begin or end on different frames.

At 4× the broad measure fell from 28.0 to 10.7 mm/frame but its median rose from 7.3 to 9.0. At 16× the means were 91.1 and 87.5. Those sparse samples span steps, sometimes a turn or an entire cycle. Use them to assess continuity, never as proof of planted feet. Normal-speed post-capture frame intervals were 1.71 / 3.99 ms median / p95 before and 1.53 / 3.18 ms after. These include instrumentation on an uncapped Windows player at 640 × 360, exclude the media capture frames, and vary with load. No speedup or device budget inferred.

## Review priorities

Even with the bursts removed, 170 mm/s requires quick steps on this short-legged body. If ordinary life still reads as hurried, separately trial three ticks per cell (about 113 mm/s) with owner approval, then requalify path timing, needs, claims, responses and replays. This assignment keeps the two-tick rule. Judge at normal scale and 1×. Fast-forward skips visible steps, especially at 16× where a captured frame can cover an entire gait cycle. Automated support measurements cannot establish naturalness.

For D12 test eyelids and gaze together across the D10 apertures, coordinate small head turns with existing attention, and layer expressive brows and deliberate signs without changing the answer ledger. Include pause, seated conversation, movement and transition sweeps. Preserve the December 20 anatomy decisions. Infant contact remains a later assignment. No owner or physical headset acceptance inferred.


## December 31 qualification and delivery

Windows development player launched the comparison album and household. All 92 Edit Mode tests, 12 Play Mode tests, 12 headless suites and nine historical replays passed. A short four-character Editor sample at startup averaged .047 ms for the contact pass and 2.20 ms main thread (primitive 1.99 ms). This does not measure sustained walk cost. Three headless checkpoint restores continued identically for 300 ticks. The players have no checkpoint import control. The lifecycle tests separately cover reset, removal, re-entry, pause and inspection.

The ARM64 IL2CPP development APK ran in PICO OS 6 with the existing XR configuration. At tick 2 the simulated right controller selected stationary Pip and confirmed stool 113. He noticed, interpreted and acknowledged it. The tick 11 state matched the D10 replay exactly. In another run a timed hold selected Pip in motion across tick 9. A late tap missed, as expected once the target moved. The Home prompt cleared input and the same process regained readiness after Cancel and a neutral interval. The world kept advancing under that overlay. Hand-data permission was declined. A later no-command replay reached tick 1,465 after 1×, 4×, 16× and 1×. Windows and Android matched both boot fixtures. The live traces also reproduced in .NET. See [XR log excerpts](../Evidence/V03/Android-XR.txt).

The private review folder is **Magic Wand / Small Wonders / D11 - Locomotion**. It includes a separate Windows ZIP, Android APK, four desktop movies, three PICO compositor movies, spatial screenshots, notes and measurements. Start with 01 for uninterrupted life and 02 for the matched close views. The close PICO recording begins at the response, with Pip walking out of the framing soon after resume. The ordinary placement shows the entire household at a distance. The emulator's bedroom background sometimes obscures foot detail. Capture rates vary. No cloud synchronization, human acceptance, physical hand input, headset comfort or device performance claim.
