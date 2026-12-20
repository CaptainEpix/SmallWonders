# SMALL WONDERS
## Game Design Document — v0.2 | Prototype feature lock

**Date:** December 7, 2026  
**Target:** PICO Space Program — Build with AI, Unity/game engine track  
**Submission deadline:** February 1, 2027, noon Pacific (carried forward from v0.1; recheck official rules before submission)  
**Status:** Prototype design agreed; implementation plan and tuning defaults proposed. Supersedes v0.1.  
**Working title:** Small Wonders (not cleared for commercial use).

### Owner decision · Gate B accepted December 20, 2026

The household develops individual identities through lived experience. Innate temperament remains distinct from bounded memory, appraisal, learned tastes, aptitudes, emotions and directional relationships. Only actual participation or legitimate observation can supply evidence. The accepted production policy is corrected B2.1 OpenIdle. B2.2 completed the diagnostic phase.

Generic Idle permits an approach after a minimum commitment. Deliberate solitude and named activities remain protected. The recipient independently accepts or declines. A failed willingness check earns neither companionship nor relationship credit. An explicit refusal suppresses retries from that initiator to that recipient for one simulated minute. Only completed shared acts earn completion benefits. An interruption earns none.

Large differences in initiative are acceptable. An inhabitant may prefer solitude, welcome invitations but rarely initiate, or experience periods of loneliness. OpenIdle makes access possible without guaranteeing satisfaction. Do not equalize initiative or compensate particular individuals. Revisit behavior through [expressive habitat observation](../Gate-B.md#deferred-observation-questions). This decision supersedes the original scheduling assumptions below. Milestone C still needs authorization.

**Reading guide:** Design rules and feature scope reflect the owner's decisions through the latest discussion. Exact tuning, fixture data, algorithms, milestone dates and visual details are implementation proposals, not additional approved design decisions. This is a specification, not a tested build. Do not add deferred features without review.

## 1. Vision

A family of tiny, slightly fantastical humanoids has made its home in yours. Watch their independent lives, earn their trust, offer gifts, and discover how a civilization develops from the objects and opportunities available to it. The inhabitants are not pets in the sense of ownership, subjects of a god, or employees of a colony manager. They are people whose lives intersect with yours.

**Pitch:** A mixed-reality colony simulator in which the colony is not yours. An intimate artificial-life game at the intersection of The Borrowers, Creatures, Chao Garden, The Sims, Black & White and Seaman.

The central fantasy is being a giant in the lives of a miniature people. The player is neither omnipotent nor entitled to obedience. Their enormous size is a source of opportunity and disruption. The game should make doing nothing enjoyable, make gentle intervention meaningful, and allow attachment to specific individuals to develop through repeated encounters.

### Design pillars (agreed)

- **Autonomy:** The inhabitants select their own actions and organize communal work without player orders.
- **Individuality:** Personality affects visible behavior, not merely hidden statistics or productivity.
- **Physicality:** Hands, gifts, proximity and manipulation of objects are the primary interaction vocabulary.
- **Reciprocity:** The inhabitants have opinions about the giant, initiate encounters, establish boundaries and may refuse interaction.
- **Continuity:** Experiences persist, affect future choices and produce recognizable histories.
- **Emergence:** Small interacting systems generate situations that are not individually scripted.
- **Legibility:** The player can learn the simulation through observation. Necessary accessibility and explanation are welcome; the experience should not depend on spreadsheets of exposed motives.

### Non-negotiable rules

- The giant is neither administrator nor owner. No forced jobs, compulsory orders or mandatory quests.
- Learning to communicate is the first meaningful interaction hurdle. Mutual understanding is earned through encounters, not purchased with progression points.
- The colony is normally self-sufficient. The giant enriches its existence; absence never causes tragedy or resentment.
- Physical interaction, including involuntary pickup, is permitted. The player cannot cause meaningful physical harm, directly or indirectly; dropped inhabitants may be briefly stunned.
- Time continues during absence, with no design cap on elapsed time. Generations succeed each other. Ordinary simulation never produces extinction or catastrophic loss.
- Natural death is accepted culturally: brief sadness and fond remembrance, no prolonged grief, depression or debilitating psychological states.
- No win or lose condition. Personal and community ambitions arise from inhabitants, not imposed player objectives.
- Challenges encourage ingenuity and cooperation, not misery. Other animal and insect species are explicitly out of prototype scope.

### Positioning

PICO has established god games, miniature city builders and conventional pet-care experiences. Small Wonders distinguishes itself through the combination of small-population social simulation, individually learned behavior and a non-administrative player relationship. Earlier catalog research suggests an underserved niche, not proof of exclusivity. Avoid direct Borrowers characters, names, designs or story adaptation; build an original species and setting.

## 2. Scope hierarchy and delivery priorities

The first integrated prototype proves that a few tiny people can live independently, act recognizably differently, learn to communicate with the giant, repurpose household objects, and leave the player wanting to return. It also proves that their community survives and changes across arbitrarily long absences. The project is a colony sim, virtual companion experience and indirect god game unified by the same behavioral simulation, not three independent modes.

| System | Prototype feature lock | Simplification / later expansion |
|---|---|---|
| Habitat | One manually placed tabletop settlement | No room reconstruction, multi-habitat traversal or automatic surface recognition required |
| Population | Four starting recognizable inhabitants; basic generational succession | Small sustainable population cap; reuse rigs and simplified age visuals |
| Behavior | Six needs, continuous temperament, values, personal drives, aptitudes, preferences, memories, relationships, emotions, smart affordances and task pool | Small bounded data sets; no neural physiology or runtime LLM |
| Communication | Original Simlish-like speech, gestures, demonstrations, reciprocal association learning | Limited authored signal inventory and observable transmission; no open-ended language generation |
| Physical interaction | Offer/move, invite, touch, voluntary/involuntary pickup, carry and release | Safe proxy physics and bounded recovery; no permanent physical harm |
| Construction | 5–8 authored discoverable constructions; approximately 12 identifiable household object archetypes | Authored uses and slots; no freeform structural engineering |
| Scavenging | Abstract off-habitat expeditions and randomized generic resource pool | Optional local photograph-based personalization experiment; native camera survey stretch only |
| Time | Save/resume, coarse offline catch-up covering full elapsed time, stable generations | Headless generation model first; simplified visual representation |
| Goals | Personal and communal ambitions, no win condition | A few task-driven ambitions; grand cultural projects later |
| Adversity | Manageable resource problems, disputes, construction failures and unsuccessful expeditions | No serious harm, premature death, depression, famine or extinction; no other creatures |
| Presentation | Readable gestures, silhouettes, sounds, living settlement and minimal UI | Art and polish after simulation and spatial controls pass |

**Priority order within the locked scope:** (1) platform smoke test; (2) independent, distinct agents and task coordination; (3) communication and relationship loop; (4) tangible materials, physical handling and construction; (5) offline/generational continuity; (6) integrated XR playtest and polish. Develop the time/persistence model alongside the core simulation so it does not require a rewrite. The first vertical slice may contain one construction and adult visuals only; those are intermediate checkpoints, not a quiet removal of the locked prototype features.

**Stretch only:** optional photo recognition if core passes; native PICO camera capture only if physical hardware/API validation becomes available. **Rejected:** a manual household inventory questionnaire. **Deferred:** other animal/insect species, room-wide colonization, mesh reconstruction, elaborate biology, elaborate cultural/religious evolution, freeform physics structures, fully distinct age-specific animations, procedural language, multiplayer, shared-space ambient operation alongside other apps, and runtime paid inference. Runtime remains local, without network dependencies for normal play. If schedule pressure threatens the core, reduce cosmetic breadth and recipe/animation variations first; seek owner approval before removing a locked gameplay system.

## 3. Inhabitants and art direction

The species is an original, slightly fantastical miniature humanoid: recognizable as people but with freedom in proportions, ears, skin/hair colors and biology. Favor a storybook quality rather than branded collectible mascots or photorealistic humans. Domestic ingenuity and use of oversized mundane objects should establish scale. Exact species name, dimensions, proportions, costume language, materials and palette are undecided.

Prototype four individuals using one shared skeleton and animation controller, modular visual differences and distinct behavior profiles. Avoid relying on facial detail that cannot be seen at miniature scale. Distinct silhouette, clothing, locomotion and gestures should make them identifiable. One compact locomotion/interactions set can support all characters: idle, walk, carry, place, work, sit, sleep, eat, investigate, converse, wave, retreat, startle, accept/refuse. Add only essential reactions first; use timing, pose, gaze and animation parameters to differentiate temperament. Character names, genders and relationships in prototype fixtures are placeholders, not canonical population rules.

## 4. Core loop and player relationship

1. Observe an inhabitant or the community doing something independently.
2. Infer a need, preference, intention or problem from its behavior.
3. Optionally offer a resource, rearrange a loose object, present an open hand or simply watch.
4. Each individual evaluates that action using its own circumstances and history. Some approach; some decline, ignore or retreat.
5. The colony responds autonomously: uses materials, completes a shared project, socializes or discovers an opportunity.
6. The resulting experience changes individuals and the habitat; observation begins again.

No job assignment, compulsory commands, miracle menus or ownership of inhabitants. Player gifts are helpful but never necessary to ordinary survival. Start with a renewable baseline of food/water, safe shelter and sufficient gathering opportunities. The colony may progress slowly without the giant. Optional personal or community ambitions arise from conditions and character motivations; the player can infer them through behavior and help, ignore or observe. See sections 6–12 for communication, construction, handling, time and goals.

## 5. Unified behavioral architecture

### 5.1 Identity, drives and state

Keep relatively persistent identity distinct from momentary state. All continuous values should have documented ranges and consistent direction. Store authored baseline temperament separately from bounded learned adjustments; do not randomly regenerate identity when loading.

| Layer | Prototype representation |
|---|---|
| Universal needs | Nourishment (food/water abstracted for now), rest, security, companionship, purpose, stimulation; 0–100 satisfaction with action-specific decay and recovery. |
| Temperament | Six bipolar axes: cautious–adventurous, solitary–sociable, traditional–inventive, industrious–playful, self-interested–altruistic, timid–assertive. Baseline plus experience-sensitive modifiers. |
| Personal drives | One or two individual recurring motives (explore, collect, invent, protect, socialize, maintain order). Drive weights/cooldowns and action tags, not separate AI subsystems. |
| Values | Two or three weighted commitments, e.g. courage, generosity, security, independence, tradition, beauty. Can counteract temperament when stakes justify it. |
| Aptitudes | Craftsmanship, foraging, ingenuity, social intelligence, athletics, caregiving; modest improvement with practice. |
| Preferences | Small bounded map of likes/aversions associated with object tags, activities and familiar places. |
| Emotion | A small set of salient state labels (content, curious, joyful, anxious, irritated, sad) derived from recent events, need pressures and temperament; fades over time. Not six separate complex meters. Sadness and anxiety are transient; no prolonged grief, depression or breakdown. |
| Relationships | Directional per-individual bonds with other inhabitants; for the giant, separate familiarity, perceived safety, affection and reliability (section 8). No automatic colony-wide trust. |
| Memory | Up to 32 meaningful episodic records per inhabitant plus a bounded learned-association map; current intention and optional longer-term project. |

**Prototype personality fixtures** (not cast decisions): a bold inventive explorer, cautious skilled maker, socially motivated caretaker, and playful collector with a strong independence value. Design meaningful overlaps and contradictions; no rigid classes. All four can meet needs, gather, help, rest and socialize. One might choose bravery while frightened; another can decline a gift despite having high trust because the gift is unwanted.

### 5.2 Smart objects and affordances (The Sims)

Objects and social actors advertise available actions, not just passive stat modifiers. An affordance definition contains a stable ID, required tags/state, action duration, expected need effects, effort, skill requirements, risk, location/interaction slots, reservations, applicable drive/value tags, event outputs and animation references. Author definitions as data, validate them on load, and keep simulation rules independent of visuals.

Examples: a berry advertises eat, gather, carry, share; a matchbox bed advertises rest and sleep; a spool advertises inspect, collect thread, carry if feasible; a companion advertises greet, chat, comfort and play when available. An unfamiliar paperclip initially advertises investigation. Learned knowledge or a recipe can reveal additional affordances later. Not every inhabitant automatically knows every object use.

### 5.3 Colony task pool (RimWorld / Oxygen Not Included, adapted)

A lightweight shared board is internal to the simulation, not a player interface. State-driven conditions create tasks such as food shortage, depleted supplies, damaged shelter, insufficient beds, craft a needed component, gather a material, assist an inhabitant or investigate a new object. Tasks have urgency, benefit, requirements, target, owner/reservation, progress and invalidation rules. Deduplicate repeated requests and release claims when an agent changes course, a target disappears or a timeout expires.

Individuals compare communal tasks to personal actions. Altruism, values, relationships, skill and effort affect their choices. Emergency tasks receive high priority, but personal safety and biological emergencies have hard overrides. No all-knowing hidden administrator chooses every individual's job. For the prototype, a shared task generator stands in for eventual social negotiation; make this abstraction explicit. Task reservations prevent four inhabitants from attempting to carry the same object.

### 5.4 Utility selection and execution (The Sims / game AI)

At a scheduled decision point, assemble candidates from nearby known affordances, appropriate social interactions, the current intention and eligible colony tasks. Filter impossible or unsafe actions before scoring. Estimate a normalized utility from need relief × urgency, personal drive/value fit, preference, social benefit, skill/confidence, memory/risk, travel and effort, recent repetition, and commitment to current work. Use saturating urgency curves so needs become compelling near critical levels.

Use seeded weighted selection among plausible candidates (e.g., softmax with configurable temperature on top eligible candidates). Do not select arbitrary low-scoring actions just to add randomness. Emergency overrides are deterministic; high-priority needs cannot be perpetually ignored. Include minimum action commitment, cooldowns, hysteresis and repetition penalties; avoid frequent re-evaluation that causes indecisive oscillation. Re-evaluate on important events and at sensible intervals. Give each action an explicit lifecycle: reserve → navigate → perform → validate and apply effects → release; handle interruption and recovery without duplicating resources. Long work can have checkpoints. Initial simulation timestep and decision intervals are profiling/tuning parameters; do not bind behavior to render framerate.

Use a primary action channel with a lightweight secondary presentation/social channel for glance, wave, expression, vocalization and compatible chatter. Define simple compatibility tags: a sleeping individual cannot wave; a carrying individual may glance or chirp but not play a two-handed game. No full Sims 4 multitasking planner required.

### 5.5 Experience, interpretation and learning

An event has a type, timestamp, participants, source, target/object tags, outcome and context. Each observing or affected inhabitant appraises it according to personality, values, expectations and relationship. Only individuals with appropriate perception or later social transmission know about it. A shelter collapse might distress its builder, alarm a cautious resident and provoke curiosity in an inventor. Preserve the event and its individual appraisal rather than broadcasting one identical mood penalty.

Episodic memories retain salient event records and decay in influence; reinforce recurring associations in a small durable table. Cap memory and association sizes. Keep important relationship milestones from being immediately evicted by routine events. Update preferences and trust gradually with bounded learning rates; repeated predictable gifts should not generate unlimited trust. Distinguish perceived intent from outcome where possible (an approaching hand may be frightening even when carrying food). Support positive and negative expectation violations so trust can recover. Learning must change candidate scores or interaction eligibility, not just a cosmetic journal entry.

- **Associative learning:** an open stationary hand often precedes a safe offer; rapid intrusive approach often precedes discomfort.
- **Experiential learning:** an object is useful, unpleasant, enjoyable or difficult; skill develops through practice.
- **Observational learning:** a witness can acquire a specific known affordance after seeing a successful use. Use explicit observation events with proximity/visibility checks, not generalized imitation or a learned neural network. Use the same observation event for object use, recipe knowledge and established communication conventions; transmission is bounded and explicit.
- **Reflection:** periodic simple aggregation of repeated experiences adjusts durable expectations. No generative summaries. A long-term intention such as completing a shelter persists across short interruptions.

### 5.6 Behavioral diversity must be visible

An inhabitant with no urgent need should still seek meaningful or pleasurable activity: watch the giant, arrange beads, admire something, play with a companion, experiment or rest sociably. Personality should affect both activity choice and how it looks. Parameterize approach speed, pauses, personal distance, glance frequency, expressive intensity and vocal variants. Include preferences for specific innocuous activities so players can recognize individuals. A player ought to discover a favorite inhabitant without ever reading its stat sheet.

## 6. Communication and reciprocal discovery (agreed)

Seaman demonstrates the impact of a consistent personality that regards the player as an interesting subject. Adopt its reciprocal curiosity and conditional authored expression, not microphone recognition, unlimited dialogue or attendance pressure. The first encounter is the first interaction hurdle: inhabitants do not initially understand the giant, and the giant has no translation. They can react to danger, novelty and obvious physical events immediately, but shared conventions form through experience. No scripted mandatory sequence or gate preventing basic survival.

### 6.1 Signal vocabulary

| Layer | Inhabitants | Giant |
|---|---|---|
| Instinctive | Retreat, reach, startle, orient, watch, refuse | Approach, withdraw, remain still |
| Demonstrative | Point, present an object, show an empty vessel, beckon, raise palms | Offer an object, point, open palm, move an object into view |
| Learned | Greeting, request, invitation, refusal, assistance, gratitude | Meaningful repetition of recognizable gestures and object offers |

Signals are suggestions, not commands. An inhabitant can understand an invitation and decline it. Gestures must be readable at scale, with corresponding posture, gaze and vocal feedback; player gestures should be easy to detect and tolerant of imperfect tracking. Prototype prioritizes open palm, offering, withdrawing, pointing (if reliably detected), and waving; use controller/mouse equivalents and contextual cues where needed. Do not require precise arbitrary gestures, head nod detection or microphone input. Player can always choose not to engage.

### 6.2 Reciprocal association model (proposed)

Each individual has a small bounded set of associations keyed by signal, context tag and plausible intent/outcome. Store evidence counts, confidence, recency and learned valence. Context distinguishes presenting a dish when hungry from presenting the same dish as a gift. A signal event identifies sender, recipient, optional referent and time. Inhabitants choose an intention first, then select a signal from authored candidates based on expected success, familiarity and effort. The recipient may respond, ignore or refuse. Observe the response within a short bounded attribution window; reinforce associations only when an outcome plausibly matches the intention. Ambiguous or interrupted encounters are neutral rather than blindly penalized. Contradictory results gradually lower confidence. Repeated signals must not farm affinity endlessly.

Example: an inhabitant with an empty dish hopes for food. They show the dish and chirp. The giant provides food nearby. They consume or store it and associate the signal with a successful request. Another resident witnesses it and may learn the same convention. The player learns through the visible response. Over time a convention can be adopted by more individuals, but no global unlock or universal comprehension is granted. A misinterpreted signal elicits confusion, a different demonstration, a refusal or an independent alternative, not an error screen.

Prototype should prove at least two distinct requests/intentions (e.g. food and construction assistance), one giant invitation, refusals and transmission of at least one learned convention. Author a limited candidate mapping; do not attempt arbitrary symbol invention or model human language comprehension. Shared customs emerge from repeated successful uses, not a linear technology or relationship XP ladder. A designated gift/request spot or small bell may be one authored communal construction if core scope allows; elaborate pictograms and writing are later features.

### 6.3 Original spoken language

Inhabitants speak an original expressive, incomprehensible language inspired by Simlish, not actual Simlish audio or vocabulary. Use coherent phonetics, short recurring syllables and expressive intonation. Internal social actions have semantic intent (greet, share discovery, complain, comfort, request, joke, remember); audio expresses tone, not a transcript or translation. In-world conversations can be meaningful to inhabitants while remaining opaque to the giant. Direct-to-giant speech uses the same vocal palette but associations form through action. Use original prerecorded clips or licensed/generated assets with redistribution rights, variation in pitch/timing and restrained repetition. No runtime speech generation, ASR, LLM or recording of player speech. Optional accessibility descriptions of observable actions may be provided, but do not spoil the discovery by automatically translating every intention.

A sociable or confident inhabitant may naturally become an informal ambassador. This is an emergent tendency from social aptitude, temperament, trust and successful communication, not a job selected by the player.

## 7. Household economy, scavenging and discovery (agreed)

One tabletop habitat, with communal area, safe starter shelter, renewable foraging supplies, beds, storage, work area and an expedition exit. The settlement is made of oversized repurposed domestic objects. All manipulable resources are virtual, even if inspired by actual household possessions. Use a bounded logical grid/graph, designated building slots and authored affordances. No geometric interpretation of the player's furniture is necessary.

### 7.1 Objects retain identity

Do not turn paperclips into generic metal points or matchsticks into wood points. Individual objects retain their recognizable identity, location, condition, availability and permitted uses. Stacks may represent identical items while retaining their archetype; reserve and transfer them atomically. Consumable food can have quantity. Smart objects advertise only known, eligible uses; investigation can reveal others. For prototype content, the following is a proposed library, not a final art list.

| Archetype | Example uses |
|---|---|
| Crumb/berry | Eat, store, share |
| Thimble | Drink reservoir, container |
| Matchbox | Bed, storage, shelter element |
| Playing card/cardboard | Roof, wall, bridge |
| Thread/spool | Tether, pulley, table |
| Paperclip | Hook, brace, climbing aid |
| Bottle cap | Dish, table, ornament |
| Button | Wheel, decoration |
| Bead/marble | Toy, counterweight, collection |
| Pencil/matchstick fragment | Beam, bridge, tool handle |
| Fabric scrap | Bedding, curtain, shade |
| Leaf/twig | Cover, decoration, construction material |

Stations and assembled structures are separate derived entity types; reusable props and modular geometry minimize asset load. Baseline necessities renew independently of the player. Gifts are generated from a limited virtual supply/catalog or in-world tray; exact presentation TBD. No actual object tracking or consumption. Prevent resource duplication, endless gift flooding and unreachable dropped items. Keep baseline needs protected even if the player removes or monopolizes objects; replace essential shelter/food access using ordinary replenishment and fallback safety rules.

### 7.2 Authored discovery, not a research tree

A recipe is a conditional affordance: known or discoverable from objects, relevant need or goal, inventor aptitude/interest, materials, location and a bounded experiment cost. Inhabitants notice a problem, evaluate a known solution or attempt a plausible unknown use, and learn from the outcome. Successful discovery adds a known affordance/recipe to that individual's knowledge; other residents can acquire it through observation or teaching. Failed attempts may consume time or a nonessential material, never harm an inhabitant. Do not require a fixed order, generic research points, or hidden player-directed unlocks. Keep finite authored recipes and deterministic preconditions; emergence comes from different priorities, availability, order, learners and outcomes.

Candidate construction set (choose 5–8, begin with one): matchbox bed; covered card/matchbox storage; cap table/dish station; card roof or shelter extension; thread-and-paperclip hoist; spool workshop component; short card/pencil bridge; communal gift/request platform. Use overlapping requirements to create meaningful tradeoffs. One object may be repurposed, not simultaneously present in two constructions. Establish at least one object with multiple discovered uses. The player can help transport or position a large component; validate placement and allow inhabitants to accept or decline help. Construction is visibly staged: identify slot, claim task/materials, carry, place, work, finish, release. Animate work at each stage, not merely materialize a building after a timer. Exact assembly points and snap positions authored; no arbitrary structural physics.

### 7.3 Expeditions

An inhabitant chooses an expedition as a utility action, exits via a virtual path, spends bounded time offstage, and returns with an object or nothing. Probability depends on household inventory weights, aptitude, curiosity, perceived risk, equipment and community need. No real-world pathfinding or unseen injury. Baseline expeditions maintain ordinary essentials; unusual finds support optional projects. Store a pending expedition with departure/return clock, seed and result or deterministic calculation; do not reroll after save/load. Offstage expeditions use the same outcome definitions as coarse offline simulation. Failed trips generate a modest disappointment and a possible new approach or request for help, never death or permanent disappearance.

### 7.4 Household Ecology — optional personalization

Default: generic randomized household inventory; every important material remains obtainable and every baseline survival need remains supported. No questionnaire, compulsory classification form, or setup paperwork. The player can skip personalization without penalty. Experiment with optional user-provided photographs processed locally by a lightweight pretrained detector. Map high-confidence detected categories (stationery, plant, computer, craft supplies, kitchenware, games, etc.) to weighted scavenging sources, not exact spatial positions or precise models of actual possessions. Use existing virtual archetypes and optional thematic variants. Low-confidence or unrecognized images fall back to generic weights; avoid asserting that an object exists unless detection is reliable. Generic categories remain present at modest probability. No progression locks based on a household.

Feasibility experiment: benchmark a small local model on consented sample photographs (prefer synthetic/public test images first), measure recognition and time, compare generic vs personalized loot distributions. Try photo import or desktop companion during development; do not assume headset photo permissions or native camera access. If reliable and simple, expose a one-step optional import with clear permission, no cloud upload, discard raw images by default after inference, retain only coarse category weights. No face identification, text extraction, sensitive inferences or background camera access. Native PICO frame capture is a separate stretch gated on real hardware and current SDK validation. Earlier research indicated SpatialML is not supported by the emulator; do not treat a desktop detector test as proof of native camera integration. If photo feature threatens schedule or quality, ship generic objects alone. The simulation accepts an inventory seed regardless of how it was produced.

## 8. Physical interaction and trust (agreed)

Physical invulnerability, emotional vulnerability. The player may handle inhabitants voluntarily or involuntarily, but cannot cause meaningful physical harm. All consequences are brief physical reactions, temporary emotional states and learned interpersonal responses. The giant is not entitled to obedience. Respecting individual boundaries is learned, not enforced by forbidding a grab.

| Dimension of relationship with giant | Meaning / updates |
|---|---|
| Familiarity | Repeated nonthreatening presence; habituation, not necessarily affection |
| Safety | Expected physical and social comfort near hands; reduced by startling, unwanted grabs/drops; recoverable |
| Affection | Enjoyment of interaction and gifts; personal preferences and voluntary social contact |
| Reliability | Expectations that the giant responds predictably to demonstrated requests and respects refusals |

Track each dimension independently per inhabitant, with bounded changes, saturation, decay toward neutral where appropriate and positive recovery. Use observed events and personal appraisal, not omniscient global reputation. Fear/irritation can influence approach distance and participation without persistent depression or severe trauma. Communities may share stories and learned signals, but an individual's actual relationship with the giant remains theirs. Reputation inherited through culture is an initial prior, not inherited trust.

| Input | Simulation response |
|---|---|
| Observe / slow approach | Attention, habituation, greeting or withdrawal depending on context |
| Offer / move a loose virtual object | Investigate, accept, decline, share, use or ignore |
| Open palm / invitation | Voluntary approach and boarding if desired; can decline or disembark |
| Gentle touch/pat | Receptive, neutral or annoyed reaction, depending on individual and current activity |
| Involuntary grab | Explicit action allowed, reaction based on surprise, safety, temperament and prior experiences |
| Carry / release | Individual may enjoy ride, protest, signal to leave; releasing on request improves reliability |
| Drop / collision / crush | At most brief stun and reaction; recovery to valid standing location; no health loss, lasting injury or death |

Implementation: use a controlled virtual hand proxy, smoothed poses, speed, range and a small gesture state. Grab only via explicit acquisition gesture/button with forgiving target selection, not raw collision impulses. Transition character to held state, suspend navigation and release conflicting task claims. Maintain safe placement on release: animate short fall or slapstick reaction if desired, resolve to nearest safe reachable habitat slot, briefly stun and restore ordinary behavior. Never allow falling out of the world, trapped characters, permanent displacement, blocked food/shelter access or repeated stun-lock. Use cooldown and automatic safe recovery, including if tracking is lost or game closes while holding an inhabitant. Object manipulation cannot crush, injure or kill indirectly; structures may be disrupted only as reversible, manageable setbacks. No lethal hazards, injury stats or player-caused premature death. Do not require throwing motions or moving real furniture.

Seated and stationary mode; manually position/recenter habitat, bound reach comfortably, provide controller/desktop equivalents for every essential gesture. Do not rely on room mesh or passthrough collision. Optional head/hand orientation drives attention and gaze; no personal data or speech inference. Primary action execution and secondary expression can run concurrently where compatible. Provide accessible feedback such as optional names, observable action labels, audio cues, scalable habitat and input alternatives.

## 9. Time, generations and persistence (agreed)

**Unbounded elapsed time, bounded instability.** The simulation progresses while the player is absent. A month or year away may produce substantial changes, including descendants of the original inhabitants. The community is generally stable, self-sufficient and able to grow slowly where conditions allow. No maximum absence duration that silently discards elapsed time; no requirement for a background daemon or cloud service. No daily streaks, guilt trips or resentment for absence. Not a dependent pet. Returning is visiting friends and their descendants.

### 9.1 Clocks and pacing

Use a persistent wall-clock timestamp for elapsed real time and an authoritative simulation clock, independent of render framerate. Pacing remains a tuning question. Proposed: ordinary actions seconds to minutes; active work projects a few minutes; one active activity cycle roughly 20–30 minutes if useful, but biological life stages follow a slower calibrated calendar. Do not age everyone decades because active actions are accelerated. A provisional life calendar could mature a child in 30–60 real elapsed days and allow natural lifespans around 150–240 real elapsed days; test and tune so a year away can plausibly mean grandchildren rather than hundreds of generations. These are design defaults for evaluation, not locked lifespans. Prototype developer controls accelerate both clocks explicitly for tests and demonstrations; production player time cannot be farmed by repeated resets. Store last processed timestamp and clock policy version; handle clock rollback as zero additional elapsed time, never negative aging. Test clock changes, shutdown mid-catch-up, repeated loads and large jumps.

### 9.2 Offline catch-up

Use same authoritative data, rules and resource constraints at two resolutions. Active simulation selects actions, reserves tasks, navigates and animates. Offline simulation processes summarized needs, renewable supply, project progress, social events, learning and demographic transitions without navigating or rendering every step. Close active reservations safely before catch-up; resume/reconcile after it. Short absences may use coarse day-sized updates; longer absences aggregate stable periods into demographic/seasonal epochs and equilibrium transitions. The algorithm must account for the full elapsed duration rather than silently limiting progress to a day or week. Bound computation and save growth with aggregated history, bounded live population and sparse event summaries, not a cap on time. Very long absences can process major transitions statistically or in chunks with a stable-state fast path. No promise of exact equivalence to millions of active ticks; verify comparable outcomes and invariants. Atomic checkpointing/idempotence: a crash or second load cannot award catch-up twice. No network/background running required.

Offline conditions: routine survival, maintenance, modest building, scavenging, social relationships, discoveries, maturing, births and natural death can occur. No catastrophe, permanent deprivation or player-dependent task blocking. Avoid flattening all individuals into identical outcomes. Generate a small meaningful set of events since last visit, then allow inhabitants to draw attention to new projects, gifts, descendants or remembered objects when player returns. Optional chronicle/family view summarizes history; no mandatory recap or notifications.

### 9.3 Stability by design and hard invariants

Active and offline modes both prioritize needs, conserve resources, postpone nonessential work, replenish essentials, maintain safe shelter and gate births by carrying capacity. Rare material scarcity is a puzzle, not famine. Use renewable baseline sources, resource caps, safe fallback actions, guaranteed emergency access, and population control that slows growth rather than causing starvation. An initial population of four is a fixture, not a permanent size. Proposed capacity range for prototype: small (e.g. 4–8 living individuals), with room for successors. Ensure sustainable fertility and lineage overlap: reserve capacity for births/succession before a cohort reaches end of lifespan; when all eligible adults are old, schedule safe demographic transition rather than extinction. No forced player breeding, sex simulation or dependence on arbitrary pairing success. If ordinary scheduling cannot maintain minimum viable population, a last-resort abstract succession/new family arrival is a transparent design safeguard, recorded in history and tested. Prefer normal descendants; exact reproduction biology and minimum population are tunable. Guard against all residents dying in a single tick; resolve successor availability and deaths atomically. Natural death should still happen, not be postponed indefinitely by a bad population model. Model invariants apply equally to extreme offline duration and active play. If safeguards trigger frequently, fix the underlying simulation rather than hide it.

### 9.4 Inheritance and mortality

Generational, not ageless. Individuals mature, age and die naturally. Use stable unique IDs, parent/ancestor IDs, birth/death times and limited historical summaries. Four inheritance channels: biological (appearance and temperament predispositions, bounded recombination/variation), educational (skills, recipes and known object uses through demonstration), cultural (values, traditions and communication conventions), historical (stories, notable events and reputation of the giant). Learned skill is not a genetic trait. Descendants are new individuals, never replacements with copied memories or exact trust. Represent childhood and old age with simplified age data and safe shared-rig visual variants if feasible; no need for dedicated child/elder animation sets. A headless accelerated test must demonstrate actual succession and distinct descendants; visual integration can show age markers and changed individuals without bespoke cinematics.

The culture accepts mortality. Ordinary death has brief sadness followed by fond remembrance: a gathering, object legacy, small memorial or story. No prolonged grief, depression, psychological breakdown, severe injury or premature death. No graphic death animation. Record meaningful contributions and parent links; compress old branches and repeated routine events rather than retain unlimited detailed memories. Preserve a compact founding lineage/history and recent family tree, with aggregated older generations; long absence remains legible. Original inhabitants may be gone after a long break, but their descendants, artifacts, techniques and stories may remain. Individual memories of the giant are not magically passed to descendants; reputation and cultural knowledge shape initial curiosity/safety expectations only.

### 9.5 Save contract

Versioned local save: world seed and RNG state, calendar/last processed timestamp, habitat slots/objects/quantities, agent IDs and age/identity/needs/skills/preferences/known uses/memories/relationships, signal associations, community knowledge/reputation, tasks and reservations, expedition state, construction progress, population/carrying capacity, lineage and compact chronicle. Store simulation state, not engine transforms alone. Validate ranges, stable IDs, resource conservation and reference integrity on load. Restore or release claims safely; save at safe checkpoints and atomically replace prior valid snapshot. Maintain recovery backup and test corrupt/old schema handling. Dev reset only; player can explicitly choose new colony with confirmation. Photo inputs not part of save; only optional confirmed category weights. Keep data local.

## 10. Open-ended ambitions, adversity and emotional tone (agreed)

There is no win condition, campaign, score chase, mandatory quest, player XP, attendance bonus or civilization advancement tier. The colony's history is the experience. Individuals and the community generate ambitions through the same task and intention machinery. Personal ambitions include collecting an attractive object, becoming skilled, helping a companion or learning a use. Communal ambitions include constructing a shelter extension, work area, storage or communication platform. Long-term generational traditions and larger construction are future depth; prototype implements a few small personal and communal projects. An ambition is a desire, not an instruction to the giant. It can be abandoned, deferred or replaced if circumstances change. Distinguish wants from survival tasks; never penalize a player for declining to assist. The game may show observable activity and an optional journal, but not an optimization checklist or compulsory mission UI.

Adversity should be solvable and recoverable: temporary scarcity of desirable nonessential materials, failed attempts, construction disruption, differing preferences and brief interpersonal disagreements, unsuccessful expeditions and mild inconvenience. Inhabitants can feel sadness, frustration, surprise and fear; these are short-lived, not debilitating clinical states. No predators, insects or other animal species in the prototype. No famine, extinction, war, serious injury, premature death or lasting harm attributable to the giant. Minor illness and property hazards are not required and are deferred rather than assumed approved. Use challenge as a source of stories, not misery. Essential infrastructure failure must have recoverable fallback. No external hazards contingent on player absence.

## 11. Implementation architecture and roadmap

**Engine recommendation (not final):** test Unity/C# using PICO's official setup path first; Godot remains allowed if its equivalent emulator deployment and hand interaction path are straightforward. Use one engine only once selected. Real hardware is unavailable as of this plan; emulator verification does not establish native tracking quality, device comfort, camera access or performance. Verify current SDK, build requirements, permissions and judging deliverables before implementation/submission. No need to buy a headset or subscriptions for the baseline. All routine inference-free simulation and saves local.

```
Data definitions (agents, affordances, recipes, signals, tasks, outcomes)
    ↓
Engine-independent simulation core + seeded random + authoritative clocks
    ↔ local save / offline demographic and economy catch-up
    ↓ events / state snapshots
Desktop behavioral laboratory and presentation adapter
    ↔ XR adapter (PICO hands/controllers, virtual placement and manipulation)
    ↔ optional photo-category provider (isolated; generic fallback)
```

Single shared logical grid/graph and discrete interaction slots. Core owns state, reservations, rules and all learned knowledge; presentation displays events and sends validated input intentions. No render physics or frame-rate dependency in decision logic. Use data definitions and stable IDs; log chosen and rejected actions, event appraisal, signal associations, state transitions and random seed. Use bounded active agents/resources/history, reusable rigs and shared props. Implement a test runner independent of headset and graphics. Profile on emulator but distinguish emulator performance from device performance. Preserve traceable AI-assisted development notes and screen recordings for potential workflow award; no runtime generative service required.

### 11.1 Phased roadmap (proposed schedule, adjustable around other projects)

Eight weeks of calendar time do not equal eight weeks of dedicated labor. Early feasibility and incremental runnable builds are more important than speculative feature breadth. Dates are suggested checkpoints, not guarantees; preserve a submission buffer and replan explicitly if a gate slips.

| Gate / target | Deliverable | Exit criterion |
|---|---|---|
| A — Dec 7–13 | Official PICO emulator build, hand/controller input, one virtual grabbable object, manual habitat placement or verified fallback | Repeatable deployment and grab/release; document SDK and hardware limitations; select engine |
| B — Dec 14–27 | Headless behavior lab, four distinct agents, needs/utility, affordances, reservations, basic task pool; save schema and clocks | Independent survival, reproducible seeds, no task/resource deadlock; inspector explains decisions |
| C — Dec 28–Jan 3 | Learned preferences, memory appraisal, four-axis giant relationship, authored communication events and original vocal fixture | Contrasting treatment changes behavior, mutual request/response works, refusal respected, one convention learned/shared |
| D — Jan 4–10 | Greybox habitat, shared rig, physical gift/pickup/release, expedition and first staged construction; expand to 5–8 constructions after stable | Observable autonomous activity, no harmful drops, real construction from intact objects; desktop interaction complete |
| E — Jan 11–17 | Coarse catch-up, demographic/inheritance model, safe successor transitions, compact history; same core in XR | 1-day to 10-year absence tests pass; saved history and descendants visible; real emulator play loop |
| F — Jan 18–24 | Integrate, refine readability and character animation, audio, onboarding, accessibility, reliability; photo experiment only if core passes | Stable integrated run and unfamiliar tester observations; freeze scope and document limitations |
| G — Jan 25–Feb 1 | Bugfix, validation, demo capture, package, rules check and submission | Submission-ready build and video before deadline; no speculative features in final buffer |

Prototype gate B can run in parallel with A after platform constraints are known. Introduce time model and save schema early, not at E from scratch. Test core systems in thin slices; don't attempt all character art or every recipe before one complete loop. If a deadline slips, reduce visual variations, recipe variants and polish extras first; optional photo/native camera features are first cuts. Do not silently remove generational continuity, physical invulnerability, autonomous communication or absence safety; seek owner approval if a locked feature is at risk. No code, assets or submission produced by this GDD itself.

### 11.2 Handoff for coding agent

First task: inspect official PICO setup, establish a minimal working sample and record exact versions; deliver an engine recommendation based on verified emulator results. Then create repository structure with pure sim module, tests, data-driven definitions, presentation and platform adapters, developer inspector, versioned saves, and README with build/run instructions. Make each gate reviewable with a small reproducible demo and automated test report. Use placeholders with clear IDs; do not lock visual species details or spend asset credits yet. Avoid secrets/paid services and record licenses for third-party assets. Do not introduce unapproved features, dependencies, model usage or account costs. Include known issues and differences between desktop and actual PICO emulator tests.

## 12. Behavioral laboratory and acceptance criteria

Developer-only inspector: select agent and view identity, needs, personal drive/value fit, available/rejected candidates and score breakdown, primary/secondary action, reservations, emotion, memory appraisal, giant relationship dimensions and signal association confidence. View task pool, household inventory weights, recipe knowledge, expeditions, resources, calendar, lineage, carrying capacity, equilibrium/safety fallback counters. Inject gifts, approach speeds, requests, drops, shortages, failed construction, time jumps and observation events; replay seeds; pause/step/accelerate; export anonymized logs. Automated tests run without renderer. Proposed quality thresholds below are acceptance targets, not measured performance.

| Test | Acceptance target |
|---|---|
| Autonomy | Across at least 20 seeds and extended active simulated days, baseline community reliably meets needs, scavenges and completes communal work without any giant; no persistent starvation or dependency. |
| Individuality | Different profiles produce measurably different tendencies under same opportunities, but none is locked into one job; unfamiliar observers recognize differences. |
| Learning | Repeated safe vs intrusive experiences change future behavior, identical starting profiles diverge, recovery possible; values may counter temperament; no omniscient learning. |
| Communication | At least two request types and one invitation demonstrate different intentions; successful response reinforces association; wrong response can produce another attempt or refusal; witness learns one convention; no mandatory speech or tutorial checklist. |
| Reciprocity | Inhabitants initiate interaction without prompting; can refuse gifts or boarding; familiarity/safety/affection/reliability diverge; no colony-wide automatic trust. |
| Coordination | Task and object reservations prevent duplication; interrupted/dropped/invalid targets release claims; deterministic seed replay reproduces outcomes. |
| Construction | At least one object has multiple meaningful uses; staged delivery/assembly, discovery and learning are visible; player can optionally help; 5–8 authored construction targets in locked scope. |
| Scavenging | Independent expeditions yield recognizable virtual objects; failures are recoverable; generic inventory supports full baseline; photo personalization remains optional and never gates gameplay. |
| Physical safety | Voluntary and involuntary handling, drop from simulated maximum height, tracking loss, collision/crush and repeated handling all recover safely; only temporary stun/emotion; no permanent physical harm, death, lost agents or stuck reservations. |
| Offline continuity | Save/load with 1 day, 1 month, 1 year and 10 years (multiple seeds); elapsed time represented, stable population, meaningful differences and descendants; no catastrophe or absence resentment; repeated loads cannot double-count elapsed time. |
| Generations | Natural deaths, successors and inherited traits/knowledge distinct from individual trust; life history preserved in compact form; stable carrying capacity and no extinction, even when cohort ages coincide. |
| Robustness | Extreme clock jumps, rollback, interruption during save/catch-up, corrupt references and depleted nonessential materials handled safely; fallback events traceable, not silently masking recurring failures. |
| XR | Repeatable emulator build, habitat position, offer, grab, pickup/drop and accessible alternatives; no required room mapping; record real-device gaps. |
| Emotional appeal | Several unfamiliar testers can identify individuals by behavior, describe a meaningful encounter, and report whether they developed a favorite; qualitative evidence, not proof from small sample. |

Run unit tests for utility scoring/filters, reservation lifecycle, learning bounds, signal attribution, object accounting, save migrations, catch-up idempotence, fertility/capacity transitions and safety invariants. Run integration and soak tests with no giant, overgenerous giant, intrusive giant, interruption, no available preferred objects, competing tasks and large time jumps. Compare statistical active vs offline behavior at manageable durations and inspect divergent distributions. Record runtime/memory and save size during long absence tests; set a reasonable catch-up latency target after profiling, do not promise infinite work in constant time. Track fallback frequency and improve ordinary stability. For XR, repeat critical interactions with emulator hand tracking and controller fallback where supported. No fake pre-scripted behavior passed off as autonomous.

**Minimum viable magic:** a little person notices a gift, interprets it, chooses what to do, carries it away and eventually uses it in a surprising but authored-possible way. Later they recognize the giant and approach voluntarily. Extend this demonstration with another inhabitant's different reaction, a request learned through a response, an autonomous construction, safe handling, and a developer-accelerated long absence showing a continuing family history. A short competition video can show those behaviors as a cohesive story, distinguishing accelerated demonstration from actual default pacing.

**Go / revise:** platform smoke test must establish a usable implementation path; core must demonstrate independence, visible individuality, reciprocal communication and safe persistent community. If quality fails, narrow optional breadth and repair core before spending on art or stretch integrations. If no acceptable emulator path exists, pause and reassess engine/competition viability rather than falsely claiming native functionality.

## 13. Remaining implementation decisions (not reopened design philosophy)

The major gameplay philosophy is locked. Still to decide: exact species name, art reference sheet, scale and palette; engine after Gate A; precise data ranges, utility weights and gestures after lab/emulator tests; construction asset list and object gift interface; age/life/calendar rates and demographic mechanics after soak tests; audio phonetics/voice casting and licensing; presentation of chronicle and accessible signals; photo detector and input mechanism only if time allows; competition build rules and hardware validation. These are design/implementation refinements, not permission to add complexity. Keep the owner informed of material tradeoffs before changing scope.

## 14. Research foundation and technical references

These references establish precedents and inspire adaptations; the system proposed here is not an assertion that any one reference implemented it in this form.

- [Forbus & Wright — Some Notes on Programming Objects in The Sims (2001)](https://users.cs.northwestern.edu/~forbus/c95-gd/2001/Programming%20Objects%20in%20The%20Sims.pdf): object advertisements and motive-driven behavior.
- [Richard Evans — Modeling Individual Personalities in The Sims 3 (GDC 2010)](https://www.gdcvault.com/play/1012450/Modeling-Individual-Personalities-in-The): individual motives, personality and utility selection.
- The Sims 4: compatible concurrent interactions inspire a deliberately reduced primary/secondary behavior system.
- [Creatures: Entertainment Software Agents with Artificial Life (1998)](https://doi.org/10.1023/A:1010042522104): adaptive artificial life, learning, heredity and development; do not replicate full neural/biochemical architecture.
- Black & White: embodied feedback and trainable behavior; adapt into reciprocal relationships rather than obedience.
- [Tarn Adams — Characterization and Emergent Narrative in Dwarf Fortress (2021)](https://doi.org/10.1515/9783839453452-007): values, personality, experience and emergent narrative.
- RimWorld / Oxygen Not Included: autonomous task selection, coordination and urgency; replace player-set work priority with internally generated opportunities.
- Chao Garden: developmental variation and visible distinctive preferences; attachment does not require maximal simulation complexity.
- [Generative Agents: Interactive Simulacra of Human Behavior (2023)](https://arxiv.org/abs/2304.03442): observation, reflection and planning as behavioral continuity; use bounded conventional systems instead of LLMs.
- [Yoot Saito — Seaman Classic Game Postmortem (GDC 2017)](https://www.youtube.com/watch?v=j4VSUs9VTvw), [2019 creator interview](https://www.gamedeveloper.com/design/20-years-after-i-seaman-i-saito-reflects-on-creativity-and-making-new-strange-things), [2017 postmortem coverage](https://gamesbeat.com/yoot-saito-tells-how-he-designed-the-quirky-seaman-for-segas-dreamcast/): consistent characterization, conditional authored response, reciprocal attention and an independent creature's point of view.
- [PICO Space Program official rules](https://pico-space-program.devpost.com/rules), [official setup](https://picospaceprogram.com/), [PICO emulator hand tracking](https://developer.picoxr.com/document/spatial-toolkit/emulator-handtracking/), [PICO OS 6 FAQ](https://developer.picoxr.com/document/discover/faqs-for-project-swan-and-pico-os-6/): current competition deadline and emulator/engine paths; verify implementation specifics before production.

- [PICO developer documentation](https://developer.picoxr.com/) — consult current emulator, SecureMR/SpatialML and camera permissions guidance before attempting native capture. Photo personalization is a new proposed experiment; prior discussion identified emulator limitations, not a successful integration. No new platform verification was performed in this revision.

*No software has been built or tested by this document. The research references are carried forward from v0.1; technical capabilities, deadline and exact competition requirements must be rechecked when implementing. Tuning, candidate content, algorithm choices and suggested milestones remain subject to playtesting and owner review.*
