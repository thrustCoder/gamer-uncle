# Dev Flex Bootstrap Execution Record

**Status:** Deployed (empty infrastructure only; quota confirmed; code and workload not approved)

The migration specification remains the source of truth:
[`dotnet10_functions_upgrade_plan.spec.md`](../.github/specs/dotnet10_upgrade/dotnet10_functions_upgrade_plan.spec.md).
This record covers only the explicitly approved empty, disabled dev bootstrap.

## 1. Scope and approval

Modernize the existing .NET worker's hosting, not a new Durable project. This is a
small, cost-conscious development bootstrap only; no application is deployed.

- Subscription: `e1a26719-3504-42e4-bc8c-05aa63259e4b`.
- Resource group: `gamer-uncle-dev-rg`; region: West US.
- User approved the nine previewed creates and four scoped access assignments.
- User approved moving actual quota verification after empty infrastructure creation,
  but before any code deployment or execution.
- No code deployment, sync, source changes, or production changes are authorized.
- USD 10 initial additional validation spend is a planning threshold, not a hard cap.

## 2. Deployment recipe

- Type: Bicep.
- Existing template: `infrastructure\functions\dev-flex.bicep`.
- Mode: Incremental; never Complete.
- Reviewed commit: `33e743ce25bf5225f5c940be82f8d561b049d71a`.
- Template SHA256: `36C8CBF3FFF42408201158DCB847424DAD6DED325492A43785CE0995C5543244`.
- Review: [PR #167](https://github.com/thrustCoder/gamer-uncle/pull/167).

## 3. Resource and access boundaries

New resources are the FC1 plan, empty .NET 10 isolated app, isolated storage account,
blob service/deployment container, and four role assignments. Use the existing dev UAMI.
All five starters must remain disabled. No always-ready instances; 2,048 MB and maximum
one on-demand instance per scaling group.

| Resource type | Creates | Limit/verification boundary |
|---|---:|---|
| `Microsoft.Web/serverfarms` | 1 | FC1; actual Flex quota is explicitly deferred to the empty-app diagnostic |
| `Microsoft.Web/sites` | 1 | Empty .NET 10 isolated app; no code or starters |
| `Microsoft.Storage/storageAccounts` | 1 | West US usage 2/250; projected 3/250; name available |
| `Microsoft.Storage/storageAccounts/blobServices` | 1 | Default blob service of only the new account |
| `Microsoft.Storage/storageAccounts/blobServices/containers` | 1 | Private `function-releases` container |
| `Microsoft.Authorization/roleAssignments` | 4 | Three new-account storage roles and one BGG-secret-only role |

Reuse existing dev Cosmos, Key Vault, Application Insights, and UAMI. Do not create
another database, identity, telemetry service, or Durable Task Scheduler. Retain the
existing worker's Azure Storage Durable backend and contract; changing backends is
outside the approved migration. No AZD initialization, application scaffolding,
container build, AVM rewrite, or additional resource generation is in scope.

## 4. Preparation

- [x] Re-read the exact existing template; its SHA256 matches the reviewed commit.
- [x] Record the quota-gate amendment in the existing specification.
- [x] Confirm requirements, dev subscription/RG/region, names, capacity, isolated state,
  cost threshold, existing dependencies, and the narrowly scoped apply approval.
- [x] Review deployment and Durable guidance without expanding the approved backend
  or changing the existing user-authored IaC.
- [x] Complete validation and retain its actual evidence.
- [x] All validation checks pass for the empty infrastructure bootstrap only:
  - [x] Core validation: CLI, authentication, Bicep build, ARM validation, and what-if.
  - [x] Linting through Bicep compilation.
  - [x] Azure Policy validation at the approved scope.
  - [x] Exact nine-create allowlist, source/configuration/name checks, and storage usage.
  - [x] Static role verification and resolved .NET 10 runtime; Node.js is not deployed.

## 5. Execution

- [x] Recheck template hash and fresh what-if against the exact approved creates.
- [x] Apply only this template to the approved dev scope.
- [x] Record deployment outcome and verify the actual footprint.

## 6. Verification and stop conditions

Verify actual configuration, all five disable flags, isolated storage/hub, UAMI and
scoped assignments. Query the new app's Flex quota diagnostic. Do not deploy code or
execute a workload, even if infrastructure and quota checks pass. On unexpected changes,
errors, insufficient quota, or unresolved access, stop and retain evidence; do not
automatically delete resources or broaden access.

## 7. Validation Proof

Evidence recorded at `2026-11-18T07:35:02Z` by the azure-validate workflow.

| Check | Command/review | Result |
|---|---|---|
| Core validation | `validate-deployment.ps1 -Scope group -ResourceGroup gamer-uncle-dev-rg -Template infrastructure\functions\dev-flex.bicep -Subscription e1a26719-3504-42e4-bc8c-05aa63259e4b` | CLI/auth, compilation, ARM validation, what-if all passed |
| Exact change set | Session `test-dev-flex-bootstrap-preflight.ps1`, including Provider-level Incremental `az deployment group what-if --result-format ResourceIdOnly` | At `07:33:40Z`, exactly nine creates at the approved IDs/scopes; zero other changes |
| Compiled safety | Same script reads actual compiled ARM | Nine resources, .NET 10 isolated, approved scaling, all five starters literal `true` |
| Drift/names/storage | Same script uses subscription-selected CLI inventory and availability/usage queries | Source still Running/Y1/net8, expected settings unchanged, no source disable flags; names available; storage projected 3/250 |
| Policy | Applicable assignments plus `az policy definition show` / `az policy set-definition show`; ARM validation passed | MFA write/delete protections retained; West Europe deny does not match West US; cloud security benchmark identified; no bypass |
| Roles | Static review of all four assignments in the unchanged template | Existing dev UAMI; three data-plane roles on only new storage; Secrets User only on BGG secret; no user grants |
| Runtime/build scope | Bicep compilation and actual `functionAppConfig.runtime` | .NET 10 isolated; no deployed Node.js app or function-code build in this empty bootstrap |

The generic helper's text parser reported ten creates; the structured JSON what-if
established the actual nine-resource allowlist. Do not rely on text-marker counts.
Session-only `dev-flex-bootstrap-preflight.json` retains the sanitized checks and exact
IDs. Flex quota was explicitly deferred by user approval and was later confirmed in
section 9; this validation does
not approve application deployment, prove effective data-plane access, or establish
runtime/workload readiness. The RG's metadata location is West US 2; the approved
new resources, like the source app, are explicitly in West US.

**Disabled dev code-run preflight, 28 December 2026 (UTC):**

| Check | Evidence |
|---|---|
| Reviewed version | GitHub confirms PR #168 merged into `main` at `491c34cf47cb61993a0f3c283cfde2392932a046`; pipeline and guard blobs match this revision. The Functions build job in main run 847 succeeded. |
| Live target | Read-only `verify-functions-flex.ps1` passed under the inspecting Azure identity, with all five starters disabled. ARM function inventory returned zero functions. No host key was accessed. |
| Regional quota | Fresh portal query for `westus`, last 24 hours, returned 250 cores / 512,000 MB and usage within limits. The reported quota row was timestamped `2026-12-27T06:22:39Z`; this is sampled evidence, not reserved capacity. |
| Build and regression | Functions Release tests passed with SDK 10.0.403 (99); pipeline tests passed (53); mocked guard scenarios passed (30). The selected deployment is .NET only; no Node.js application is deployed. |
| Access | ARM role-assignment reads confirmed the federated CI principal's dev RG Contributor role and the app identity's three scoped storage roles. OneDeploy has not yet been exercised. |
| Run scope | The authenticated Azure DevOps draft pins the reviewed `main` commit, opts in to dev only, targets `gamer-uncle-dev-function-flex`, and names the operator. The run summary confirms only `DevBuild`, `DevTest`, and `DevDeployFunctions` are selected. |

**Hub-fix preflight, 29 December 2026 (UTC):** Main run 853 passed Dev Build,
Dev Test, and the Functions ZIP checks. A local read of the published ZIP
confirmed its recorded SHA-256 and `%DurableTaskHubName%` reference. Read-only
checks confirmed .NET 10 isolated, all 13 functions, five disabled starters,
isolated dev storage, two terminal hub instances, and the existing CI and
storage roles. The region-selected portal diagnostic reported West US usage
within the quota of 250 cores / 512,000 MB (quota row `2026-12-28T16:46:30Z`).
The new setting was absent and the existing override still selected the intended
hub. This preflight does not approve the next run's ZIP or authorize a sync.

## 8. Execution Result

`functions-flex-dev-bootstrap-20261118` succeeded at `2026-11-18T07:38:00Z`.
Correlation ID: `56570a64-2496-468e-b6a3-ebea318f0103`.
ARM operations confirmed nine approved creates and only expected dependency reads;
no modifications/deletions of source or production resources.

Read-only verification at `07:45:35Z` confirmed FC1/Linux, .NET 10 isolated, approved
scaling, existing UAMI, isolated storage/deployment container/hub, all five starters
disabled, and the four correct resource/secret-scoped roles. Key Vault reference
status was `Resolved` at `07:44:07Z`, without exposing any secret value.
The source remained Running/Y1/net8 with no starter-disable flags.

Empty endpoint:
[https://gamer-uncle-dev-function-flex.azurewebsites.net](https://gamer-uncle-dev-function-flex.azurewebsites.net).
Root HEAD returned HTTP 200 at `07:46:52Z`; ARM inventory showed zero deployed
functions at `07:46:54Z`. These are empty-infrastructure checks, not worker readiness.
No code deployment or workload execution occurred.

**Initial blocking result:** Flex quota diagnostic returned no information, both at default
time range and with an expanded two-day range. Actual quota/usage/headroom remain
unverified. Do not deploy code or execute a sync until authoritative quota evidence
and the separate pipeline/workload approvals are obtained. Do not infer zero usage.
Effective worker data-plane access, host discovery, telemetry, BGG/Cosmos execution,
recovery, and cutover remain pending.

Sanitized evidence is retained in the session files:
`dev-flex-bootstrap-preflight.json`, `dev-flex-bootstrap-verification.json`,
`dev-flex-keyvault-status.json`, and `dev-flex-quota-diagnostic-expanded.json`.
No additional commit or push was performed; this record and the spec changes are local.

## 9. Read-only quota follow-up

On 19 November 2026 local time, Browser MCP inspection in the migration directory and
subscription obtained authoritative evidence through the new app's **Flex Consumption
Quota** diagnostic: select `westus`, then **Submit** the read-only diagnostic query.

- Applied quota: `250` Max Allowed Core Count; `512000` Max Memory (MB).
- Report timestamp: `2026-11-20T06:29:06Z`.
- Recommendation: `No action needed. Current usage is within limits.`
- All 24 displayed hourly app-usage data labels report `0.00` cores, covering
  `2026-11-19T06:00:00Z` through `2026-11-20T05:00:00Z`.

On 20 November local time, applying a newly selected **Last 12 Hours** window
reconfirmed the same quota and recommendation. Its quota timestamp was
`2026-11-20T06:45:12Z`; the regional chart reached `18:25Z`, and all 12 displayed
hourly app samples from `06:00Z` through `17:00Z` reported `0.00` cores.
The ordinary Refresh action had retained the earlier window; select a newly ending
time range for subsequent deployment preflight.

The missing quota-evidence blocker is resolved. These are rounded historical usage
samples, not instantaneous usage or a reservation; refresh quota/usage immediately
before an approved deployment or execution. The portal still showed an empty app.
No provider registration, quota increase, role change, code deployment, sync, source
change, or production change was performed.

Session evidence: `dev-flex-portal-quota-20261120.json`. The primary spec records the
separately inspected PR/CI evidence and remaining gates: publish the local records,
satisfy PR review/merge requirements, verify CI deployment identity/access, name
independent approvers, select an approved main-run artifact and dev-only stage scope,
and obtain separate code/workload approvals. No pipeline was queued or approved;
both Functions deployment opt-ins remain off by default. These records remain local
and uncommitted.

CI service-connection/approver inspection was not completed: user sign-in handoffs
repeatedly returned to the Azure DevOps account/profile page rather than exposing
signed-in project settings. This is a browser project-context blocker, not evidence
of insufficient Azure RBAC. Do not broaden access or alter authentication/browser
security settings to work around it.

## 10. December deployment preflight

On 26 December 2026 local time, Edge reached signed-in project settings and the
pipeline. `thrustCoder.gamer-uncle` is authorized to use `gamer-uncle-dev-sc`; the
enabled federated CI principal has an unconditional `Contributor` role on the dev
resource group. Actual OneDeploy under the pipeline identity was not exercised.
The dev replacement still has zero functions and all five starters disabled.

The live Flex response exposed a deployment-guard bug: `az functionapp show`
omits Flex fields expected by the guard. The local fix reads the canonical ARM
site properties. The corrected guard passed a read-only check under the inspecting
Azure identity, not the pipeline identity.

The Azure DevOps run dialog allowed a draft containing only Dev Build, Dev Test,
and Approved Dev Flex Code Deployment. It was discarded without queueing.
The guard fix merged in PR #167 on 27 December. The subsequent single-operator
policy allows the named operator to queue and manually approve the same run at
each Functions migration gate. Before queueing, confirm that the reviewed `main`
revision contains the policy, refresh the West US quota in the Flex diagnostic,
and verify the dev-only stage selection. Confirm the artifact hash at the manual gate.
Do not reuse this scoped run for production promotion. No code deployment, access
change, sync, or source/production change occurred.

## 11. Disabled dev code run preflight

**Code run validation status:** Validated for scoped queueing only; the exact ZIP
still requires the operator's manual approval before deployment.

Use the existing Azure DevOps pipeline and the existing West US dev Flex app.
Do not reapply the bootstrap template or change Azure access. The run must pause
for the operator's decision on the exact ZIP before deployment.

- [x] All prequeue code-run validation checks pass:
  - [x] Confirm the exact reviewed `main` revision, live app configuration, disabled
    starters, empty function inventory, and fresh regional quota evidence.
  - [x] Confirm the .NET 10 Functions build and guard tests.
  - [x] Verify the configured CI service connection and live role assignments.
  - [x] Confirm the complete pipeline stage allowlist and named operator in the run draft.

The operator authorized queueing, and Azure DevOps created
[run 848 / 20261228.1](https://dev.azure.com/rpsingh129/Gamer%20Uncle/_build/results?buildId=848)
from `491c34cf47cb61993a0f3c283cfde2392932a046`. Azure DevOps recorded the named
operator's manual approval at `2026-12-28T00:48:50Z`; the run succeeded at
`2026-12-28T00:50:39Z`. Only Dev Build, Dev Test, and Dev Flex Deployment ran.
The build and deployment verification logs both recorded SHA-256
`59767e71769ce3325dfd07c061a6a425af0a90235cae18dfe58704606eb0ae2d`.

OneDeploy succeeded on `gamer-uncle-dev-function-flex`. The pipeline reported
the host Running and discovered all 13 artifact functions; a separate ARM
inventory and read-only guard recheck verified 13 functions and all five starters
still disabled. This is disabled code deployment and host-readiness evidence
only. No sync was run, and no source or production stages ran in this run.
The bounded BGG/Cosmos workload, recovery rehearsal, and any cutover require
separate approvals and evidence.

## 12. Single-game dev smoke test

The operator approved exactly one invocation for BGG `391137` (Galactic Cruise)
with a 10-minute deadline and a 60-minute observation window after completion.
The dev Cosmos point read confirmed `bgg-391137` was absent before execution.
The existing high-signal HTTP starter accepted the single-ID request without
changing any of the five disabled starter settings.

Instance `78939ae59da54a2fa259cc1a62f878e9` was created at
`2026-12-28T01:17:04Z` in `GamerUncleDevNet10Flex`. It did not leave `Pending`
within the deadline. The read-only check at `2026-12-28T01:27:31Z` still showed
`Pending`, no Durable history events, and one approximate message in
`gameruncledevnet10flex-control-00`. The dev Cosmos document was still absent.
Telemetry confirmed the starter and scheduling call, but not orchestration
execution, BGG fetch, or Cosmos upsert. The smoke test failed its deadline and the
post-completion observation window did not start.

No retry, termination, repair, configuration change, or source/production action
was performed. Keep promotion blocked and account for the pending dev instance
before restarting, scaling, or restoring its listener: it may still resume and
write the approved document. Investigate Durable queue pickup/scale activation
before proposing a separately approved remediation. The exact cause is not proven.

### Durable pickup follow-up

At `2026-12-28T04:33:39Z`, the original test was still the only instance in
`GamerUncleDevNet10Flex` and remained `Pending` with no history. The dev
Cosmos document was still absent, `control-00` had one approximate message, and
the other three control queues and work-item queue were empty.

The deployed package is still active and the deployment-time trigger sync
diagnostic found no failures. App logs showed HTTP scale-group startup but no
Durable group startup in the available traces. A host health warning reported
`Unable to create client for AzureWebJobsStorage`; this does not establish
which storage request is failing. Azure Storage metrics from `04:16Z` through
`04:35Z` showed 4,800 OAuth `ClientOtherError` responses each for
`GetQueueMetadata` and `PeekMessage`. That bucket does not identify the exact
status, queue path, or caller. The app's existing storage identity grants are
still present. AppLens could not access the tenant, and the isolated queue
service has no request-level diagnostic setting.

The operator approved a 15-minute `StorageRead`-only diagnostic capture on
the isolated dev queue service into the existing dev Log Analytics workspace.
The capture showed that the dev managed identity repeatedly peeked and queried
metadata for `durablefunctionshub-control-00` through `-03` and
`durablefunctionshub-workitems`; Storage returned `404 QueueNotFound`. Work
was actually scheduled into `GamerUncleDevNet10Flex`. The packaged `host.json`
sets the former hub, while the runtime-only `AzureFunctionsJobHost__...`
override selects the latter. The Functions host builds Durable trigger sync
metadata from packaged `host.json`; a successful sync therefore does not
prove that the scaler monitors the correct hub. This explains the observed
pickup failure without establishing a separate RBAC or capacity defect.
The collected sample contained 7,128 reads: all matched those wrong-hub
404s, and none targeted the expected hub. The temporary diagnostic setting
was removed and verified absent at `2026-12-28T05:54:21Z`.

### Late completion and fix

The original instance completed at `2026-12-28T06:49:40Z`, over five hours
after scheduling, without a retry or a configuration change by this session.
Telemetry showed a Durable worker start and one successful upsert. A point read
at `06:51:17Z` confirmed `bgg-391137` with the expected title and ratings. The
hub had no nonterminal instances. The instance and document were left intact;
the post-write ETag is retained outside Git. The original smoke test still
failed its 10-minute deadline.

The local fix sets the Flex ZIP's `host.json` to reference `%DurableTaskHubName%`
before the ZIP is hashed. The deployment guard requires that reference, a valid
replacement hub setting, and an exact match if the old runtime override is
present. The dev Bicep uses the existing hub name for both settings, so the
previous package remains compatible during the transition. This does not change
the source package, task hub, storage, or starter settings.

Before a new dev-only deployment, approve adding only `DurableTaskHubName` to the
existing app with its current hub value; do not reapply the bootstrap to set it.
Publish the reviewed fix and deploy the newly approved artifact. Verify that the
scaler polls the intended hub and a separately approved smoke test with an absent
game completes within its deadline. The late result is evidence of the data path,
not evidence that the scale-from-zero fix works or authorization to promote.

### Hub-fix dev redeployment preflight

**Code run validation status:** Validated for the scoped dev setting and queue
actions, pending operator approval. The new run's ZIP has its own manual gate.

PR #170 merged at `08a6145f69044e780e9ee2934f9e090918e5537a`. This is a
code-only CI/CD rollout to the existing dev Flex app. Do not reapply Bicep,
change identities or storage, or enable any sync starter.

- [x] Verify the run draft is pinned to the merge commit and selects only
  `DevBuild`, `DevTest`, and `DevDeployFunctions`; production opt-in stays off.
- [x] Confirm the exact merged artifact and regression results.
- [x] Confirm current West US quota, live isolation, disabled starters, and an idle hub.
- [x] Verify the existing deployment and storage role assignments.
- [x] Approve the single app setting and queue the three-stage dev-only run.

The operator approved the West US dev target and queue scope. At
`2026-12-29T02:24:49Z`, the existing dev Flex app had exactly one new setting:
`DurableTaskHubName=GamerUncleDevNet10Flex`. All other app settings matched the
pre-change readback. The hub was idle before the change.

[Run 854 / 20261229.3](https://dev.azure.com/rpsingh129/Gamer%20Uncle/_build/results?buildId=854)
was queued from the pinned `main` commit at `2026-12-29T02:30:38Z`. Dev is
opted in and production is off. The operator must still review that run's
exact ZIP at the manual gate before code deploys.

The operator approved the ZIP at `2026-12-29T02:37:37Z`. Run 854 succeeded
at `02:39:06Z`. The verified SHA-256 was
`894242ad6e467d7864e9026e276c585eb803da337c2dccae7ea5fc1b15b4aaa4`.
Only the selected three stages ran. OneDeploy and host readiness succeeded;
all 13 functions were discovered and all five starters remained disabled.
This did not start a smoke workload or prove Durable pickup from zero.

### Post-fix smoke test

The operator separately approved one dev invocation for Andromeda's Edge
(BGG `358661`). The hub had no active work and `bgg-358661` was absent
immediately before invocation. All five starter flags stayed disabled.
Instance `56af45da56364005930b0a0571532735` completed at
`2026-12-29T02:48:37Z`. The expected Cosmos document was read back 9.131
seconds after the request started, within the 10-minute limit. Dev telemetry
correlated the Durable start, successful BGG fetch activity, and one upsert.
The ETag is retained outside Git. No additional sync, source change, or
production stage was triggered.

The previous queue-read error metrics dropped to zero from `02:40Z` through
`02:51Z`, with successful queue reads in the same interval. This verifies
timely pickup and the data path. It does not prove scale-from-zero: the
processing worker was already present before invocation, and app-level
instance counts did not reach zero in the lead-up. Verify cold pickup with
separate approval after observing a zero-instance baseline. Production
promotion also still requires the representative dev regressions and recovery
rehearsal.

### Cold-start validation preflight

The West US Flex diagnostic still reported usage within the quota of
250 cores / 512,000 MB in a refreshed 12-hour window (quota row
`2026-12-29T02:38:56Z`). After the warm smoke, App Insights recorded the
Durable worker and listeners stopping, the ARM instance inventory showed
zero instances, and all five isolated Durable queues were empty.

The existing dev API returned both earlier smoke documents (`bgg-391137`
and `bgg-358661`) with HTTP 200; 14 response fields matched their Cosmos
documents exactly. Dev Cosmos remains on periodic backup (four-hour
interval, eight-hour retention, geo-redundant). The `Games` database has
no separate recovery container; no restore or recovery write was attempted.

The operator then approved one invocation for The Elder Scrolls: Betrayal of
the Second Era (BGG `356080`). The hub had no active work, the document was
absent, and the five Durable queues were empty. Instance
`3083f9b8e5da4c7a989ade1cbd07bae9` completed at `2026-12-29T03:37:10Z`.
Cosmos readback took 12.21 seconds from request start. Telemetry confirmed the
BGG fetch and one upsert; the new parent and child were terminal. The
unchanged dev API returned HTTP 200 and matched all 14 checked Cosmos
fields. No starter flag changed, and there was no retry or promotion.

**Cold Durable pickup remains unproven.** ARM `/instances` reported zero
immediately before invocation, but the eventual processing worker allocated
at `03:31:33Z` during the preflight status check and handled the orchestration
on the same host. Azure Monitor also reported one instance at `03:36Z`.
A new HTTP host started at `03:37:06Z`, which does not prove a new Durable
worker. Do not treat either a missing metric sample or an empty ARM list as
proof of zero. For the next separately approved test, do all host-facing
checks before the cooldown, require telemetry showing shutdown of the
previous Durable host, and avoid further status probes before the one-shot
start. Confirm that a different Durable host starts after scheduling and
processes the instance.

Focused local ranked and Functions migration regression tests passed (31).
Live ranked, continuation/restart, and selective recovery rehearsals remain
open. Periodic Cosmos restore targets a separate account; an isolated
synthetic-document ETag rehearsal does not by itself prove actual backup
restore or production recovery objectives.

### Verified cold Durable pickup

The operator approved one invocation for Vantage (BGG `420033`). The previous
Durable worker stopped at `2026-12-29T03:42:46Z`. Before submission, the dev
hub queues were empty, ARM listed no instances, and `bgg-420033` was absent
in dev Cosmos. The request was sent at `04:05:45.598Z`. A different Durable
worker was allocated at `04:05:50.453Z` and processed orchestration
`ce6e018f92a9478e97499bcb8a5bde7d` after it was scheduled at `04:05:51.018Z`.
That worker logged the BGG fetch, one Cosmos upsert, and completion at
`04:05:54.093Z`; no status request was sent before the Cosmos write.

The document was read back 10.523 seconds after submission. The unchanged
dev API returned HTTP 200 and matched 14 Cosmos fields. No work remained
active, and all 13 functions and five disabled starters were verified.
The cold-pickup gate passes; this does not approve any production action.

### Bounded ranked validation

The operator approved one ranked run with a temporary `IdsPerPage=5` and
restoration to `1000` only after the run was terminal. A new dev host was
verified at the cap before submission. Instance
`0645e4db6be346afaa89c2870ffda45a` for page `84007` completed at
`2026-12-29T05:02:40Z`. Telemetry confirmed the BGG scan covered exactly
`420031`–`420035`, qualified only Vantage, and skipped it because it already
existed. The other four documents remained absent and Vantage's ETag was
unchanged. No full game fetch or Cosmos upsert was observed.

The original setting `IdsPerPage=1000` was restored at `05:03:06Z`, after
the idle hub was verified. The dev host was Running with all 13 functions
and all five starters disabled. This passes ranked discovery/filter and
existing-document skip validation, not ranked write evidence.

### Remaining regression and recovery scope

- Live continuation/restart and representative failure-path checks remain
  separate exercises. No in-flight restart was part of the ranked test.
- For selective recovery, rehearse a stale `If-Match` conflict against a
  synthetic document in an isolated dev recovery container. Verify HTTP 412
  and that the competing update is unchanged before attempting an explicitly
  scoped repair with a current ETag. The dev database uses shared autoscale
  throughput; approve the new container and its cost/retention separately.
  This does not restore an Azure backup or prove production RTO/RPO.

### Isolated Cosmos recovery rehearsal

**Status:** Passed. The operator approved the exact dev target,
single-container deployment, one synthetic fixture, and one-hour expiry.

**Target:** Visual Studio Enterprise Subscription
(`e1a26719-3504-42e4-bc8c-05aa63259e4b`), resource group
`gamer-uncle-dev-rg`, existing account `gamer-uncle-dev-cosmos` (write region
West US 3), existing database `gamer-uncle-dev-cosmos-container`. Add only
`FunctionsNet10RecoveryRehearsal`, with partition key `/id`, a one-hour
default TTL, and no dedicated throughput. Leave the container in place
after the document expires; container deletion is not part of this approval.

**Read-only preflight:** `Games` is the only existing container. The database
reported 100 RU/s and an autoscale maximum of 1,000 RU/s. Going from one to
two containers does not raise the documented minimum for shared autoscale.
The signed-in operator has ARM deployment and container-write permissions
and Cosmos DB Built-in Data Contributor. Azure write/MFA policy still
applies; stop if validation or deployment is denied rather than changing
access or using keys. No new dedicated throughput is requested. One fixture
under 1 KiB and a handful of point operations bound the workload, but shared
capacity and TTL processing can consume RUs; zero marginal cost or
contention is not guaranteed.

**Execution after approval:**

1. Validate an incremental Bicep deployment that references the existing
   account and database. Require what-if to show exactly one resource change:
   creation of the named container. Recheck that the name is unused and
   verify the created partition key, TTL, and shared throughput before
   making any document write.
2. Create and point-read one synthetic document, `functions-net10-recovery-001`.
   Save its known-good `syncStatus`, the unrelated fixture fields, and its
   ETag. Simulate a bad sync field and a legitimate concurrent edit to
   `operatorNote` in one write guarded by the baseline ETag; point-read and
   verify the resulting body and ETag.
3. Attempt to restore only `syncStatus` using the now-stale baseline ETag.
   Require HTTP 412 and a point read proving the entire body and current ETag
   are unchanged. Only then patch `syncStatus` using the exact ETag verified
   in that read. Point-read to confirm the repair, preserve the competing
   `operatorNote` and all other application fields, and verify a new ETag.
   Stop on any unexpected state, throttling, or repair conflict; do not
   refresh an ETag and retry a write.
4. Record the resource scope, HTTP outcome, ETags, field comparisons, and
   TTL disposition outside source control. The synthetic fixture expires
   one hour after its last successful write; physical removal is asynchronous.

`Games`, the dev API and Function App, the source apps, Azure access
assignments, and production are out of scope. The account remains on
periodic backup (four-hour interval, eight-hour retention, geo-redundant).
This rehearsal tests selective repair only, not backup restore, production
recovery objectives, or Durable restart behavior.

**Validation checklist (incremental Bicep):** Compile and lint the
session-local `dev-cosmos-recovery-rehearsal.bicep`; run ARM provider
validation and what-if against the approved resource group. Verify the
exact child resource, TTL, and partition key and reject all unexpected
changes. No app/runtime or role assignments are part of this deployment.

**Validation proof:** `az bicep build` and `az bicep lint` passed. The
standalone Bicep validation helper passed CLI, subscription authentication,
compile, ARM validate, and what-if. The helper's text count included the
legend; machine-readable `az deployment group what-if` with
`--mode Incremental --validation-level Provider --no-pretty-print` at
`2026-12-29T05:50:29Z` confirmed exactly one `Create`, the approved child
container with `/id` and TTL 3600.
No existing resource change or dedicated throughput was present in the
preview. The compiled template has only one deployable resource and no RBAC
changes. The rehearsal deploys no Node.js app or runtime configuration.

**Execution proof:** Incremental deployment `functions-net10-recovery-rehearsal`
succeeded at `2026-12-29T05:53:16Z`. ARM reported only the approved container
creation. Readback confirmed partition key `/id`, TTL 3600, no dedicated
throughput offer, and the same database autoscale maximum of 1,000 RU/s.
`Games` still reported `/id` and no default TTL.

At `2026-12-29T05:54:09Z`, the one-fixture rehearsal passed. The stale
`If-Match` returned HTTP 412; point readback showed the competing document
and ETag were unchanged. A patch with the verified current ETag restored
only `syncStatus`; readback matched the write receipt, reported a new ETag,
and preserved `operatorNote` and all unrelated fields. No explicit deletion,
app setting change, or Functions invocation was performed. The fixture was
scheduled to expire at `2026-12-29T06:54:10Z`; physical removal has not been
observed. The container stays in place. Detailed operation evidence is in
the session's `dev-cosmos-recovery-rehearsal.jsonl` journal.

### Bounded ranked write rehearsal

**Status:** Passed. One new dev game verified, and `IdsPerPage=1000`
was restored and independently verified.

**Scope:** Existing .NET 10 Flex release from run 854 on
`gamer-uncle-dev-function-flex` (West US, `gamer-uncle-dev-rg`, Visual Studio
Enterprise Subscription `e1a26719-3504-42e4-bc8c-05aa63259e4b`). Use the
existing isolated hub `GamerUncleDevNet10Flex` and dev Cosmos `Games`.
No deployment, starter changes, source changes, or production operations.

**Candidate:** `bgg-421006`, The Lord of the Rings: Duel for Middle-earth.
BGG's XML API returned a base board game with 23,897 votes and an 8.35035
average (thresholds: 50 and 5.0). A dev Cosmos point read returned 404.
Preflight found all five starters disabled, `IdsPerPage=1000`, matching hub
settings, nine completed orchestrations, and five queues reporting zero.

1. Recheck the target, five disabled starters, idle hub, and document
   absence. On the dev Flex app only, lower `IdsPerPage` from `1000` to `1`;
   confirm the exact setting, unchanged other settings, and a distinct
   ready host before proceeding. The setting change can recycle dev workers.
2. Submit exactly one `GameSyncRankedStart` invocation on that app using
   `{"StartPage":421006,"EndPage":421006}`. At a verified page size of one,
   page `421006` maps to the single ID `421006`. Never send empty or fallback
   input; no retries on an uncertain POST. The existing disabled flags stay
   in place. Only one new `bgg-421006` document is expected.
3. Verify the exact scan range, terminal status, one matching upsert, and
   Cosmos point read plus unchanged dev API readback. Restore `1000` after
   all work is terminal and the isolated queues are empty; verify the
   restored setting, healthy host, and five disabled starters. If submission
   is uncertain or the run misses the 10-minute deadline, do not replay,
   terminate, or restore while work may still be active. Inspect and report
   the true state. The new game remains in dev; deletion is out of scope.

This tests the ranked write path only, not an in-flight restart, continuation,
or failure recovery. It consumes one bounded dev invocation and ordinary
BGG/Cosmos requests; no new Azure resources or service capacity are needed.

**Execution proof:** The operator approved the exact scope. A distinct
running dev host was verified at cap `1` before the sole request at
`2026-12-29T06:33:51Z`. Instance `053551e7c392448a95d0f01bb31b76ac`
completed at `06:33:57Z`. The first status GET returned HTTP 202 (in progress);
observation resumed against the same instance, with no second POST.
Telemetry recorded the exact one-ID scan, one attempted upsert, and one
successful upsert of `bgg-421006`. A Cosmos point read verified the new
document, and the unchanged dev API returned HTTP 200 with all 14 checked
fields matching.

All work was terminal and the hub queues empty before the only restoration
request at `06:35:26Z`. The cap returned to `1000`, with the other settings
unchanged. The uptime-based readiness check could not establish startup
time, so startup was verified separately in AppTraces: the host seen at
`06:38:50Z` had a `Job host started` event at `06:37:24Z`. Live readback
confirmed the restored cap, Running status, 13 functions, five disabled
starters, ten terminal orchestration instances, and five empty queues.
No source or production changes. Session journals:
`dev-flex-ranked-write-421006.jsonl` and `dev-flex-ranked-write-421006.observe.jsonl`.

### Remaining dev workload validation batch

**Status:** Automated validation, cloud activity-failure handling, and
cloud continuation passed. The paused instance resumed across an app
restart with zero writes. Failure of the Durable worker itself was not
exercised; the original Durable worker processed the resumed orchestration.

- The unchanged API functional suite passed all 45 reported tests against
  the dev endpoint, with the pipeline's usual voice exclusion. Existing
  Functions contract, continuation, ranked and activity-failure tests
  passed 31/31.
- Built exact source snapshots `df61b45` (.NET 8) and
  `08a6145f69044e780e9ee2934f9e090918e5537a` (.NET 10 Functions release)
  separately. Nine paired synthetic payload fixtures matched, including
  request/response fields, orchestration/activity inputs, document shape,
  numeric values, nested lists, and UTC timestamps. This is local payload
  evidence, not a cloud replay test.

**Approved live scope:** `gamer-uncle-dev-function-flex` (West US,
`gamer-uncle-dev-rg`, Visual Studio Enterprise Subscription
`e1a26719-3504-42e4-bc8c-05aa63259e4b`), release run 854 and hub
`GamerUncleDevNet10Flex`. All five starters stay disabled. No deployments,
source/production changes, Cosmos writes, permission changes, or fault
injection against shared dependencies.

1. **Ranked failure and host restart.** Recheck an idle isolated hub and
   point-read all five existing games (`bgg-1` through `bgg-5`, all verified
   qualifying in BGG). Snapshot their ETags. Set `IdsPerPage=1` from `1000`
   and confirm a ready replacement host and unchanged other settings. Send
   one well-formed `GameSyncRankedStart` request,
   `{"StartPage":0,"EndPage":5}`. Page 0 deliberately triggers the activity's
   input exception before any BGG request; pages 1–5 scan only the five
   existing IDs. Require the expected failed activity plus a successful
   checkpoint and remaining work before suspending that instance. Require
   confirmed `Suspended` status and no other work before restarting the app
   once. After a different host is verified healthy, resume the same
   instance once, never call the orchestration restart endpoint. Verify the
   original history and checkpoint, each remaining page exactly once, no
   upserts, and unchanged ETags. If the run finishes before suspension, do
   not restart or resubmit; record restart as inconclusive. Restore
   `IdsPerPage=1000` only after terminal status and an idle hub; verify
   restoration and starter flags.
2. **High-signal continuation.** After the first case is accounted for and
   the cap is restored, send one `GameSyncHighSignalStart` request covering
   only IDs `420032`–`420033`, with `ChunkSize=1`, `MaxChunksPerCycle=1`,
   `MinVotes=2147483647`, `MinAverage=10`, and `MinBayes=10`. The no-write
   filter rejects absent `bgg-420032` (one vote); existing Vantage
   (`bgg-420033`) must be skipped. Verify the same parent continues at
   `420033`, exactly two distinct one-ID child chunks, terminal status, no
   upserts, unchanged Vantage ETag, and `bgg-420032` still absent.

Do not repeat uncertain requests, change access, or terminate/purge work.
Apply the ten-minute deadline per instance and stop on unexpected scope,
state, or writes. The activity input failure is deliberate and bounded;
it does not simulate a real Cosmos or BGG outage. Rollback, backup
readiness, and production cutover remain separate.

**Execution proof (2026-12-29 UTC):**

- Ranked instance `f35fbdc19fdd41f181a19c523d423cb5` was submitted once at
  `07:09:54Z`. Its history recorded one failed activity before page 1, then
  the page-1 result and one existence check. The instance was confirmed
  `Suspended` with remaining work. The single ARM app restart succeeded at
  `07:10:17Z`. The old HTTP host stopped and a different HTTP host started
  at `07:12:45Z`. Readback on the new host found the original suspended
  instance and unchanged checkpoint.
- One resume was accepted at `07:14:48Z`. The same instance completed at
  `07:15:00Z`, within ten minutes of submission. Durable history and
  telemetry showed each page 1–5 exactly once, with pages 2–5 after resume.
  No upserts or document changes were observed. Crucially, orchestration
  telemetry shows the same Durable host instance ID
  `14b6aaa5-6858-4bb2-b4c1-2a69e405d3f6` before and after the app restart.
  This verifies checkpoint survival and same-instance resume across the
  HTTP host recycle, not recovery after losing the Durable worker itself.
- `IdsPerPage=1000` and the other original settings were verified by
  `07:18:03Z`, with a Running host, 13 functions, five disabled starters,
  and empty queues. Only then was high-signal parent
  `cb65788839514519b74fd3cb0f9ed963` submitted once. AppTraces recorded
  `ContinuedAsNew: True` at `07:18:26Z`, and the same parent completed at
  `07:18:27Z` with input advanced to `420033`. Its two child executions
  covered exactly `420032` and `420033` once each and reported zero
  writes. `bgg-420032` stayed absent and all six existing fixture ETags
  were unchanged. Final idle and settings checks passed; no source or
  production changes were made.

Detailed evidence is in the session's `dev-flex-workload-rehearsal*.jsonl`
journals, `dev-api-unchanged-validation.trx`,
`functions-workload-contract-validation.trx`, and the paired payloads under
`functions-contract-pair`.

### Recovery and production promotion preflight

**Status:** Read-only preflight complete (2026-12-30 UTC). No Azure changes,
restore request, pipeline run, or cutover was made during preflight. The
separately approved dev worker rehearsal subsequently passed; production,
restore, and promotion remain unapproved.

#### Dev worker recovery and rollback

The existing .NET 10 app `gamer-uncle-dev-function-flex` is Running in
West US (`gamer-uncle-dev-rg`, Visual Studio Enterprise Subscription
`e1a26719-3504-42e4-bc8c-05aa63259e4b`). All five starters are disabled,
the ranked cap is `1000`, and the isolated `GamerUncleDevNet10Flex` status
read showed 14 terminal and zero active instances. The operator has ARM
stop/start permissions on this app. Both legacy apps are still Running.

- Reuse the no-write ranked fixture, not the failure case already covered:
  under a verified temporary `IdsPerPage=1`, submit one request for pages
  `1`–`5` (IDs `1`–`5`). Before submission recheck the five existing Cosmos
  documents and record their ETags, require the isolated hub idle, verify
  a fresh host at the cap, and keep starters disabled. Pause only after a
  successful scan and existence-check checkpoint with pages remaining.
  If that checkpoint cannot be observed, do not repeat or stop the app.
- Record the processing Durable worker's host ID from instance-correlated
  telemetry. Once this instance alone is confirmed suspended, stop **only**
  the dev Flex app once and verify ARM `Stopped` and shutdown of that
  Durable worker, not just the HTTP host. Start the same app once, preserving
  its storage and settings. After host readiness and checkpoint readback,
  resume the same instance once. Require continuation on a **different
  Durable worker**, one successful scan per page, unchanged ETags, and no
  upserts. If worker identity is not proven, mark that portion inconclusive;
  do not force another recycle or edit leases, queues, or history.
- Agree stop/start and drain deadlines, and a recovery action to get the
  test app Running and resume the known instance if the evidence gate is
  inconclusive. Reconcile uncertain responses by reading state before
  acting; never blindly retry, purge, or terminate. Restore `1000` only
  after the instance is terminal and queues are empty; verify all flags.
- In the same session, walk through rollback and duplicate-start controls:
  inventory source callers, timer configuration, artifact, and hub; show
  which starts must be blocked and how to drain and account for an active
  instance without touching the other hub. A disabled Function can still
  be invoked with an app master key, so freeze manual master-key starts
  as well as ordinary callers. This read-only walkthrough does not prove
  an actual handoff. Any source flag, caller, or timer change requires
  separate approval; never enable both schedules. Returning to .NET 8 is
  a temporary risk-accepted rollback, not a supported steady state.

**Approved dev execution (2026-12-30 UTC):** One ranked run
`de0775d1604b491581a47b55862a43a9` started at `01:07:53Z` with cap `1`.
The first page and existence check completed before the same instance
was suspended. The old Durable host `9b6a244d-f0ca-4379-94ae-1283c45bd1d7`
logged `Job host stopped` at `01:10:32.859Z`, after ARM confirmed
`Stopped`. Azure Activity Log recorded one successful stop and one
successful start. The original suspended checkpoint was verified after
start and the instance resumed once. Durable host
`041d1df6-8947-4d03-ace0-675edd39faa1` processed pages 2–5 and logged
completion at `01:13:06.505Z`. No page repeated, none of the five fixture
ETags changed, and the correlated window contained no upsert traces.
The runner's telemetry wait expired; a read-only follow-up query verified
the exact worker transition and all five scans without repeating work.
By `01:15:58Z` the original settings including `IdsPerPage=1000`, 13
functions, and five disabled starters were restored and verified, with
15 terminal instances and empty queues. Session journal:
`dev-flex-worker-recovery.jsonl`.

**Read-only rollback walkthrough:** The legacy dev app still reports
`DOTNET-ISOLATED|8.0`, no starter-disable, hub, or timezone override, and
repository references still target it for alert deployment and isolation
checks. The source hub defaults to `DurableFunctionsHub` per source
configuration. The ARM deployment list returned no entries, so the
exact retained legacy deployment package and any external/manual callers
remain to be inventoried before an actual handoff. No source change,
cutover, or live duplicate-start test was performed.

#### Cosmos recovery

Live control-plane metadata confirms periodic geo-redundant backups every
four hours, with eight hours of retention in dev and 24 hours in prod.
Both accounts write in West US 3. Prod `Games` is the sole container in its
database, uses `/id`, and has dedicated autoscale (1,000 RU/s maximum);
dev restore scope is its entire shared-throughput database. Azure Support
restores to a **new** account in the source write region, not in place or
into the dev rehearsal container. The signed-in principal has ARM support
ticket and Cosmos account write permissions, and `Microsoft.Support` is
registered. These do not establish technical-support entitlement or time
to restore. On 2026-12-30 UTC, the operator confirmed technical-support
coverage for this subscription; no request was opened. The named restore
requester and recovery objectives are not yet recorded. The operator
deferred the isolated restore decision until recovery objectives are
known. A four-hour cadence is not a guaranteed recovery point; restore
duration depends on support and data size and is not measured.

Record owner-approved maximum data loss (RPO) and downtime (RTO), the
rollback-retention window, and the decision on an isolated dev restore
rehearsal before approving production writes. For a restore, prepare the
account/database/container, precise UTC recovery time, and request for
network isolation. Confirm the new account's network controls and Entra
access before inspecting data; they are not inherited. Microsoft advises
contacting Support within eight hours of accidental corruption and
increasing retention to at least seven days as soon as possible; any
planned retention change, support request, restore cost, or cleanup needs
separate approval. The earlier ETag exercise proved selective repair only.
Keep a secure per-ID before/after body and ETag record for canary writes;
app rollback does not undo data changes.

References: [periodic backup behavior](https://learn.microsoft.com/azure/cosmos-db/periodic-backup-restore-introduction)
and [requesting a restore](https://learn.microsoft.com/azure/cosmos-db/periodic-backup-request-data-restore).

#### Exact-artifact promotion and production sequence

[Run 854](https://dev.azure.com/rpsingh129/Gamer%20Uncle/_build/results?buildId=854)
is retained and succeeded from `main` at `08a6145f69044e780e9ee2934f9e090918e5537a`.
Downloaded its `dropFunction` build artifact read-only and independently
matched the ZIP bytes and sidecar to the dev release SHA-256
`894242ad6e467d7864e9026e276c585eb803da337c2dccae7ea5fc1b15b4aaa4`.
The timeline shows that `DevDeployApi`, `FunctionalTestsDev`, and
`FunctionsValidationDev` were skipped. The current evidence stage depends
on successful `FunctionalTestsDev`, which depends on `DevDeployApi`.
The ordinary API path can proceed to unrelated production stages; do not
queue it just to unblock Functions. A new build from the same commit is
not proof of identical ZIP bytes.

The local [`pipelines/functions-promotion.yml`](../pipelines/functions-promotion.yml)
defines a separate manual-only, `main`-only promotion run. It imports the
retained classic build artifact from pipeline `2`, build `854`, validates
successful `main` provenance and the dev deployment stage, and verifies
the ZIP against a read-only SHA-256 independent of its sidecar. Read-only
ARM metadata confirmed the active dev deployment ID
`55d78e0e-fd95-45e3-a4e2-4e24e91ba0a0`; the run 854 hash log and deployment
record support this pin. The pipeline checks that deployment before and
after the unchanged API suite, not by granting blob access or claiming an
independent read of the bytes from the running host.

The same verified files are republished as the new run's `dropFunction`.
The run requires a secure dev evidence reference and a named manual review,
then a separate, default-off production code gate that reuses the target
guard and rehashes the ZIP. There are no API, mobile, or alert deployments,
sync starts, or scheduling changes. Existing pipeline behavior and gates
are unchanged. This YAML is prepared for review on `users/rajsin/v4.0.13`;
registration, resource authorizations and any execution are separate
decisions. It has not been registered or run. The runtime boundary remains
unverified until the new pipeline
identity can read the retained build and perform the dev attestation.
Azure DevOps expanded both production opt-in choices in preview-only mode;
the existing pipeline regression suite passed (53 tests). No run was
created by either preview.

Production `gamer-uncle-prod-function` is Running on Linux Y1/.NET 8 with
no explicit starter disables. No production Flex app exists. Prepare a
separate production IaC preview for the proposed West US FC1 replacement
in `gamer-uncle-prod-rg`, with isolated storage/hub, least-privilege identity,
and all starters disabled; refresh regional capacity, scope, costs, and
service-connection access before approval. The proposed storage name
`gameruncleprodflexsa` was available when checked, not reserved.

After the dev recovery and promotion gates: approve provisioning and
disabled code deployment separately; confirm backup and ownership; block
new legacy starts and drain the old hub without stopping its workers;
then approve a canary of at most five explicit IDs, a completion deadline
(proposed ten minutes), and numeric abort limits. Observe for the agreed
window (proposed minimum 60 minutes) and complete a bounded ranked
equivalent before switching callers/alerts and enabling Flex scheduling
only. The legacy production cron and lack of timezone override imply a
nominal `2027-01-01T00:00:00Z` occurrence; check timer status and avoid
overlapping the scheduled work rather than rushing the approval gates.
Retain source state for rollback; cleanup is separately approved.

### Functions promotion pipeline registration preflight

**Status:** Registered and scoped dev permission authorized. Run 858 failed
at the retained-build API check before API tests or deployment. PR #171 merged as
`04fbe2ce7105945c607a6a1ce6b74e0c4d9b75aa`; the merged promotion YAML
matches the reviewed file. Build 854 is still retained and successful.
Only pipeline definitions 2 and 3 exist; no promotion definition was found.

Propose registering `Gamer Uncle - Functions Promotion` in the existing
`rpsingh129` / `Gamer Uncle` project, using `pipelines/functions-promotion.yml`
on `main`, the existing GitHub repository service connection recorded on
pipeline 2, and hosted queue 18. Set skip-first-run during registration,
then verify the saved definition and preview the pinned merged revision.

Queue only `VerifyDev` with `deployProduction=false`, explicitly skipping
`ReviewFunctionsEvidence` and `DeployDisabledProductionFunctions`. Reuse
the prior named operator and point to the committed evidence record.
This run reads retained artifacts and dev metadata, executes the unchanged
dev API suite, and publishes test results and verified artifact copies.
It deploys nothing and does not approve any outstanding recovery decision.

The existing PAT can inspect builds/definitions but was denied the
service-endpoint inventory endpoint. Do not change credentials, grant
broad service-connection access, or authorize a production connection to
unblock this run. If registration or scoped dev resource authorization
is denied, report the exact blocker for the operator to resolve in ADO.

The operator approved registration with skip-first-run and one pinned
`VerifyDev`-only request. Created pipeline **4**, `Gamer Uncle - Functions
Promotion`, using the expected repository/YAML/GitHub connection and hosted
queue 18. Verified that no automatic run existed. The server preview for
the approved stage skip list contained only `VerifyDev` and the existing
`gamer-uncle-dev-sc` connection; no review or production stage was included.

Queued [run 858 / 20261230.1](https://dev.azure.com/rpsingh129/Gamer%20Uncle/_build/results?buildId=858)
at `2026-12-30T01:56:36Z`, pinned to the PR #171 merge with
`deployProduction=false`. It is `notStarted`; Azure DevOps shows
"Permission needed" specifically for `gamer-uncle-dev-sc`. The operator
must authorize **only pipeline 4** for that existing connection. No access
was granted, no jobs started, and no new run should be queued while 858
waits. Keep both later stages skipped and production off. No Azure resource
changes, deployment, or sync was performed.

On `2026-12-30` UTC, the operator approved authorizing only pipeline 4 for
`gamer-uncle-dev-sc`. The PAT's scoped read worked, but its permission write
returned HTTP 401. Opening the organization home in the existing personal
browser restored authenticated ADO context, after which the service
connection's Security page exposed the per-pipeline selector. Added only
`Gamer Uncle - Functions Promotion`. Independent readback verified that
pipelines 2, 3, and 4 are authorized and all-pipeline access remains off.
No Azure RBAC or production connection permissions changed.

The existing run resumed without a second queue request, then failed at
`2026-12-30T02:12:14Z`. The primary failure was the provenance guard's
`keepForever` check: the Build REST API 7.1 response omits that property,
although Azure CLI reports the retained flag. Direct API 6.0 readback
explicitly returned `keepForever=true` for the same successful pinned
build 854; all the other compared fields matched. The test-result publish
error was secondary because the job had stopped before running tests.
Evidence and production stages were skipped.

The local correction reads only the build metadata through API 6.0,
retaining API 7.1 for timeline and every provenance/hash/approval guard.
The exact corrected PowerShell block passed against authenticated,
read-only build and timeline responses. Publication and a new verification
run are still pending; nothing was deployed or synced.

### Promotion verification after retention fix

**Status:** Source provenance and artifact verification passed; dev release
attestation is blocked by malformed ARM metadata. PR #172 merged as
`56d027cd38c00b35a3a344dc3351354398d16ebe`. Reuse pipeline 4 and its
already-scoped dev connection authorization, pin this merged revision,
set `deployProduction=false`, and skip evidence review and production
deployment. No infrastructure, app setting, sync, or access change is
part of this retry.

Run 861 used the merged revision and skipped both later stages, but failed
the provenance guard at `2026-12-30T04:18:21Z`. Readback through both API 6.0
and Azure CLI then reported source build 854 with `keepForever=false`,
although its artifacts and all other expected provenance fields were
present. No cause for the different retention state is established.
The guard was not bypassed and API tests did not start.

The operator explicitly approved retaining only build 854 indefinitely
and retrying dev verification. Updated only its `keepForever` flag to
`true` through Build API 6.0 and verified the successful completed state
and pinned source commit were unchanged; no rebuild was requested.
Queued [run 862](https://dev.azure.com/rpsingh129/Gamer%20Uncle/_build/results?buildId=862)
once with the same merged revision, production off, and evidence and
production stages skipped. It failed at `2026-12-30T04:23:07Z`.

Run 862 successfully verified retained-build provenance, downloaded
`dropFunction`, matched the independently pinned ZIP hash, and extracted
the expected metadata. It then failed before API tests because the ARM
`sites/.../deployments` response contained JSON followed by an HTML error
page despite HTTP 200 and a JSON content type. The exact deployment GET
and newer API versions returned the same malformed shape under operator
credentials. No malformed or partial response was accepted, no approval
was bypassed, and both later stages were skipped. Response evidence and
request IDs are saved outside Git in
`dev-flex-deployment-metadata-invalid-response.*`.

A read-only alternative succeeded: the existing app's SCM endpoint at
`/api/deployments/55d78e0e-fd95-45e3-a4e2-4e24e91ba0a0` returned valid
JSON using an Entra bearer token from the existing Azure login. The exact
deployment ID, site name, active status, successful completion, and
`remoteBuild=false` all matched. The local pipeline correction uses that
single explicit SCM route, rejects redirects, and preserves every
deployment field check and the original runtime/isolation/discovery guard.
It does not use storage account keys or grant new access.

The exact corrected attestation function and the existing 13-function
host guard passed against the real dev app under operator credentials;
the subscription was pinned per command without changing global CLI
configuration. Azure DevOps expanded the correction in dev-only preview,
and the existing pipeline regression suite passed 53 tests. Execution
under the service connection still requires publishing/merging this
correction and a separately authorized retry. No deployment or sync was
performed by either verification run.

### Promotion verification after SCM attestation fix

**Status:** Passed under the CI service connection after PR #173 merged
as `18034d20b61b56cd26fc8b43e637d505002ff016`. Build 854 is explicitly
retained and pipeline 4 still has only its scoped dev connection permission.
Pin the merged revision, keep `deployProduction=false`, and skip evidence
review and production deployment. This request does not authorize any
deployment, sync, settings, retention, or permission change.

[Run 866](https://dev.azure.com/rpsingh129/Gamer%20Uncle/_build/results?buildId=866)
succeeded at `2026-12-31T05:54:37Z` on the pinned merge revision.
Only `VerifyDev` executed; `ReviewFunctionsEvidence` and
`DeployDisabledProductionFunctions` were skipped, with production off.
Source-build provenance, retained artifact download, and the independently
pinned SHA-256 checks all passed.

The existing dev service connection authenticated to SCM and verified the
pinned active deployment `55d78e0e-fd95-45e3-a4e2-4e24e91ba0a0` before
and after the API suite. Both host guards reported Running status and all
13 expected functions with the five starters disabled. The unchanged dev
API suite passed 45/45 in the normal pipeline profile, and the test-results
task successfully published all 45 results as test run 1244. The operator
PAT could not separately query the Test API (HTTP 401); counts and persisted
publication were verified through the successful task logs without changing
permissions.

Downloaded the republished `dropFunction` from run 866 and independently
verified that its 22,223,701-byte ZIP and sidecar both match the original
run 854 SHA-256:
`894242ad6e467d7864e9026e276c585eb803da337c2dccae7ea5fc1b15b4aaa4`.
This verifies the new pipeline's runtime authorization and artifact path.
It is not the manual evidence-review decision or production deployment
approval. No deployment, sync, source change, or new permission was part
of run 866. Production provisioning, recovery objectives/restore disposition,
the live rollback handoff, and cutover approvals remain open.

### Production Flex infrastructure and recovery sign-off

**Status:** Validated (template and preview only). Preparation is complete;
no production resource, permission, code, scheduling, or data change is
authorized yet.

**Proposed target:** Visual Studio Enterprise Subscription
`e1a26719-3504-42e4-bc8c-05aa63259e4b`, existing `gamer-uncle-prod-rg`,
West US. Reuse the narrow, validated dev Bicep pattern; this is not a new
application or a Durable storage-provider migration.

| Component | Proposed configuration |
|---|---|
| Empty replacement | `gamer-uncle-prod-function-flex`, Linux .NET 10 isolated; all five starters disabled before code |
| Hosting | `gamer-uncle-prod-flex-plan`, FC1, 2,048 MB, max one on-demand instance per scaling group, no always-ready instances |
| New storage | `gameruncleprodflexsa`, Standard LRS, TLS 1.2+, HTTPS, no shared-key or anonymous access |
| Deployment container | Private `function-releases`; same account also isolates host and Durable state from the legacy app |
| Durable hub | `GamerUncleProdNet10Flex`; both hub settings agree with the packaged `%DurableTaskHubName%` reference |
| Existing identity | `gamer-uncle-prod-function-uami`; reuse existing Cosmos data and telemetry access |
| Dependencies | Existing prod Cosmos `Games`, App Insights, and `BggApiBearerToken` via a Key Vault reference; no plaintext secret |
| New role assignments | Blob Data Owner, Queue Data Contributor, and Table Data Contributor on the new storage only; Key Vault Secrets User on the one BGG secret |
| Preserve production defaults | `Production`, `SyncGameCount=500`, `RankedSyncPages=70`, `IdsPerPage=1000`; preserve schedules in the artifact |

Read-only checks on 2026-12-31 UTC found both proposed globally unique
app/storage names available and no existing production Flex app/plan.
The existing production identity has Cosmos DB Built-in Data Contributor
and Monitoring Metrics Publisher assignments. The enabled BGG secret exists
in the RBAC-enabled production vault. Cosmos public network access is
enabled, with no IP or virtual-network filters; no networking change is
proposed. Legacy app, plan, identity roles, Cosmos, vault, API, and alerts
are not deployment targets. Names are checked, not reserved.

The expected incremental preview is nine creates: storage account, blob
service, private container, FC1 plan, Function App, and four narrowly
scoped role assignments. Require no modifications/deletions to existing
resources; inspect actual what-if before approving apply.

**Preparation only after approval:** Generate `infrastructure/functions/prod-flex.bicep`,
compile/lint it, validate its exact resource scope and existing references,
and obtain a provider-level incremental what-if. Do not apply it or grant
roles. Initial quota/price lookups returned a region-selection form and
no retail meters under ARM SKU `FC1`; neither represented zero usage or
zero cost. The subsequent capacity and mapped retail-meter evidence is
recorded below and must be refreshed before apply. No new Cosmos, API,
telemetry workspace, or always-ready compute is proposed; storage/transactions/logging and
future on-demand execution can still add cost. The allowed budget and
current regional capacity remain apply prerequisites.

**Recovery decisions required before production writes:** Confirm maximum
acceptable data loss (RPO), restoration downtime (RTO), named restore and
rollback owner, legacy retention window, and the decision on an isolated
dev backup-restore rehearsal. Propose a four-hour data-loss target and a
24-hour restoration target for discussion only, not a measured capability
or Azure guarantee; current four-hour periodic backups and Support-based
restore do not establish those objectives. Propose retaining the old app,
artifact, and history for seven days after cutover, with starters disabled;
cleanup still requires separate approval. Keep the already-verified
per-document snapshot/ETag controls for bounded canary writes. If the
objectives or restore disposition remain undecided, preparation can
continue but production writes stay blocked.

The operator confirmed the proposed subscription/West US target and
preparation-only scope, selected four-hour RPO and 24-hour RTO targets
subject to validation, and approved seven days of retained legacy resources
after cutover. The operator also requested preparation of an isolated dev
backup-restore proposal, with no Support request or restore action yet.
These decisions do not establish achieved RPO/RTO or authorize production
provisioning or writes.

**Validation checklist:** All validation checks pass only after Bicep
compilation/lint, provider-level incremental validation and what-if, exact
resource/role scope review, and applicable policy review. The deployment
is .NET 10 only; it creates no Node.js runtime. Require nine approved
creates with no modification/deletion of existing resources. An apply
still requires fresh capacity/cost review and explicit operator approval.

**Validation proof:** `prod-flex.bicep` compiled and linted. The standalone
Bicep validation helper passed CLI/authentication, compile, ARM validation
and what-if. Its text count included the legend; the machine-readable
Provider-level Incremental preview at `2026-12-31T06:46:47Z` confirmed
exactly nine creates and zero existing-resource modifications or deletions.
The exact five ordinary resource IDs, four role definitions/scopes, and
live production identity binding passed the session's fail-closed preview
check. Production source matches the reviewed dev template with only the
approved names, environment and sync-default substitutions.

ARM redacts app settings and identity, omits some defaults and leaves
reference expressions unresolved in what-if. Those fields were checked
against the compiled template and independently read existing identity,
not declared to be live on the uncreated app. Verify actual identity,
Key Vault reference resolution, settings, zero functions, and all five
disabled starters immediately after any separately approved bootstrap
and before code deployment. Static review found only the four intended
data-plane grants: three on the new storage and one on the existing
secret; no new Cosmos/telemetry grants are needed. Applicable policy review retained
MFA write/delete protections; the West Europe restriction does not match
West US. The selected resource changes introduce no Node.js runtime.

**Capacity refresh:** The Azure Portal Flex diagnostic, submitted with
`westus` selected, reported a quota of 250 cores / 512,000 MB and
"No action needed. Current usage is within limits." Its quota row displayed
`12/31/2026 05:54:05`. This is sampled output, not reserved capacity; numeric
usage was not inferred from missing samples. No quota increase or provider
registration was requested. Refresh before apply and execution. Evidence:
session `prod-flex-capacity-cost-preflight.json`,
`prod-flex-what-if.json`, and `prod-flex-preview-verified.json`.

**Retail compute estimate:** The FC1 ARM SKU maps to the Flex Consumption
`On Demand` retail meters, not a retail SKU named FC1. Current West US
USD pricing returned $0.000037 per GB-second and $0.000004 per ten
executions after the zero-priced tiers. One aggregate hour at 2 GB is
$0.2664 before execution-count charges, allowances/credits, storage,
transactions, and telemetry. This is a usage illustration, not a monthly
budget or a guaranteed cost ceiling. No always-ready tier is configured.

#### Isolated dev periodic-backup restore proposal

This is preparation only: do not open a Support case, modify retention,
create a restore account, grant access, or change any app configuration.

1. Use the dev account `gamer-uncle-dev-cosmos` in West US 3, not production.
   Because its database uses shared throughput, request the complete
   `gamer-uncle-dev-cosmos-container` database into a new isolated account;
   the recovery container is included, not a destination for an Azure
   backup restore. Do not precreate the destination account or overwrite
   either existing account. Confirm the final new account/RG, naming,
   network isolation, throughput, budget, operator, and cleanup scope with
   Support and the owner before approving the request.
2. Select a recent clean snapshot within the actual retained window,
   confirmed by Support. Do not request the historical December 29 test
   time after its eight-hour retention has elapsed. Propose temporarily
   extending dev retention to seven days before the request so the
   selected backup survives Support processing; this policy/cost change
   and restoration of the original policy require separate approval.
3. Keep the source unchanged. Capture at most five agreed document
   snapshots and ETags securely before and after the selected backup
   window. Establish that each compared source document was unchanged
   across that window; compare application fields on the restored target,
   not account-specific system ETags/IDs. The existing app must never
   point at the restored account. Ask for the new account without network
   access, then verify approved networking and separately approved,
   read-only Entra access before comparing records; these controls are
   not inherited from the source.
4. Record the Support-confirmed restore point and the start-to-verified-read
   wall-clock duration, including Support and access setup. Evaluate
   observed recovery-point lag against the four-hour target and verified
   restoration time against the 24-hour target. Do not claim either target
   achieved from backup configuration or the earlier ETag-only rehearsal.
5. Budget for an additional account, restored data/index storage, provisioned
   throughput and any extra backup copies; do not assume the source's free
   tier applies to the destination. Retain the evidence and request
   separate cleanup approval for only the new recovery resources. No
   deletion of source data, automatic repair, or production rollback is
   part of this proposal.
