# Registry handoff

Base commit: 26772dc60a21c2ca976a0181dd03fbc5cc18484e. Implementation commit: 0b0f67c717807ccdf74220f9ca9e01c78869b0a0. Candidate version proposed: 0.26.12.2; no publishing. Resolve the final exact SHA from the PR head.

R01 canonical ID, R02 typed official metadata, R03 immutable indexed catalog, R04 static endpoint hints and migration sketch, R05 expanded console checks/documentation. Public API and migration: ../API/Registry.md.

## Provenance

Repository trees, project files and release lists inspected on 2026-12-13 via GitHub. All default branches master. Source/release evidence, not installed software:
- LavHub: src/LavHub/LavHub.csproj (Windows x64, assembly Laveyana.LavHub); LICENSE (noncommercial); README; no releases or confirmed standalone icon.
- LavPulse: samples/LavPulse/LavPulse.App.props, LavPulse.csproj and LavPulse.Android.csproj (Windows, Android, iOS, MacCatalyst; Android/Apple application ID com.laveyana.lavpulse.mixer is distinct from logical ID); LICENSE (noncommercial); release v1.26.11.03 contains Windows x64, Android and experimental Apple assets; appicon_mark.png exists.
- LavOSC: src/LavOSC/LavOSC.csproj and Directory.Build.props (Windows x64, assembly Laveyana.LavOSC); LICENSE MIT; lavosc.ico exists; no releases returned.
- Maui.UI: src/Laveyana.Maui.UI/Laveyana.Maui.UI.csproj and Directory.Build.props, MIT, release list returned v1.26.12.9 (not a claim about latest NuGet package).
- Security: src/Laveyana.Security/Laveyana.Security.csproj and Directory.Build.props, LICENSE.txt MIT, release list returned v1.2610.0-alpha.3. Existing does not imply security audit approval.
- Registry, Contracts, Authorization, IPC: respective project files declare package IDs and MIT; latter three kept Planned pending implementation. Registry Existing denotes source implementation candidate, not publication.
- LavTime repository lookup returned 404; omitted rather than inventing metadata. Agent planned in LavHub.
- README paths confirmed by repository trees. Raw icon paths also agree with LavHub/src/LavHub/AppIcons.cs. Branch links may change; no live downloads were performed. Library platform metadata left empty pending package/platform matrix verification. No confirmed Windows package IDs for unpackaged apps. NuGet.org listing was not independently verified.

## Integration contract

Canonical logical ID string, maximum 128, exact ordinal comparison, default invalid. JSON string, not a CLR object; adapters use TryParse and Value. Existing official IDs unchanged. All sorting now ordinal; consumers must not rely on previous declaration order. Default ToString now empty instead of throwing, Value still throws. No dependencies beyond net10.0. No trust, process identity, installed versions, runtime capabilities, commands, permissions, or transport ownership. Proposed endpoint names are hints only; no binding or naming negotiation claimed.

## Verification

Expanded dependency-free checks cover invalid/default IDs, equality, string and dictionary JSON round trips, unique IDs, nested-first access, immutable snapshots, lookup/filter, planned status, safe links, duplicate/override rejection and concurrent reads. Existing CI builds, runs checks and packs on Windows/Linux. Local SDK absent and container has no GitHub DNS access; build, runtime checks and pack NOT RUN locally. CI results must be inspected before merge. Cross-library integration and process-level tests belong to integration barrier; not run here. No NuGet publish or master merge.

## R06 follow-up audit (same candidate version)

Previous PR head d6c3741906efda638b99ca1df01bdb53ad666671: push and PR workflows 49101577122 and 49101580297 succeeded on Windows/Linux (restore, build, console checks, pack, artifacts). R06 adds canonical GitHub repository slug/path validation, legacy Windows metadata fallback, explicit library endpoint rejection, nullable lookup annotations, no-filter snapshot reuse and five isolated cold-start modes in CI. The LavHub migration now preserves its explicit two-product installer allowlist and current AppSpec signature; do not auto-install every catalogued application. No changes to canonical ID grammar, official component IDs, candidate version, other repositories or publication. R06 CI is required independently; no local SDK run. Resolve its exact commit from PR #1 head.

## R07 package consumer and Contracts boundary

Adds Windows/Linux CI verification of the actual nupkg and snupkg: identity, exact version, MIT license, README, assembly, PDB and no package dependencies. An isolated temporary net10.0 consumer restores only the just-built candidate from a local feed with a fresh package cache, builds with nullable warnings as errors, and executes public API, JSON wire, platform and extension checks. The SHA256 is logged per platform; packages with the same version but different commits must be distinguished by exact source SHA and artifact hash, not version alone. No publishing or version change.

Read-only comparison with Contracts master e6cf1e5bdfa9f58015d06160b65098c197e38523 (no open PR at inspection): OperationKey has separate ID/version, max 160, positive version, lowercase ASCII segments; ComponentId max 128 and no version. CommandDescriptor and KnownCommands do not yet expose a canonical target ComponentId. Ping must have explicit recipient; SetVolume target is com.laveyana.lavpulse per agreement. Contracts owns the target mapping and operation schemas; Registry must not duplicate them. Use exact wire string and ComponentId.TryParse in the eventual adapter. No cross-project dependency or new operation registry added. This comparison is not an integration test; final Contracts handoff and matching SHA package integration remain required.

R06 push and PR workflows 49101822426 and 49101827831 completed successfully on Windows and Linux. R07 new package checks require successful CI; not locally executed.

## R08 final independent-scope audit

R07 head b40b7854a506dc79c7db1b8302c053a1b65e2337: Linux package-consumer checks passed in both workflows 49101981097 and 49101987608 at initial inspection. Windows status is recorded by those runs. Reviewed canonical IDs, immutable catalog initialization, extension collision rejection, platform filtering, package smoke isolation and consumer boundary. Added host-independent Windows executable filename validation (catalog admission, not execution trust), regression checks for all original official IDs and malformed executable metadata. No new dependency, no runtime discovery, no duplicate operation catalog. CI now has a timeout to bound initialization hangs and a monthly regression schedule (first day, 03:00 UTC), in addition to push/PR/manual verification. Final R08 CI must pass before independent candidate acceptance. No benchmark or full cross-library integration was run; platform/package matrix beyond declared source metadata remains incomplete. No publication or merge; retain 0.26.12.2 and pin exact PR head for integration.
