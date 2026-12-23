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

## Later checkpoints

**C2 continuity, C04–C08.** Expand object identity and 5–8 recipes, then test save recovery, offline accounting, demographics and succession, coarse calibration and return history with approved portability materials.

**C3 concept review, C09–C10.** Integrate clean desktop play, autonomous observation and human readability review on fresh seeds. The owner decides readiness for D. No B2.3 or automatic transition.
