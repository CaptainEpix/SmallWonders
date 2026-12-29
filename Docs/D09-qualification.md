# SW-V01 · Native adult integration

December 29, 2026 · D09 engineering record · [Owner playtest](D09-playtest.md) · [Verification](../Evidence/V01/verification.txt)

## Receipt and custody

Verified the clean relocated checkout at `C:\Magic Wand\Projects\Small Wonders`, CaptainEpix/SmallWonders, local and remote main at df8ff2c3dd0fe042af64c172d7c665f5a04db104 (PR #8). Preserved the pre-existing analyzer stash 932df5fce5f03e277973cb0652104c4ae660c8de. The Editor reproduced that same path edit. Excluded generated changes. Reviewed implementation status, Unity operations and addendum, canonical GDD/TDD, shared presentation, D07/D08 qualification and playtests, Library design snapshots, anatomy decisions, December 20 owner evaluation, backlog and v1.9 character portability contract.

Recovered the project's existing v1.9 ZIP in the Small Wonders Library Archive, Root_Exports. All 796 entries passed its verifier, zero extras. The v0.15.3 LivingPopulationReference contains the corrected adult, unlike the earlier Tripo 02D/02E pilots. The 63-pivot hierarchy, four influences, inherited fit, wardrobe, eye sockets and ocular geometry, sampled skin matrices and palettes come from that reference. The NPZ confirms the skeleton lineage. The retained Veluni v0.7 document covers language. Anatomy follows the handoff's three fingers plus thumb and three toes, without remeshing. The December 20 acceptance concerns research appearance and growth only.

This is an internal derivative of existing project research. The archive includes AI-assisted Tripo work. No new service calls for asset generation, uploads for generation, procurement, new terms or spending. Publisher entitlement, attribution, AI-use conditions, company transfer and redistribution remain unresolved. Keep the archive, staged files, generated assets including metadata, screenshots, videos and builds private. Public Git carries the importer, integration, hashes and non-art results only. Keep a private copy of the bake alongside the authorized master. Do not infer permission to publish from a successful import.

## Rebuild on an authorized workstation

Use Node 24, Python 3.12 and the existing Unity 6000.6.12f1 installation. Run from the relocated project root with the Editor closed and an empty private destination. Skip extraction and baking if already populated. Preserve previous versions separately before any rebake.

```powershell
. 'C:\GameDev\SpaceProjectPICO\SpaceProgram\Enter-SpaceProgram.ps1'
$u = "$env:LOCALAPPDATA\Unity\bin\unity.exe"
$zip = 'E:\My Drive\Magic Wand\Small Wonders\Library Archive\Root_Exports\Small_Wonders_Unity_Portability_Handoff_v1.9.zip'
if ((Get-FileHash $zip).Hash -ne 'B0C3D751AA4AE07A546F05853CF068A35E64BC1D183961D3CB5815646DD0E89A') { throw 'Unexpected archive' }
$raw = 'Evidence/Raw/D09'
New-Item -ItemType Directory "$raw/src"
tar -xf $zip -C "$raw/src"
python "$raw/src/SmallWonders_Unity_Handoff_v1.9/Tools/verify_v19.py"
if ($LASTEXITCODE) { throw 'Manifest mismatch' }
node Tools/StageVelunu.cjs
if ($LASTEXITCODE) { throw 'Staging failed' }
& $u run . --log-file "$pwd/Logs/V01-import.log" --timeout 900 --format json -- -buildTarget Win64 -executeMethod SmallWonders.Editor.ImportVelunu.Run
```

The offline extractor pins four source files, runs the adult fit functions only, and writes the four models to ignored scratch. No browser policy, infant, voice or second world enters the player. The data is indexed binary arrays, not an import-ready FBX. The Editor converts those arrays to ordinary Unity meshes, bind poses, AnimationClips, a shared AnimatorController, materials and prefabs under `Assets/SmallWonders/Content/Resources/Velunu`. The [bake hashes](../Evidence/V01/bake.sha256) identify this local output. Unity-generated GUIDs can vary on a fresh bake.

The importer reflects X, retaining Y up, Z front and anatomical left. It reconstructs each posed world matrix from skin × bind, then takes the transform relative to the posed parent. Mesh and clock data use the same basis. The 17 frames per loop give 2 s idle and 1 s walk. The original adult has tints and vertex shades. A 4 × 19 RGBA palette texture per adult encodes them using the existing URP Lit household template, double-sided for open surfaces. These are palette textures, with no external skin bitmap. The inner scalp region uses hair tint. Some skin-colored temple locks remain.

## Live presentation

Each adult prefab is keyed to the existing ID, with fixed sample appearances for this four-person roster. No appearance record, inheritance policy or RNG changes. Missing private art falls back to the corresponding primitive. Both players continue using SettlementPresentation. Its existing roots supply position, facing, labels, targeting and offstage visibility. Reset disposes the household. Creation and removal follow the fixed roster's lifecycle. There is no dynamic population system. The native models add no colliders, root motion or gameplay callbacks. The original carry anchor remains. The animation clock follows activity speed, including zero on pause. Navigation plays walk, sleep reuses the reclining transform, other activities use idle. Props, inspector and response signs retain their meaning.

Kept the accepted habitat scale at 1.08 cells (91.8 mm at 85 mm/cell) for pointing and prop fit. The 42 mm research envelope is a separate proposal. Raised the desktop slab surface from −0.05 to zero, matching the feet and the logical grid. Native placement unchanged. Known defects include intermittent garment or furniture penetration, rigid task poses, weak hand contact, sliding and fast cell interpolation. The source loop endpoints agree numerically. No extended stall qualification. Forward eyes, visible sclera, shallow face, absent eyebrows, repetitive outfits and limited presentation differences remain. No active lid, facial or speech animation, so dynamic eye clipping is unqualified.

## Results and next review

The four residents add 137,724 triangles and 252 bone transforms. Profiler object sizes for the four meshes total 13,382,776 bytes and the four textures total 21,312 bytes. The batch timing comparison covers startup at tick zero only. Player GPU timing and draw-call totals remain unqualified. Retain full geometry until measured on a representative target. See the evidence for build details, live Windows replay, Android XR capture route, controller trial and limitations.

For D10, keep the corrected skeleton and compare fixed per-ID appearances in identical views. Prioritize the scalp boundaries, lid clearance, eye depth and clothing contrast before extending variation. Keep appearance independent of simulation randomness. Use the same motion and pointing trials to separate legibility from style. Defer stride, seated and task-specific animation work to locomotion. No D10 work started.
