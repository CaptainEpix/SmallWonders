# Gate B finalization · December 20, 2026

**Owner accepted.** Production on main uses B2 identity, bounded memory, learning, appraisal and directional relationships with corrected B2.1 OpenIdle. B2.2 is complete diagnostic research. The optimization phase is closed. No B2.3, C implementation, speech integration or asset acquisition is authorized.

## Integration and provenance

The repository was clean and synchronized at 423e41809f3fe96c32a9dfd2911b55db88c3d330. Both remote research tips were already ancestors of main. No additional branch merge or history rewrite was needed. Final verification commit 00ad6024a9b6ecd7fa6ae6146c6747c728f56168 adds a headless guard and evidence. The documentation commit containing this file completes the handoff.

|Preserved checkpoint|Commit|
|---|---|
|B1.1 implementation|901d970ae22d4acd69d22805abedbc1bca33e2ad|
|Original B2|a19ac19e98084b87e7b5ec804f450feff7b2e337|
|Accepted player source and corrected per-partner refusal|df1e02d7650a3f526f3697d82cb9289bcc6cbc9f|
|B2.1 report and independent confirmation|d643d24275477a97662143e401b1d7910c7c74b6|
|B2.2 including recovered reference review|423e41809f3fe96c32a9dfd2911b55db88c3d330|

The [GDD](Design/Small_Wonders_GDD_v0.2.md) records the decision. The [TDD](Design/Small_Wonders_Behavioral_Simulation_TDD_v0.1.md) describes the conditions. After its initial commitment, generic Idle may yield to an accepted approach. Deliberate solitude and named activities remain protected. A recipient may decline independently. An explicit refusal blocks only that initiator's retries to that recipient for one simulated minute. Failed willingness and interruptions earn no completion relief or relationship credit. Only actual completions grant these benefits. Different initiative rates and occasional loneliness are compatible with autonomy.

### Research boundary

[Core](../Assets/SmallWonders/Core/SocialOpportunity.cs) initializes OpenIdle, with an assembly-internal setter. No Unity source assigns another policy. No player control, content setting or loader selects one. Remember, Combined, Original and Selection branches remain in shared source for reproducibility. Their selection, checkpoint experiments and audit implementations live under Headless outside Unity. Player preprocessing disables lab overrides and unimplemented partial audit calls compile away. Extended Pause exists only in the .NET experiment. Preserve these boundaries. Future changes inside Core must not introduce another policy assignment. The new default-versus-explicit test compares state and event digests after 6,000 ticks.

Retain [B2](B2-results.md), [B2.1 trials](B2.1-results.md), [B2.2 and recovered research](B2.2-results.md), [paired tails](../Evidence/B22/pairs.csv) and original fixtures. B2.2 Pause reduced refusals but also reduced total relief and Tern's contacts. Approval leaves the shorter suppression in place. Pip's adverse episodes remain in the record. The owner-supplied reference ZIP is preserved locally in ignored Evidence/Raw/GateB, outside the player and Git. Keep that archive with private portability materials when transferring machines. Its digest, reproduction script and [fixture checks](../Evidence/B22/reference.txt) are versioned.

## Final verification

* **Headless .NET** — [run](../Evidence/GateB/run.txt), [social checks](../Evidence/GateB/social-tests.txt), [identity and restoration](../Evidence/GateB/identity.txt), [activities](../Evidence/GateB/b11-activities.json). B01–B09 and B1.1 passed. The 20-seed, ten-cycle survival suite passed. Archived comparisons preserved project completion across 160 runs. B08 recorded 96 autonomous chats, 59 asymmetric pair occurrences and 22 witnessed discoveries. Stale targets, repeated and independent refusals, deliberate solitude, emergency cancellation, restoration, event parity and memory bounds passed. All 432 B2 preservation records and 80 historical run comparisons matched.
* **B10** — [measurements](../Evidence/GateB/performance.json). Release, 57,600 ticks with four/eight agents took 0.84/1.88 seconds against the 60-second target. Process CPU 18.45/33.64 µs per tick, managed allocation 35,487/102,744 bytes per tick, checkpoints 73,946/137,665 bytes. Episode cap 32, event ring 512. Allocation churn still merits profiling before scaling.
* **Unity Editor** — [operations and outstanding checks](Unity-operations.md). Live identity, hierarchy, compilation, console and reversible selection verified. Existing passing B2.1 EditMode and PlayMode reports rechecked. No fresh Unity suite or build was necessary.
* **Windows Mono** — retained Builds/B21-Final-Desktop/SmallWonders.exe verified against the recorded executable digest. The archived player passed both fixtures. Its live export replayed again on .NET. No fresh desktop launch. Retain the [historical shutdown issue](IMPLEMENTATION_STATUS.md).
* **Android IL2CPP emulator** — retained Builds/PicoB21-Final/SmallWonders-B21.apk digest, both player fixtures and [XR runtime report](../Evidence/B21/Android/runtime.json) verified. The archived live export replayed again on .NET. No fresh emulator run.
* **Physical PICO** — outstanding. Editor and emulator checks cannot establish tracking quality, interaction, comfort or on-device performance.

[Full hashes and artifact sizes](../Evidence/GateB/platforms.txt) exactly reproduce [B2.1 verification](../Evidence/B21/verification.txt). Assets, Packages and ProjectSettings have no changes from df1e02d. Retain the existing qualified builds. For a repeat use a new SMALL_WONDERS_EVIDENCE directory and run dotnet run --project Headless -c Release -- with each of all, b11, b2, b21, bench and replay followed by each B21 fixture or live export path. Run python Tools/VerifyB21.py with and without --baseline. Compare the latter output with Evidence/B21/verification.txt before claiming artifact identity.

## Deferred observation questions

Observe in a richer expressive habitat before proposing any change. These questions authorize no experiments.

1. Do repeated invitations feel irritating once voiced and animated?
2. Can observers see inhabitants respecting each other's boundaries after a decline?
3. Would graded, decaying directional response history improve plausibility? Compare the archived Pause result with SocialOpportunityPolicy before proposing it.
4. Can quiet companionship and nonverbal attention carry some of the social meaning of conversation? Review SocialContinuityPolicy without equating individual Quiet with a shared act.
5. Do Pip's adverse periods on 31008 and 31019 look believable in context?
6. Does the utility cutoff suppress a meaningful choice when a resident genuinely wants company?

[Milestone C proposal](Milestone-C.md) awaits owner review.
