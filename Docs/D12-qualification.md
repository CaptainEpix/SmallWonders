# SW-V04 · Expressive characters and body language

January 1, 2027 · [Owner review](D12-playtest.md) · [Verification](../Evidence/V04/verification.txt)

## Receiving audit

Started on clean local and remote main at c8530148f1ef67c510b6c34da72329a336b45d1b, PR #11 in CaptainEpix/SmallWonders. Reviewed the GDD, behavioral TDD, implementation status, operations addendum, the December 20 backlog, C01a to C01g, D08 and D09 to D11 records, portability handoff v1.9 and the earlier facial, rig and speech research. Kept every earlier review build, the private character assets and the analyzer stash. No acquisition, generation, new terms, external upload or spend.

## What already existed

Nothing here needed a new facial system. The search came before any code.

| Capability | Where it was | Use in D12 |
| --- | --- | --- |
| Eight gaze targets per eye, bilinear between them | CE geometry, present in the D09 and D10 meshes but never driven | Driven separately for each eye |
| Lid targets, open to half to closed | CE, same meshes | Blink, lowered lids, tiredness, sleep |
| Jaw open, round and spread, with a small vowel table | v1.9 parts 0, 4 and 5. D09 and D10 left them behind | Staged from the archive, connected, dormant |
| Ear root and ear bend bones | The 63-bone rig | Interest, concern and a rare flick |
| Static fitted brows | D10 | Given four targets on the same forehead |
| Clips: idle and walk. A talk clip that only nods by 5° | D09 | Kept. The talk clip was not worth adding |
| Late correction with exact restoration each frame | D11 | The face joins the same pass |
| Noticing, interpreting, willingness and answering | C01c to C01f | Read, never changed |

The Animation Rigging package was considered. It would add a package and a rig-building step to a skeleton that is fitted at run time, and the D11 pass already solves the same problem. Not added.

## How attention works

* Each resident has one place to look: a person, an object, the destination, the thing in hand, a noticed point, or nothing in particular. The choice is a pure function of the world at the current tick. It reads what the resident already perceives, knows or is doing, and writes nothing.
* A glance at a peer needs Core's own visibility rule. A glance at an object also needs that resident to have perceived it. A point that was not noticed never moves a head.
* Two residents share the timing of a glance, so looks are often returned. Over the sampled households a resident was looking at a peer 14.9% of the time and 66.5% of those looks were returned. No look at a peer reached six seconds.
* The eyes move first and the head follows part of the way, by a share that differs per resident. Eyes converge on near things, up to 5° each, and stop short of their range. A small resettling about once a second keeps a fixation from looking frozen.
* The player is looked at only while a resident is answering them. Their position is taken once when the answer starts. Moving the camera does not move a head.

## Lids, blinks and brows

* A blink closes in 75 ms, holds for 30 and opens in 165. Gaps vary from about two to six seconds, with an occasional double, and differ per resident. Large gaze shifts often carry a blink. Timing comes from presentation time and the roster ID. It never draws from the simulation.
* The geometry was checked on eleven fits: four residents, four extremes of eye size and frame, and ages 7, 14 and 72. At 25 gaze directions and five closures the eye never passes through the lid. The first version failed this check by 1.2 thousandths of body height when looking up and outward. The lids are now slightly fuller, the eye stops short of the fold above, and it settles towards the middle as the lids close. This also changes the resting lid by under two thousandths.
* A person bent over work looked sinister in the first recordings: seen from above, lowered lids and level brows read as a scowl over a smile. Looking down is now mostly eyes and lids, with less head, the inner brows lift slightly and the smile eases. A lowered head should read as busy.
* Each brow raises, lowers, lifts at the inner end and knits, independently and in the inherited hair colour. A heavy fringe still hides part of the brow, most of all on Pip.

## Expressions

Relaxed, attentive, interested, pleased, uncertain, concerned, mildly displeased and tired, plus closed eyes for sleep. They combine in small amounts and ease in and out. The household uses only what Core already states: the current mood and its strength, a low rest need, the activity, and an answer the resident chose to give. No need bar is translated into a face. Weak moods do not show.

## Answering the player

Everyone who notices gives the same one-second glance at the place. Only then does anything differ.

| Core outcome | What the body does |
| --- | --- |
| Acknowledge | Looks up and dips the head once. No smile and no repeat, so it says "I saw that" and not "yes" |
| Show interest | Stays with the place, brows up, leaning in, with one look back |
| Show uncertainty | Looks between place and player, head tilted, hands half open |
| Decline | Two small slow turns of the head and a low outward hand |
| Disengage | Eyes leave first, the head follows, then back to work |
| Stay silent | The same glance, then their own business |
| Did not notice | Nothing |

The body reads only whether Core marked an answer as communicated, and which sign it was. Interpretation, willingness and reasons are never read by this code. A test varies the private reason behind a silence and finds the body identical to an ordinary moment every time. Occupied hands stay occupied: the head and face answer alone.

## Individuality

Playfulness sets how much shows and sociability how long a look is held, within about 19% and 28% of the middle. Blink rate, head share, tempo, resting mouth and brow and a slight ear asymmetry come from the roster ID. These are visual habits. None is a claim about personality, and none is saved.

## Working with D11

Order each frame is the sampled clip, D11 posture and feet, face and head, arm gestures, then the carry hold. Everything is undone in reverse before the next evaluation. With every upper-body channel busy, feet and hips moved 0.00 thousandths of a cell against an identical quiet body, walking or seated, and carrying hands moved at most 4.3, about 0.4 mm. A first version moved them 23. The trunk now yields to whatever the hands hold.

## Later speech

Three inputs, Open, Round and Spread, wait on the face component and drive the recovered shapes. Nothing writes to them outside the labelled preview. Expressions give way at the mouth while speech is active and continue at the eyes and brows. Lips, skin, mouth interior and eye sockets move together without opening a seam. Concerns for that increment: the archive has three shapes and five vowels, so consonants need either a mapping or new shapes. There are no teeth or tongue targets. Timing and audio ownership still have to be decided.

## Results

* **Authority unchanged.** Core and Headless have no source difference from D11. Twelve suites, twelve historical replays and three checkpoint continuations match D11, and expression on or off gives equal hashes, events and random state on five seeds. Test counts are in the [verification record](../Evidence/V04/verification.txt).
* **Windows.** The review player opens, runs its album, matches both fixtures and its live replay reproduces outside Unity.
* **PICO OS 6 emulator.** The ARM64 IL2CPP player renders eyes, lids, brows and mouth correctly in compositor captures at close, nearer and ordinary distance. A simulated right controller selected Pip and pointed to stool 113. Pip looked at the place, looked up, dipped the head once and kept walking, and the world reached the same hash as D11 at tick 11. Pause, 4×, 16× and the return to 1× worked. The Home prompt held input while the household carried on, and the same process recovered. The 1449-tick trace replays outside Unity.
* **Cost, in the Editor on the development PC.** The late pass for four residents has a median of 0.144 ms, of which the face is 0.060. Building a typical body takes about 40 ms against 46 in D11. Skinned meshes total 10.2 MB against 9.8. Emulator recordings ran at similar rates for D11 and D12 and say nothing about a headset.

## Limits

* A physical headset, hand input, comfort and headset frame rate are untested. So is whether anyone can read a face at the real viewing distance.
* At the ordinary habitat distance a face is only a few pixels. Head direction and posture carry the meaning there. Brows and lids are for close viewing.
* Pip's fringe covers part of the brows. Eating, working and play still use D11's simple hand poses, so gestures wait or stay with the head when hands are busy.
* Hands, cloth, collars and furniture can still intersect. At 4× and 16× looks and blinks are compressed or dropped.
* Residents look at each other because Core says they can see each other. They are not conversing, and nothing should describe it that way.
* The mouth shapes are connected but have never been driven by sound here.

## For D13, habitat presentation

Recommendations only. Nothing was started.

1. Light the places where faces rest: the table, the bench and the stools. Faces there are often in flat or downward light, and a soft key from the room side would do more than stronger expressions.
2. Keep backgrounds behind seated heads quiet and a little lighter or darker than hair, so a turning head reads as a silhouette from across the room.
3. Give objects residents already look at a clear front and a finished top, since attention now leads the eye there.
4. Match furniture height and contact to the fitted bodies. Seats, table edges and bowls are where the remaining intersections show.
5. Judge every change at the ordinary PICO distance first, then close.
