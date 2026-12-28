# Milestone C proposal · owner review only

## Recommended next assignment — C1 reciprocal desktop play

Let the player understand a request, offer help, misinterpret a signal and recognize a refusal while the household continues independently. The GDD's original calendar bundles some learning work already accepted in B. Follow the TDD checkpoint order and use the existing B2 learning model. No implementation is authorized by this proposal.

### First playable sequence

1. Begin in clean desktop observation mode. A resident may present a dish for food or indicate a staged component needing assistance when an actual need or project warrants it. Show attention, referent, response and disengagement through the existing shared presentation. Leave room for the player to ignore either signal.
2. Let the mouse-controlled giant point, offer an appropriate or mismatched object, or invite a resident onto an open palm. Keep comprehension, willingness and actual help separate. Make hesitation, refusal and the return to another activity legible. Allow one convention to be learned and witnessed without settlement-wide knowledge.
3. Include safe voluntary and involuntary handling. Preserve object identity and claim ownership, interrupt work correctly and recover after release, invalid drops or tracking-loss surrogates. Bound any stun and protect against repeated handling. Keep this a desktop test of the model.

### Integration boundaries

Reuse the Laboratory, four residents, settlement layout, dish and component, existing shared cues, directional experiences, giant relationship fields, task ledger, replay and inspector. Extend the existing command path with tick-stamped input, stable participant and referent IDs, perception checks and ordered outcomes. Core arbitrates survival, cooldowns, OpenIdle, consent, handling, resource transfer, learning and rewards. Distinguish proposal, perception, acceptance or decline, start, interruption and completion. Preserve silence and invalidation as separate outcomes. A committed outcome can be consumed only once for credit.

Use existing proxy characters for early interaction checks. Renderers, speech and animation may express authoritative events and cancel stale presentation. Playback, clip duration, facial motion, dropped frames and animation callbacks must never decide consent, completion, reward, timing of simulation steps or simulation RNG. Keep the same engine-independent Core for future PICO input and verify muted and presentation-disabled replay equality.

### Parallel character work

**Independent after approval.** Desktop inputs, event semantics, visible referents, proxy gestures, basic interaction and recovery, deterministic fixtures and clean-mode observation can proceed with current assets. Preserve the social planner's distinction between response and completion without importing its scheduler or coefficients.

**Wait for the next character portability package.** Reuse authoritative mappings for persistent identity and ancestry, heritable and age-dependent appearance, population presentation, youth anatomy and garments. Confirm stable IDs and lifecycle ownership before C2. Await approved rigs, asset provenance, event-to-utterance bindings, full-utterance IPA, facial articulation, listener reactions, floor timing and cancellation contracts before expressive integration. Use the autonomous two-character prototype as a reference only. The infant asset remains in separate Tripo qualification. Do not duplicate procurement, recreate workbench logic or import the diagnostic world. Mark any unavailable original vocal fixture as outstanding for GDD review.

### C1 exit evidence

* **C01** — demonstrate distinct food and component requests, a correct and mismatched response, voluntary refusal, an ambiguous or unseen response with no false credit, and a convention learned by an actual witness. Verify nonparticipants do not gain it.
* **C02** — compare matched calm and intrusive histories. Check familiarity, safety, affection and reliability separately, including exposure cooldowns, different future approach choices and no absence penalty.
* **C03** — test voluntary and forced handling, abrupt drop beyond the habitat, loss of input, repeated stun and interruption while carrying or working. Verify bounded recovery, no lost inhabitant, duplicate materials or lingering claims.
* Preserve Gate B regression and fixture evidence, no-player survival, voluntary leisure and unequal initiative. Version changed contracts and establish new deterministic fixtures across .NET, desktop Mono and Android IL2CPP for material shared changes. Verify builds, console, clean mode and live exports. Physical PICO checks remain separate.
* Observe an unscripted 15–20 minute clean desktop session with only controls and premise explained. Ask what the resident wanted, how refusal was recognized and whether help felt optional. Record examples and misunderstandings. Stop for owner review before extending scope.

## SW-C02a · native pointing · December 28

The owner moved the native input check ahead of desktop usability review. Both emulator input methods reached the same pipeline using the accepted point command. No behavior follows the signal. See the [daily record](D08-qualification.md), [emulator guide](D08-playtest.md) and [runtime evidence](../Evidence/C02a/verification.txt). Historical scheduling below is superseded for D08 only. No further assignment has started.

## C1 progress

C1 is proceeding in owner-authorized daily slices under the v1.9 metered protocol. Each slice is one tested increment; none of them authorizes the next.

### SW-C01a · readable food-need cue · December 21, 2026

**What it is.** A read-only *diagnostic* projection, not a request. Core b2.1 has no authoritative request or signal episode, so nothing was fabricated. `FoodNeedProjection` (Core assembly, engine-independent, version `c01a-diagnostic-1`) reports a cue for a resident only while all of these hold:

* the resident's own Core-selected Eat action is current and Reserved, Navigate or Perform (shown as *seeking*, then *eating*);
* Nourishment is at or below that action's authored `maxSatisfaction` (650). *Critical* reuses Core's existing food emergency;
* the referent is the action's own target, still valid and stocked: food store #100, food source #101 or the built cap dish #108;
* the resident is onstage.

No new tuning numbers were added. The projection is stateless, so a cue clears in the same tick that the action completes, is interrupted, or its referent becomes empty, stale or invalid. It never writes state, emits events or draws RNG, and Simulation never reads it.

**Laboratory.** `FoodNeedCueView` draws a marker over the resident, a ring on the referent object, a tether between them and the label "food need → referent · DIAGNOSTIC, not a request". It also adds Agent and World inspector sections and a sidebar toggle. It appears only in inspect mode, never in clean observation mode.

**Contract for later C01 request semantics.** A real food request must not be derived from this cue. It needs a Core signal episode carrying sender, receiver (the giant), referent, intent, emitted signal, start tick and expiry (TDD proposal: 20 s). It also needs perception of the giant, one outstanding directed episode per actor, a tick-stamped giant response matched by referent, proximity and timing, and an exactly-once committed outcome. Silence and invalidation are separate from refusal. Until those exist, the cue grants no help, credit, relationship change or learning evidence. `FoodNeedCue.IsRequest` is fixed `false`.

**Evidence.** [Verification record](../Evidence/C01a/verification.txt) covers the following:

* headless `c01a`: positive, negative, clearing and observer-on/off parity checks, with cue digest `254cee8db6bb6c9d` pinned and reproduced under .NET and Unity Mono;
* B01–B07, B11, B2 identity and B2.1 social checks;
* all four b2.1 replay goldens reproduce their exact committed hashes;
* Unity EditMode 25/25 and PlayMode 2/2;
* live Laboratory captures: [seeking](../Evidence/C01a/lab-cue-tick176-seeking.png) and [eating](../Evidence/C01a/lab-cue-tick200-eating.png).

**Limitations.**

* Diagnostic only. A hungry resident not yet on an Eat action shows no cue, because the observer never chooses a referent of its own.
* Cues track autonomous eating, so they are brief and sparse at 1× (about 18 s each, 10 per two seed-42 cycles).
* No player input, offering, transfer, consent or relationship effect exists.
* Android IL2CPP, standalone and PICO were not run for this slice.
* Batch PlayMode is sensitive to the external Unity AI MCP relay-signature warning. The accepted Laboratory test fails if it runs late in the session; see the verification record. This is a tooling follow-up, not a game defect.

**Owner review backlog (not scheduled).** Judge readability of label size and tether at the default view. Decide whether a clean-mode, non-diagnostic expression belongs to the real request in D02/D03.

**Next proposed slice (D02 / C01b).** One tick-stamped giant pointer or offer intent routed through the existing command path with stable resident and referent IDs. Cover valid and invalid targets and duplicate-command protection, with no transfer yet.

### SW-C01b · player pointing and referent identification · December 22, 2026

**What it is.** The first genuine player command. The giant points at an existing habitat object for an intended resident. It is a recorded signal only. Nothing models whether the resident saw it, understood it, agreed or acted. The command keeps five things apart:

* **intention:** the command kind `Point`, the only kind marked as a player command (`Simulation.IsPlayerCommand`). Developer kinds stay inspector injection;
* **recipient:** a stable resident ID in `Target`;
* **referent:** a stable object ID in `Referent`, plus the object `ReferentVersion` the player saw;
* **submission and processing:** submission is `Enqueue`, stamped for the next tick. A reused, past or already-applied sequence is refused there. Processing happens at the stamped tick, in (tick, sequence) order;
* **validity:** decided by Core at processing. The outcome is one of `Valid`, `UnknownRecipient`, `RecipientOffstage`, `UnknownReferent`, `ReferentUnavailable` (retired), `StaleReferent` (the version changed after the player saw it) or `Duplicate` (the same recipient and referent already pointed validly in that tick).

**Contract `c01b-point-1`.** This is additive: Core stays `b2.1`, and no accepted golden was regenerated.

* `LabCommandKind.Point` is appended to the enum, and `LabCommand` gains `Referent` and `ReferentVersion`.
* `GiantPoint.cs` holds the authoritative ledger. It keeps the last 64 records plus unbounded totals. Each record holds sequence, tick, recipient, referent, seen version, outcome and the authoritative recipient and referent cells; a carried referent uses its carrier's cell.
* Processing emits one event, `GiantPoint` or `GiantPointInvalid`, with actor 0 (the giant) and the sequence as cause.
* The ledger and the referent fields of pending Point commands enter canonical state only once a player has pointed. That keeps no-player state byte-identical to pre-C01b main.
* The headless lab checkpoint persists the ledger.
* A point never draws RNG and never touches residents, objects, claims, tasks, needs, relationships, memories, knowledge or food.

**Laboratory.**

* A *GIANT · POINT* section works in clean and inspect modes. With point mode on, clicking a resident chooses the recipient and clicking a habitat object submits the point. The current selection is the default recipient.
* Picking is screen-space nearest within 40 panel units, using the real UI Toolkit pointer event on the habitat area, with no colliders or physics.
* `GiantPointView` draws the acknowledgment: a giant fingertip over the referent, blue rings on the referent and on the recipient, and a label.
    * It shows *pending* until Core processes the point, then the authoritative record for 40 ticks. A double click still reads as a successful point.
    * Invalid points are red, with a plain reason such as "they are away".
    * Clean mode shows plain words only; inspect mode adds sequence, tick and outcome, plus World and Agent ledger sections that say "not perception".
* Visibility depends only on Core state and ticks. Frame time animates the pulse and nothing else.
* It is deliberately unlike the orange C01a diagnostic cue, which stays inspect-only and is unaffected by points.

**Evidence.** See the [verification record](../Evidence/C01b/verification.txt).

* Headless `c01b` 7/7. No-player hashes are identical to pre-change main for seeds 42 and 7. The pointed-vs-no-player world state, event stream and RNG are identical. The scenario ledger `6a0f526cf3766bae` and hash `afc41ee0…` are pinned and reproduced under Unity Mono.
* B01–B07, B11, B2 identity, B2.1 social and C01a all match baseline, and the four b2.1 replay goldens are exact. The only difference is lab checkpoints growing by +125 bytes.
* EditMode 32/32 and PlayMode 3/3.
* A live Laboratory export replayed in .NET.
* Captures: [pending](../Evidence/C01b/lab-point-tick169-pending.png), [recorded, inspect](../Evidence/C01b/lab-point-tick170-recorded-inspect.png), [clean](../Evidence/C01b/lab-point-tick170-clean.png) and [offstage recipient](../Evidence/C01b/lab-point-tick171-offstage-clean.png).

**Limitations.**

* No perception, attention, comprehension, response, signal episode, consent, credit or learning. Future request matching must read this ledger and add those as separate Core stages.
* Pointing at residents, beds and the project (non-object referents) is not supported. Only items 100–114 are referents.
* Duplicate detection covers the same tick only, within the retained 64-record ledger.
* A lower sequence stamped after an applied higher one is still dropped at processing. This is the existing B1 rule, now tested.
* The acknowledgment's rings overlap when the recipient stands beside the referent.
* Live MCP pointer simulation reaches the Game view only while it holds focus, and focus returns to the host after each call. Delivery was observed once but could not be reproduced on demand, so the captures use panel-dispatched pointer events. See [Unity operations](Unity-operations.md).
* Android IL2CPP, standalone and PICO were not run.

**Owner review backlog (not scheduled).**

* Judge whether a fingertip, rings and a short label read as "the giant pointed".
* Decide whether the recipient should also be chosen implicitly, by gaze or proximity, for the PICO port.
* Decide how long the acknowledgment should persist.

**Next proposed slice (D03).** Resident perception of a giant point: a deterministic, bounded check of whether the recipient could have seen it (onstage, awake, line or distance, attention), recorded as a separate stage with *unseen* distinct from *seen but not acted on*. No response, credit or learning yet.

### SW-C01c · resident perception of a giant point · December 23, 2026

**What it is.** A deterministic Core stage that decides whether the intended recipient *noticed* a valid giant point. It keeps six things apart: player intention (the Point command), command validity (C01b), and now perception. Comprehension, willingness and response stay unmodelled, and so do any consequences. Noticing grants no understanding, credit, relationship, need, memory, learning or resource change, and nothing in Simulation reads it.

**Model, contract `c01c-perceive-1`.** It follows the TDD's §9.1 guidance on range and blocker checks. The gesture is the giant's fingertip over the referent, at the cell Core recorded when it processed the point. Only `Valid` records enter perception, so invalid and `Duplicate` records are `NotApplicable`. The check runs once per tick, immediately after commands are applied, so it reads tick-boundary state before needs, decisions and movement. It covers the processing tick and the following ticks while the giant holds the gesture: `PointHoldTicks` = 8, or 2 s, provisional. The first passing check records `Noticed`. Otherwise the last check records `Unnoticed` with that check's reason. A decided record never changes again. The rules apply in this order:

| Factor | Authoritative state reused | Unnoticed reason |
|---|---|---|
| Presence | `Agent.Offstage` | `Away` |
| Sleep | Rest action at Perform, the same rule `Visible` uses | `Asleep` |
| Competing demand | `ThreatUntil`, `Agent.Emergency` (Core's hard priority) | `Absorbed` |
| Distance | grid distance ≤ 5, the TDD radius for visible acts | `TooFar` |
| Attention and current activity | engaged in a non-Idle, non-Observe action at Perform: ≤ 3, the TDD's detailed-observation radius ("labor may glance") | `Occupied` |
| Obstruction | existing `Visible` line of sight through `Blocked` cells | `Obstructed` |

A noticed record reads `Watchful` (unoccupied) or `Glanced` (engaged). The radii 5 and 3 are the ones `ExperienceOutcome` already uses for witnesses; no new perception distance was invented.

**Deferred factors.**

* **Orientation and facing.** Core has no facing state; presentation facing must not drive simulation.
* **Bystander perception.** Only the intended recipient is evaluated.
* **The giant's own body position.** Core has no giant pose; the fingertip is located at the referent.
* **Graded salience.** Repeated or larger gestures add nothing.
* **Habitat objects as occluders.** Only `Blocked` cells obstruct.
* **Perception of the referent changing after the point.** The gesture stays at its recorded cell.

**Records and determinism.**

* Perception lives on each `GiantPoint` record: outcome, reason, decided tick, viewer cell and distance. `ToString` is unchanged, so the C01b ledger digest is unchanged.
* `PointsNoticed` and `PointsUnnoticed` totals are kept, and Core validates noticed + unnoticed + pending = valid points every tick.
* A pending record pushed out of the 64-record ledger is first recorded `Unnoticed/LedgerOverflow`, so every valid point is counted exactly once.
* Perception events `PointNoticed` and `PointUnnoticed` carry the recipient as actor and the sequence as cause.
* Canonical state appends a separate `perceive:`/`pc:` section once a valid point exists. No-player state stays byte-identical, and the C01b view (canonical state less that section) still hashes to the accepted pin `afc41ee0…`.
* The headless lab checkpoint persists the totals; pending perception resumes from the records.
* No RNG is drawn.

**Laboratory.**

* `GiantPointView` adds "Tern noticed" or "Tern didn't notice — too far away" (plain reasons) in clean and inspect modes. While perception is undecided it says nothing.
* Inspect mode adds `PERCEPTION noticed tick 170 · watching, in view, 2 cells` and "noticing is not understanding, agreeing or acting".
* For 3 s after a Core `Noticed` record, the recipient's head turns toward the fingertip under a small pale mark. This attention cue is presentation only and follows Core ticks.
* The Agent inspector shows "Attention now", and the World inspector shows both contracts and the totals.

**Evidence.** See the [verification record](../Evidence/C01c/verification.txt).

* Headless `c01c` 10/10, covering perceived, every supported constraint, invalid and duplicate, ordering, stale participants and referents, bounded ledger, pinned replay, no side effects, checkpoint resume while pending and after decision, and C01b export compatibility.
* The C01b, B01–B07, B11, B2.1 social, C01a and B21 replay goldens are unchanged. B2 lab checkpoints are exactly 46 bytes larger.
* EditMode 41/41 and PlayMode 4/4.
* A live export replayed in .NET.
* Captures: [noticed, inspect](../Evidence/C01c/lab-perceive-tick170-noticed-inspect.png), [noticed, clean](../Evidence/C01c/lab-perceive-tick170-noticed-clean.png), [unnoticed, clean](../Evidence/C01c/lab-perceive-tick191-unnoticed-clean.png), [unnoticed, inspect](../Evidence/C01c/lab-perceive-tick191-unnoticed-inspect.png) and [occupied, submitted with Input System clicks](../Evidence/C01c/lab-perceive-tick199-occupied-clean-inputsystem.png).

**Limitations.**

* Perception only. There is no comprehension, signal episode, response window, consent, credit or learning.
* The hold of 8 ticks and the engaged/watchful split (Observe and Idle count as watchful; Quiet, Relax, Eat, Chat and work count as engaged) are provisional.
* Emergency reads Core's `Emergency` as evaluated in the previous tick.
* The attention mark is small at the default view, and the head turn is subtle.
* In inspect mode the label can clip at the narrower viewport's edge for referents near the habitat corner.
* No physical mouse verification. The Laboratory was driven with panel-dispatched UI events and, this time successfully, with `runtime_simulate_pointer` Input System clicks. Both are synthetic.
* Android IL2CPP, standalone and PICO were not run.

**Owner review backlog (not scheduled).**

* Judge whether a head turn plus a pale mark reads as "noticed" without implying understanding.
* Decide whether clean mode should state the reason for not noticing at all.
* Decide the hold length.
* Decide whether bystanders should notice.

**Next proposed slice (D04).** Comprehension of a *noticed* point: a deterministic, per-resident interpretation stage that reads only `Noticed` records and ranks plausible meanings from current context, recorded separately, with no willingness, response or learning yet.

### SW-C01d · contextual interpretation of a noticed point · December 24, 2026

**What it is.** The first Core stage in which a resident makes something of a gesture. It is interpretation, not translation: the reading comes from the resident's own circumstances and may be wrong, ambiguous or missing. Player intention, command validity (C01b), perception (C01c) and interpretation are now separate records. Willingness, response and consequences remain unmodelled, and nothing in Simulation reads an interpretation.

**No access to the player's meaning.** Core stores no player intention beyond "pointed at this object for this resident". The interpreter does not get even that: `Interpret` receives only the resident and the *cell* under the fingertip. Where two objects share a cell, the resident cannot tell which one was meant. Objects brought back from expeditions all land on the exit cell, so this happens in ordinary play.

**Model, contract `c01d-interpret-1`.** Core considers each object at the indicated cell that the resident knows:

| Meaning | Holds when | Explains the gesture? |
|---|---|---|
| `RelevantToActivity` | their current action uses the object, or their own open intention does | yes |
| `SuggestingUse` | they know a use of it *and* have their own reason: it serves one of their drives, or relieves their least satisfied need | yes |
| `ShowingObject` | they know a use of it, or remember an experience with it | no, it only means something to them |

| Outcome | Rule |
|---|---|
| `Formed` | exactly one leading reading. Readings that explain the gesture lead; `ShowingObject` leads only when there are none |
| `Ambiguous` | several leading readings. All are recorded and none is selected: no draw and no score breaks the tie |
| `Unclear` | no reading, because of `NothingThere`, `UnfamiliarObject` or `NoKnownSignificance` |

No confidence number is recorded, because nothing yet justifies one.

**Supported context, all existing authority.**

| Factor | State reused |
|---|---|
| Knowledge of the referent | `Agent.Perceived`. A found object starts known only to its finder |
| Known affordances | `Agent.KnownUses` against the authored action targets, as the object stands now (loose, staged or installed cap; card not yet arranged) |
| Current activity | `Agent.Action` and the resources it uses |
| Goals | `Experience.Intention`, while still open |
| Needs | the least satisfied need, within the use's authored `maxSatisfaction` |
| Motivations | profile `Drives` |
| Experience | retained `Memories` about that object. Someone who tried the clip and failed finds it significant; someone who never tried it does not |

**Timing and records.**

* Evaluated once, in the tick the point is noticed, directly after perception and before needs, decisions and movement. Points are read in sequence order. Later changes of context never revise a reading.
* The record lives on its `GiantPoint`, so it shares that point's sequence, tick and perception. It keeps the candidates with their evidence and the context that was read. At most 8 candidates are kept (the rest are counted), and records leave with the 64-record ledger.
* Totals `PointsFormed`, `PointsAmbiguous` and `PointsUnclear` must sum to `PointsNoticed`; Core validates this every tick. One event, `PointInterpreted`, is emitted per noticed point.
* Canonical state appends a separate `interpret:`/`ip:` section once a point has been noticed. No-player state stays byte-identical, and the C01b and C01c views still hash to their accepted pins.
* The headless lab checkpoint persists the records and totals. A checkpoint holding a noticed point *without* an interpretation (written before C01d) is refused, because its context is gone.
* No RNG is drawn.

**Representative outcomes.** Unscripted seed 42, tick 171, the same gesture at the loose cap in the same tick:

| Resident | Circumstance | Reading |
|---|---|---|
| Tern | drives *make, order*; knows how to deliver it | suggesting they deliver it to the project |
| Moss | knows a use of it, no reason of their own | showing them the cap |
| Wren | already admiring it | about their own admiring |

Others, from fixtures: a lonely, orderly Tern at a stool is `Ambiguous` between sitting quietly and relaxing with company; the matchbox is `Unclear` to everyone, because nobody knows a use for it; a spool Pip found is `UnfamiliarObject` to Tern.

**Laboratory.** Inspect mode only. The Agent and World inspectors show whether a point was interpreted, the candidates, the selected one, the evidence, the uncertainty and the context at that moment. The point label adds one `INTERPRETATION` line. Clean observation is unchanged from C01c: it says only whether the resident noticed. The head turn and pale mark are unchanged and no new animation exists.

**Provisional assumptions.**

* A reading that explains the gesture outranks `ShowingObject`.
* A drive and the least satisfied need count equally as reasons. "Least satisfied" is relative: it applies even when all needs are fairly well met.
* Not being able to do the suggested thing now (path, claims, stock, cooldown) does not rule out a reading. That belongs to willingness and response.
* Interpretation takes no time.

**Deferred or unsupported.**

* **Learned conventions.** Core has no `SignalAssociation` table, so the TDD's "posterior × current context fit" ranking has only its context half. Nothing here is a prior or an association.
* **Repetition.** Pointing twice is two independent readings, not stronger evidence.
* **Feelings about the giant** (safety, affection, reliability, familiarity), mood, and learned tastes are not read.
* **Novelty.** An unfamiliar object is `Unclear`. Curiosity about it is not modelled.
* **Residents, beds and the project site** cannot be pointed at, so they have no readings.
* **Orientation, bystanders and the giant's pose** stay deferred from C01c.

**Evidence.** See the [verification record](../Evidence/C01d/verification.txt).

* Headless `c01d` 14/14, covering plausible, contrasting, ambiguous and unclear readings, no access to player intention, timing, unnoticed and invalid points, ordering, bounds, a natural survey, pinned replay, no side effects, checkpoint resume and C01c export compatibility.
* Natural survey, seeds 42 and 7, one cycle each: 2,810 of 4,448 gestures visible to several residents were read differently by them.
* The C01b and C01c pins, B01–B07, B11, B2.1 social, C01a and B21 replay goldens are unchanged. B2 lab checkpoints are exactly 67 bytes larger.
* EditMode 54/54 and PlayMode 5/5. `B06_Soak` had timed out in two earlier runs while a desktop file indexer held 4–5 cores; it passed at normal speed, limit unchanged, once that was paused.
* A live export replayed in .NET.
* Captures: [Tern](../Evidence/C01d/lab-interpret-tick171-tern-inspect.png), [Moss](../Evidence/C01d/lab-interpret-tick171-moss-inspect.png) and [Wren](../Evidence/C01d/lab-interpret-tick171-wren-inspect.png) reading the same gesture, [the clean view](../Evidence/C01d/lab-interpret-tick171-clean.png), and [an ambiguous reading](../Evidence/C01d/lab-interpret-tick348-wren-ambiguous-inspect.png).

**Limitations.**

* Interpretation only. There is no willingness, response, consent, credit or learning.
* `ShowingObject` is the most common reading, because knowing any use of an object is enough.
* The pinned C01b scenario contains no ambiguous case. Ambiguity is covered by fixtures, the natural survey and the live capture.
* Checkpoints written before C01d that hold a noticed point cannot be loaded.
* No physical mouse verification. All Laboratory input was synthetic.
* Android IL2CPP, standalone and PICO were not run.

**Owner review backlog (not scheduled).**

* Judge whether "explaining readings outrank showing" feels right, or whether plain "look at this" should compete.
* Decide whether an unfamiliar object should invite curiosity rather than `Unclear`.
* Decide whether interpretation should take a moment, for legibility once a response exists.

**Next proposed slice (D05).** Independent willingness toward a *formed* interpretation: a deterministic Core stage that reads this record and decides whether the resident would be inclined, disinclined or undecided, from competing needs, commitments and feelings about the giant. Recorded with its reasons, with `Ambiguous` and `Unclear` kept distinct from unwilling, and still without any visible response, action or learning.

### SW-C01e · independent willingness · December 25, 2026

**What it is.** A resident who thinks the giant is suggesting something now has a disposition of their own toward it. It belongs to the resident: nobody is obliged to cooperate, and understanding a suggestion earns nothing. Player intention, command validity (C01b), perception (C01c), interpretation (C01d) and willingness are separate records. A communicated response, action and consequences remain unmodelled, and nothing in Simulation reads a willingness.

**When it applies.** Only a `Formed` interpretation that suggests a use (`SuggestingUse`) is something to be willing about. Every other interpretation is recorded `NotApplicable` with its basis, and nothing is weighed:

| Basis | Meaning |
|---|---|
| `Suggestion` | they think a use is suggested. The only basis with a disposition |
| `ShownSomething` | their attention was drawn to an object; nothing was asked |
| `OwnActivity` | it is about what they already do or plan. Calling that agreement would credit the giant with their own choice |
| `AmbiguousMeaning` | several meanings fit, so there is no single thing to be willing about |
| `UnclearMeaning` | they did not understand it |

**Model, contract `c01e-willing-1`.** Two questions are answered from existing authority, and every reason is recorded.

* **Appeal** is what speaks for and against the act itself, to this resident.
* **Moment** is what else has a claim on them now.

| | Free | Preoccupied | More urgent need |
|---|---|---|---|
| Appealing (reasons for only) | Inclined | Undecided | Disinclined |
| Mixed, or indifferent (no reasons) | Undecided | Disinclined | Disinclined |
| Unappealing (reasons against only) | Disinclined | Disinclined | Disinclined |

One rule comes first. An act that relieves their own urgent need is `Inclined` whatever speaks against it, unless their other vital need is urgent too (`Undecided`). Reasons are never counted, weighted or drawn, and no confidence number is recorded. The `Grounds` field names the rule that decided.

| Factor | State reused | Effect |
|---|---|---|
| Needs | the need the use relieves, below 500 | for |
| | that need above the use's authored `maxSatisfaction` | against |
| | another need below 500 and lower than the one relieved | competing |
| | nourishment or rest below 250 | urgent |
| Drives and values | profile `Drives`, `Values` | for |
| Preferences | profile `PreferenceTags` and weights | for, or against if negative |
| Temperament | the family and trait pairs `Utility` already scores, with lived offsets, around their midpoint | for; only sociability also counts against |
| Household | a valid communal task of that kind, for an altruistic resident | for |
| Risk | authored `Risk`, for a resident who is not adventurous | against |
| Prior experience | their latest retained memory of that use, good or bad | for or against |
| Commitments | an activity of their own (not Idle or Observe), or an open intention to do something else | competing |

No new psychological attribute was added. The levels 500 and 250 are the ones residents already use to want or decline each other's company (`SocialOpportunity.cs`).

**Willing is not able.** Path, claims, stock, project stage and cooldown are not consulted. Hungry Pip is inclined to eat from an empty store, and Tern to deliver a cap that Wren is using. Moss is disinclined to inspect a spool that is free and reachable. Feasibility stays with Core's action selection.

**Timing and records.**

* Weighed once, in the tick the interpretation forms, directly after it and before needs, decisions and movement. Points are weighed in sequence order. A decided record never changes.
* `Weigh` receives only the resident and their own interpretation. It never sees the point, so the player's referent and meaning cannot matter.
* The record lives on its `GiantPoint` beside the perception and interpretation. It leaves with the 64-record ledger.
* Totals (inclined, disinclined, undecided, not applicable) must sum to `PointsNoticed`; Core validates this every tick. One `PointWeighed` event is emitted per noticed point.
* Canonical state appends a separate `willing:`/`pw:` section once a point has been noticed. No-player state stays byte-identical, and the C01b, C01c and C01d views still hash to their accepted pins.
* The headless lab checkpoint persists the records and totals. A checkpoint holding an interpreted point *without* a willingness (written before C01e) is refused: what the resident felt then cannot be known from their state now.
* No RNG is drawn.

**Representative outcomes.** The same gesture at the spool with the same needs, all taken to suggest inspecting it (fixture):

| Resident | Disposition | Why |
|---|---|---|
| Pip | Inclined | an inventive drive and temperament |
| Tern | Undecided | values craft and likes thread, but it feels risky |
| Moss | Disinclined | only the risk speaks to them |
| Wren | Undecided | no reason either way |

Unscripted seed 42, one gesture at stool #113 in tick 3: Moss is inclined to relax there, Tern would like to sit quietly but is busy (undecided), and Wren is disinclined because sitting alone does not suit them. Moss does go and relax, but they do so with no player as well: the pointed and unpointed worlds stay identical. Tern is undecided about stool #114 at tick 167 while busy, and inclined at tick 169 once free. After coming home from an expedition with nothing, Pip goes from inclined to undecided about another.

**Laboratory.** Inspect mode only. The Agent and World inspectors show applicability, disposition, reasons for and against, competing claims and what is unresolved, under the originating interpretation. The point label adds one `WILLINGNESS` line. Clean observation is unchanged: it says only whether the resident noticed. There is no new animation.

**Provisional assumptions.**

* An urgent vital need elsewhere always means "not now". The other reasons stay on record. Core's social willingness already works this way.
* Being in the middle of any chosen activity counts as a claim, even a light one such as sitting quietly.
* One reason against is enough to make an appeal mixed, however many speak for it.
* `Inclined` and `Disinclined` describe this moment, not a lasting attitude to the giant.

**Reconsideration, not implemented.** A later stage could weigh the *same* interpretation again on an explicit trigger, such as finishing an activity or relieving an urgent need. `Weigh` is pure, so it can be called with the original interpretation and the circumstances then. The result should be a new record with its own tick and trigger, never an edit of the first. It must be bounded, and must not be driven by repeated pointing, or it becomes persuasion.

**Deferred or unsupported.**

* **Feelings about the giant.** Only calm presence moves familiarity and safety, and nothing yet moves affection or reliability. Reading them now would be the simple relationship threshold this slice avoids.
* **Mood, learned tastes and learned expectations.** Tastes and expectations summarize the same events as the memories that are read, so using both would count them twice.
* **Repetition and boredom** (`Recent`), secondary needs, drive salience, and competing opportunities a resident has not yet chosen.
* **Social pressure, or what others would think.**

**Evidence.** See the [verification record](../Evidence/C01e/verification.txt).

* Headless `c01e` 17 checks, covering contrast, changed circumstances, urgent needs, feasibility, non-applicability, no access to player intention, timing, invalid, duplicate and unnoticed points, ordering, bounds, no behaviour change, a natural survey, two pinned replays, no side effects, checkpoint resume and C01d export compatibility.
* Natural survey, seeds 42 and 7, one cycle each: of 2,762 suggestions, 111 inclined, 984 disinclined, 1,667 undecided.
* The C01b, C01c and C01d pins, B01–B07, B11, B2.1 social, C01a and B21 replay goldens are unchanged. B2 lab checkpoints are exactly 95 bytes larger.
* EditMode 70/70 and PlayMode 6/6. `B06_Soak` took 103.0 s against its unchanged 180 s limit.
* A live export replayed in .NET.
* Captures: [Moss inclined](../Evidence/C01e/lab-willing-tick3-moss-inspect.png), [Tern undecided](../Evidence/C01e/lab-willing-tick3-tern-inspect.png), [Wren disinclined](../Evidence/C01e/lab-willing-tick3-wren-inspect.png), [the clean view](../Evidence/C01e/lab-willing-tick3-clean.png), and [Tern inclined once free](../Evidence/C01e/lab-willing-tick169-tern-inspect.png).

**Limitations.**

* Willingness only. There is no response, action, consent, credit or learning, and the player cannot tell in clean mode.
* `Inclined` is uncommon in ordinary play (4% of natural suggestions), because residents are usually busy with something of their own.
* Urgent hunger or tiredness never coincided with a noticeable suggestion in the natural survey. Those rules are covered by fixtures only.
* The shared C01b scenario contains no suggestion at all, so a second pinned scenario covers dispositions.
* Checkpoints written before C01e that hold a noticed point cannot be loaded.
* No physical mouse verification. All Laboratory input was synthetic.
* Android IL2CPP, standalone and PICO were not run.

**Owner review backlog (not scheduled).**

* Decide whether a light activity should claim a resident as firmly as work does. This would make `Inclined` more common.
* Judge whether a single reason against should be enough to make a much-liked suggestion mixed.
* Decide which feelings about the giant should matter once play can change them.

**Next proposed slice (D06).** Communicated response: a deterministic Core stage that reads this record and decides whether the resident shows anything, and what (interest, declining, puzzlement or nothing), kept distinct from their private disposition. One small readable gesture in clean mode, and still no action, compliance, credit or learning.

### SW-C01f · communicated response and activity interruptibility · December 26, 2026

**What it is.** Two bounded changes to how a resident takes a giant's point.

1. **Interruptibility.** Sitting around, relaxing or casually looking at things no longer makes a resident busy (owner-approved correction to C01e).
2. **Communicated response.** After privately weighing a point, the resident decides what, if anything, to let the giant see.

Player intention, command validity, perception, interpretation, private willingness and communicated response are six separate records. A response is a sign and nothing more. Nothing in Simulation reads it: no action, interruption, rescheduling, compliance, credit, relationship, need, resource or knowledge changes.

**Interruptibility model.** The question is what interrupting this resident would cost now. The grade is read from the state behind the activity, never from a table of activity names. The first row that holds applies.

| Grade | Holds when | Effect on willingness |
|---|---|---|
| `Critical` | refuge from an active threat; or the activity answers hunger or tiredness below 250 (or still recovering from it) | not now |
| `Important` | carrying the household's food or component; or a valid communal task with authored urgency of 500 or more | not now |
| `Costly` | in a conversation, whoever started it; or the activity answers a need below 500; or it is purposeful work | a claim: undecided if it appeals |
| `Free` | everything else, including idling, observing, and leisure or self-care that no wanting need drives | no claim |

So the same nap is free at rest 60%, costly at 40% and critical at 20%. Restocking is important while the household is short of food and only costly once nobody needs it. A free resident may still be disinclined: interruptible is not willing.

**Willingness, now `c01f-willing-2`.** Same factors and table as C01e, with one change to what counts as a claim. `Free` activities no longer do. `Costly` ones do, as before. `Important` and `Critical` ones make an otherwise appealing suggestion `Disinclined`, with the new grounds `MoreImportantActivity`. Every applicable record keeps the grade and its reason.

**Response model, contract `c01f-respond-1`.** `Respond` receives the resident, their own interpretation, their own willingness and the gesture's cell. It never sees the point, the referent or the player's meaning.

| Situation, in order | What they show |
|---|---|
| It would relieve their own urgent need | interest |
| Something urgent: a critical activity, or a vital need below 250 | nothing |
| In a conversation | nothing |
| *Nothing was suggested:* busy | nothing |
| several meanings fit | uncertainty |
| not understood | uncertainty, or interest if the object is new and they are inventive |
| understood | interest if they remember it fondly, else acknowledgment if sociable, else nothing |
| *Suggestion:* an important activity | disengages |
| inclined | interest if sociable, else nothing (kept private) |
| undecided, mixed feelings | uncertainty |
| undecided otherwise | acknowledgment if sociable, else nothing |
| disinclined | declines if frank, else acknowledges if sociable, else disengages |

*Sociable* and *frank* are the existing sociable and assertive traits, with lived offsets, around their midpoint. Frank also requires assertiveness to be at least as strong as sociability. No obedience, friendliness or responsiveness statistic was added.

* **Not the private disposition.** Tern can like an idea and show nothing. Moss acknowledges a suggestion they are privately disinclined toward, without agreeing. Ambiguity is shown as uncertainty and never recorded as refusal.
* **Silence is a decision.** `StaySilent` is a full record with a reason. A point never noticed has no response at all.
* **Not a reward for repetition.** The same answer at the same place within 120 ticks (30 s) becomes silence (`AlreadyAnswered`). The 30 s follows the TDD's signal cooldown. A changed answer is still shown.
* **Timing.** Decided once, in the tick the point is weighed, in sequence order, before needs, decisions and movement. One `PointAnswered` event per noticed point.
* **Bounds.** Records live in the 64-record ledger. Six totals must sum to `PointsNoticed`; Core validates this every tick.
* **Replay.** No RNG is drawn. Canonical state gains a separate `respond:`/`pr:` section once a point has been noticed, so no-player state stays byte-identical.

**Representative contrasts.** One gesture at stool #113, seed 42, tick 3, unscripted:

| Resident | Privately | Shows | Why |
|---|---|---|---|
| Pip | was only shown something | acknowledges | sociable |
| Tern | inclined to sit quietly | nothing | too reserved to show it |
| Moss | inclined to relax | interest | it appeals, and they are sociable |
| Wren | disinclined | declines | frank |

At tick 246 the same stool gets Tern, delivering for the household, to disengage, while Moss acknowledges and Wren shows interest. At tick 272 the cap puzzles Moss, reminds Wren of something good, and gets nothing from Tern. Moss does relax after tick 3, as in C01e, but they do so with no player as well.

**Laboratory.** Small lilac marks above the resident's head, one second after they notice, for four seconds: a still ring (acknowledgment), beads growing toward the place (interest), two beads swaying past each other (uncertainty), an upright bar (declining), beads shrinking away from the place (disengaging). Deliberate silence shows nothing. All cues share one colour, so colour never reads as approval. These are provisional laboratory marks, not a gesture language that residents are born with or that the player should already know.

* **Clean mode** shows the marks, and the label adds only "and gave a sign". It gives no reasons, disposition or name for the sign.
* **Inspect mode** adds interpretation, willingness with reasons, interruptibility then and now, the response with its reason and the temperament read, and the cue's timing and state.
* The view depends only on Core records and ticks, and Core never reads it.

**Matched survey.** The C01e method: hypothetical gestures at every object for every resident, every 20 ticks of one activity cycle, seeds 42 and 7. "Before" applies the C01e claim rule to the same recorded motives, so the moments are identical.

| | Count |
|---|---|
| Gestures (5,347 to residents who were away) | 42,160 |
| Noticed | 14,050 |
| Read as one meaning / ambiguous / not understood | 12,403 / 785 / 862 |
| Read as a suggestion | 2,762 |

| Of 2,762 suggestions | Before (C01e) | After |
|---|---|---|
| Inclined | 111 (4.0%) | 382 (13.8%) |
| Undecided | 1,667 (60.4%) | 1,651 (59.8%) |
| Disinclined | 984 (35.6%) | 729 (26.4%) |

*Caused by interruptibility.* 575 of 2,762 changed grounds. All 549 loosened ones were at leisure: 271 undecided became inclined, and 278 disinclined became undecided. The other 26 were delivering or assembling for the household, and are now disinclined because of it (23 of them were undecided).

| Activity | Inclined before → after | Undecided | Disinclined |
|---|---|---|---|
| inspect | 0 → 98 | 240 → 221 | 120 → 41 |
| play | 0 → 55 | 214 → 226 | 235 → 168 |
| explore | 0 → 47 | 139 → 121 | 73 → 44 |
| admire | 0 → 28 | 28 → 0 | 0 → 0 |
| quiet-sit | 0 → 16 | 165 → 149 | 18 → 18 |
| relax | 0 → 11 | 15 → 103 | 239 → 140 |
| sharedmeal, eat, refuge | 0 → 16 | 69 → 57 | 10 → 6 |
| deliver, assemble | 0 → 0 | 23 → 0 | 3 → 26 |
| idle, observe, nothing | 111 → 111 | 605 → 605 | 182 → 182 |
| practice, tend, experiment, expedition, conversation, sleep, nap | 0 → 0 | unchanged | unchanged |

*Caused by communication.* C01e had no outward response. Of the 14,050 noticed gestures:

| Shown | Now | With C01e's willingness |
|---|---|---|
| Acknowledgment | 5,395 | 5,782 |
| Interest | 1,916 | 1,694 |
| Uncertainty | 1,857 | 1,596 |
| Declining | 212 | 273 |
| Disengaging | 95 | 132 |
| Deliberate silence | 4,575 | 4,573 |

Privately disinclined residents (729) acknowledged 380 times, declined 212, disengaged 95 and stayed silent 42. Privately inclined ones (382) showed interest 326 times and stayed silent 56.

Eight further seeds (1–6, 8, 9; 8,455 suggestions) move the same way: inclined 854 to 1,854, undecided 4,900 to 4,949, disinclined 2,701 to 1,652.

**Finding for the owner: plans now claim more than activities.** Of the 1,968 suggestions that still meet a competing claim, 1,632 are held back only by an open intention, the resident's own next plan. Idle residents barely changed for this reason. If plans did not claim, 1,481 of 2,762 would be inclined, 1,085 undecided and 196 disinclined. That is a counterfactual in the survey, not implemented: the approval covered activities, and whether a loose plan should weigh like work is a separate decision.

These are observations of one build's rules, not targets. Nothing was tuned toward them.

**Provisional assumptions.**

* An important activity turns an appealing suggestion into "not now" rather than indecision.
* Someone being talked to is now as claimed as the one talking. C01e saw no claim on them.
* The household threshold of 500 is the midpoint of the authored task scale. It includes the shared dish (750–800) and excludes tidying beds (350).
* An urgent need silences a resident unless the gesture would relieve it.
* The trait cut-offs make temperament decisive. Tern, neither sociable nor frank, was silent for 3,703 of 4,178 noticed gestures.

**Evidence.** See the [verification record](../Evidence/C01f/verification.txt) and the [survey data](../Evidence/C01f/c01f-survey.json).

* Headless `c01f` 16 checks. C01a–C01e, B01–B07, B11, B2, B2.1 and four replay goldens pass.
* EditMode 84/84 and PlayMode 7/7. `B06_Soak` took 105.2 s against its unchanged 180 s limit.
* A live Laboratory export replays in .NET with the same hash.
* Clean: [tick 11](../Evidence/C01f/lab-response-tick11-clean.png), [tick 252](../Evidence/C01f/lab-response-tick252-clean.png), [tick 278](../Evidence/C01f/lab-response-tick278-clean.png). Inspect: [Wren declines](../Evidence/C01f/lab-response-tick11-wren-inspect.png), [Moss uncertain](../Evidence/C01f/lab-response-tick278-moss-inspect.png), [Tern inclined but silent](../Evidence/C01f/lab-response-tick278-tern-inspector.png), [all records](../Evidence/C01f/lab-inspector-tick278.txt).

**Limitations.**

* Nobody has yet judged whether a person can read the cues. Interest and disengaging both use a trail of beads and differ in direction and growth. Cues of neighbouring residents can overlap, and inspect-mode labels cover some of them.
* In clean mode a deliberate silence looks the same as a cue not given yet. That is intended, but it may read as a fault.
* The survey asks what would happen at sampled moments. It submits no points, so repetition never arises in it. Moments 20 ticks apart are correlated, and every object is sampled equally, which no player would do.
* Mood and feelings about the giant are still not read.
* Checkpoints written before C01f that hold a noticed point are refused. What the resident would have shown then cannot be known. Old command replays still work, and their C01e view reproduces the accepted hashes. Full hashes and event digests of runs with noticed points have changed.
* No physical mouse verification; all Laboratory input was synthetic. Android IL2CPP, standalone and PICO were not run.

**Owner review backlog (not scheduled).**

* Decide whether an open intention should claim a resident as firmly as an activity with stakes.
* Judge the five cues by eye, especially interest against disengaging, and whether silence needs any clean-mode hint.
* Decide whether very reserved residents should show a little more.

**Historical D06 proposal for D07.** Integrated communication review: the owner uses the chain from point to sign in clean mode with a real mouse and without reasons on screen, says what each resident seemed to mean, and compares that with the inspector. Settle the backlog above before any behaviour is allowed to follow from a response. See the D07 result below.

### SW-C01g · December 27 · Integrated communication qualification

The [spoiler-free owner sheet](D07-playtest.md) covers the natural household and reproducible pointing study. [Engineering record and answer key](D07-qualification.md) and [qualification evidence](../Evidence/C01g/verification.txt) are separate. The first integrated qualification preserves a read-only response boundary and tests replay, omission, silence and autonomy. An ordinary future plan no longer automatically preoccupies a resident. Need-backed and sponsored plans still compete. This interpretation is provisional. The next seven increments are suggestions only. Gate C and human acceptance remain open.

## Later checkpoints

**C2 continuity, C04–C08.** Expand object identity and 5–8 recipes, then test save recovery, offline accounting, demographics and succession, coarse calibration and return history with approved portability materials.

**C3 concept review, C09–C10.** Integrate clean desktop play, autonomous observation and human readability review on fresh seeds. The owner decides readiness for D. No B2.3 or automatic transition.
