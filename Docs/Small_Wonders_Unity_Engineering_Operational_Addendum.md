# Small Wonders / Hidden Habitats — Unity engineering and procurement operational addendum

Status: owner-directed standing operating policy, 2026-12-19. Apply to the next appropriate production Unity engineering assignment. This is not a new milestone, a design change, or authorization to interrupt an active assignment.

## 1. Reported qualified infrastructure

The owner reports Unity CLI 1.4.0 stable at `%LOCALAPPDATA%\Unity\bin\unity.exe`, official Unity agent plugins for Codex and Claude Code, official CLI/Pipeline/package-management/Asset Library skills, project-scoped MCP through T3, and authenticated Unity Asset Library CLI 0.1.0-beta.1. Codex live Editor integration was verified in the qualification project; Claude Code live verification is deferred. Small Wonders reportedly has Pipeline 1.1.0, versus 1.2.0 in qualification. These engineering capabilities reportedly require no Unity AI subscription or paid AI credits. Verify local facts during onboarding; do not infer production qualification from the separate lab.

## 2. One-time onboarding (next production assignment)

- Identify the canonical project absolute path, Git root/branch/status, T3 project configuration, Editor version and installed Pipeline version. Preserve unrelated changes, PICO dependencies and platform integrations.
- Verify the permanent CLI and official agent skills. Assess whether Pipeline 1.1.0 meets the actual task requirements; do not upgrade for parity alone. Any justified change must be reviewed for compatibility and be independently verified.
- Register Unity MCP in the **Small Wonders project scope only**, using the permanent executable and arguments equivalent to `unity mcp --project-path "ABSOLUTE_SMALL_WONDERS_PROJECT_PATH" --cli-tools`. Resolve the actual path; do not use the placeholder literally. Do not modify global registration, unrelated T3 projects or the Unity Qualification Lab. Start a fresh agent session where needed for tool discovery.
- Verify the connected live Editor identity, canonical project path, scene hierarchy, compilation state and basic reversible functionality. Use a safe, non-destructive check; verify restoration and inspect Git/scene state afterward. Do not execute qualification replay scripts against Small Wonders.
- Update the existing repository agent instructions (e.g. AGENTS.md if used) and engineering documentation in place. Record the exact project-scoped configuration, evidence, limitations and verification steps. Avoid duplicating existing instructions or inventing configuration locations. If blocked, report the blocker and continue the primary assignment using the established workflow where safe.
- Resume the original task and honor its scope and review gates. Do not start a new qualification track or formal comparative benchmark.

## 3. Standing engineering workflow

Prefer official CLI/MCP for live scene and prefab inspection/configuration, component and asset checks, lighting/material/camera work, compilation and diagnostics, Play Mode inspection, automated tests, captures of our own content, build execution and monitoring when they offer practical advantages. Retain source editing, headless simulation and conventional batch-mode workflows where suitable. Do not add a custom adapter, parallel planner or orchestration layer without demonstrated need.

Before mutations, confirm the project and Editor identity, Git status, relevant unsaved changes and one active writer per Editor. Wait for compilation/domain reload/asynchronous completion, re-resolve object references, inspect actual error/success fields, explicitly save changed scenes/prefabs, independently verify persistence, inspect console and targeted Git diffs, and use targeted runtime assertions. Verify completed build artifacts, not merely queue acceptance or exit code. Never force-close an Editor with unsaved work.

Use the new tooling for native Velunu assembly/rig/material/animation checks, habitat and furniture assembly, lighting, UI, simulation state inspection, gameplay verification and PICO builds as those tasks enter their approved milestones. Do not alter game design, visual identity, simulation architecture or platform requirements to suit tooling. Actual target-device testing remains mandatory for headset-specific tracking, interaction, comfort and performance; Editor and emulator evidence must be labeled as such.

## 4. Standing asset procurement workflow

Consider existing authorized assets and suitable free assets before new paid/generative acquisition. Unity Asset Library is an additional discovery and acquisition channel, not a mandate to import. Prefer appropriate generic furniture, props, vegetation, prototype animations, SFX, UI assets, placeholders, materials and textures; retain bespoke generation (including Tripo) for signature Velunu and other art-direction-critical content. Use Magic Wand's Central Asset Registry for its itch.io/RUN.world holdings as that service becomes available; do not duplicate it in Small Wonders.

For each requested acquisition, search on demand with the official CLI and approved account. Verify zero price, entitlement, applicable license and AI-use restrictions, publisher, pinned version, dependencies, size and render-pipeline compatibility. Use dry-run before download/import. Stage privately outside public repositories and synchronization roots. Keep necessary source files, Unity metadata and provenance under permitted access. Never force overwrite. Verify imported shaders, materials, texture bindings, animations and runtime suitability; keep project acquisition and attribution records (source/asset ID, publisher, version, license/entitlement, date, destination, dependencies, modifications, attribution and AI-use restrictions as applicable).

Do not transmit third-party files, previews, source code or other restricted asset content to model services without established permission. Prefer local deterministic checks and human review. Do not assume personal entitlements transfer to a future company. No purchases, new subscriptions, additional legal agreement acceptance or unapproved paid generation are authorized. When terms, permissions or cost are unclear, defer acquisition and report the issue.

## 5. Reporting and continuity

Include a concise operational section in the next engineering review: onboarding status/evidence, actual useful operations, persistent configuration, blockers and workarounds, verification limitations, any asset acquisition records and recommendations grounded in real production use. Report recurring problems to Magic Wand. Do not fabricate efficiency measurements or substitute a qualification benchmark for development.

For B2.2 specifically, all existing baseline preservation, diagnosis, controlled comparison, deterministic replay, build and Gate B review requirements remain unchanged. No Milestone C or production speech integration is authorized by this addendum. If B2.2 is already running, attach this addendum to the next production assignment instead. CE-08A local character research proceeds independently. Include this policy and the resulting production configuration in the next planned canonical portability handoff revision; do not rewrite an accepted handoff in place.
