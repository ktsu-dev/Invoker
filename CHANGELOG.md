## v1.6.4-pre.2 (prerelease)

Changes since v1.6.4-pre.1:

- Bump Polyfill from 12.1.0 to 12.2.0 (dependabot[bot])
- Pin ktsu SDKs to one version (github-actions[bot])

## v1.6.4-pre.1 (prerelease)

Changes since v1.6.3:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.6.3 (patch)

Changes since v1.6.2:

- Catch only what the demo throws in DemoTests [patch] (Claude)
- Keep the demo's owner-thread calls on the owner thread [patch] (Claude)
- Re-peek both queues before every item a pump runs [patch] RunPendingWork peeked both queue heads once, then re-peeked only the queue it had just taken from. An item that changed the other queue while it ran left the outer pump holding a stale head. A nested DoInvokes ran that head itself, and the outer pump then dequeued and dropped the next item and ran the stale one a second time. When the dropped item was an Invoke, its caller blocked until Shutdown. A Shutdown called from queued work emptied both queues, but the outer pump still ran the action it had peeked. (Claude)

## v1.6.3-pre.1 (prerelease)

Changes since v1.6.2:

- Bump Polyfill from 12.0.0 to 12.1.0 (dependabot[bot])

## v1.6.2 (patch)

Changes since v1.6.1:

- Allow the producer's one in-flight submission in the pump-bound test [patch] (Claude)
- Defer a failure raised inside a BeginInvokeFailed report to the next pump [patch] (Claude)
- Add Invoke(Func\<Task\>, CancellationToken) and Invoke\<T\>(Func\<Task\<T\>\>, CancellationToken) [patch] (Claude)
- [patch] Bound each DoInvokes pump by one submission number, not two queue counts (Claude)

## v1.6.1 (patch)

Changes since v1.6.0:

- ci: call the shared Update SDKs workflow instead of the inline script (#119) (matt-edmondson)

## v1.6.1-pre.2 (prerelease)

Changes since v1.6.1-pre.1:

- Bump Polyfill from 11.4.5 to 12.0.0 (dependabot[bot])

## v1.6.1-pre.1 (prerelease)

Changes since v1.6.0:

- Bump the microsoft group with 1 update (dependabot[bot])
- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.6.0 (minor)

Changes since v1.5.0:

- Keep every inner exception when an async delegate's task faults with several [patch] (#110) (matt-edmondson)
- Release blocked Invoke callers with a cancellation token or Shutdown [minor] (#112) (matt-edmondson)
- Queue an owner-thread TryBeginInvoke for the next pump while DoInvokes runs [patch] (#114) (matt-edmondson)
- Report an owner-thread TryBeginInvoke failure instead of throwing it to the caller [patch] (#99) (matt-edmondson)

## v1.5.2-pre.2 (prerelease)

Changes since v1.5.2-pre.1:

- Bump MSTest.Sdk from 4.5.2 to 4.5.3 (dependabot[bot])

## v1.5.2-pre.1 (prerelease)

Changes since v1.5.1:

- Bump the microsoft group with 1 update (dependabot[bot])
- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.5.1 (patch)

Changes since v1.5.0:

- Report an owner-thread TryBeginInvoke failure instead of throwing it to the caller [patch] (#99) (matt-edmondson)

## v1.5.0 (minor)

Changes since v1.4.0:

- Name the ValueTask overloads InvokeValueTask and InvokeValueTaskAsync (#97) (matt-edmondson)
- Raise each BeginInvokeFailed failure to every subscriber, even after one throws [patch] (#101) (matt-edmondson)
- Hold the owner thread, not its ID, so a reissued ID isn't the owner [patch] (#104) (matt-edmondson)
- Move the caller's code after an async delegate's await off the owner thread [patch] (#105) (matt-edmondson)
- Document TryBeginInvoke instead of the BeginInvoke the library doesn't have [patch] (#90) (matt-edmondson)
- Deny child attachment to the tasks Invoke queues [patch] (#93) (matt-edmondson)
- Regenerate CompatibilitySuppressions.xml after the Polyfill 11.4.5 bump [patch] (#89) (matt-edmondson)
- Report every TryBeginInvoke failure when a BeginInvokeFailed handler throws [patch] (#88) (matt-edmondson)
- Wait for ValueTask-returning delegates in Invoke and InvokeAsync [minor] (#87) (matt-edmondson)
- Throw ArgumentNullException from InvokeAsync at the call site [patch] (Claude)
- Run InvokeAsync and TryBeginInvoke work in submission order [patch] (Claude)
- [patch] Run queued Invoke/InvokeAsync work on the default scheduler, so it stays on the owner thread (matt-edmondson)
- [patch] Reject a TryBeginInvoke capacity above 2^30 with ArgumentOutOfRangeException (matt-edmondson)
- Wait for the task an async delegate returns in Invoke/InvokeAsync (matt-edmondson)
- Keep the DoInvokes comments next to the code they describe (matt-edmondson)
- Run only the work queued when DoInvokes starts (matt-edmondson)
- Move CI onto the shared ci-shared.yml pipeline (Claude)

## v1.4.4 (patch)

Changes since v1.4.3:

- Throw ArgumentNullException from InvokeAsync at the call site [patch] (Claude)

## v1.4.3 (patch)

Changes since v1.4.2:

- Run InvokeAsync and TryBeginInvoke work in submission order [patch] (Claude)

## v1.4.3-pre.2 (prerelease)

Changes since v1.4.3-pre.1:

- Bump MSTest.Sdk from 4.4.1 to 4.5.1 (dependabot[bot])

## v1.4.3-pre.1 (prerelease)

Changes since v1.4.2:

- Bump Polyfill from 11.4.2 to 11.4.3 (dependabot[bot])

## v1.4.2 (patch)

Changes since v1.4.1:

- [patch] Run queued Invoke/InvokeAsync work on the default scheduler, so it stays on the owner thread (matt-edmondson)
- [patch] Reject a TryBeginInvoke capacity above 2^30 with ArgumentOutOfRangeException (matt-edmondson)
- Wait for the task an async delegate returns in Invoke/InvokeAsync (matt-edmondson)
- Keep the DoInvokes comments next to the code they describe (matt-edmondson)
- Run only the work queued when DoInvokes starts (matt-edmondson)

## v1.4.2-pre.1 (prerelease)

Changes since v1.4.1:

- Bump Polyfill from 11.4.1 to 11.4.2 (dependabot[bot])

## v1.4.1 (patch)

Changes since v1.4.0:

- Move CI onto the shared ci-shared.yml pipeline (Claude)

## v1.4.0 (minor)

Changes since v1.3.0:

- Raise BeginInvokeFailed directly so analyzers see it used (matt-edmondson)
- [patch] Run InvokeAsync continuations off the owner thread (matt-edmondson)
- [minor] Keep DoInvokes draining when a TryBeginInvoke action throws (matt-edmondson)

## v1.3.1-pre.1 (prerelease)

Changes since v1.3.0:

- Bump Polyfill from 11.4.0 to 11.4.1 (dependabot[bot])

## v1.3.0 (minor)

Changes since v1.2.0:

- Keep the failing delegate's stack trace when Invoke rethrows (Claude)
- Join paths instead of combining them in ProjectNamingTests (Claude)
- [patch] Rename the Sample project to Invoker.Demo (Claude)
- Gate Dependabot auto-merge on CI actually being green (Claude)
- ci: hold the blocking quality gate at the release, not at every pull request [patch] (Claude)
- ci: adopt the consolidated .NET workflow [patch] (Claude)
- ci: make the SonarQube quality gate opt in [patch] (matt-edmondson)
- ci: adopt the unified dotnet workflow [patch] (matt-edmondson)
- chore: store icon.png in LFS as .gitattributes declares (matt-edmondson)
- docs: scope build badge to the default branch (matt-edmondson)
- docs: correct README, DESCRIPTION and TAGS metadata (matt-edmondson)
- Fix build against ktsu.Sdk 2.27.0 (matt-edmondson)
- Stop Update SDKs failing when there is nothing to update (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Sync .editorconfig (KtsuTools)
- Sync global.json (KtsuTools)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- chore: update ktsu.Sdk to 2.21.1 [patch] (matt-edmondson)
- chore: remove unused SourceLink package versions (matt-edmondson)
- chore: remove SourceLink package references from projects (matt-edmondson)
- Update compatibility suppressions (matt-edmondson)

## v1.2.38 (patch)

Changes since v1.2.37:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.2.37 (patch)

Changes since v1.2.36:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.2.36 (patch)

Changes since v1.2.35:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.2.35 (patch)

Changes since v1.2.34:

- Join paths instead of combining them in ProjectNamingTests (Claude)
- [patch] Rename the Sample project to Invoker.Demo (Claude)

## v1.2.34 (patch)

Changes since v1.2.33:

- Bump Polyfill from 11.3.0 to 11.4.0 (dependabot[bot])

## v1.2.33 (patch)

Changes since v1.2.32:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.2.32 (patch)

Changes since v1.2.31:

- Bump MSTest.Sdk from 4.4.0 to 4.4.1 (dependabot[bot])

## v1.2.31 (patch)

Changes since v1.2.30:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.2.30 (patch)

Changes since v1.2.29:

- Gate Dependabot auto-merge on CI actually being green (Claude)

## v1.2.29 (patch)

Changes since v1.2.28:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.2.28 (patch)

Changes since v1.2.27:

- ci: hold the blocking quality gate at the release, not at every pull request [patch] (Claude)
- ci: adopt the consolidated .NET workflow [patch] (Claude)

## v1.2.27 (patch)

Changes since v1.2.26:

- Bump Polyfill from 11.2.0 to 11.3.0 (dependabot[bot])

## v1.2.26 (patch)

No significant changes detected since v1.2.25.

## v1.2.25 (patch)

Changes since v1.2.24:

- ci: make the SonarQube quality gate opt in [patch] (matt-edmondson)
- ci: adopt the unified dotnet workflow [patch] (matt-edmondson)

## v1.2.24 (patch)

Changes since v1.2.23:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.2.23 (patch)

Changes since v1.2.22:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.2.22 (patch)

Changes since v1.2.21:

- chore: store icon.png in LFS as .gitattributes declares (matt-edmondson)
- docs: scope build badge to the default branch (matt-edmondson)
- docs: correct README, DESCRIPTION and TAGS metadata (matt-edmondson)

## v1.2.21 (patch)

Changes since v1.2.20:

- Fix build against ktsu.Sdk 2.27.0 (matt-edmondson)
- Stop Update SDKs failing when there is nothing to update (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Sync .editorconfig (KtsuTools)
- Sync global.json (KtsuTools)
- Sync .github\workflows\dotnet.yml (KtsuTools)

## v1.2.20 (patch)

Changes since v1.2.19:

- chore: update ktsu.Sdk to 2.21.1 [patch] (matt-edmondson)

## v1.2.19 (patch)

Changes since v1.2.18:

- Bump Polyfill from 11.0.1 to 11.0.2 (dependabot[bot])

## v1.2.18 (patch)

Changes since v1.2.17:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.2.17 (patch)

Changes since v1.2.16:

- Sync .github\workflows\update-sdks.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dependabot-merge.yml (ktsu[bot])
- Sync .gitattributes (ktsu[bot])

## v1.2.16 (patch)

Changes since v1.2.15:

- Bump MSTest.Sdk from 4.3.2 to 4.3.3 (dependabot[bot])

## v1.2.15 (patch)

Changes since v1.2.14:

- Bump the ktsu group with 8 updates (dependabot[bot])

## v1.2.14 (patch)

Changes since v1.2.13:

- Bump Polyfill from 10.11.2 to 11.0.1 (dependabot[bot])

## v1.2.13 (patch)

Changes since v1.2.12:

- Bump MSTest.Sdk from 4.3.0 to 4.3.2 (dependabot[bot])

## v1.2.12 (patch)

Changes since v1.2.11:

- Bump MSTest.Sdk from 4.2.3 to 4.3.0 (dependabot[bot])

## v1.2.11 (patch)

Changes since v1.2.10:

- Bump the ktsu group with 8 updates (dependabot[bot])

## v1.2.10 (patch)

Changes since v1.2.9:

- Bump Polyfill from 10.11.1 to 10.11.2 (dependabot[bot])
- Bump the ktsu group with 8 updates (dependabot[bot])

## v1.2.9 (patch)

Changes since v1.2.8:

- Bump Polyfill from 10.11.0 to 10.11.1 (dependabot[bot])

## v1.2.8 (patch)

Changes since v1.2.7:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.2.7 (patch)

Changes since v1.2.6:

- chore: remove unused SourceLink package versions (matt-edmondson)
- chore: remove SourceLink package references from projects (matt-edmondson)

## v1.2.6 (patch)

Changes since v1.2.5:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\dependabot.yml (ktsu[bot])
- Sync icon.png (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync .gitattributes (ktsu[bot])
- Sync global.json (ktsu[bot])
- Bump Polyfill from 10.10.0 to 10.11.0 (dependabot[bot])

## v1.2.5 (patch)

Changes since v1.2.4:

- Bump the ktsu group with 8 updates (dependabot[bot])

## v1.2.4 (patch)

Changes since v1.2.3:

- Bump Polyfill from 10.8.1 to 10.10.0 (dependabot[bot])
- Bump the ktsu group with 8 updates (dependabot[bot])

## v1.2.3 (patch)

Changes since v1.2.2:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.2.2 (patch)

Changes since v1.2.1:

- Sync .github\workflows\update-sdks.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\dependabot.yml (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync .gitattributes (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.2.1 (patch)

Changes since v1.2.0:

- Update compatibility suppressions (matt-edmondson)

## v1.2.0 (minor)

Changes since v1.1.0:

- Update exception handling and method XML docs (matt-edmondson)
- Use a primary constructor in Invoker (Claude)
- Add non-blocking TryBeginInvoke and clarify threading model (Claude)
- Add TAGS.md with NuGet package tags (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Remove legacy build scripts (matt-edmondson)
- Remove .github\workflows\project.yml (matt-edmondson)
- migrate to dotnet 10 (matt-edmondson)
- migrate to dotnet 10 (matt-edmondson)
- Refactor asynchronous task execution in InvokerTests to use Thread instead of Task.Run, ensuring tasks are queued correctly before assertions. (matt-edmondson)
- Refactor project files and configurations for .NET 9 compatibility. Update indentation settings in .editorconfig, adjust .gitattributes and .gitignore for consistency, and remove deprecated polyfill code. Enhance Invoker class methods with Guard checks for null arguments. (matt-edmondson)
- Enhance .NET workflow with manual trigger support, update build steps for SonarQube integration, and improve error handling in PSBuild scripts. Adjust project files for .NET 9 compatibility and refine test cases for better exception handling. (matt-edmondson)
- Update configuration files and scripts for improved build and test processes (matt-edmondson)
- Remove Directory.Build.props and Directory.Build.targets files, delete unused PowerShell scripts, and add copyright headers to Invoker and InvokerTests classes. (matt-edmondson)
- Update project metadata and enhance documentation with detailed features and usage examples for the ktsu.Invoker library. (matt-edmondson)

## v1.1.7-pre.1 (prerelease)

Changes since v1.1.6:

- Sync .github\workflows\dotnet.yml (KtsuTools)

## v1.1.6 (patch)

Changes since v1.1.5:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.1.6-pre.1 (prerelease)

Changes since v1.1.5:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.1.5 (patch)

Changes since v1.1.4:

- Remove legacy build scripts (matt-edmondson)

## v1.1.4 (patch)

Changes since v1.1.3:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync global.json (ktsu[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync global.json (ktsu[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync global.json (ktsu[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])
- Sync COPYRIGHT.md (ktsu[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync global.json (ktsu[bot])
- Sync COPYRIGHT.md (ktsu[bot])

## v1.1.4-pre.7 (prerelease)

Changes since v1.1.4-pre.6:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])

## v1.1.4-pre.6 (prerelease)

Changes since v1.1.4-pre.5:

- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.1.4-pre.5 (prerelease)

Changes since v1.1.4-pre.4:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.1.4-pre.4 (prerelease)

Changes since v1.1.4-pre.3:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.1.4-pre.3 (prerelease)

Changes since v1.1.4-pre.2:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])
- Sync COPYRIGHT.md (ktsu[bot])

## v1.1.4-pre.2 (prerelease)

Changes since v1.1.4-pre.1:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])

## v1.1.4-pre.1 (prerelease)

Changes since v1.1.3:

- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync global.json (ktsu[bot])
- Sync COPYRIGHT.md (ktsu[bot])

## v1.1.3 (patch)

Changes since v1.1.2:

- Remove .github\workflows\project.yml (matt-edmondson)

## v1.1.3-pre.1 (prerelease)

Changes since v1.1.2:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .gitignore (ktsu[bot])

## v1.1.2 (patch)

Changes since v1.1.1:

- migrate to dotnet 10 (matt-edmondson)
- migrate to dotnet 10 (matt-edmondson)

## v1.1.2-pre.4 (prerelease)

Changes since v1.1.2-pre.3:

- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])

## v1.1.2-pre.3 (prerelease)

Changes since v1.1.2-pre.2:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.1.2-pre.2 (prerelease)

Changes since v1.1.2-pre.1:

- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.1.2-pre.1 (prerelease)

Changes since v1.1.1:

- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .editorconfig (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync .runsettings (ktsu[bot])

## v1.1.1 (patch)

Changes since v1.1.0:

- Refactor asynchronous task execution in InvokerTests to use Thread instead of Task.Run, ensuring tasks are queued correctly before assertions. (matt-edmondson)
- Refactor project files and configurations for .NET 9 compatibility. Update indentation settings in .editorconfig, adjust .gitattributes and .gitignore for consistency, and remove deprecated polyfill code. Enhance Invoker class methods with Guard checks for null arguments. (matt-edmondson)
- Enhance .NET workflow with manual trigger support, update build steps for SonarQube integration, and improve error handling in PSBuild scripts. Adjust project files for .NET 9 compatibility and refine test cases for better exception handling. (matt-edmondson)
- Update configuration files and scripts for improved build and test processes (matt-edmondson)
- Remove Directory.Build.props and Directory.Build.targets files, delete unused PowerShell scripts, and add copyright headers to Invoker and InvokerTests classes. (matt-edmondson)
- Update project metadata and enhance documentation with detailed features and usage examples for the ktsu.Invoker library. (matt-edmondson)

## v1.1.1-pre.2 (prerelease)

Changes since v1.1.1-pre.1:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .editorconfig (ktsu[bot])
- Sync .runsettings (ktsu[bot])

## v1.1.1-pre.1 (prerelease)

Changes since v1.1.0:

- Sync .editorconfig (ktsu[bot])

## v1.1.0 (minor)

Changes since v1.0.0:

- Add LICENSE template (matt-edmondson)
- Update changelog script to include additional version check for the initial version (matt-edmondson)

## v1.0.1-pre.2 (prerelease)

Changes since v1.0.1-pre.1:

- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])

## v1.0.1-pre.1 (prerelease)

Changes since v1.0.0:

- Update changelog script to include additional version check for the initial version (matt-edmondson)

## v1.0.0 (major)

No significant changes detected since v0.0.1.

## v0.0.1 (patch)

- Update changelog script to include additional version check for the initial version (matt-edmondson)
- Update Sample.csproj to executable output type (matt-edmondson)
- Update sample project file to disable packing (matt-edmondson)
- Remove exclusion of LICENSE.md from project (matt-edmondson)
- Update README.md for ktsu.Invoker usage examples (matt-edmondson)
- Fix DoInvokesSameThreadShouldExecuteAllTasks test (matt-edmondson)
- Update README.md with improved usage examples (matt-edmondson)
- Initial commit (matt-edmondson)

