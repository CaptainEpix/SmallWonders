# Scope and authority

The owner explicitly authorized B0 then B1, conditional on B0 verification. The GDD is design direction; the TDD supplies tunable technical defaults. Document descriptions of B2/C/D/E are future contracts, not authorization to implement them.

Desktop-only Unity 6000.6.12f1; URP template 17.2.6, URP 17.6.0. No cloud link, telemetry, paid assets or XR packages. Minimal bootstrap overrides generic new-project skill defaults. Official project CLI 1.3.0 checked current. Project-scoped Pipeline 1.1.0 supports inspection; global MCP remains pinned to Cup Toss.

The first create extracted the template but compilation failed because the new editor builder lacked an explicit URP assembly reference. That reference was corrected in a separate Editor assembly. ProjectVersion.txt was restored to the exact installed version after the interrupted create. No user project was overwritten.

Existing .NET 10.0.402 is used only as an optional fast runner linking the exact Core source; Unity remains the shipping compiler. No second simulation implementation or new toolchain was installed. Full save codec, life/offline processing, learning and physical/giant controls are deferred to their specified later checkpoints.
