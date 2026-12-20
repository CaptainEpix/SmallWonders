# Scope and authority

## Current authority · December 20, 2026

The owner accepted Gate B. Follow the [GDD](Design/Small_Wonders_GDD_v0.2.md), [TDD](Design/Small_Wonders_Behavioral_Simulation_TDD_v0.1.md) and [final decision record](Gate-B.md). B2.2 completed diagnosis. Leave experimental policies archived. The [C proposal](Milestone-C.md) awaits authorization. For project scope, tooling, Editor safety and procurement use [Unity operations](Unity-operations.md). Earlier records below describe their original checkpoints.

## Historical B0 and B1

The owner explicitly authorized B0 then B1, conditional on B0 verification. The GDD is design direction; the TDD supplies tunable technical defaults. Document descriptions of B2/C/D/E are future contracts, not authorization to implement them.

Desktop-only Unity 6000.6.12f1; URP template 17.2.6, URP 17.6.0. No cloud link, telemetry, paid assets or XR packages. Minimal bootstrap overrides generic new-project skill defaults. Official project CLI 1.3.0 checked current. Project-scoped Pipeline 1.1.0 supports inspection; global MCP remains pinned to Cup Toss.

The first create extracted the template but compilation failed because the new editor builder lacked an explicit URP assembly reference. That reference was corrected in a separate Editor assembly. ProjectVersion.txt was restored to the exact installed version after the interrupted create. No user project was overwritten.

Existing .NET 10.0.402 is used only as an optional fast runner linking the exact Core source; Unity remains the shipping compiler. No second simulation implementation or new toolchain was installed. Full save codec, life/offline processing, learning and physical/giant controls are deferred to their specified later checkpoints.

## B1 numeric tuning and bounded implementation choices

The first broad B1 run exposed an expedition off-by-one return boundary and an emergency test that sampled after recovery had decayed. Those were corrected and the original failing report retained. After that, seed5 produced one essential fallback at tick51828: already-fed individuals could consume food for positive value fit. Eating, resting and refuge now have an authored maximum-satisfaction precondition of650/1000. The final baseline20×10-cycle run has zero fallbacks, without changing decay rates, force-filling needs or scripting agent outcomes.

The action table also supplies the initial profiles, need rates, utility weights and secondary need effects. The first construction is a cap dish/table (a permitted B1 choice), with explicit carry/staging, checkpointed aptitude-scaled work and a real shared-meal affordance. A cap retains its object ID and becomes installed, so it cannot remain a loose admired prop or be delivered twice. Food transfer has a separate carried quantity included in the conservation ledger and returned safely on interruption.

See IMPLEMENTATION_STATUS.md for numeric simplifications, mutable-model boundary, family novelty cooldown, idle/purpose balance and all deferred systems. These are disclosed B1 review limits; they are not claimed to satisfy B2 or Gate C. No material replacement of the pure-core/adapter architecture was made.

## Tooling references used

Unity CLI skill pages: `references/projects-templates.md`, `common-workflows.md` (bootstrap), `build-run-test.md`, and `playmode-verification-loop.md`. Installed Pipeline1.1.0 documentation: `commands/scripts.md`, `commands/build-and-compilation.md`, `commands/capture.md`, and `runtime-setup.md`. UI Toolkit uses the pinned6000.6 UIDocument API and a default theme; the newer general UI skill's6000.7 defaults do not change the owner's explicit editor choice. Computer Use followed its Windows guidance/API/confirmation instructions, targeting only the new lab window.

The PCG32 published reference fixture was verified against [the official minimal implementation documentation](https://www.pcg-random.org/using-pcg-c-basic.html). No third-party character/object art was acquired; the laboratory uses authored procedural primitive placeholders and Unity's existing URP template. No paid service or runtime generative model is used.
