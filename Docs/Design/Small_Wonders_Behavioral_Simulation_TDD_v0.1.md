# SMALL WONDERS
## Behavioral Simulation — Technical Design Document v0.1

**Date:** December 11, 2026  
**Companion specification:** `Small_Wonders_GDD_v0.2.md` (December 7, 2026)  
**Technical baseline:** `FEASIBILITY-STATUS.md` (December 11, 2026)  
**Status:** Gate B accepted December 20, 2026. Subsequent gates remain proposed.
### Gate B production contract

Use one engine-independent Core in both players. The accepted B2 experience systems and corrected B2.1 OpenIdle supersede earlier defaults wherever they differ. See [verification and provenance](../Gate-B.md). The B2.2 diagnostic phase is complete.

* Candidate eligibility confers no consent. Recheck current availability, sight, cooldowns, claims, emergency state and willingness at approach. Only generic Idle may yield after minimum commitment. Named actions, including Quiet, Relax, Observe, Play and work, retain their commitment. A decline leaves the current action intact.
* On explicit refusal set the initiator's retry deadline for that recipient to the current tick plus 240 at 4 Hz. Preserve other partners' deadlines and the reverse direction. Do not infer refusal from lack of eligibility, a failed approach, silence or interruption.
* Grant social relief and relationship experience only on actual shared completion. Refusal and interruption earn no completion benefits. Only participants and legitimate observers may learn. Never use presentation callbacks as simulation evidence.
* Initiative may be strongly asymmetric. No quotas or guarantee of need satisfaction. The approved one-minute suppression is fixed for this baseline. Eight ticks of initial Idle commitment, interest thresholds, utility cutoffs, score weights and relief amounts are versioned implementation parameters, subject to later review. No tuning is authorized.
* Player construction defaults to OpenIdle. Research variants remain archived, with no player selector. Headless measurement, policy comparisons and checkpoint tools stay outside Unity. Preserve deterministic state and event parity when observing.

**Immediate objective:** Establish a convincing artificial-life game on the desktop before requiring a webcam or doing further PICO integration.

---

## 1. Purpose, authority and gates

Small Wonders is a simulation of autonomous miniature people whose lives intersect with an enormous human. The player is neither owner nor manager. Inhabitants need the world, one another and meaningful activity; they do not need a daily visit from the giant to survive. The simulation must create observable, individual behavior, a self-sustaining community, meaningful reciprocal communication and history across generations.

This TDD translates the approved GDD into executable defaults. The GDD controls design intent; this document controls the initial technical implementation where consistent with it. Numbers, fixture identities, formulas, content definitions and engineering choices below are proposed and tunable. Do not silently expand or remove locked features. This document does not revise the competition deadline or claim physical-device validation.

### Non-negotiable invariants

- No player job assignments, compulsory orders, victory condition, attendance obligation or runtime LLM.
- Communication begins with mutual unfamiliarity. Comprehension and willingness are different. Individuals can refuse a request or invitation.
- The colony must function without gifts and cannot become extinct through ordinary play or elapsed time. Player interference cannot permanently injure or kill anyone. A drop may cause a bounded temporary stun and an emotional reaction.
- Natural death and generational succession are real. The original inhabitants need not survive a year-long absence. Sadness is brief; no depression, prolonged debilitating grief, famine or premature death.
- Household objects retain identity. Authored recipes and learned affordances, not generic research points or unrestricted physics engineering.
- No manual household inventory questionnaire. Generic scavenging is sufficient; optional photo recognition is a later experiment. No other creatures, room mesh, multiple habitats or shared-space background operation in this prototype.

### Delivery gates (not calendar promises)

| Gate | What we prove | Required environment | Owner decision |
|---|---|---|---|
| A — Platform | Working ARM64 Cup Toss build and emulator path | Existing setup | Conditional pass; real hands/performance still untested |
| B — Behavioral | Autonomous inhabitants, distinctive tendencies, meaningful learning and communal coordination | Headless tests + desktop laboratory | Review behavior and decide whether to expand |
| C — Experience | Readable communication, optional help, safe handling, tangible projects, persistence and generational continuity | Playable mouse-driven desktop greybox | Decide if the concept merits spatial work |
| D — Spatial | Same world with hand input, placement and physical affordances | PICO emulator + webcam when owner chooses | Human interaction review; hardware caveats remain |
| E — Submission | Complete locked prototype, stability, presentation and rule verification | Appropriate build and demonstration | Separate submission approval |

Gate B can be evaluated before all Gate C systems are finished. Do not call the desktop experience complete until C passes. The authoring agent should stop after each checkpoint with evidence rather than completing all future gates unreviewed. Do not spend on assets, hardware or APIs at B/C. Webcam setup is not required before D.

## 2. Project setup and dependency boundary

The existing CupToss project at `C:\GameDev\SpaceProjectPICO\SpaceProgram\CupToss` is a known-working reference. Preserve it, its evidence and existing tool settings. Create a separate Unity project `SmallWonders` under the same SpaceProgram root. Inventory actual paths before writing. Use the project-scoped `Enter-SpaceProgram.ps1` setup as appropriate. Do not edit global MCP, Windows settings, Gradle installation or shared SDKs. Do not start the emulator, install a webcam driver or build a new APK for Gate B.

Reported baseline: Unity 6000.6.12f1, C#, PICO XR 6.3.2 / SpatialAdapter 6.3.0, Emulator 6.3.0, XR Interaction Toolkit 3.6.1, XR Hands 1.7.3, Input System 1.20.1, URP 17.6.0. Cup Toss used local compatibility repairs and pinned vendor commits. Reuse verified versions when integrating XR; do not automatically upgrade them. A desktop-only project may postpone importing PICO packages until D, but must use the same Unity version and core source. Preserve the known PICO setup documentation and exact patch provenance; do not indiscriminately copy Cup Toss assets or diagnostics. The original report records intermittent transport warnings and missing webcam/real-device checks.

### Suggested source layout

```text
SmallWonders/
  Assets/SmallWonders/
    Core/                # SmallWonders.Core.asmdef, noEngineReferences=true
      Model/             # state, IDs, commands, events
      Systems/           # clocks, decisions, actions, economy, learning
      Persistence/       # plain DTOs, validation, migration contract
    Content/             # authored versioned definitions + loader
    Desktop/             # Unity adapters, lab, greybox, inspector
    XR/                  # reserved until D; separate assembly
    Tests/EditMode/      # deterministic rule and integration tests
    Tests/PlayMode/      # presentation adapter and lifecycle tests
  Docs/                  # GDD, TDD, decisions, test reports, known limits
```

Core is plain C# compatible with the pinned Unity editor and eventual IL2CPP target. No `UnityEngine`, MonoBehaviour, GameObject, ScriptableObject, physics, frame time, Unity random, editor types or direct file IO in simulation logic. Use plain structs/classes, explicit bounded collections and integer IDs. Unity serialization of authored assets is optional; convert to validated immutable definitions before creating world state. Keep persistence codec and filesystem adapter separate; no dynamic runtime code generation or dependence on editor reflection. Use Unity Test Framework EditMode batch tests initially; optionally add a standalone .NET runner linking the same source if profiling demands it, not a second implementation or mandatory new toolchain. One Unity project, two presentation adapters, one core.

```
Definitions + seed + commands --> Simulation.Step --> state + events
                                      |                   |
                                 save/catch-up     read-only snapshot
                                                         /   \
                                                  desktop     XR (later)
```

Desktop and XR issue the same semantic commands; visuals never decide whether a recipe succeeds or how trust changes. Renderer interpolates authoritative positions; physical proxy events are converted to validated intents. The desktop is a surrogate giant, not a separate colony management game.

## 3. Time, numeric representation and reproducibility

### 3.1 Clocks

- Active simulation tick = 250 ms (4 ticks/sec). Run fixed steps using an accumulator, max 8 ticks per rendered frame at normal speed; never silently discard authoritative simulation time. Headless runs advance explicit tick counts without sleeping. Render interpolation is nonauthoritative.
- Decision scheduling: each idle agent gets a decision every 4 ticks, phase staggered by ID. An invalid action or important event sets a replan flag for the next tick. An active action is not replaced every decision interval. Need updates at 4 ticks. Continuous position changes use fixed tick interpolation. Use integer tick counts for all timers.
- Active activity cycle = 24 real minutes at normal running speed, used for routine scheduling and source replenishment. This is NOT a biological day. A child matures at a provisional 45 elapsed real days; adult natural lifespan is initially 180–240 elapsed days (total age including childhood). These values preserve the GDD's intent of meeting later generations after a year. Biology and offline economic time are explicitly separated. Lab controls independently accelerate activity and life clocks; never advance real-time save timestamps during a debug-only jump. Production elapsed time uses UTC, not local time or renderer time.
- Persist `lastAccountedUtc` and a life/calendar offset. The host supplies monotonic elapsed duration while running and UTC at save/load boundaries. Account active elapsed and absent elapsed exactly once; rollback to an earlier wall clock gives zero additional duration, never negative aging. Pause freezes active activity; elapsed wall time is accounted as absence on resumption or at save, not silently duplicated. Explicit developer-only time jumps operate on disposable scenarios, not production saves.

### 3.2 Determinism and numbers

Use integer satisfaction/trait/utility units 0–1000 (UI can show 0–100), signed modifiers -1000..1000, integer cell positions and elapsed ticks. Use explicit checked long intermediates and documented round-to-nearest (ties away from zero); clamp after applying updates. For subunit rates use residual accumulators. Avoid `GetHashCode()`, unordered iteration, wall clock queries and engine RNG inside core. Use stable sort by ID and deterministic tie breaks. Suggested PRNG PCG32 with explicitly specified unsigned overflow and saved state/stream; test against published algorithm vectors or documented golden fixtures before relying on it. Separate random streams for choice, expeditions, discovery, demographics and offline summaries; adding cosmetic variants cannot change outcomes. A seed + definitions version + ordered command trace should reproduce an identical canonical state hash within the same core version. For weights requiring exponentials, precompute and version a small integer lookup table; no runtime floating-point scoring required. Cross-version replay may be rejected explicitly. Do not promise cross-platform bit equality until tested.

### 3.3 Tick order (single writer)

1. Increment active tick and apply accepted input commands in stable sequence order; deduplicate command IDs. Handle lifecycle cancellation and forced-safe releases before ordinary actions.
2. Resolve due expeditions, replenishment and scheduled life events at their respective clock boundaries. Reconcile protected essentials and demographic invariants.
3. Update needs, affect expiry, perception and belief timestamps. Derive tasks from actual world state plus eligible observation/discovery triggers.
4. In stable agent ID order: check invalidated action/reservations; apply deterministic emergency interrupts; advance active action stages; stage outcomes. Commit outcomes in stable order with revalidation; publish events and release claims. An interrupted transaction cannot consume resources twice.
5. Idle/replanning agents generate and score candidates against the resulting state; acquire claims atomically in stable ID order (loser retries next decision, not unbounded within tick). Rotate the first eligible agent per decision cycle to reduce permanent ID advantage; rotation is deterministic and saved.
6. Resolve perception-filtered event appraisal, learning and compatible secondary expression. Clear expired interactions and conversation episodes; maintain bounded logs.
7. Check invariants, publish immutable snapshot and event batch. Save only at a consistent tick boundary.

New work begins on the next tick. Event effects that create new decisions are processed at the next tick, not recursively. Explicit deterministic order matters more than trying to mimic physically simultaneous outcomes. Fail loudly in lab on invariant breach; production recovery is limited to documented safeguards, never a blanket catch that silently resets people.

## 4. Authoritative model and content contract

Use monotonically allocated `EntityId` (64-bit, never reused); stable definition IDs are versioned strings or assigned integer catalog keys. Relationship IDs reference a live inhabitant, historical record or fixed Giant entity. Reserve ID 0 as none. Every state item has exactly one authoritative owner.

| Record | Required fields (minimum; split if useful) |
|---|---|
| WorldState | schema, definition version, seed, RNG streams, tick, life clock, last accounted UTC, next ID, agents, objects, slots, tasks, projects, expedition records, household weights, communal knowledge, lineage, chronicle, safety counters |
| AgentState | ID, name/appearance seed, parents, birth/death schedule, life stage, cell/edge progress, mode, needs/residuals, base temperament/learned offsets, values, drives, skills, preferences, knowledge, memories, associations, giant bond, social bonds, emotion, intention, action, recent action history |
| ObjectState | ID, archetype, quantity, condition, logical location, one ownership state, optional discovered uses, generation/version |
| ProjectState | ID, recipe, anchor slot, stage, reserved/installed component IDs, work progress, sponsor, known contributors, status |
| TaskState | ID, kind, target, dedup key, urgency, benefit, eligible requirements, claim, expiry/progress, validity |
| ActionInstance | ID, actor, definition, target/referent, stage, start/remaining ticks, path, claims, locked effects, interrupt policy, checkpoint |
| MemoryRecord | event ID, category, participants, object/context, age/tick, appraisal, salience, compact emotional tags |
| SignalAssociation | sender role, signal, context, candidate intent/outcome, positive/negative evidence, confidence, last observation |
| Expedition | actor, departure/return, stored outcome, outcome seed, claim, status |
| LifeHistory | IDs, birth/death dates, parent links, few notable contributions; aggregates for older generations |
| WorldEvent | unique sequence, tick/life time, kind, participants, source, referent, context, outcome, witnesses, cause ID |

`ObjectState` ownership enum: AtSlot, CarriedByAgent, HeldByGiant, ReservedAtSlot (or claim overlay), InstalledInProject, StoredAtSlot, Consumed/Retired. Do not give an object two simultaneous owners; reservations do not imply physical ownership. Track food quantities and source production/consumption explicitly. A consumed food or installed component cannot also be offered or used elsewhere. Remove or aggregate old retired records with ledger accounting; don't keep every crumb forever.

Definitions: AgentProfile, ObjectArchetype, Affordance, Action, TaskKind, Recipe, Signal, SourceTable, Emotion/Reaction and ClockPolicy. Validate unique IDs, ranges, all references, known tags, nonzero durations, legal effect kinds, bounded output and recipe input quantities at startup. Data cannot execute arbitrary code; use a small enum of effect handlers, conditions and tags, not a general-purpose scripting language. A definition describes advertised effects for planning separately from effects on successful execution. Avoid authoring a new generic DSL in this jam.

Commands include OfferObject, MoveLooseObject, Approach, Withdraw, ObserveStart/End, Point, Wave, InvitePalm, Touch, Grab, CarryMove, Release, TrackingLost, Pause, and developer-only InjectEvent/AdvanceTime. Every command has monotonic sequence, source and target. Reject invalid IDs, out-of-range positions, incompatible state and duplicated transactions. No command for AssignJob, ForceAccept, SetTrust or SpawnReward in normal play; inspector injection is clearly separate and never accessible in release UI.

## 5. Habitat and initial fixtures

Use a small bounded graph/grid (proposed 16×12 logical cells, orthogonal paths, fixed slots). No freeform navigation mesh or real room understanding at B. Each slot has stable ID, cell, tags, occupancy/capacity, interaction entry cell and protected-essential flag. Deterministic BFS with fixed neighbor order, no diagonal corner cases. Agents may share transit cells initially, with simple visual offsets; only interaction slots and claimed items are exclusive. This avoids multi-agent pathfinding complexity. Failed/unreachable paths invalidate and release claims; agents never walk through blocked geometry or repeatedly target unreachable objects. Essential recovery uses a protected reachable refuge node. Rendered table dimensions provisional (e.g. 0.8×0.6 m and 4–6 cm tall figures), not art lock.

Start with four adults, starter shelter, four usable rest spaces (plus protected reserve), common area, food/water source and store, work area, expedition exit, optional object tray, and free construction slots. Starter object uses for basic needs are known. Optional uses are individually discoverable. Everyone has access to a protected renewable essentials route. Scavenging for rare materials is optional. Generic household inventory weights seeded per world, every supported archetype remains obtainable. Proposed initial food reserve 16 servings; source restores 8 servings per 24-min activity cycle, cap 24; see balance calculations below. Use a small tutorial-free scene with sufficiently interesting objects already present. Do not script a designated inhabitant to approach first.

### 5.1 Four provisional profiles

All values below are 0–100 for readability; store ×10. Axis order: adventurous, sociable, inventive, playful, altruistic, assertive (low is opposite pole). Skill order: craft, forage, ingenuity, social, athletics, care.

| Fixture | Traits | Skills | Personal drives | Values | Starting preferences |
|---|---|---|---|---|---|
| Pip (curious) | 82,55,85,62,45,72 | 35,65,70,40,65,35 | Explore, invent | Courage 80, independence 65 | Shiny +40, experiment +30 |
| Tern (maker) | 28,38,65,25,62,45 | 78,45,65,35,45,45 | Make, maintain order | Security 80, craftsmanship 75 | Thread +35, tidy space +25 |
| Moss (caretaker) | 42,82,40,45,86,58 | 48,50,35,76,40,78 | Protect, socialize | Generosity 85, community 75 | Shared meal +35, helping +30 |
| Wren (collector) | 62,62,48,86,38,68 | 40,55,45,60,58,35 | Collect, play | Beauty 80, independence 85 | Beads +45, solo play +20 |

Names, traits, preferences, pronouns, relationships and eventual designs are fixtures, not final cast decisions. All agents can eat, rest, forage, learn, work, socialize and experiment. No exclusive job class. Base needs initially 65–90, randomized in narrow seeded bands; giant familiarity 0.10, safety 0.40, affection 0.50, reliability 0.50 before individual prior adjustment. Use similar starting ages with staggered death schedules; do not seed all four at the same birth date. For demographic tests create explicit worst-case synchronized cohorts as well.

## 6. Needs, motivation and decision mathematics

All formulas in this section are in normalized decimal notation (0–1, except explicitly signed terms); implement in integer units as in §3. Keep parameters in versioned data so behavior can be tuned without recompiling logic. Need is satisfaction, not deficit.

### 6.1 Universal needs and balance

Every active second subtract rate × elapsed from satisfaction, with context modifiers. Initial proposed rates (satisfaction points on 0–100 scale per active minute):

| Need | Decay/min | Common action | Relief (points) | Critical? |
|---|---:|---|---:|---|
| Nourishment | 2.0 | Eat serving (12s) | +48 | Yes |
| Rest | 1.5 | Nap (35s), sleep (75s) | +35 / +75 | Yes |
| Security | 0.3 baseline | Retreat/refuge (10s) | +35 | Yes, under perceived threat |
| Companionship | 1.0 | Chat (12s), shared meal | +22 / +14 | No |
| Purpose | 0.9 | Work checkpoint, helpful task | +18–35 | No |
| Stimulation | 1.2 | Inspect/play (12–20s) | +24–35 | No |

Resting reduces other decay moderately; sleeping suppresses ordinary social activity. Security is strongly event/context driven: protected shelter raises it toward at least 0.65; intrusive approach temporarily reduces it. Do not stack repeated frame-based penalties. Purpose/stimulation are never survival conditions. Need floors, caps and residuals prevent negative values. Action relief at completion only unless explicit checkpoint effects; preview expected relief capped by missing satisfaction. No passive gain during uncompleted sleep unless checkpointed.

Baseline budget: four adults × 2 points/min × 24 min / 48 points per serving ≈ 4 servings per activity cycle, versus 8 renewable servings. At capacity 8, demand ≈ 8; scale baseline production by population (proposed `max(8, 2 * liveCount + 2)` servings/cycle; reserve cap `3 * production`), accounting for action time, interruptions and losses. These are provisional abundant-source economics, not a proof of stability. For active play replenish proportionally on fixed intervals (e.g. one serving per source interval), not only at a day boundary. Births depend on adequate protected capacity; do not let capacity or food availability depend on giant gifts. Plot measured consumption and idle time during soak tests and tune. No actual hunger damage/death.

Personal drive salience rises with time since relevant satisfactory activity, starting at 0.3, +0.05 per activity minute to 1, reset down by completed tagged actions. 1–2 drives per individual. Values are signed action fit tags weighted by personal commitments, not additional need meters. Aptitudes predict duration/success; skills increase modestly on actual practice (see §9). Preferences are signed desirability modifiers for tagged actions/objects.

### 6.2 Candidate generation and filtering

At a decision point gather: known object affordances, self-care, perceived social opportunities, eligible communal tasks, open intentions, limited exploration of a discoverable use, and giant interactions currently perceived. Candidate key `(actor, actionDef, target, referent, project)` deduplicates. Hard filter: target exists, known use or permitted experiment, usable location/path, compatible age/state, requirements/materials available, no exclusive claim by other, willing social recipient when required. Candidate generation is capped (e.g. 48 per agent), retain emergencies first, then nearest relevant targets and best task urgency per type; never drop protected recovery. Keep debug rejection reasons. Inhabitants may use shared established resources and posted tasks without a global omniscient list of unknown objects; novel gifts and offstage finds must become perceived or communicated before ordinary use. Emergency access to protected essentials is intentionally always known.

Each candidate declares expected need effects, action tags, estimated success, effort, duration and risk. The estimator may use coarse information the actor knows; it must not read hidden experiment outcomes or a secret future event. Resolve actual success only at completion, with a stored outcome if interrupted/reloaded after commitment.

### 6.3 Utility score (initial proposal)

For need i: deficit `d_i = 1 - satisfaction_i`; urgency `u_i = d_i*d_i`. Effective expected relief `r_i = min(d_i, max(0, advertisedRelief_i))`. `N = clamp(sum(2 * u_i * r_i), 0, 1)`. Use signed negative effects separately in effort/risk; do not reward an action for relieving a need already satisfied. Let `D` be max matching personal drive salience (0 if none), `V` weighted mean signed value fit, `P` mean relevant signed preference, `K` normalized skill fit (0 if irrelevant, otherwise skill scaled by challenge), `C` communal benefit × urgency × (0.25 + 0.75*altruism), `S` signed social fit, `R` perceived risk, `E` effort/travel cost, `H` commitment bonus for current intention, `Q` recent repetition penalty. Signed V/P/S in [-1,1]; other terms [0,1].

```
U =  0.46*N + 0.18*D + 0.14*V + 0.13*P + 0.08*K
   + 0.25*C + 0.10*S + 0.10*H - 0.22*R - 0.14*E - 0.18*Q
```

Do not clamp signed utility before ranking. Initial boredom/curiosity and temperament effects enter D, P, R and C, not multiple hidden copies of the same personality multiplier. For example, adventurous reduces perceived novelty risk (bounded, cannot override hard safety); inventive raises experiment drive fit; sociable increases social fit for willing familiar companions; playful increases leisure fit; altruism scales C; assertiveness reduces social approach cost. Learned fear modifies perceived risk and personal distance. Values independently affect V: a cautious, altruistic person valuing courage can still help. Debug inspector must expose each term with its source. Scale travel effort as `min(1, travelTicks/80 + expectedWorkTicks/240)`, and reduce duration estimates by skill within bounded limits. `H` applies to a chosen longer intention, not every current action. `Q = min(1, countMatchingActionFamilyInLast6 / 3)`; recent necessity actions are exempt when emergency, and cooldowns are distinct from penalty.

Example (illustrative): hunger .35 satisfaction, eat +.48 gives N≈.406; another action with hunger relief zero and stimulation .55 satisfaction gives much smaller N, but a strong invention drive can win when hunger isn't critical. A true emergency does not rely on these weights.

### 6.4 Emergency, stochastic selection and commitment

Hard priority: forced physical recovery > immediate perceived threat/refuge > nourishment below .18 > rest below .15 > ordinary utility. If both hunger/rest are critical, choose larger normalized deficit-to-threshold or eat first when tied. Emergency persists until satisfaction ≥ .42 for that need (hysteresis). Use shortest known valid recovery action; no stochastic selection for emergencies. If no ordinary resource is reachable, protected fallback restores access and records `EssentialFallback`, not damage. No giant needed. Critical needs can preempt ordinary commitments; held/stunned recovery remains bounded. Test starvation despite repetitive interruptions.

Otherwise sort candidates by utility; take top 5 within 0.25 utility of best, exclude negative utility unless no positive alternative (then choose eligible quiet idle/watch/rest). Weight `w_i = exp((U_i-U_best)/T)` using lookup table, initial `T=.09`, configurable 0.03–0.20; normalize with integer weights and select seeded categorical draw. This yields recognizable preferences without fixed roles. Never sample an invalid/unsafe action. Idle has small nonzero utility (.02) with a short duration and cooldown; should not dominate healthy curious agents.

Minimum action commitment = 2 seconds for ordinary actions, then finish by default; no opportunistic switching unless target invalid, emergency, explicit physical interruption or new score exceeds committed action by .25 at an interruptible checkpoint. Long actions use checkpoints every 5–10 seconds. Cap social chat/request repetition using family cooldown 20–45 seconds and per-object novelty cooldown 60 seconds, tuned. When repeated failure occurs, blacklist target/action pair 30–90 seconds or until relevant state changes. Store cause. This is not a full GOAP planner; plan one actionable step plus a persistent intention/project. The colony task generator supplies remaining steps as progress changes.

## 7. Action lifecycle and coordination

`Proposed -> Reserved -> Navigate -> Perform -> Commit -> Complete` with `Interrupted`, `Invalid`, `Failed` terminal paths. One primary action per agent. Reserve all required exclusive resources in sorted ID order, all-or-nothing; no partial waiting claims. Claim has owner action ID, target/version, expiry tick and renewal heartbeat while progress is valid. Initial TTL 80 ticks (20 s), renew every 20 ticks while actively navigating/performing; suspended or unresponsive actions cannot renew. Checkpoints consume/transfer only explicitly defined quantities; commit verifies target version and claim ownership before applying effects. If any fails, no partial transaction. Release claims on every terminal path, pickup, offstage, death, reset/load reconciliation. A held object is still carried ownership after claim release; define explicit safe deposit/reclaim. Never re-create material after interrupted delivery.

Secondary channel: gaze, glance, brief wave, vocalization, posture or compatible chatter. It cannot consume resources or mutate the same state as primary; meaningful conversation uses primary bilateral interaction, secondary chatter only visual/low-impact effects with a bounded cooldown. Sleep/offstage/held/stun block incompatible gestures; carrying may glance/chirp; labor may glance or exchange short sounds. Present intention/action tags to animator, not direct animation events into authoritative outcomes.

### 7.1 Internal task generator

Run every 4 ticks and on relevant state changes. Produce dedup key `(taskKind,targetId,stage)`; update urgency and validity, do not create duplicates. Tasks are shared opportunities, not assigned jobs. Community knowledge of baseline needs is intentionally abstracted; unknown objects/project ideas must originate from observation, discovery or individual intent. Initial types:

| Task | Trigger / completion | Urgency | Reservation |
|---|---|---|---|
| Replenish food store | Store below 4 servings; bring available source serving | .8–1 | source serving, storage slot |
| Forage expedition | Desired material unavailable, or routine resource need | .3–.7 | actor/exit slot |
| Maintain shelter | Condition below .75; repair checkpoint to 1 | .7–.9 | structure work slot |
| Make rest space | Available beds < population + planned successors | .6–.9 | materials/slot |
| Investigate novelty | Perceived unknown plausible use | .3–.5 | object |
| Transport component | Valid project lacks staged material | .5–.8 | material/stage slot |
| Assemble project | Required components delivered | .5–.8 | project work slot |
| Assist companion | Visible request/need, willing target | .3–.7 | social/assist slot |

Recompute communal urgency from scarcity/benefit; block optional projects when essentials need attention. Individual decisions choose whether to work on these; task claims do not change identity or desire. Use project sponsor and contribution history for display, not a rigid foreman. Support one or two concurrent optional projects initially. Task pool cap 48, preserve essential tasks, dedup and expire stale ones. Avoid manufacturing work forever after target is satisfied.

### 7.2 Initial action inventory (Gate B then C)

Core first: Eat, Rest, Refuge, Observe, Wander/Explore, Inspect, Gather, Carry/Deposit, Chat, Play/Admire, Maintain, DeliverComponent, Assemble, Experiment, Expedition. Next: Greet/Orient, Comfort, RequestFood, RequestHelp, ApproachInvitation/Board, Decline, Show/Gift, RecoverFromDrop. Treat variants as parameterized definitions (e.g. sleep/nap), not bespoke code. Every action includes source tags, requirements, duration, effect preview and validated effects, cooldown, interrupt policy, compatible expressions and animation cue. Use a data registry and table-driven tests.

## 8. Objects, projects and expeditions

Begin with food, bed/matchbox, paperclip, card, spool/thread, cap and bead plus stations/refuge; expand to the approximately 12 GDD archetypes in C. Objects stay recognizable and physically tangible. `Inspect` exposes plausible uses (not instant full unlock). Known-use registry per actor; an affordance becomes visible only when known or explicitly discoverable. Source table produces actual object IDs/quantities. Gift tray supports virtual items with capped availability/rate (e.g. max 4 loose player gifts, 30s replenish); no unlimited flooding or dependence on player. Only virtual resources are manipulated.

Example definitions (starting content, not art list):

| Recipe/use | Requirements | Stages / effect |
|---|---|---|
| Matchbox rest space | matchbox, fabric scrap, free slot | deliver box, deliver fabric, work 24s; rest affordance |
| Cap dish/table | bottle cap, free slot | orient, work 12s; dish/storage or social seat; alternate use competes for same cap |
| Covered storage | matchbox, card | deliver, work 30s; extra protected storage |
| Card shelter extension | card, matchstick fragments ×2 | stage, request optional help, work 45s; cover |
| Paperclip/thread hoist | clip, spool | stage, work 35s; enables easier transport |
| Spool workbench | spool, card | stage, work 30s; crafting/experiment station |
| Request platform | card, cap or bead | stage, work 20s; stable demonstration location |

Choose 5–8 for C; B needs just cap alternate uses and one staged construction. Discoverable use e.g. paperclip as hook vs brace. If no optional rare material arrives, inhabitants can continue comfortable lives. Recipe knowledge comes from own successful experiment or observation/teaching. Initial experiment preconditions: perceived suitable object, unmet relevant ambition or need, available time, one of finite candidate uses; no research points. Base success `clamp(.25 + .55*ingenuity + .15*relevantCraft - .15*difficulty, .15,.90)` (difficulty 0–1). On failure spend time and optionally a declared nonessential consumable; object remains otherwise intact. After 3 eligible failed attempts, next eligible attempt guaranteed to succeed for that actor/use (bounded frustration protection; no hidden player unlock). Successful outcome commits known use. Teaching/witness transfers knowledge only if explicit successful observation, not all agents magically learn; §9. Work progress in checkpoints, component transfers and final assembly atomic. Giant may stage a compatible component in an offered work slot; project validates it, no direct player build command. If unwanted/invalid, it stays loose or returns to tray. Inhabitants may decline help.

Expedition: duration 60–150 active seconds, stored deterministic outcome at departure. Outcome chosen from weighted source table; baseline foraging success guaranteed when needed for essentials, unusual material success probability `clamp(.45+.35*forage+.10*adventurous-.10*challenge,.35,.90)`. No injury or permanent disappearance. Mark offstage, free unrelated claims, reserve return location, commit once on return. No reroll on save/load. Record failure as brief disappointment, cooldown and alternate plan. Sources cap storage and renew; avoid resource accumulation without bound. Household weights optional import contract `{version, categoryWeights}`, generic minimum weight for each supported category. Photo recognition is outside B/C critical path; no questionnaire or camera dependency.

## 9. Learning, emotions and individuality

### 9.1 Perception and attribution

Use logical cell radius (proposed 5 cells for visible acts, 3 for detailed observation), simple line-of-sight through grid blockers, actor/recipient always aware of own outcome unless offstage. Explicit `ObserveEvent` determines witnesses at event time, then each appraises individually. No learning from events not witnessed, participated in or explicitly taught. Giant presence is local perceived context, not global. Store limited known object IDs/tags and timestamps; stale target is removed when disproved. Avoid a heavyweight perception system; deterministic range + blocker checks suffice.

### 9.2 Experience updates

Normalized values; signed event valence v ∈ [-1,1], salience s ∈ [0,1]. Each event maps to affect tags and context, appraised by relevant traits, values, expectations, relationships. Example `v=clamp(baseValence + .25*valueFit + .20*preferenceFit - .20*perceivedRisk,-1,1)`; don't turn an intrinsically intrusive act positive solely from arbitrary weighting. Store interpretation and cause. Preference learning `p <- clamp(p + alpha*(v-p),-1,1)` with alpha .08 ordinary, .16 significant. Update only relevant known tags; cap preferences at 24, deterministic eviction least salient/oldest except profile anchors. Skill learning after completed genuine practice `k <- clamp(k + .012*challenge*(1-k),0,1)`; no XP on interruption, no infinite practice farming while action repeats within cooldown. Observe knowledge after successful use with probability `clamp(.30+.50*socialOrRelevantSkill,.3,.8)`; two explicit teaching exposures guarantee knowledge. Track per-use evidence; no generalized procedural imitation.

Temperament baseline stable, experience modifier bounded ±.15; reflection after every 5 meaningful related events adjusts modifier toward bounded repeated outcome tendency by .02 max per reflection. Values mostly stable in B/C; cultural transmission later, no rapid trait drift from a single gift. Affective reactions influence immediate behavior, durable associations and preference updates affect later choices. Do not conflate mood with identity.

Memory capacity 32 per agent. Admit meaningful events with salience ≥ .25 or tagged milestone; no duplicate memory per event ID. Effective salience decays with activity elapsed time (proposed half-life 3 activity cycles; significant milestones 30 cycles). Use versioned lookup or simple bucketed decay; retain birth/first-contact/project/loss highlights up to 8 protected slots. Evict weakest decayed nonprotected entry, stable oldest tie. Durable learned associations survive episodic eviction; bounded map 48. Chronicle stores compact achievements separately. Repeated trivial observation must not crowd out important events. Memory use enters score as specific learned expectation/risk; no scanning all historical events for every candidate.

### 9.3 Affect and safety

Six labels: Content, Curious, Joyful, Anxious, Irritated, Sad; surprise can be a transient animation cue. Affect intensity [0,1], cause and expiry; select strongest current event/need signal with deterministic precedence. Default recovery 10–60 active seconds, sadness from natural death up to 120 seconds with remembrance (not prolonged grief). No depression state, no lasting debuff for absence, no emotional spiral that disables essentials. Distinguish momentary discomfort and durable relationship expectations: an inhabitant can still prefer distance from the giant after recovering from fear. Gentle opportunities for recovery always exist.

### 9.4 Relationships

Directional social bonds between inhabitants: affinity [-1,1], familiarity [0,1], support expectation [0,1]; update only participants/witnesses as appropriate. For social engagement, require recipient available and willing; decline respects boundaries. Conversation and help can strengthen bonds; disagreements produce brief irritation, cooldown then ordinary life. No serious psychological harm. At most 8 live inhabitants initially, so pair table is small.

Giant bond per individual F familiarity, S safety, A affection, R reliability, all [0,1]. Event-driven update `x <- clamp(x + alpha*(target-x),0,1)`. Use exposure cooldown per event/context to prevent farming. Illustrative targets and max update rates:

| Event | F | S | A | R |
|---|---|---|---|---|
| 20s calm nearby observation (once/60s) | 1/.06 | .9/.025 | — | — |
| Accepted desired gift (once per genuine use) | 1/.05 | .9/.06 | 1/.10 | — |
| Correct answer to request | 1/.05 | — | .9/.06 | 1/.14 |
| Surprising unwanted pickup | 1/.04 | .15/.16 | .25/.08 | .2/.08 |
| Release promptly on protest | — | .9/.10 | .8/.05 | 1/.14 |
| Drop/stun | — | .25/.12 | .4/.06 | .35/.08 |
| Inappropriate offer/refusal respected | — | .8/.04 | — | .9/.06 |

Cells = target/alpha, not additive points. Modulate by individual appraisal and outcome; repeated unwanted handling can make someone avoid the hand but cannot induce permanent pathological state. No negative absence update; familiarity can remain or slowly normalize only through actual encounters, not time away. New generations use community reputation to set initial safety expectation within narrow bound (.35–.65), not copy ancestor F/A/R. Update actual personal bond from own encounters. Family stories do not magically constitute direct memories.

## 10. Communication and physical interaction (Gate C)

### 10.1 Reciprocal communication

Do not implement speech recognition, procedural language or player command menus. Original Simlish-like prerecorded expressive clips later; initial simple chirps, posture and colored placeholder props for debug. Internal conversations have semantic intent (greet, share discovery, comfort, complain, remember), audio expresses tone not translation. The player infers meaning from observable actions. Accessible observable labels optional; no default intent subtitles that solve the puzzle.

Use small authored signal vocabulary: point, present dish, present component, reach, beckon, wave, raised palms/refuse, nod, chirp; giant observe/approach/withdraw, offer, open palm, point, wave. Inhabitants choose intention from current motivation (food, help move component, greeting, invitation response, refusal, gratitude); then select feasible signal with expected success, clarity and effort. Initial association weak but nonzero for intuitively demonstrative signals; no fixed tutorial sequence or secret exact gesture puzzle. Context tags include hunger, current project, held, idle, novelty, presence. Signal episode record includes sender/receiver, referent, chosen intent, emitted signal, start, expiry (proposed 20s), resolution status. One directed outstanding episode per actor; giant may have multiple nearby observers but do not attribute same gift to every request. Match referent, proximity, timing and actual outcome, choose most specific then oldest eligible episode. Acknowledged but mismatched offer can cause confusion/retry or independent solution; no response is neutral unless explicit reliable evidence of rejection. A completed request consumes one evidence outcome once.

Association evidence: store positive/negative counts in fixed-point bounded 0..20; prior 1 positive/1 negative for plausible mapping (stronger prior for obvious physical affordance, e.g. open palm). On clear success +1 positive; clear contradictory result +1 negative; ambiguous interruption no update. When total exceeds 20, decay both proportionally to fit; confidence `positive/(positive+negative)`, require ≥3 actual observations and confidence ≥.65 to treat learned convention as established. Counts and confidence per actor/context/intent, not a global unlock. A witness to resolved episode receives half evidence if perceived; can learn one convention after repeated observed success. Inbound gesture interpretation ranks plausible meanings by posterior × current context fit; still chooses whether to respond based on safety, affection, competing needs, desire. No assumption that understanding mandates compliance. Signal cooldown 30s per intent/context; vary authored delivery style. Inhabitants can initiate request voluntarily, fall back to own work rather than stall for giant.

Minimum demo: food request with dish; assistance request with staged component; open-palm invitation; one refusal; one observer adopts convention; ambiguous response doesn't falsely reinforce. Use traces to establish learning rather than script progress after N seconds. Observe how quickly a fresh human can infer meaning without debug inspector.

### 10.2 Interaction adapter

Desktop controls: mouse hover/slow approach, click/drag loose object or inhabitant with explicit grab, release into habitat, present open palm via distinct key/button, point/wave via simple surrogate buttons; zoom/orbit view, pause only via lab or explicit menu. Controls may be taught; inhabitant intentions are not translated. Desktop commands generate same semantic events as future XR adapter. No direct stat edits, job assignment, forcing acceptance or debug gizmos in clean play mode. Provide clear input cheat sheet separate from in-world meaning.

Explicit mode transitions `Grounded -> VoluntaryBoarding/Held -> Released -> Recovering -> Grounded`. Grab is permitted even if unwilling, provided valid target. Voluntary boarding comes from agent choice; holding suspends navigation, releases claims, deposits/reconciles carried material safely; any unfinished task becomes available again. Hold position is controlled proxy, not unconstrained rigidbody damage. Release resolves to nearest valid reachable free interaction cell; if outside bounds, protected refuge. Drop effect max 2s stun, then recovery; 5s stun immunity prevents stun-lock. Tracking loss/pause/close safely releases to valid location with zero throw impulse (adapting Cup Toss's proven application-side safety pattern). Repeated attempts cannot imprison/erase an inhabitant; after bounded hold time (proposed 30s) and protest, arrange safe auto-release if necessary to protect essentials. This is a proposed guardrail, not a ban on involuntary pickup. No injury/damage system; collisions/crush can move or briefly startle only. An object moved by giant invalidates incompatible reservations, never depletes protected baseline. Test physical abuse paths as invariant checks, not intended progression.

## 11. Persistence, offline and generational model (Gate C; schema from B)

### 11.1 Save semantics

Versioned plain DTOs, canonical sorted records, explicit defaults/migrations. Persist all authoritative state and RNG streams, not derived view data. Use JSON with schema and content version plus checksum; codec validates ranges, unique IDs, live references, ownership, claim links and timestamps. Unknown newer schema fail clearly, offer previous valid backup; never silently regenerate a colony. Atomic temp write + flush + replace/rename in same directory; keep one validated backup and recover on crash. Filesystem adapter may differ by platform; core only accepts bytes/DTO and returns validated state. Test on target later. Save at tick boundary, pause/exit and periodic checkpoint (e.g. 60s); do not overwrite original on failed catch-up. Load active snapshot then reconcile held/offstage actions and claims explicitly; persist completed catch-up and advanced timestamp in same atomic snapshot before displaying success. Reopening same save cannot award resources twice. A crash before commit deterministically recomputes from original snapshot; no external side effects. Keep debug branches disposable.

### 11.2 Two resolutions, not two unrelated games

Implement active detailed simulation first and establish comparable coarse economy after metrics exist. Offline input = elapsed UTC duration since last accounted instant. For short absences (< activity cycle) process coarse fraction and due events; no need to run render/navigation. Each complete coarse 24-minute activity cycle uses same source production, consumption, task requirements, project stages, action/skill eligibility, and recovery constraints. Summarize work budgets per individual from calibrated active action-time distributions conditioned on needs, traits, skill and available tasks. Allocate essential work first, then project and leisure; preserve per-agent preferences, learned opportunities and existing intent. No arbitrary global reward multiplier. Simulate social opportunities among available individuals, bounded significant events, completed expeditions, discovery chances using same definitions. Store aggregate outcomes, not every meal. If no elapsed time, no new events. Partial cycles use residuals. Never add player-directed trust or new shared giant convention offline absent a witnessed/teaching event from existing knowledge.

Biological clock uses real elapsed days, not 24-minute activity cycles. For long gaps, split at births/deaths/maturation and coarse epochs; aggregate stable economy once source stock/capacity/projects are saturated. Optional projects finite due to slots and storage, maintain rather than grow without bound. Use bulk count math for completed routine cycles, bounded event summaries, saturated skill updates, sampled significant social/innovation events. Keep exact elapsed duration, final calendar and generation count; long-history detail may be summarized. No cap such as 'only simulate last seven days'. Initial target test 1 day, 1 month, 1 year, 10 years, then extreme representable date range. Do not loop one active tick or even one activity cycle per minute of a decade. Proposed long-gap path uses monthly biological epochs and an equilibrium fast path for large stable spans, then final detailed epoch. For extreme spans where exact individual history is impractical, use explicitly labeled summarized generational transitions preserving current population, age distribution, lineage counts, founding links and inherited knowledge; validate no impossible ancestry. Do not fake detailed historical biographies. Document approximation and compare active/coarse distributions on matched seeds/durations, not exact per-event equality. If offline implementation cannot yet guarantee long-gap correctness, fail Gate C rather than truncate time silently.

### 11.3 Demography and inheritance

Initial capacity 8, starter population 4, target viable band 4–8. All normal births occur autonomously when suitable adults, spare protected food/rest capacity and succession need exist; no player breeding management or detailed reproductive biology. Provisional rule: at monthly life checkpoints if adults ≥2 and population below capacity, schedule one birth when population below target 6 or a death due within next 60 days; allow sufficient overlap for young to mature. Choose eligible adult parent(s) deterministically/seeded, record parents with stable IDs; parent relation is cultural/biological abstraction pending species lore, not simulation of sexual behavior. Birth intervals and family preference optional after basic stable model. Death scheduled once at birth from 180–240 day total lifespan, no reroll on reload. Maturation at 45 days. For at-risk cohorts, reserve capacity and plan succession before death dates; resolve same-time births and natural deaths in a transaction with minimum viable population. If planned births fail to maintain viable minimum, schedule abstract new family arrival/succession before loss; recorded `DemographicFallback` with history, not resurrection or infinite postponement. Ordinary descendants preferred; fallback frequency is a bug metric. No premature death, injury or extinction. Death cannot be prevented indefinitely by player holding someone; resolve at safe checkpoint with dignified offstage natural passing, not as consequence of handling.

Biological inheritance: each trait `clamp(mean(parentBaseTraits)+seededVariation[-.12,.12],0,1)`; appearance seed recombination/variation; learned offsets not inherited genetically. Aptitude potential may vary by inheritance, acquired skill starts low; schooling from explicit educational knowledge/mentor opportunities, not copied mastery. Cultural values/conventions selected from community knowledge and caregiver exposure; reputation prior separate from personal giant bond. Historical records retain parents, birth/death, contributions and notable artifacts. Short remembrance event and fading sadness, optional memorial, no grief debuffs. New agent = new ID, personality, memories, actual relationship. Keep up to e.g. 64 detailed deceased records, compact older generations into per-lineage summary preserving founder links and counts. Current living family tree and recent ancestors remain inspectable, historical gaps explicitly summarized. Age visuals simplified shared rig and marker, no dedicated childhood/elder animations required. Offline no player-presence events, no anger about absence.

## 12. Laboratory and playable desktop adapter

### 12.1 Instrumentation is part of the deliverable

Unity desktop scene with orthographic orbit/zoom or fixed isometric view, simple colored humanoid placeholders (capsule head/body, visible facing, hand/prop proxies), readable idle/walk/carry/work/sit/eat/sleep/inspect gestures, selection and time controls. Separate Developer mode and Clean Play mode. Lab supports pause, tick step, speed 1×/4×/16×, seed reset, spawn fixture scenario, event injection, long time jump and trace export. Inspector must show:

- Selected agent ID, name, traits, skills, drives, needs, emotion/expiry, intention, action stage and remaining duration.
- Top candidate breakdown (N/D/V/P/K/C/S/H/R/E/Q), rejected reasons, random choice/temperature and emergency trigger.
- Perceived objects, known uses, task claims/TTL, projects/material ownership, path status, source balances, expedition outcome.
- Individual memories, preference/skill change, giant bond dimensions, signal evidence and actual witnesses.
- Tick, seed, canonical hash, live count, resource accounting, fallback counters, catch-up duration and history.

Use bounded event ring (e.g. 512 entries) and opt-in CSV/JSON trace for development. No personal data or recorded microphone/camera. Sample metrics per activity cycle; verbose scoring only on selected agent or trace mode so simulation tests remain fast. Record outcome distributions across seeds. Provide replay input trace and explicit configuration hash. No hidden debug manipulation in player-facing demonstrations.

### 12.2 Playable greybox requirements

Clean Play removes motive bars, numerical trust, direct entity job assignment and debugging affordance labels. Retain basic controls, optional names and readable observable action hints for accessibility. Mouse giant can offer, withdraw, touch, pick up, carry, release, point/wave and open palm. Readable reactions and object movements are essential. Initial visual placeholders may be simple rigged shapes; no paid asset work. Use sound cues for vocal affect if possible with original synthesized/recorded chirps, not actual Simlish. At least two inhabitants should visibly differ in approach speed/pauses, preferred leisure and social tendency. Never script a favorite or stage a false spontaneous encounter.

First-session scenario: standard seed selected without forcing specific choices. Observe autonomous activity for a few minutes; offer a bead/paperclip, see a differentiated response, optional request and response, optional help with ongoing project, later unsolicited approach. Player can ignore everything and observe. Repeat with another seed and an intrusive giant. The experience is not a quest checklist. If nothing interesting happens in twenty minutes, investigate action repertoire, pacing, legibility and interaction opportunity, not just adding more hidden variables.

## 13. Verification plan and evidence

Tests below are proposed acceptance targets, not achieved performance. Every reported pass must distinguish headless, Unity EditMode, PlayMode, human and eventual emulator/physical validation. Keep failing seeds and actual outputs. Never pass tests by scripting desired results, special-casing fixture names or disabling safety checks.

| ID | Test | Required result |
|---|---|---|
| B01 | Identical seed + trace twice | Equal canonical state hash and ordered event log; cosmetics do not affect RNG |
| B02 | Utility term fixtures | Expected signs/ranges; need urgency monotonic; invalid action never selected; known seeded choice histogram within tolerance |
| B03 | Emergency contention | Critical food/rest interrupts, recovers above hysteresis; no repeated emergency switching; safe fallback only when deliberately forced |
| B04 | Claim collision/expiry | Two agents one object -> one owner; interrupt/target removal releases all claims; retry, no duplicate consumption |
| B05 | Resource/project ledger | Initial + produced + gifted = held/stored/installed + consumed/retired; no double use; staged work resumes correctly |
| B06 | Autonomous soak | ≥20 seeds × 10 active cycles, no giant; essentials met, meaningful leisure/work, no agent permanently idle/stuck; zero physical harm/extinction; measure fallback counts |
| B07 | Individuality counterfactual | Matched world opportunities, 20 seeds; inventive/adventurous profiles attempt more exploration/experiments, sociable more social time; traits swap reverses tendency, not fixed roles |
| B08 | Learning counterfactual | Identical agents with different observed histories diverge in chosen action distribution; unobserved event no update; bounded recovery, memory eviction |
| B09 | Persistence foundation | Round trip canonical equivalence at tick boundary; corrupted/invalid refs rejected; no duplicate claims or replay RNG changes |
| B10 | Performance baseline | Record CPU/tick, allocation, save size with 4/8 agents; target 10 active cycles in ≤60 s headless on dev PC (profile before tuning) |
| C01 | Communication | Two distinct intentions, correct/mismatched response, refusal, witnessed convention; no omniscient or duplicated credit |
| C02 | Giant bond | Calm vs intrusive history changes future approach; F/S/A/R diverge; repeated exposure cooldown; absence no penalty |
| C03 | Physical handling | Voluntary and involuntary, drop outside habitat, tracking-loss surrogate, repeated stun, hold during job; recover in bounded time, no lost agent/material |
| C04 | Object identity | 5–8 recipes, known alternate uses, discovery/teaching, staged construction, optional player help; no global research unlock |
| C05 | Offline | 1d/1mo/1y/10y across ≥10 seeds; full elapsed accounted, meaningful changes and descendants, no catastrophic loss, repeat-load idempotence |
| C06 | Demographic adversarial | Synchronized old cohort, full capacity, scarce rare materials, no births by usual preferences; natural death and viable succession; explicit fallback counted |
| C07 | Coarse calibration | Same starting fixtures and no giant for 1–3 activity cycles: compare economy, activity proportions, needs, learning/project progress, no invariants violated; document divergences |
| C08 | Save crash/time | Clock rollback, future jump, failed write during catch-up, duplicate load, corrupt backup, held state; no duplicated elapsed or items |
| C09 | Readability/experience | Human clean-play test; see rubric below |
| C10 | Integration | Complete desktop scene with autonomous no-player mode and giant interaction; same core tested, no debug commands exposed in clean mode |

For B06 sample per-agent fraction of time with critical needs, action diversity, completion rate, path failures and fallback. Initial thresholds: critical nourishment/rest time <2% per agent, no episode >60 active seconds in baseline, ordinary `EssentialFallback` zero across baseline soak (forced adversarial case allowed and logged), every agent performs ≥4 action families over 10 cycles, at least one communal project completes per baseline run with available materials, no permanently stuck claim or repeated unreachable action. These are hypotheses to tune against; do not optimize away individuality or make all needs permanently full to pass. For B07 test counterfactual profile pairs in standardized opportunities rather than expect each person to perform every role. Initial meaningful difference target ≥20% relative rate in matching activity when enough opportunities exist; report absolute counts and uncertainty. B08 use matched stimuli and log actual choices, not just changed numbers. C05 target long catch-up ≤2 s for typical year and ≤5 s for ten years on dev PC after profiling; no promises for arbitrary hardware. Measure archive growth and include extreme-date test. Long absence fast path may approximate routine work; document what changed and what was aggregated. Zero catastrophe, extinction or duplicated time is hard gate; latency and subjective quality are review thresholds.

### 13.1 Human playability gate (owner + unfamiliar testers)

Use clean mode, explain only controls and premise, not trait profiles or gesture meanings. Run one 15–20 minute session without scripted events; a second seed if time. Invite 2–3 unfamiliar testers if practical, but owner judgment is sufficient to decide whether further development is warranted. Observe without leading. Ask afterward: Who did you notice? How were they different? Did anyone surprise you? What did you think they wanted? Did you ever choose to help? Did you feel they were independent? Would you return tomorrow? Record qualitative notes and concrete examples, not artificial success scores.

Proposed go target: owner identifies ≥2 distinct individuals by behavior, can describe one meaningful reciprocal interaction or surprising object use, enjoys some passive observation, wants to return. At least two unfamiliar testers (if available) independently identify personality difference and interpret one signal through visible cues; not proof of general audience appeal. If players need inspector to understand behavior, fix presentation or communication; if inspector shows all agents doing same thing, fix simulation; if interaction dominates and autonomy vanishes, restore boundaries. Don't set up webcam merely because automated tests are green. Gate C passes with both systemic correctness and credible appeal, not one alone.

## 14. Milestones, scope and handoff contract

**B0 — Repository/bootstrap:** inspect current workspace, create separate project, core assembly and tests, definition loader, state/RNG/tick contract, snapshot and minimal lab. Preserve Cup Toss. Exit: deterministic smoke test and reproducible command, empty scene/fixture rendered. Review before adding behavior.

**B1 — Autonomous behavior:** needs, smart objects, grid navigation, utility scoring, reservations, core actions, tasks, one construction, expedition. Implement B01–B07 as features arrive; inspector explains real decisions. Exit: 20-seed baseline soak, varied personalities and no player dependency. No relationship polish, no XR.

**B2 — Identity and experience:** memories, preference/skill learning, giant and social bonds, emotion, compatible secondary expression, observed discoveries, save round-trip. Exit: B08–B10, paired experiments, visible individual differences. Owner reviews behavioral gate B and decides to proceed to C.

**C1 — Reciprocal play:** desktop giant controls, authored signals, learned conventions, requests and refusals, safe voluntary/involuntary handling, readable expressions. Exit: C01–C03, minimum interaction loop human test. Expand project set and art placeholders only as required.

**C2 — Continuity:** full locked 5–8 recipes and ~12 object archetypes, persistence recovery, offline engine, demographics, history, return/show-and-tell behavior. Exit: C04–C08 and bounded performance, test long gaps, no loss of baseline. Integrate into clean-play session.

**C3 — Concept review:** C09/C10, fresh seed observation and documented quality issues. Owner decides whether to proceed to D. If not compelling, fix the largest demonstrated deficit in one bounded iteration before adding features. If fundamental concept fails, preserve the laboratory and reassess. Do not disguise failure with polished art or scripted demonstration.

**D/E (not authorized by this document):** apply validated Cup Toss path to same core, add XR adapter, test webcam hand interaction when available, record hardware limitations and real-device performance unknowns, complete competition polish/rule review. No optional photo recognition until core passes and time remains. As of December 11 there are about seven weeks until the GDD's February 1 deadline, and the owner has other commitments; prioritize short reviewable increments. The milestone sequence is not an assumption of seven full-time weeks. If schedule threatens locked features, present tradeoffs to owner, never silently drop generational continuity or communication.

### Required output at each checkpoint

- Git commit or clearly bounded diff, clean separation of project files and generated caches, no secrets, SDK binaries or large logs committed unnecessarily. Do not create remote repo/publish without owner approval.
- `Docs/IMPLEMENTATION_STATUS.md`: implemented vs deferred, exact build/test commands, versions, seed and config, results and failures, performance numbers with machine context, known deviations, next recommended bounded step.
- Automated test report and representative trace(s), plus screenshots or short capture of actual lab behavior where possible. No claim of manually observed behavior unless a human actually observed it.
- Owner-run instructions for desktop clean-play and lab; clear controls and reset rules. Do not claim subjective acceptance on owner's behalf.
- ADR only for material architecture changes; explain conflict with TDD/GDD and request review if scope/semantics change. Tune data defaults with before/after test evidence; avoid hidden special cases.

## 15. Starting prompt for coding agent (B0–B1 only)

Use with the two design documents and the feasibility report in a dedicated Small Wonders workspace. Replace paths only if actual inventory differs.

> Read `Small_Wonders_GDD_v0.2.md`, `Small_Wonders_Behavioral_Simulation_TDD_v0.1.md`, and `FEASIBILITY-STATUS.md` in full. The GDD owns approved design intent; the TDD provides initial technical defaults. We have conditionally passed PICO platform feasibility using Cup Toss. Real webcam/physical headset validation remains unperformed and is deliberately deferred until we prove the desktop concept. Do not work on Cup Toss, XR integration, hardware setup, camera recognition, art assets or runtime AI. Preserve existing tools and projects. Create SmallWonders as a separate Unity 6000.6.12f1 C# project under the existing SpaceProgram root, with an engine-independent core and desktop lab as specified. Inventory available tooling first. Implement B0, then B1 if B0 is green; keep steps reviewable and test-driven. The simulation, not the UI, owns outcomes. Use data-driven affordances, deterministic fixed ticks, explicit reservations, utility selection and protected essential access. Implement only the minimum content needed for B1. Run the applicable automated tests including multi-seed autonomous soak; report exact commands, actual results, failure seeds and measurements. Include a runnable desktop scene and inspector with real score breakdowns. Do not fabricate success or subjective human review. Stop at B1 handoff for owner review; do not proceed to B2/C/D or install additional software/purchase services without authorization. If a proposed algorithm is ambiguous or impractical, document the narrowest alternative and its impact rather than quietly inventing a competing architecture.

## 16. Source basis and limitations

This technical design is derived from the owner's agreed Small Wonders GDD v0.2 and current conversation, plus the Cup Toss feasibility report dated December 11. It synthesizes the earlier research carried in GDD §14 (The Sims smart objects and personality-based choice, Creatures adaptive life, Black & White learning, Dwarf Fortress values and memories, RimWorld/Oxygen Not Included task coordination, Chao Garden attachment, Seaman reciprocal character, and bounded planning/memory concepts from Generative Agents). These are precedents, not claims that their actual formulas match the proposed implementation. No new external research or benchmark is asserted here. The numerical algorithms, scheduling, fixture economy, representation and milestone split are author proposals requiring implementation and empirical review. Cup Toss success is reported evidence, not a rerun performed here. No source project, repository, Unity scene, APK or test result has been created by this specification.
