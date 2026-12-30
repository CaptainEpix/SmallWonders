# SW-V02 · Population appearance and individuality

December 30, 2026 · [Owner review](D10-playtest.md) · [Evidence](../Evidence/V02/verification.txt)

## Receiving audit

Started on clean local and remote main at 597c277c0009ed2c948a20018f180f84a3a5b2c6 in CaptainEpix/SmallWonders. The analyzer stash at 932df5fce5f03e277973cb0652104c4ae660c8de remains separate. Verified 38 D09 bake hashes, all 796 handoff entries and both D09 player traces. Read the canonical prototype GDD and behavioral TDD, status, engineering rules, D09 importer, rig, presentation and qualification. Cross-checked v1.9 anatomy decisions SW-33/34, character contract, ART-01–04 and FACE-01–02, December 20 H02–H08, Option C, Adult Diversity, the exploratory life-stage sheet, research face and variation images and prior Windows and XR captures. The newer digit decisions take precedence over concept sketches. No change to hands, feet, bind skeleton, activity authority or targeting.

## Rebuild and custody

Use [the D09 procedure](D09-qualification.md) for the verified private v1.9 extraction and native rigs. Keep those assets in place. From the project root with the Editor closed, run `node Tools/StageVelunu.cjs --population` exactly once into an empty Population.bytes destination beside the D09 prefabs. This reads four pinned project sources and produces only numerical bind geometry, weights, alternate cuts, socket loops and shape data. The stage refuses overwrite. The original staging command still builds the D09 input. The new player falls back to D09 when the extra data is absent, then primitives without a bake. Keep all art, generated metadata, screenshots and players in private custody. No source assets in Git.

Existing v0.15.3 CE research, including earlier AI-assisted Tripo work, is being used for internal review under owner authorization. No new acquisition, generation, external model upload, spend, provider terms or SDK changes. No concrete additional restriction identified in the inspected project records. Historical provider entitlement, attribution, company transfer and redistribution clearance remain unresolved. No commercial release or public distribution implied.

## Native contract

The present Core has a stable long ID and behavior traits, without a physical genome, sex, genealogy or growth clock. The same ID denotes the same appearance across scenarios. The V02 projection uses independent numbered channels on that ID, no mutable seed or render-order dependency. All twelve visual inputs and the continuous frame parameter are presentation data. No new checkpoint fields. A future authoritative appearance record should override the projection at identity creation, with explicit version migration. Preserve existing channels for returning residents.

The offline stage reads the corrected 63-joint adult and CE09 ocular generator. Native fitting uses the source nose, flatness and chin deltas, cheek, ear and aperture fields, swatches, freckle distribution and anisotropic build. Founders use a narrower height and breadth range to keep the current cell scale. The frame field adds tapered or broader jaw and shoulders, chest depth and brow relief. The matched study holds wardrobe, hair, height and pigmentation fixed. Masculine and feminine readings are provisional and have no demographic meaning.

The catalogue has original, cropped and swept hair, original and relaxed tops, original and roomy trousers, three cloth pairs and no independently fitted accessory set. The cuts share topology and weights. Two additional dyed cloth pairs use the same palette mechanism. Selection allows repetition. No new material per part. Existing household roots, idle and walk motion, proxy switch, offstage behavior, pointing, calibration and focus gates remain in place.

## Mesh and face audit

The D09 palette already tinted both the inner scalp and the detachable hair. The base head also contains locks in the skin partition, especially in front of and behind the ears. The fitted mesh now classifies those triangles in neutral bind space. The same shape and weights continue across the seam, with separate UVs where the hair and skin swatches meet. Earlier trials bled color into ear roots, left a small high lock untinted and showed white above the lids. Checked those locations with contrasting and similar tones in the same views. The coarse silhouette and angular shirt cuffs are inherited. The comparison does not certify every possible pose or combination.

The historical eyes are depth-sampled patches over a cut socket, not rigid spheres. The stage decreases the center projection by .0062 bind units, widens the iris and narrows the exposed band. The runtime fits the outer collar to the deformed skin, shortens the hidden scleral edge and tucks the fixed lid rim into the collar. Eight gaze targets plus half and full closure use separate blend shapes. No automatic blink, animated eyebrows or speech. Static tapered brows sample the fitted forehead. The original speech source survives in the private archive. D12 still needs combined gaze, blink, asymmetry, lip and expression tests. D10 does not certify dynamic clearance.

Each actor has a single skinned renderer, 63 bones and one material using a 64 × 128 RGBA atlas. Iris color, pupil, highlight, hair, skin, subtle freckles, lip color, cloth binding and stitching share that atlas. Geometry is built at creation or explicit comparison changes, never per simulation tick. Mesh, material and atlas are released with the rig. Creation cost includes a new per-instance mesh and dormant facial targets. The old prefab resources are still available for the comparison.

## Growth and family scope

The comparison uses the research day 7, 14, 21 and late-life scale anchors, youth head, jaw and torso fields, elder cheek taper and gray ramp. It holds the pose and shows the whole lineup at common scale. The family fixture blends twelve parameters using the reference 28–72% weighting and triangular variation up to 9% of each range. Wardrobe and frame are separate projections. The pair are examples, independent of the actual household relationships. No infant mesh, cross-rig day 6–7 bridge, youth motion retargeting, caregiver behavior, birth, aging or offline policy is in this slice. Cross-rig and infant contact remain D14 questions.

## December 30 verification

The [verification record](../Evidence/V02/verification.txt) separates automated checks, native player observations and owner review. Twelve headless suites passed, the survey was byte-identical to D09, and the checkpoint exercise reproduced four appearances on each of three seeds. Unity passed 91 Edit Mode and 11 Play Mode tests. Both development players matched the 1,200 and 6,000 tick references and their live command traces replayed headlessly. The Windows recording follows ordinary activity for 18.6 seconds. In the PICO OS 6 emulator the projected controller selected Pip and the stool at normal scale. Pip noticed the point and acknowledged it. The guest trace matches D09. The XR face and body captures use the same cell scale with a temporary inspection placement. Hand data access was declined. Physical tracking and headset speed remain untested.

| Four active residents | D09 | D10 |
| --- | ---: | ---: |
| Triangles before passes | 137,724 | 137,916 |
| Skinned renderers and materials | 4 each | 4 each |
| Mesh objects in Editor, bytes | 13,382,776 | 9,796,424 |
| Palette objects in Editor, bytes | 21,312 | 265,856 |
| Twelve warm creations in the same Editor run, ms | 104.71 | 958.71 |

Active mesh sizes exclude retained D09 resources, the 2,057,876-byte input, decoded data and temporary fit buffers. Fitting has a measurable startup cost. Recheck stalls on population changes before adding a cache. Short CPU samples varied with host load. Draw and GPU counters were unavailable. The private Drive folder **D10 - Population appearance** contains the gallery, individual captures, timing-based movie, builds and review notes. Look for angular hems, the coarse brow and temple boundary and the amount of white at the eye corners. The sampled poses showed no gross garment breakthrough. Owner visual acceptance is open.

## Next review

D11 should reproduce the reported intermittent playback breakdown in a long uninterrupted native session. Log actual root distance, left/right foot plant slip, normalized clip time, activity speed, stalls, transition reasons and frame intervals for each stature. Compare turns, short paths, pause/resume and accelerated time before changing stride or cadence. Keep cell decisions authoritative. D12 should sweep independent eyelids and gaze with speech poses and test expressive brows. Owner judgment, hardware profiling and distribution clearance remain outstanding. Stop at D10.
