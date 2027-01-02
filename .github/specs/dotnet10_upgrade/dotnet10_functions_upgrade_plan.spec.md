# Azure Functions .NET 8 -> .NET 10 Migration Specification

## Trigger

**Azure Service Health advisory (Tracking ID: 0RYZ-CKZ)**:
> Support for .NET 8 ends on 10 November 2026—upgrade your apps to .NET 10.
> You're receiving this notification because you're associated with one or more Azure
> subscriptions that use .NET 8 app(s) on Azure Functions. Your Azure Function Apps will
> continue to operate, but security updates will no longer be provided.

- **Deadline**: 10 November 2026
- **Live Azure assessment**: 8 November 2026; read-only refreshes on 10, 17, 19, and 20 November and 26 December 2026
- **Spec updated**: 1 January 2027 (verification timestamps below are UTC)
- **Runway**: The support deadline has passed. The retained source apps still use .NET 8,
  but the validated .NET 10 Flex replacements are deployed. Production source starts are
  quarantined and production scheduling now belongs only to Flex; retain rollback state
  through the approved seven-day period before separately approved cleanup.
- **Affected subscription**: `e1a26719-3504-42e4-bc8c-05aa63259e4b` (Visual Studio Enterprise Subscription)
- **Status**: Repository implementation and the preflight evidence were merged in
  [PR #166](https://github.com/thrustCoder/gamer-uncle/pull/166) on 17 November 2026
  (merge commit `f0450e30cc5599b14bea45b41185b7f6b1ba31be`). Actual local host verification,
  Azure DevOps server-side preview, and a read-only preflight refresh have completed.
  Dev provisioning configuration and the deployment-guard fix merged in
  [PR #167](https://github.com/thrustCoder/gamer-uncle/pull/167) on 27 December 2026
  (merge commit `d0333c1e844a8ec2f822e11f2fae8c9c823fa1b0`).
  PRs #168-#173 completed single-operator gates, exact-artifact deployment and promotion
  fixes; PR #174 merged the production Flex infrastructure. Dev workload, restart/replay,
  payload and API validation passed. Production run 870 deployed the identical retained ZIP.
  The ranked canary `bgg-421041`, API/ETag verification and 15-minute observation passed.
  Legacy ingress/starters are quarantined in both environments; the role-scoped Flex failure
  alerts are live, and only each environment's matching Flex timer is enabled. PR #175 merged
  the production operational alignment. The approved `users/rajsin/v4.0.18` follow-up removes
  the obsolete Function metric lookup and generalizes future Flex monitoring to dev/prod.
  Merge and later legacy cleanup remain gated.

This specification establishes the proposed change, approval gates, and acceptance criteria.
Updating or approving this document does not authorize provisioning, deployment, disabling
triggers, stopping apps, changing access, or deleting resources. Those actions require separate
implementation approval.

The deadline is an end-of-support date, not an automatic shutdown date. Existing apps continue
to operate, but .NET 8 no longer receives security updates or support after that date. Continued
operation is not a reason to defer the upgrade or a guarantee of uninterrupted service.

### The good news (up front)

The email's in-process -> isolated worker migration path **does not apply to us**.
`GamerUncle.Function.BggSync` is **already on the isolated worker model**
(`Microsoft.Azure.Functions.Worker.*` packages and executable Functions host v4 configuration).
The new build SDK supplies the executable/host properties. Both assessed live apps report `DOTNET-ISOLATED|8.0`.
No in-process migration or Functions host major-version upgrade is required.

### The catch (the real work)

.NET 10 isolated is supported on Azure Functions, **but Linux Consumption does not support
.NET 10**. Live resource inspection confirmed that both apps use Linux Consumption
(`Y1` / `Dynamic`); the pipeline's `functionAppLinux` value alone does not establish their plan.
The dominant scope item is a **side-by-side migration to new Flex Consumption apps**, not just
a code/package bump or a portal runtime-setting change.

---

## Scope Summary

One Functions code project and its **two deployed Function Apps** are in scope:

| Item | Value |
|---|---|
| Function project | `services\functions\GamerUncle.Function.BggSync\GamerUncle.Function.BggSync.csproj` |
| Test project | `services\tests\functions\GamerUncle.Functions.Tests.csproj` |
| Shared dependency | `services\shared\models\GamerUncle.Shared.Models.csproj` (also referenced by the net8 API) |
| Dev app | `gamer-uncle-dev-function` (RG `gamer-uncle-dev-rg`) |
| Prod app | `gamer-uncle-prod-function` (RG `gamer-uncle-prod-rg`) |
| Pipeline | `pipelines\azure-pipelines.yml` |
| Operational dependencies | Deployment verification, function callers/keys, maintenance scripts, monitoring, and alert resource references |

`GamerUncle.Api` and `GamerUncle.Mcp` runtime upgrades are **out of scope for this change**, not
exempt from .NET 8 end-of-support. They also target `net8.0` and require separate, independently
deployable upgrade work against the same .NET support deadline. Any deferral requires explicit
risk ownership; completing this spec's migration does not make the entire backend supported.

No mobile store release, mobile version bump, API contract change, Cosmos schema change, BGG
selection change, or timer cadence change is intended. Existing supported mobile clients must
continue to work unchanged.

---

## Current State

The source runtime, running state, plan, and identity configuration below were reconfirmed on
**17 November 2026** in the advisory's subscription, following the initial 8 November assessment.
The additional preflight findings are recorded below; neither inventory nor a quiet instance
snapshot is a completed migration-readiness assessment.

| App | Region | OS / plan | Runtime | State |
|---|---|---|---|---|
| `gamer-uncle-dev-function` | West US | Linux / Consumption (`Y1`, `Dynamic`) | `DOTNET-ISOLATED\|8.0` | Running |
| `gamer-uncle-prod-function` | West US | Linux / Consumption (`Y1`, `Dynamic`) | `DOTNET-ISOLATED\|8.0` | Running |

Both apps have system-assigned and user-assigned managed identities, HTTPS-only enabled, and
client certificates disabled. Existing user-assigned identities are
`gamer-uncle-dev-function-uami` and `gamer-uncle-prod-function-uami`. The startup code selects the
identity through `AZURE_CLIENT_ID`; the replacement must preserve that configuration and verify
the identity's actual access to dependencies.

Azure CLI listed **West US** as supporting Flex Consumption and listed **.NET 10 isolated**
as an available Flex runtime there. Actual West US quota/usage evidence was subsequently obtained
through the portal, as recorded below. Operating cost, deployment permissions, complete configuration
compatibility, effective dependency access, and cutover/drain readiness remain unverified.
Identity assignments and a dated Durable status snapshot are recorded below; neither
establishes replacement access or source isolation. At assessment, the local machine had .NET 8
and 9 SDKs installed, but no .NET 10 SDK;
repository preparation subsequently used a session-local .NET 10 SDK without replacing them.

The repository changes are bounded as follows. Dependency selections below are now pinned in
the project files; local compatibility evidence does not establish deployed runtime compatibility.

| Component | Assessed baseline | Repository target | Notes |
|---|---|---|---|
| Function `TargetFramework` | `net8.0` | `net10.0` | Functions project only |
| Worker model | Isolated | Isolated | No in-process migration needed |
| Functions host | `v4` | `v4` | Do not confuse host version with .NET version |
| `Microsoft.Azure.Functions.Worker` | `1.21.0` | `2.52.0` | Verify Worker 2.x behavior locally and in dev |
| Build SDK | `Microsoft.Azure.Functions.Worker.Sdk` `1.17.0` | `Azure.Functions.Sdk/1.0.0` | Old SDK reference and SDK-supplied project properties removed |
| `...Worker.Extensions.Http` | `3.1.0` | `3.1.0` (unchanged) | Preserve HTTP request/response behavior |
| `...Worker.Extensions.Timer` | `4.3.1` | `4.3.1` (unchanged) | Preserve schedules and environment gating |
| `...Worker.Extensions.CosmosDB` | `4.0.0` | `4.0.0` (unchanged) | Verify bindings and permissions in dev |
| `...Worker.Extensions.DurableTask` | `1.1.0` | `1.21.1` | Verify serialization and orchestration behavior |
| `Microsoft.DurableTask.Client` / `Worker` | Direct `1.10.0` references | Direct references removed; extension resolves `1.27.0` transitively | Avoid overriding the extension's compatible dependencies |
| Azure SDK / Application Insights packages | Existing pinned versions | Change only where required for compatibility or a directly relevant fix | Avoid unrelated dependency modernization |
| Test project `TargetFramework` | `net8.0` | `net10.0` | Must match — a net8 test project cannot reference a net10 project |
| Test `Microsoft.Extensions.Hosting` | `8.0.0` | `10.0.14` | Aligned with the upgraded worker |
| Shared models `TargetFramework` | `net8.0` | `net8.0` (keep) | net10 function can reference a net8 lib; net8 API cannot reference net10 — so **leave shared at net8** |
| Pipeline SDK (function build/test jobs) | `8.x` build SDK | .NET 10 SDK | Keep .NET 8 available for unrelated net8 jobs |
| Deployment task (dev + prod) | `AzureFunctionApp@1` | `AzureFunctionApp@2`, `isFlexConsumption: true` | Task v1 does not support Flex |
| Runtime configuration | Legacy `runtimeStack` / `linuxFxVersion` | Flex `functionAppConfig.runtime`: `dotnet-isolated`, `10.0` | Do not configure Flex through the legacy deployment-task `runtimeStack` input |
| Hosting plan | Linux Consumption | Flex Consumption (`FC1`) | Separate replacement apps; no in-place recreation |

Source anchors: Functions project lines 4 and 21-29; `host.json` line 5; pipeline function build
job near line 161, deployments near lines 485 and 1166, and alert resource lookups near lines
956 and 1480. Line numbers describe the assessment baseline and may move during implementation.

### Repository preparation and non-mutating verification evidence

This table records the PR #166 preparation, before the separately approved dev bootstrap below.

| Area | Observed result |
|---|---|
| Tooling | Session-local .NET SDK `10.0.403`; repository NuGet feeds and machine-wide SDK configuration unchanged |
| Functions | Release build and publish succeeded; all 99 Functions tests passed |
| Generated discovery | Actual generated `IFunctionMetadataProvider` exposes all 13 functions with entry points and bindings |
| Actual local host | Core Tools `4.0.7317`, host `4.1038.300.25164`: net10 worker initialized, host `Running`, storage-backed host lock acquired, all 13 functions discovered, and all five starters confirmed disabled |
| Existing consumers | Unchanged net8 API and MCP projects built successfully; shared models remain net8 |
| Pipeline checks | All 53 existing pipeline tests passed; changed YAML parsed and stage dependency references resolved locally |
| Deployment guard logic | All 29 Azure/HTTP-mocked PowerShell scenarios passed without contacting Azure, including wrong runtime/plan, missing configuration, enabled starters, hub reuse, host errors, and incomplete discovery |
| Artifact | Actual pipeline contract/checksum scripts passed against local publish output and ZIP, including hidden `.azurefunctions` assemblies and rejection of an incorrect approved SHA256 |
| Azure DevOps preview | Pipeline `2` expanded commit `2a116348b8d85ff5a86311f83708dae0903cb5a6` successfully through the dry-run-only preview API; all 15 stages, default-off guards, three non-self-approvable approval tasks, two Flex deployment tasks, and artifact output references were checked |
| Automatic PR checks | All nine reported GitHub/ADO checks succeeded for the pushed commit, including the Functions artifact build, API/mobile/pipeline tests, and PR functional tests |
| Azure changes | None performed: no provisioning, access changes, deployment, sync starts, source changes, or cutover; cloud interactions were read-only inventory and pipeline preview |

Local host verification used a copy of the validated ZIP, an empty memory-only Azurite instance
on dedicated loopback ports, and the unique `LocalNet10MigrationVerification` task hub. No Azure
storage/Cosmos credentials or BGG token were supplied, and no function was invoked. Azurite
`3.34.0` initially rejected the storage SDK's `2026-02-06` API version; its documented
`--skipApiVersionCheck` option allowed the isolated check to complete without listener/worker
errors. This emulator compatibility option is not Azure Storage compatibility evidence. Both
temporary helper processes were stopped afterward. The verified local ZIP SHA256 is
`42701b5746ac435f37ab0be087db2dce205f08a2993bafe98e54c6e663918883`; do not substitute this local
hash for the approved CI artifact hash.

`Azure.Functions.Sdk/1.0.0` embeds generated metadata in the application assembly and enables worker
indexing; this project does not publish `functions.metadata`. CI obtains discovery evidence from
the actual generated provider through a regression test and packages it as `functions.manifest.json`.
This manifest is verification evidence, not a fabricated host metadata file. Previously generated
`publish` content is excluded from project inputs to prevent stale nested deployment files.

The only production logic adaptation is preserving the established Cosmos database/container
defaults when environment values are empty: newer .NET preserves empty values on Windows. The
configuration theories now exercise the real constructor rather than duplicating its expressions.
No function names, HTTP semantics, schedules, orchestration ordering, filters, or schemas were changed.

Both deployment opt-ins default to `false`. The shared Flex deployment template verifies the ZIP
against both its SHA256 sidecar and the current build's approved output hash. Separate named,
non-self-approvable manual gates cover dev code deployment, same-artifact dev evidence, and production
code deployment. No deployment task enables starters or starts an orchestration.

This is not a production-readiness declaration. Server-side expansion and successful build checks
do not execute the disabled deployment stages or prove deployment-time hash propagation and access.
Actual Flex deployment, real dev replay/restart, BGG/Cosmos execution, API readback, telemetry,
recovery, and cutover evidence are still pending. Local mocks, host discovery, and preview output
do not satisfy those operational gates. Existing alerts intentionally retain source-app targets
until their approved operational ownership transition.

### Read-only preflight refresh: 10 November 2026 local

The following observations were obtained without changing resources, settings, permissions, or
instance state. UTC timestamps cross into 11 November because the local assessment was in
UTC-08:00.

| Area | Observation and remaining gate |
|---|---|
| Source apps | Both remain `Running`, Linux Consumption `Y1` / `Dynamic`, and `DOTNET-ISOLATED\|8.0` in West US; neither has migrated |
| Durable snapshot | GET-only queries returned zero `Running`, `Pending`, `ContinuedAsNew`, or `Suspended` instances in both source apps, with pagination exhausted, at `2026-11-11T01:05:02Z` (dev) and `2026-11-11T01:05:15Z` (prod) |
| Cosmos recovery | Both Cosmos accounts are in West US 3 and use **Periodic**, not Continuous, backup with a 240-minute interval and Geo redundancy; retention is 8 hours in dev and 24 hours in prod |
| User-assigned identity | Both existing UAMIs have Cosmos built-in data-contributor assignments; retaining those identities does not prove access to new host/deployment storage |
| System-assigned identity | Both source system identities have Key Vault Secrets User assignments on their environment's vault; a replacement system identity will not inherit them. Production also has a Cosmos data-contributor assignment on its source system identity |
| Storage configuration | Connection-string and identity-based storage setting names coexist. The dev UAMI has no direct storage role in the retrieved assignment inventory; the prod UAMI has a blob-data-owner assignment on source storage. Do not infer queue/table or replacement-storage access from these observations |
| Quota and capacity | The generic regional App Service usage response did not establish the Flex regional memory quota; Flex capacity/quota remains an explicit unresolved gate |
| Decisions | Replacement names, new storage/deployment configuration and access, memory/concurrency/scale limits, cost, provisioning approach, owners, recovery objectives, retention, and workload/abort thresholds still require approval |

The empty Durable snapshot is **not** source isolation or a cutover drain certificate: HTTP and
timer starters have not been disabled and can accept new work. Repeat the inventory after the
separately approved pause of all five source starters, keeping orchestration/activity processing
available, immediately before authorizing any replacement write to live production Cosmos.

Periodic backup does not establish point-in-time recovery. Confirm the actual restore procedure,
permissions, achievable RPO/RTO, and selective document-repair rehearsal before any production
write. Do not silently convert backup mode or add access as part of this read-only assessment.

### Read-only refresh and proposed dev configuration: 17 November 2026 local

The source apps still report `Running`, `DOTNET-ISOLATED|8.0`, and their original Y1 plans.
Cosmos backup policies remain Periodic with the interval, retention, and redundancy recorded
above. GET-only Durable inventory again exhausted pagination and found zero nonterminal
instances at `2026-11-18T06:49:03Z` (dev) and `2026-11-18T06:49:36Z` (prod). No source starter
disable flags were present; this is not a drain certificate or permission to write.

West US currently lists .NET 10 isolated on FC1, supports 2,048 MB instances and a lowest
maximum-instance setting of 1, and has `Microsoft.App` registered in this subscription.
The generic App Service usage endpoint still does not establish Flex regional quota; do not
substitute its Y1/VM counts or the published default quota for the actual subscription limit.
The Azure MCP inventory returned no resources in this subscription context; the inventory above
was obtained through the established CLI account with the subscription explicitly selected.

The following is a **proposal**, not authorization to provision, grant access, deploy, or start
work. Recheck name availability and quota immediately before an approved provisioning operation.

| Item | Proposed dev value / boundary |
|---|---|
| Scope | Existing advisory subscription, `gamer-uncle-dev-rg`, West US; no production resource changes |
| Replacement app / plan | `gamer-uncle-dev-function-flex` / `gamer-uncle-dev-flex-plan`, FC1 and .NET 10 isolated |
| Isolated storage | New `gameruncledevflexsa`, Standard LRS StorageV2, private containers and TLS 1.2 minimum; separate deployment container and `GamerUncleDevNet10Flex` Durable hub, with no source storage reuse |
| Availability | Proposed app and storage names were available when checked; this does not reserve them |
| Capacity | 2,048 MB, maximum on-demand instances 1 per independently scaling group, zero always-ready instances; preserve current Durable concurrency initially and measure before tuning |
| Identity | Reuse `gamer-uncle-dev-function-uami` and its existing dev Cosmos/telemetry assignments; explicitly configure it for host, Durable, deployment storage, and Key Vault-reference resolution |
| Proposed new access | Storage Blob Data Owner, Storage Queue Data Contributor, and Storage Table Data Contributor scoped only to new dev storage, subject to confirming host/Durable requirements; Key Vault Secrets User for the required dev BGG secret only |
| Secret handling | `BggApiBearerToken` is a Key Vault reference on the source. Preserve the reference, not the secret value; explicitly verify the replacement's reference identity and access |
| Telemetry | Reuse `gamer-uncle-dev-app-insights`; distinguish the replacement by cloud role/resource identity. Do not retarget source alerts before approved dev cutover |
| Trigger safety | Set all five starters disabled before deploying any code; disabled code deployment does not authorize enabling a starter or running a sync |
| Provisioning | Prepare a narrowly scoped, repeatable configuration and review its changes before apply; no automatic bulk migration/copy of legacy settings |
| Remaining gates | Actual Flex quota/capacity, deployment-principal access, named independent approvers, workload inputs/limits, recovery objectives, and explicit resource/access approval; initial validation budget recorded below |

Public West US Flex On Demand prices retrieved on 17 November are USD `0.000037` per billable
GB-second and USD `0.40` per million billable executions, before discounts and excluding storage,
transactions, telemetry, Cosmos, and networking. For illustration, one 2-GB group actively
executing for one hour is USD `0.2664` before grants and execution charges; this is not a monthly
estimate or a hard spending cap. Free grants are subscription-shared and must not be assumed
available. A maximum of 1 applies per scaling group, not to the app's aggregate instance count.
Validate actual consumption before workload execution; approve ongoing operating costs before
enabling normal scheduling.

PR #166 merged at `2026-11-18T06:55:55Z`; the native merge watcher confirmed the terminal state.
The session did not self-approve or bypass GitHub rules. Future pull requests must still satisfy
recorded GitHub approval requirements; chat approval does not replace them.

### Dev provisioning preparation and approved bootstrap

The user approved the proposed dev target design and preparation only. The repeatable
configuration is `infrastructure\functions\dev-flex.bicep`. Local Bicep compilation and checks
of the compiled ARM template passed: .NET 10/FC1, the approved capacity, all five starters
disabled, identity-only new storage, dev dependencies only, and no secret-value retrieval.
The template preserves the observed dev database/container and sync-count settings. It resolves
the existing BGG Key Vault reference through the dev UAMI and proposes Secrets User only at
that secret's scope, not across the whole vault.

An Incremental ARM what-if with Provider validation succeeded against the explicit advisory
subscription and `gamer-uncle-dev-rg`. It predicted nine creates: the new storage account,
blob-service/container resources, three storage role assignments, one BGG-secret role assignment,
the FC1 plan, and the replacement app. Existing resources were ignored, with no predicted
existing-resource modification or deletion. The user committed and pushed this follow-up as
`33e743ce25bf5225f5c940be82f8d561b049d71a`; PR #167 targets `main`. It is not an amendment to
merged PR #166. A subsequent Provider-level preview of that pushed template again predicted
only the same nine creates.

What-if is a preview, not deployment or effective-access evidence. It does not confirm actual
Flex regional quota, role propagation, Key Vault resolution, host startup, CI-principal access,
or real workload behavior. The source's discovered `FunctionFlexQuota` diagnostic also returned
"Site SKU unavailable" / no Flex SKU data for the current site; no actual quota was established.
The subscription-selected quota CLI query returned `MissingRegistrationForResourceProvider`
for `Microsoft.Quota`; no provider registration or quota increase was performed. The official
[Flex quota guidance](https://learn.microsoft.com/en-us/azure/azure-functions/flex-consumption-plan#regional-subscription-memory-quotas)
allows creating an app even when quota is exhausted and exposes the quota tool through an
existing Flex app. Neither fact establishes this subscription's quota or workload readiness.

The user selected **USD 10 of additional spend for the initial dev-validation phase** as a
planning threshold, not a hard spending cap or permission to create resources. Include new
compute, storage, and telemetry consumption when tracking that threshold. No budget alert or
automated spending control has been created; ongoing operational costs remain a later decision.

The user explicitly approved an exception to the quota-before-any-apply ordering for **only an
empty, disabled dev bootstrap**: the nine previewed creates, including the four scoped access
assignments. Review costs against the threshold, recheck source configuration/name availability
and the unchanged template hash, and review a fresh what-if before applying. Use only the assessed
subscription and dev resource group, with Incremental mode; never Complete mode.

After infrastructure creation, query actual regional quota/usage using the new Flex app and
verify resource configuration and the scoped assignments. **Unresolved or insufficient quota
still blocks code deployment and workload execution.** This approval does not authorize code
deployment, starter enablement, syncs, source changes, or any production changes. Do not register
providers, request quota increases, broaden access, or clean up resources automatically.
The approved execution record is `.azure\deployment-plan.md`; the migration specification remains
the primary plan. No infrastructure has been applied at the time of this approval entry.

#### Applied bootstrap and remaining block: 17 November 2026 local

Deployment `functions-flex-dev-bootstrap-20261118` succeeded at
`2026-11-18T07:38:00Z`, correlation ID `56570a64-2496-468e-b6a3-ebea318f0103`.
The applied Bicep SHA256 remained
`36C8CBF3FFF42408201158DCB847424DAD6DED325492A43785CE0995C5543244`.
ARM operations confirmed exactly the nine approved creates plus reads of existing dependencies;
no source or production resources were modified.

Read-only verification completed at `2026-11-18T07:45:35Z`: the new app is Running on Linux
FC1 with `dotnet-isolated` `10.0`, 2,048 MB, maximum one on-demand instance per scaling group,
and zero always-ready instances. All five starter-disable flags are literal `"true"`.
Host/deployment storage uses the existing UAMI and the new account only; the hub is
`GamerUncleDevNet10Flex`. The new private deployment container, storage security settings,
three account-scoped data roles, and BGG-secret-only Secrets User assignment were verified.
The BGG Key Vault reference reports `Resolved` without retrieving or recording its value.
Effective worker access to BGG/Cosmos/storage and actual runtime behavior are not yet established.

The empty app endpoint is
[https://gamer-uncle-dev-function-flex.azurewebsites.net](https://gamer-uncle-dev-function-flex.azurewebsites.net).
Its root returned HTTP 200 and ARM function inventory returned zero functions at
`07:46:52Z` / `07:46:54Z`. These confirm an empty bootstrap, not a deployed-function readiness
check. No function code was deployed, no starter was enabled, and no sync was invoked.
The source dev app still reports Running/Y1/net8, its expected configuration, and no starter
disable flags. Production remains outside this operation.

At bootstrap, the new app's `FunctionFlexQuota` diagnostic returned **no quota information for the selected
time range**, both with its default window and an explicit expanded two-day window. Actual
West US quota, usage, and headroom therefore remain unknown; do not infer zero usage or use a
published default. **Stop before code deployment or execution** until authoritative quota
evidence is available through the Flex quota tool or Azure support. No provider registration,
quota increase, additional grants, or cleanup was attempted.

All nine reported PR #167 checks passed for `33e743c`, but GitHub review remains required.
The approval/result documentation added after that commit is local and uncommitted; it is not
yet part of the PR. Keep the USD 10 planning threshold under review: provisioned storage and
other meters can accrue cost even while no function code is deployed, and billing data can lag.

#### Browser quota and CI evidence: 19-20 November 2026 local

Read-only Browser MCP investigation used Azure Portal in the migration subscription's directory.
The dev app overview confirmed West US/Flex/2,048 MB and still showed the empty-app
function-creation screen. In **Diagnose and solve problems -> Flex Consumption Quota**, selecting
`westus` and clicking the diagnostic's **Submit** produced the subscription-specific report.
This submitted a read-only diagnostic query, not a quota-increase request.

| Evidence | Observed value |
|---|---|
| Subscription / region | `e1a26719-3504-42e4-bc8c-05aa63259e4b` / `westus` |
| Applied quota | Max Allowed Core Count `250`; Max Memory (MB) `512000` |
| Quota report timestamp (UTC) | `2026-11-20T06:29:06Z` |
| Recommendation | `No action needed. Current usage is within limits.` |
| Displayed app usage | All 24 hourly accessibility data labels report `0.00` cores for `gamer-uncle-dev-function-flex`, from `2026-11-19T06:00:00Z` through `2026-11-20T05:00:00Z` |
| Headroom boundary | The displayed historical usage is negligible relative to the 512,000-MB allowance; it is rounded hourly evidence, not an instantaneous usage measurement or reserved capacity. Refresh quota/usage immediately before approved deployment and execution |

After the sign-in handoffs on 20 November local time, selecting and applying a new
**Last 12 Hours** window reconfirmed `westus`, `250` cores / `512000` MB, and the same
within-limits recommendation. That report's quota timestamp was `2026-11-20T06:45:12Z`;
its regional chart covered `06:45Z` through `18:25Z`, and all 12 displayed hourly app
samples from `06:00Z` through `17:00Z` were `0.00` cores. These are still sampled values,
not instantaneous capacity. Merely clicking **Refresh** had retained the earlier window;
select a newly ending time range and requery the region for the later deployment preflight.

This resolves the missing quota-evidence blocker for the current dev preflight. It does not
establish worker readiness or authorize deployment/execution. No provider registration, quota
increase, additional grants, code deployment, sync, source change, or production change occurred.
The earlier empty/default diagnostic responses did not establish a quota shortage.
Sanitized evidence is retained in session file `dev-flex-portal-quota-20261120.json`.

Browser inspection also confirmed that PR #167 remains open at `33e743c`, with all nine reported
checks successful and no reviews recorded. Its Functions check links to Azure DevOps pipeline `2`,
run **`807` / `20261118.3`**. The successful **Record Functions Artifact SHA256** log reports
`c6b323de463604f15d06a85d16108cac447fbb7d8e5fe2f9b17e56b52cff1955`.
That run checked out `refs/pull/167/merge`; its Functions deployment/evidence stages were skipped.
This is CI build evidence, **not an approved deployable main-branch run**. Do not substitute its
hash, or the earlier local ZIP hash, for the output of the later approved deployment run.

At that time both Functions deployment opt-ins defaulted to `false`, the target app and
`functionsMigrationApprovers` defaulted to `__REQUIRED__`, and self-approval was disabled.
Effective access through `gamer-uncle-dev-sc`, eligible approvers, and the deployment-run
artifact/hash still needed confirmation. Public CI logs were readable without an
Azure DevOps sign-in; that does not establish permission to inspect service connections or deploy.
Subsequent user-completed sign-in handoffs repeatedly returned to the Azure DevOps account/profile
page; the requested project did not expose signed-in project settings. Browser inspection of the
service connection and approvers is therefore **blocked by project sign-in/navigation**, not a
proven RBAC failure. Do not change permissions or browser/authentication security settings to
force access. No pipeline was queued, approved, rerun, or changed.

The next gates are to publish the pending documentation and satisfy PR review/merge requirements,
confirm existing CI identity/access and named approvers without broadening permissions, then
obtain separate approval for a disabled dev code deployment from `main`. Review the complete run's
stage selection before queueing: opting out of production **Functions** deployment does not by
itself exclude unrelated API/mobile/production deployment stages. The approved execution must
remain dev-Functions-only, with all five starters disabled. Bounded workload approval and inputs
remain a subsequent gate; production provisioning/cutover remains separate.

#### Read-only deployment preflight: 26 December 2026 local

- **Azure DevOps access:** The correct signed-in account reached Project settings from the
  organization home and remained signed in on pipeline `2` after refresh. The pipeline
  `thrustCoder.gamer-uncle` is authorized to use `gamer-uncle-dev-sc`. The project overview
  displayed one member, and the service connection has no checks of its own. No other
  eligible manual approver had been confirmed at that point.
- **Azure access and app state:** The enabled federated CI principal has an unconditional
  `Contributor` assignment on `gamer-uncle-dev-rg`. This confirms its assigned ARM role, not a
  successful federated OneDeploy. Do not infer live deployment or storage data-plane access
  from this role; the app uses a separate user-assigned identity for deployment storage.
  The target remains FC1/Linux/.NET 10 isolated, 2,048 MB, maximum one instance per scaling
  group, no always-ready instances, zero deployed functions, and all five starters disabled.
  Both source apps are still running .NET 8 isolated.
- **Guard fix:** The live CLI `az functionapp show` omitted Flex runtime/plan/state fields
  expected by the guard. Use the pinned ARM site GET and its `properties` instead. The
  corrected pre-deploy guard passed against the empty dev target under the inspecting Azure
  identity, not the pipeline identity. No host key was accessed and no code was deployed.
- **First run scope:** The Azure DevOps stage picker accepted a draft with only `DevBuild`,
  `DevTest`, and `DevDeployFunctions` selected. The draft was discarded without queueing.
  Pin the reviewed `main` commit containing the fix. Opt into dev only, use
  `gamer-uncle-dev-function-flex` and the named operator, explicitly exclude
  every other stage, and require approval against the current run's Functions ZIP hash.
  This scope is for disabled code deployment only. `FunctionsValidationDev` depends on
  `FunctionalTestsDev`, which depends on the dev API deployment; the dev-only run must not
  be used for same-run production promotion. Resolve that dependency before planning promotion.
- **At that preflight:** The guard fix and evidence were still awaiting merge in
  [PR #167](https://github.com/thrustCoder/gamer-uncle/pull/167).
  A normal merge into `main` can trigger API, mobile, and alert deployments;
  review that scope separately rather than treating merge as a Functions-only action.
  Refresh the West US quota in the Flex diagnostic close to the approved run.
  `Microsoft.Quota` was still unregistered; it was not changed. No run,
  deployment, access change, or sync was performed.

#### Single-operator approval policy: 27 December 2026

The named Azure DevOps operator may queue and manually approve their own run at all three
Functions migration gates: dev code deployment, dev evidence review, and production code
deployment. This is a recorded operator decision at each gate, not independent review or
automatic approval. Keep explicit named approvers, reject on timeout, default-off deployment
opt-ins, and all existing run, artifact, environment, and evidence checks. This change
does not modify GitHub review protections or Azure DevOps resource-level checks and does
not authorize workloads, live-data writes, or cutover. Use a reviewed `main` revision
containing this policy and record the run, artifact hash, and decision at each gate.

---

## Risk Assessment

Risk is **moderate-high**, driven by stateful cutover and the short deadline, not by an
in-process migration.

| Risk | Required mitigation |
|---|---|
| Old and new apps compete for Durable work | Separate task hubs or storage during parallel operation; never run both deployments against the same hub |
| Duplicate timer or HTTP-started syncs | Keep replacement timer starters disabled until cutover; prevent new starts on the source before draining |
| Pending orchestrations are abandoned or replay incompatibly | Inventory and drain source work; do not assume live state can be copied to a new hub |
| Identity, storage, or secret access differs | Reattach the user-assigned identity and verify required access end-to-end; inventory system-assigned identity dependencies separately |
| Worker/SDK upgrade changes behavior | Pin compatible versions and exercise host startup, HTTP serialization, orchestration, and activity execution |
| Pipeline still deploys to or monitors the old app | Update deployment targets, scripts, callers, verification, alert references, and resource-specific service-connection permissions |
| Costs or scaling increase unexpectedly | Approve the estimate and explicit memory/concurrency/scale settings; use on-demand capacity unless always-ready instances are justified |
| Deadline pressure bypasses validation | Keep acceptance gates mandatory; record any missed deadline and unsupported-runtime exposure explicitly |

Existing isolation, one bounded code project, and observable Cosmos upserts reduce the code-change
scope. They do not remove the need for separate dev and production validation.

---

## Scope of Changes

### 1. Function project package + TFM upgrade

Retarget the Functions project to `net10.0` and pin a supported worker, build SDK, and compatible
binding/Durable dependencies. Confirm the current Microsoft guidance rather than treating an old
minimum `Worker.Sdk` version as the target.

If adopting `Azure.Functions.Sdk`, follow the documented project migration, including removing the
old `Microsoft.Azure.Functions.Worker.Sdk` reference and properties supplied by the new SDK. Verify
the direct project restore/build/publish sequence used by CI. Do not mix incompatible build SDK
paths or change function names, orchestration activity ordering, payload shapes, filters, or
schedules as part of this upgrade.

### 2. Test project and coverage

Retarget `GamerUncle.Functions.Tests` to `net10.0`, align hosting dependencies, and run all existing
Functions tests. Add or update unit tests for changed C# methods. Include a dedicated Functions
test job in CI; the existing API/mobile/pipeline test jobs are not a substitute for it. Do not
add tests solely for YAML edits.

Cloud verification must cover a small approved BGG sync through HTTP start, Durable orchestration,
activity execution, Cosmos upsert, and telemetry. A successful build, app root response, or
function listing alone does not prove that the migration works.

For the smoke test, use an explicit request covering **at most five approved candidate IDs**,
for example a bounded `GameSyncHighSignalStart` request with explicit `StartId` and `EndId`.
Select input expected to pass the existing filters and exercise a real BGG fetch and Cosmos
write. An orchestration that only skips existing games or returns no data is insufficient evidence.
Read back the expected document and correlate it with the instance/activity logs. Never delete
production documents to force a test write. Do not submit empty/default high-signal or ranked
requests: their defaults can scan very large ranges. Agree on a completion timeout during
preflight and fail the verification if it expires.

### 3. Shared models compatibility

**Leave `GamerUncle.Shared.Models` on `net8.0`.** The net10 Function can reference this library
while the net8 API/MCP consumers retain compatibility. A net8-targeted class library executing
inside a supported .NET 10 process does not require a separate .NET 8 process. Do not retarget
this shared project or add multi-targeting merely for this migration.

### 4. Hosting-plan migration: Consumption -> Flex Consumption

The proposed target is **new Flex Consumption apps alongside the existing apps**, in the same
resource groups and West US region, subject to quota and user approval. Retain the originals for
rollback; do not delete/recreate them to preserve their names. Dev names were approved above;
production replacement names still require approval. Flex does not support deployment slots,
so this is not a slot-swap deployment.

Inventory and deliberately translate settings, including storage, identity, Cosmos, BGG credentials,
Key Vault references if used, telemetry, environment selection, HTTPS/authentication, networking,
and scale/concurrency limits. Flex uses `functionAppConfig` for runtime, deployment storage, and
scaling; do not blindly copy legacy Consumption settings. Preserve secure secret handling and
existing authentication; no secret values belong in this spec, source control, or deployment logs.
Preserve `AzureWebJobsStorage` or its supported identity-based equivalents for required host and
Durable access. Flex deployment blob storage is not a replacement for Durable state storage;
validate the permissions for each use separately.

Reattach each environment's existing user-assigned identity and preserve `AZURE_CLIENT_ID`.
A new system-assigned identity is a different principal: discover and explicitly approve any
role assignments needed for it. New app URLs and function keys must be handled through approved
operational configuration, not assumed to match the originals.

At assessment, the repository had alert Bicep templates but did not define the Functions app/plan
itself. The approved dev bootstrap now uses `infrastructure\functions\dev-flex.bicep`; choose and
approve a similarly narrow, repeatable production configuration before production provisioning.
Do not expand this into a general infrastructure rewrite.

Elastic Premium or Dedicated hosting is a contingency requiring a separate compatibility, cost,
and approval decision if a concrete Flex blocker is found; it is not the default.

### 5. Durable state and trigger isolation

`services\functions\GamerUncle.Function.BggSync\host.json` explicitly sets the hub name to
`DurableFunctionsHub`. Copying that configuration and its backing storage to a running
replacement would make both apps compete for the same work.

- Before hashing the Flex release ZIP, set packaged `host.json` to reference
  `%DurableTaskHubName%`. Preconfigure that setting to each replacement's existing or
  approved isolated hub. Trigger sync reads packaged `host.json`, so a runtime-only
  `AzureFunctionsJobHost__extensions__durableTask__hubName` override is insufficient.
  If the override is retained for compatibility with the previous package, it must
  match `DurableTaskHubName` exactly. Keep the same ZIP for both environments and
  leave the source `host.json` unchanged. Verify actual Durable queue pickup after deployment.
- Use separate Durable storage or a unique task hub for every concurrently running replacement.
  Preserve the source hub and history; a new hub does not inherit outstanding instances.
- Configure all five replacement HTTP/timer starters as disabled **before the first code deployment**.
  Separate hubs prevent message competition but do not prevent duplicate syncs or Cosmos writes.
- Inventory all HTTP and timer starters, including `GameSyncHttpStart`, `GameSyncHighSignalStart`,
  `GameSyncRankedStart`, `GameSyncTimerTriggerDev`, and `GameSyncTimerTriggerProd`.
- At cutover, prevent new source starts while leaving its orchestration/activity processing
  available to drain existing work. Stopping the source prematurely is not a drain strategy.
- Record pending, running, suspended, and other nonterminal source instances. Resolve them before
  retiring the source; do not silently terminate or abandon them to meet the deadline.
- Preserve environment gating and the schedules in code. Existing pipeline messages describe
  different cadences; do not use those messages as the source of truth.

The code currently uses `0 0 0 1 */3 *` for dev (quarterly) and `0 0 0 1 */6 *` for prod
(semiannual), with `RunOnStartup = false` and environment/past-due checks. Verify timer discovery
and gating without waiting months for the next scheduled execution or enabling a full default
sync during deployment.

### 6. Pipeline and operational references

Update `pipelines\azure-pipelines.yml` and the operational references that target the migrated
apps. Both environment deployments require the same migration treatment.

- Install the .NET 10 SDK in Function build/test jobs. Retain the .NET 8 SDK/runtime where
  unchanged API/MCP or existing test jobs require them; do not globally replace every `8.x`.
- Replace `AzureFunctionApp@1` with `AzureFunctionApp@2`, retain `appType: functionAppLinux`,
  and set `isFlexConsumption: true`. Configure .NET 10 through the Flex resource configuration,
  not the legacy `runtimeStack` task input, which applies to non-Flex Linux deployments.
- Update app names, settings targets, deployment permissions, maintenance scripts, function
  callers, and approved key distribution. Resolve `defaultHostName` from Azure rather than
  constructing or copying old hostnames.
- Update alert and suppression resource references, including the Function app ID lookups near
  lines 956 and 1480. Confirm monitoring follows the replacement, not just the retained source.
- Make verification fail on host errors, missing functions, failed orchestration, dependency
  errors, or missing expected telemetry. A root URL that returns HTTP 500/503 is not a success.
- Gate production Functions code deployment on successful **Functions-specific dev validation** and
  explicit code-deployment approval. Live-data writes and cutover require separate, scoped approval;
  approving disabled code deployment does not authorize either. API functional-test results alone
  are insufficient.
- Default both Functions deployment stages to disabled during repository preparation. Require
  explicit replacement names and opt-in approval; never fall back to the existing Consumption
  apps. A merge must not deploy the net10 artifact to a net8/Y1 app.
- Before deployment, fail closed unless the target is a different app on Flex with the .NET 10
  isolated runtime, a replacement-specific task hub, and all five HTTP/timer starters disabled. Do not
  enable scheduling or start a sync as a deployment-task side effect.
- Treat host readiness and complete function discovery as infrastructure checks only. Require a
  separate evidence review for real execution, data verification, and rollback readiness before
  production promotion. Publish the exact artifact hash with that evidence.

### 7. Local development tooling

Install an approved .NET 10 SDK and compatible Azure Functions Core Tools v4 before local
verification. Update only Functions-specific debug paths if necessary. The current net8 launch
path for the out-of-scope API must not be mechanically rewritten. Follow the isolated worker
guide's Windows installation guidance for Core Tools; its `dotnet run` integration requires a
non-npm Core Tools installation.

### 8. Regression, observation, and data-recovery gates

The five-ID smoke test is a connectivity and data-path check, not the complete regression gate.
Before production promotion, record the following additional dev evidence:

- Exercise the actual ranked orchestrator used by the timers, with explicitly bounded pages and
  `IdsPerPage`; one default page can scan 4,100 IDs and is not an approved small test.
- Exercise high-signal chunk boundaries and `ContinueAsNew`, existing-document skips, empty BGG
  results, activity failures, and interrupted/restarted work. Confirm completed work is not
  unintentionally repeated. Unit mocks do not establish cloud replay or restart correctness.
- Compare representative serialized request, orchestration, activity, and Cosmos document payloads
  with the net8 baseline, including property names/types, ratings, lists, and UTC timestamps.
  Preserve existing HTTP responses, filters, timer schedules, and environment gating.
- Run existing API functional tests unchanged and verify the API can read the validated documents.
  Keep representative workload/fault exercises in dev; do not generate production load to prove
  a code path.

Production verification must not race the source against the same Cosmos documents. Before source
draining, allow only non-writing checks or execution against an approved isolated validation
container. Disable all source HTTP/timer starters and drain nonterminal work before any replacement
sync writes to the live production container. Keep replacement timers disabled through the bounded
live-data canary and its observation gate.

Record a signed-off gate sheet before the first production write:

| Gate | Required value / decision |
|---|---|
| Bounded canary | At most five explicit approved candidate IDs; record expected IDs, filters, document state, and instance IDs |
| Completion deadline | Proposed maximum 10 minutes for the bounded canary; approver must confirm or replace this value before execution |
| Correctness | Zero failed/terminated/unaccounted instances, duplicate starts, unexpected document changes, or schema/HTTP contract differences |
| Observation | Proposed minimum 60 minutes after canary completion, followed by a separately approved bounded ranked-workload equivalent before normal scheduling |
| Performance and dependencies | Record comparable baseline, sample sizes, and numeric limits for sync duration/throughput, BGG errors, Cosmos 429/retries, API errors/p95 latency, and cost; missing limits or insufficient evidence block promotion |
| Abort and recovery | Any correctness failure or approved-limit breach pauses further replacement starts and invokes the per-instance recovery procedure; no automatic restart of source scheduling |
| Accountability | Named production approver, migration/rollback owner, decision timestamps, evidence location, and rollback resource-retention end time |

These are proposed defaults, not observations or approval to run a canary. Because scheduled syncs
are quarterly/semiannual, a quiet hour is not evidence that the normal workflow works. The bounded
equivalent must exercise that workflow, and the owner must approve the input, duration, and expected
output. Extend observation when the agreed workload has not completed; do not promote on elapsed
time alone.

Application rollback does not roll back Cosmos writes. Before live-data verification:

1. Inventory the actual Cosmos backup mode, retention, recovery permissions, and restore procedure.
   Record approved recovery-time and recovery-point objectives; do not assume point-in-time restore
   is enabled or can restore the live container in place.
2. Record each approved document's ID/partition key, presence/absence, pre-write body and ETag, and
   post-write ETag/instance correlation in an approved secure evidence location. Keep document
   snapshots out of source control and build logs.
3. Rehearse recovery in dev: restore into a separate recovery target where required, compare the
   affected documents, and perform only approved selective repairs. Use ETag preconditions so
   reconciliation cannot overwrite intervening legitimate writes.
4. For newly created incorrect documents, approve a per-document correction or other recovery
   action. Do not automatically delete records, restore the entire shared container, or overwrite
   unrelated application data. Any deletion requires separate explicit approval.
5. Verify repaired documents through Cosmos and the unchanged API before declaring recovery
   complete. If concurrent changes make repair ambiguous, stop and escalate rather than guessing.

### Approved recovery-scope amendment: 31 December 2026 Pacific time

The operator approved deferring the Support-dependent whole-database periodic-backup restore
rehearsal. It is no longer a prerequisite for preparing a bounded production canary. The narrower
recovery gate uses the already-passed isolated dev selective-repair/ETag-conflict exercise and
requires private pre-write snapshots for every separately approved canary document, with
post-write ETags and instance correlation. Do not repeat the dev fault exercise merely to
replace the deferred restore drill.

This is accepted limited recovery coverage, not proof of whole-database restoration or achieved
four-hour RPO/24-hour RTO. Those objectives remain unverified; selective repair does not cover
bulk corruption, database loss or changes without retained snapshots. Any repair, deletion or
restoration still needs its applicable scoped approval.

The amendment authorizes planning only. Unknown legacy callers/key holders, source starter
isolation and drain, exact canary inputs, performance/observation/abort limits, and explicit
production write/cutover approvals remain gates. Do not change backup mode, reduce retention,
create restore resources or enable production starters under this amendment. No Support request
has been submitted; dev retention remains at its separately approved seven days.

---

## Implementation Steps and Status

The following phases are ordered gates, not permission to execute. Branch creation, commits,
pushes, provisioning, access changes, deployment, and source-app changes require their applicable
user approvals. This spec does not prescribe creating or switching a branch automatically.

### Phase 0: Preflight and decisions

The owner reviews the proposal and records unresolved blockers before the dependent cloud phases.
Repository-only implementation was authorized separately; it does not resolve these resource decisions.

- [ ] Approve the target subscription, West US region, Flex plan, replacement names, cost
  estimate, and implementation scope.
- [x] Pass the advisory subscription explicitly to the read-only Azure CLI assessment; continue
  doing so for later operations. Do not rely on the
  machine's active subscription, which differed during the assessment.
- [ ] Confirm quota/capacity, deployment permissions, dependency access, configuration compatibility,
  and provisioning approach.
- [ ] Capture a secure configuration/identity inventory and retain the original deployment artifact.
- [ ] Record all starters, callers, function-key handling, active Durable instances, and hub/storage
  isolation strategy; define drain and rollback procedures.
- [ ] Approve the gate sheet, observation/timeout values, dependency/performance limits, recovery
  objectives, secure document evidence location, and Cosmos recovery method.
- [x] Pin the worker/build SDK/dependency choices and identify locally required behavior adaptations.
  Validate the selected combination through the real dev workload before promotion.
- [ ] Assign separate ownership for API/MCP runtime upgrades and any deadline exception.

### Phase 1: Code, tooling, and pipeline preparation

The Functions upgrade must be verifiable without deploying a net10 artifact to a Y1 app.

- [x] Upgrade Functions and Functions tests, preserving shared models and existing contracts.
- [x] Prepare .NET 10 SDK tooling, targeted CI build/tests, and default-off Flex-aware deployments.
- [x] Build/publish, pass all 99 Functions tests, and verify generated discovery and ZIP layout locally.
- [x] Verify actual host startup/function discovery with compatible Core Tools, isolated local
  storage, and all five starters disabled; no sync execution.
- [x] Validate unchanged API/MCP consumers still build against the shared models.
- [x] Stage pipeline targeting changes so a merge cannot deploy the new artifact to the old apps
  or enable replacement starters; locally exercise fail-closed deployment guards.
- [x] Validate server-expanded pipeline/task configuration in Azure DevOps for the exact pushed
  commit, including default-off conditions, approval gates, and preserved output-hash references.
- [x] Verify runtime output-hash propagation and target permissions through the separately approved
  disabled dev code deployment before any production deployment; preview does not execute these tasks.

### Phase 2: Dev replacement and validation

Dev must exercise the same hosting, identity, storage, and deployment approach intended for prod.

- [x] Provision the approved empty dev replacement with isolated Durable state and all five
  starters disabled.
- [x] Obtain actual West US quota/usage evidence through the region-selected Flex diagnostic;
  retain its timestamps/precision limits and refresh before an approved deployment or execution.
- [x] Configure dependencies and deploy through the updated pipeline.
- [x] Verify runtime/configuration, expected functions, HTTP behavior, identity access, and telemetry.
- [x] Run a small approved sync to terminal completion and confirm the expected Cosmos result.
- [x] Complete the representative ranked/continuation/restart regression exercises, payload
  comparison, and unchanged API functional tests; retain results and the exact artifact hash.
- [x] Rehearse cutover and rollback, including a nonterminal orchestration and duplicate-start
  prevention; preserve evidence and identify any behavior differences.
- [x] Rehearse selective data recovery with ETag conflict handling and verify API readback.
- [x] Complete the approved dev cutover: prevent new source starts, drain source instances, update
  callers/monitoring, and enable scheduling only on the replacement.

### Phase 3: Production replacement and cutover

Production promotion requires recorded dev evidence and explicit approval for production changes.

- [x] Provision/configure the approved prod replacement with isolated state and all five starters disabled.
- [x] Deploy the same validated artifact; perform only non-writing readiness checks or use an
  approved isolated validation container while the source can still write production data.
- [x] Confirm the approved narrower recovery readiness and capture pre-write absence evidence.
- [x] Prevent all new HTTP/timer starts on the source; drain and account for all nonterminal
  instances while keeping its orchestration/activity processing available.
- [x] With source drain confirmed, run the approved bounded live-data canary with replacement
  timers still disabled; verify documents, API readback, telemetry, and completion deadline.
- [x] Pass the signed-off observation/abort gate and approved bounded ranked-workload equivalent.
- [x] Switch the live monitoring target and prepare repository operational-reference updates.
- [x] Enable production scheduling on only the replacement after the observation gate and source
  starter isolation have been explicitly approved.
- [x] Confirm completion, Cosmos results, telemetry, and absence of duplicate or stranded sync work.

### Phase 4: Observe and close

Closure follows operational evidence, not merely a deployment-task success or advisory refresh.

- [x] Record runtime, artifact, app names, identities, validation instance IDs, and cutover results.
- [x] Confirm an approved ranked equivalent and review errors, latency, throttling,
  resource use, and cost against the recorded baseline and approved numeric limits.
- [x] Retain the old app, storage/history, and artifact for the approved rollback period, with its
  starters disabled; cleanup requires separate approval.
- [ ] Review advisory `0RYZ-CKZ` for eventual clearance. Refresh can lag, and retaining old net8
  apps may keep them listed; track this explicitly rather than treating clearance as immediate.
- [ ] Mark complete only after the acceptance criteria are met and the rollback-retention/cleanup
  disposition is recorded. Do not claim subscription-wide remediation while old net8 apps remain.

## Target Schedule and Approval Gates

As of 27 December, the approved empty dev bootstrap remains intact, historical quota/usage
evidence is on record, and the CI connection's Azure DevOps authorization and role have been checked.
The guard fix is merged. Code deployment, real dev validation, and cutover have not started.
The support deadline has passed. Record a revised migration ETA and explicit risk ownership after resolving the
remaining resource, cost, access, and
recovery gates; no production completion date is established by the current evidence.

| Target | Milestone | Gate |
|---|---|---|
| 10 November 2026 | Repository preparation, local host verification, server preview, and read-only preflight refresh | Completed evidence above; no Azure changes or sync execution |
| 17 November 2026, read-only refresh | Refreshed source/runtime/backup/Durable evidence and proposed dev names, capacity, identity, and pricing | At that refresh, quota, budget, access, and provisioning approval remained open; subsequent decisions are recorded above |
| 17 November 2026, after scoped approval | Empty, disabled dev Flex bootstrap applied; scoped grants and configuration verified | No code or sync execution; actual quota still unknown and blocks code deployment |
| 19 November 2026, read-only browser investigation | Actual West US quota 512,000 MB; usage reported within limits; PR/CI evidence inspected | Missing quota evidence resolved; refresh before deployment; PR review, CI access, independent approvers, and deployment approval remain open |
| 20 November 2026, browser follow-up | New 12-hour window reconfirmed the quota and within-limits usage | CI private-settings inspection blocked by project sign-in/navigation; no deployment or permission changes |
| 26 December 2026, read-only preflight | Resolved sign-in blocker, verified pipeline authorization and assigned Azure role, reproduced/fixed guard shape locally, and previewed dev-only stage selection | Required PR review, named independent approver, fresh quota, and separate run approval still open |
| 27 December 2026 | PR #167 merged; operator authorized self-approval at the three Functions migration gates | Still requires the reviewed policy on `main`, fresh quota, dev-only stage selection, and a manual decision on the run's artifact |
| Next, after remaining preflight and separate scoped approval | Disabled dev code deployment, then separately approved bounded workload/recovery validation | Fresh quota/headroom, CI identity/named approvers, exact approved main-run artifact, scoped stage selection, approved inputs/limits, and recovery plan |
| Only after successful dev evidence | Production migration and controlled cutover | Explicit production approval, same approved CI artifact, source isolation/drain, and rollback readiness |
| After cutover | Observation and eventual source cleanup | Owner-approved retention window and separate cleanup approval |

Do not waive validation or terminate outstanding work to meet the date. If the deadline cannot
be met safely, record the blocker, owner, revised ETA, and explicit acceptance of temporary
unsupported-runtime exposure. Rollback after the deadline is recovery, not a supported end state.

---

## Acceptance Criteria

Record evidence for each criterion separately in dev and prod where applicable.

| ID | Criterion |
|---|---|
| AC-1 | Both replacements run `dotnet-isolated` `10.0` on Flex Consumption with Functions host v4; the deployed artifact is built for `net10.0` |
| AC-2 | Functions unit tests and host discovery pass; unchanged API/MCP consumers still build; existing HTTP routes, payloads, and status semantics are preserved |
| AC-3 | A sync covering at most five approved candidate IDs completes within the preflight-agreed timeout, with a real BGG fetch, verified Cosmos write/readback, and correlated telemetry; skip-only or no-data runs do not pass |
| AC-4 | Source and replacement state are isolated during overlap; all nonterminal source instances are accounted for; no duplicate scheduled syncs or stranded work remain |
| AC-5 | Relevant deployment targets, callers, keys, scripts, monitoring, alert references, and permissions target the correct replacement resources |
| AC-6 | Production code deployment is blocked without Functions-specific dev evidence and explicit code-deployment approval; live-data writes and cutover require separate scoped approval |
| AC-7 | Rollback is rehearsed in dev; original artifacts/configuration/history are retained; ownership, retention period, and post-deadline exposure are recorded |
| AC-8 | Schedules, BGG selection, Cosmos schema, supported mobile behavior, and unrelated runtime targets remain unchanged; no secrets are committed or logged |
| AC-9 | Representative ranked, continuation, restart/failure, payload-compatibility, and unchanged API functional evidence is recorded in dev; smoke-only evidence cannot authorize production |
| AC-10 | No replacement writes reach live production Cosmos before source starters are disabled and work is drained; the bounded canary and observation/abort gates pass before normal scheduling |
| AC-11 | Cosmos recovery capabilities/objectives are confirmed, document-scoped evidence is retained securely, and selective recovery with ETag conflict handling and API readback is rehearsed in dev |
| AC-12 | Functions deployment defaults are disabled; opted-in deployments fail closed for legacy/wrong-runtime targets, missing isolation, any enabled HTTP/timer starter, or artifact-hash mismatch; production cannot bypass Functions-specific dev evidence and approval |

## Rollback Plan

Prepare the rollback inventory before any resource changes. The default is recovery to the
retained source app, not destructive recreation or an untested live-state transfer.

1. Pause new starts on the replacement and record all replacement instance IDs and statuses.
2. Drain replacement work where safe, or approve a per-instance recovery action. Do not blindly
   restart every request or purge the replacement hub; already completed writes must be reconciled.
   Use the approved document inventory and Cosmos recovery procedure above. Restoring the old
   runtime alone is not data recovery; stop on ETag conflicts or unaccounted writes.
3. Keep the two hubs isolated and verify that the retained source artifact, configuration,
   identity access, and storage/history are intact.
4. With approval, restore operational callers/pipeline targets/monitoring to the source and verify
   its runtime health. Restore source scheduling only after duplicate-start risk is resolved.
5. Account for work completed, pending, or interrupted on either app. Verify Cosmos results and
   telemetry before declaring recovery complete.
6. Preserve both apps and their history for investigation; do not delete either app or storage
   automatically.
7. Record the failure, owner, revised migration ETA, and any unsupported .NET 8 exposure. After
   10 November, source restoration is a temporary risk-accepted fallback only.

## Decisions and Open Questions

The design recommendations are not yet approved resource changes. Resolve these before their
dependent implementation phases.

| Decision | Proposed position / information needed |
|---|---|
| Hosting and topology | Side-by-side Flex replacements in existing RGs / West US; confirm quota, names, capacity, and cost |
| Durable storage and cutover | Prefer draining the source and using isolated replacement state; confirm actual active instances, storage configuration, and drain duration |
| Provisioning | Dev bootstrap uses the approved Bicep and execution record above; production configuration still requires its own scope/approval; retain reproducible configuration |
| SDK and dependencies | Pinned selections and actual local host verification recorded above; real Flex-host and representative dev compatibility remain approval prerequisites |
| Operational ownership | Assign production approver and migration/rollback owner; approve the gate sheet, baseline, numeric abort limits, observation duration, and retention window before cutover |
| Cosmos recovery | Periodic backup observed: 240-minute interval, dev 8-hour/prod 24-hour retention; confirm restore permissions/objectives, secure document inventory, and rehearsed selective repair without assuming PITR or overwriting concurrent writes |
| API/MCP follow-up | Separate deployments, same .NET 8 support deadline; assign owners and explicitly acknowledge any unsupported-runtime deferral |

---

## References

Use Microsoft guidance and the dated live assessment as the evidence baseline; recheck support
and package compatibility before implementation.

- Azure Service Health advisory — Tracking ID **0RYZ-CKZ** (Service Health → Health advisories)
- [Isolated worker guide, .NET support, and SDK migration](https://learn.microsoft.com/en-us/azure/azure-functions/dotnet-isolated-process-guide)
- [Azure Functions language support policy](https://learn.microsoft.com/en-us/azure/azure-functions/language-support-policy)
- [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)
- [Update language stack versions in Azure Functions](https://learn.microsoft.com/en-us/azure/azure-functions/update-language-versions)
- [Consumption to Flex migration](https://learn.microsoft.com/en-us/azure/azure-functions/migration/migrate-plan-consumption-to-flex?pivots=platform-linux)
- [Azure Functions Flex Consumption plan](https://learn.microsoft.com/en-us/azure/azure-functions/flex-consumption-plan)
- [Azure Pipelines Functions deployment support](https://learn.microsoft.com/en-us/azure/azure-functions/functions-how-to-azure-devops)
- [AzureFunctionApp@2 task inputs](https://learn.microsoft.com/en-us/azure/devops/pipelines/tasks/reference/azure-function-app-v2?view=azure-pipelines)
- [Durable task hubs and multi-app isolation](https://learn.microsoft.com/en-us/azure/durable-task/common/durable-task-hubs)
