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

**Production code-promotion validation proof (31 December 2026 UTC):**
The later code-only phase passed the shared baseline helper (CLI/auth,
compile, ARM validate and what-if), original build 854 timeline and exact
ZIP checks, current-main server preview, static role review, effective
subscription policy review and fresh target/source configuration checks.
Build verification reuses the successful original build/publish/regression
jobs and pinned ZIP; no replacement artifact was built. The existing
production connection role is Contributor on only the production RG;
its narrowly approved pipeline authorization now contains exactly 2 and 4.
The live target at `09:16:04Z` still has zero functions, five disabled
starters and a resolved Key Vault reference; the source baseline matches.
No Node.js application or container build is in scope. Four inherited
policy assignments were reviewed, including unchanged MFA protections,
West Europe restriction and the security benchmark.

The shared helper's text counts include property changes/legend entries,
not resource counts. Structured baseline what-if contains no resource
creates/deletes and seven apparent modifications involving unresolved
identity/storage references and provider defaults. It is not approval to
reapply infrastructure; this phase only queues the reviewed ZIP-promotion
pipeline. At this preflight, both mandatory manual gates were unapproved;
later operator decisions are recorded below. Detailed commands
and timestamps are preserved in session `prod-functions-code-*`,
`prod-functions-source-build-verification.json` and
`prod-functions-connection-permissions-after.json`; see the final code-only
preflight section for scope and execution status.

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
### Production empty bootstrap apply preflight

**Status:** Preflight passed; approved empty bootstrap deployed and verified
below. The
operator explicitly approved the exact nine creates, each of the four
scoped grants to the production identity, and a $5/month incremental
planning threshold (not an enforced spending cap). PR #174 merged as
`2a3a115b92b68a8dee249fecf877846238d82d6d`. Local source matches the merge.
The `2026-12-31T07:50:59Z` Provider-level Incremental preview again showed
exactly nine creates, four approved role assignments, and no existing
resource modification/deletion. The compiled input SHA-256 is
`896566339a6db6e72e4d48a65e59c4752344ea2bdbcf2c17b58984b7dd9fa24d`.
Immediately before apply, the three new top-level resource names were
absent. Operator permissions covered deployment creation and the requested
scoped grants.

The refreshed West US Flex diagnostic still reports 250 cores / 512,000 MB
and usage within limits, with displayed quota-row timestamp
`12/31/2026 05:54:05`. This is sampled evidence, not reserved capacity.
Retail rates are unchanged: on-demand compute $0.000037/GB-second and
$0.000004/ten executions; Hot LRS blob data starts at $0.0208/GB-month.
Storage/queue/table operations and telemetry are additional. The empty
app has no always-ready instances and no approved workload. The approved
incremental monthly planning threshold is $5; it is not an Azure-enforced
spending cap and no budget resource is in this template.

Apply scope is only the empty disabled app, FC1 plan, isolated storage,
blob service/private deployment container, and the four named grants to
the existing production identity. No code deployment, sync, source change,
scheduling, backup/restore request, additional grant, or cleanup is included.
The source remains Running/net8; its nonsecret configuration baseline is
saved securely for comparison after provisioning. If the apply fails or
is uncertain, inspect the specific deployment before considering any
retry; do not delete resources or broaden access automatically.

**Final apply validation proof:** After the explicit apply/grant/cost
approval, the required validation helper again passed CLI/authentication,
Bicep compilation, ARM provider validation and incremental what-if.
Lint passed, and the newly compiled input still matches the reviewed
SHA-256 above. Static role/principal/scope checks and current applicable
policies passed; MFA protections remain in force. The target is .NET 10
only, with no Node.js runtime. Resource names and nonsecret source baseline
are recorded, and code, workload and cutover remain outside this approval.

### Production empty bootstrap applied and verified

**Status:** Deployed (empty infrastructure only). The one approved
Incremental deployment `functions-flex-prod-bootstrap-20261231` succeeded
on `2026-12-31T08:40:39Z` in subscription
`e1a26719-3504-42e4-bc8c-05aa63259e4b`, existing
`gamer-uncle-prod-rg`. The existing group's metadata location remains
West US 2; the new app, plan and storage are in the approved West US.
No retry, code upload, workload, source change or cutover was performed.

The final Provider-level what-if at `2026-12-31T08:39:09Z` again contained
exactly nine creates and no existing-resource modifications/deletions.
The deployment used the exact session `prod-flex-prepared.json`, SHA-256
`896566339a6db6e72e4d48a65e59c4752344ea2bdbcf2c17b58984b7dd9fa24d`,
without rebuilding or changing the approved input. Deployment outputs and
all nine successful Create operations match the preview resource IDs;
other operations were only approved dependency reads and output evaluation.

Live verification completed at `2026-12-31T08:50:07Z`:

- `gamer-uncle-prod-function-flex` is Running, Linux FC1/.NET 10 isolated,
  2048 MB, maximum one on-demand instance per scaling group, and zero
  always-ready instances. HTTPS and web/SCM TLS 1.2 are configured.
- The app uses only the existing production user-assigned identity.
  Exactly the three approved storage data roles exist on
  `gameruncleprodflexsa` for that identity, plus Key Vault Secrets User
  on the existing `BggApiBearerToken` secret only. Actual principal,
  role definitions, assignment IDs and scopes match the approved creates;
  no Cosmos, telemetry or broader grants were added.
- Storage is Hot Standard_LRS/StorageV2 with shared keys and anonymous
  blobs disabled, HTTPS/TLS 1.2 enforced, and the private
  `function-releases` container. Deployment and host/Durable storage use
  the expected managed identity and this new account.
- Both hub settings equal `GamerUncleProdNet10Flex`. All five starter
  disable flags are `true`; Production, the existing production Cosmos
  and telemetry targets, and defaults 500/70/1000 match the approved
  configuration. The BGG setting remains a versionless Key Vault
  reference; Azure reports `Resolved` using the user-assigned identity.
  No secret value was read into the execution evidence.
- The replacement has **zero deployed functions**. The unchanged legacy
  app remains Running on .NET 8; its site, plan, identity, runtime,
  selected nonsecret settings and starter/hub overrides match the saved
  pre-apply baseline. This comparison does not certify a drained or idle
  Durable workload.

Azure-reported endpoint:
https://gamer-uncle-prod-function-flex.azurewebsites.net .
A single HTTPS `GET /` returned 200 at `2026-12-31T08:50:40Z`; this proves
root reachability only, not a deployed Functions workload or its Cosmos
and Durable data-plane behavior. No sync starter was invoked.

Sanitized evidence is retained in session files
`prod-flex-bootstrap-execution.json`,
`prod-flex-bootstrap-verification.json`,
`prod-flex-bootstrap-endpoint.json`,
`prod-flex-preview-verified.json`, and
`prod-flex-apply-validate-status.json`. The owned generated validation
status and compiled JSON were removed from the checkout after archival;
the reviewed Bicep is unchanged. This record remains local/uncommitted.

The $5/month incremental planning threshold remains advisory, not an
Azure spending cap. Production connection authorization, same-run manual
evidence review, exact-artifact code promotion, workload/canary permission,
legacy drain/rollback handoff, scheduling and cutover remain separate
gates. The periodic-backup restore rehearsal is still proposal-only;
four-hour RPO/24-hour RTO are not yet demonstrated. Retain the legacy app
until its separately approved drain and seven-day post-cutover retention
procedure; no cloud cleanup was authorized or performed.

### Production disabled-code promotion preflight

**Status:** Deployed (disabled code only); run 870 succeeded. Both manual
gates were completed by the operator, not approved automatically.
The operator requested the next
steps after the successful empty bootstrap. Prepare a code-only promotion
through existing pipeline 4, using retained build 854 and the pinned
`894242ad6e467d7864e9026e276c585eb803da337c2dccae7ea5fc1b15b4aaa4`
ZIP; do not rebuild. Refresh provenance, pipeline expansion, scoped
service-connection authorization and target safety before requesting any
new permission or production deployment.

All five replacement starters must remain disabled. No source setting,
timer, production data, backup policy, recovery account or caller may be
changed in this phase. Same-run evidence review and the production
code-only approval must remain intact. Record outstanding restore,
rollback and cutover decisions honestly; do not treat the infrastructure
apply or run 866's skipped gates as production code approval.

**Read-only findings (2026-12-31T09:08Z):** Current GitHub `main` remains
`2a3a115b92b68a8dee249fecf877846238d82d6d`. Its promotion YAML, shared
deployment template and target guard exactly match the reviewed local
files. Registered pipeline 4 still uses that YAML and the correct GitHub
repository. Build 854 remains successful and explicitly retained, from
the pinned source commit. The republished ZIP independently matches the
approved hash and original 22,223,701-byte length. A preview-only request
returned run ID `-1`, with all three stages and both manual approval jobs
intact, production opt-in true and no skipped stages; no run was queued.

After operator-completed browser sign-in, read-only inspection identified
production connection `d8914d42-2926-4d93-ab55-8c99ab10d21a`,
`gamer-uncle-prod-sc`, using workload identity federation. Only existing
pipeline 2 is authorized. The browser offers `Open access`, confirming
unrestricted pipeline access is not enabled; do not enable it. The PAT
cannot enumerate endpoints (HTTP 401), but the narrower pipeline-permission
GET succeeded. No permission was changed.

The connection's existing principal `8f4181aa-3638-4026-be0e-6e2b77a0008f`
(client `18362cd0-56ad-421c-beae-9559ecf599c8`) already has Contributor
only on the production RG in the assessed subscription. This was verified
using a subscription-selected token and ARM role inventory, without
changing global CLI context or adding Azure RBAC. Direct Graph CLI
lookups initially selected the unrelated default account; no sign-out,
policy change or access workaround was performed.

**Proposed next execution, subject to explicit approval:** Add only
pipeline 4 to this existing production connection, preserving pipeline 2
and restricted access. Queue one pipeline 4 run pinned to the current
`main` commit, with the original build/hash, production opt-in true and
no skipped stages. It runs the required unchanged dev API profile once,
then pauses for same-run dev-evidence review and the separate production
code-only approval. Do not treat either approval as permission for
workloads or cutover.

After those decisions, deploy only the retained ZIP to
`gamer-uncle-prod-function-flex`, West US, existing Visual Studio Enterprise
subscription `e1a26719-3504-42e4-bc8c-05aa63259e4b`. Verify the runtime,
13 functions, five disabled starters, isolated hub/storage and unchanged
legacy configuration. No new infrastructure or Azure grant is proposed.
On failed or uncertain deployment, inspect the exact attempt and keep
starters disabled; do not blindly retry, enable a schedule, or change the
legacy app.

Propose retaining the $5/month incremental planning threshold for this
code-only phase, including host readiness and associated validation.
It is not an enforced cap or approval for later workloads. Source drain,
external caller/legacy artifact inventory, actual rollback handoff,
backup-restore rehearsal and demonstrated RPO/RTO remain incomplete and
must block production writes and cutover, not be marked passed by this run.
This explicit disposition must accompany the named evidence review.

The operator explicitly approved adding only pipeline 4 to the existing
production service connection, queueing one gated promotion run, and
extending the advisory $5/month incremental planning threshold to this
code-only phase. The run must pause at both existing manual approval
gates; this approval does not authorize automatically approving either
gate. Preserve existing pipeline 2 access and keep unrestricted access
off. No new Azure RBAC, workload, source change or cutover is approved.
For this phase the execution recipe is the existing Azure DevOps
Functions-only pipeline using the retained ZIP (AZCLI/API queueing), not
another Bicep infrastructure apply.

**Validation checklist for this code-only phase:**
- [x] All validation checks pass for queueing the gated run only.
  - [x] Core validation: CLI/authentication and the shared read-only
    compile/ARM-validate/what-if helper against the existing prod template.
    This is baseline validation only; do not apply the template again.
  - [x] Docker build: not applicable; this is a retained .NET Functions ZIP.
  - [x] Applicable Azure Policy review.
  - [x] Static identity/data-role review and resolved .NET 10 runtime;
    no Node.js application runtime is deployed.
  - [x] Exact retained ZIP/provenance, current-main server preview, scoped
    connection authorization and fresh disabled-target/source checks.

**Scoped authorization result:** The one approved browser selection
persisted. A subsequent API read at `2026-12-31T09:13:28Z` confirms exactly
pipelines 2 and 4 authorized for the existing production connection.
Unrestricted access remains off; no user/project permissions or Azure
roles were changed.

**Approved run queued:** Pipeline 4 created
[run 870](https://dev.azure.com/rpsingh129/Gamer%20Uncle/_build/results?buildId=870)
at `2026-12-31T09:26:05Z`, pinned to the approved `main` commit with
production opt-in true and no skipped stages. It was submitted once.
The actual server response confirms the revision and parameters.

At `2026-12-31T09:30:09Z`, `VerifyDev` had succeeded,
`ReviewFunctionsEvidence` was in progress at its `ManualValidation`
task, and `DeployDisabledProductionFunctions` had not started. The
same-run logs independently confirm the exact pinned ZIP hash and active
dev deployment `55d78e0e-fd95-45e3-a4e2-4e24e91ba0a0` before and after
the unchanged API profile. All **45 tests passed**, with zero failures
or skips; the publishing task persisted 45 results as test run **1256**.
The verified ZIP and sidecar were republished successfully in this run.

The browser also displays one manual validation requiring review and
production deployment `Not started`. No manual gate was approved or
rejected by the agent. The next action is the named operator's explicit
same-run `ReviewFunctionsEvidence` decision; the separate
`ApproveProductionCode` gate must still be decided afterward. The pending
recovery/source-handoff limitations remain visible in the evidence
reference and must not be marked passed.

Production remains at the empty bootstrap state; no code upload, starter
enablement, sync, source change or cutover was performed. No further run
or retry is approved by this result. Session evidence:
`prod-functions-code-promotion-submission.json`,
`prod-functions-code-promotion-run870-status.json`,
`prod-functions-code-promotion-run870-timeline.json`,
`prod-functions-code-promotion-run870-dev-evidence.json`, and
`prod-functions-code-validate-status.json`. Generated validation status
and compiled JSON were archived/removed; only this existing execution
record is modified in the checkout, uncommitted.

**Evidence approval confirmed:** After the operator reported completion,
the `2026-12-31T09:34:22Z` read confirmed `ReviewFunctionsEvidence`
succeeded; its manual task completed at `09:33:46Z`. The separate
`ApproveProductionCode` manual task has been waiting since `09:33:50Z`.
The code-deployment job has not started. No agent gate approval, retry,
code upload, workload or source change was performed. The next action is
the named operator's explicit code-only decision in the same run.

### Production disabled-code promotion completed

**Status:** Passed for code deployment and host readiness only. After the
operator reported approval, Azure DevOps confirmed the separate
`ApproveProductionCode` manual task succeeded at
`2026-12-31T16:26:29Z`. Existing run 870 continued without another run,
retry, agent approval or gate bypass. All three stages succeeded; the
run completed at `2026-12-31T16:28:02Z` from the approved
`main` commit `2a3a115b92b68a8dee249fecf877846238d82d6d`.

The production job verified SHA-256
`894242ad6e467d7864e9026e276c585eb803da337c2dccae7ea5fc1b15b4aaa4`
at `16:27:01Z`, validated the disabled isolated target, and deployed the
same retained ZIP between `16:27:23Z` and `16:27:39Z`. It performed no
rebuild or unrelated API/mobile/alert deployment. At `16:27:57Z` the
post-deployment guard confirmed host `Running` and all 13 artifact
functions discovered. This evidence establishes the pipeline's verified
artifact-to-upload chain; it does not claim an independent download/hash
of bytes from the running host.

Independent live readback at `2026-12-31T16:32:57Z` confirmed:

- The [production replacement](https://gamer-uncle-prod-function-flex.azurewebsites.net)
  remains Linux FC1/.NET 10 isolated, 2048 MB, maximum one on-demand
  instance per scaling group, and zero always-ready instances.
- All 13 function names exactly match the verified artifact manifest.
  All five HTTP/timer starters remain disabled. Both hub settings still
  name `GamerUncleProdNet10Flex`; managed-identity deployment and
  host/Durable storage still use the isolated new storage account.
- The identity, four narrowly scoped data roles, private deployment
  container, TLS/HTTPS controls, production defaults, Cosmos target and
  existing telemetry target are unchanged. The versionless BGG Key Vault
  reference still reports `Resolved`.
- The legacy production app remains Running on .NET 8. Its site, plan,
  identity, runtime, selected nonsecret settings and starter/hub overrides
  match the pre-bootstrap baseline. No source change or drain was
  performed; this is not a source-idleness certificate.

No sync starter was invoked, no production data test was performed, and
no schedule, caller, alert, backup policy, recovery account or resource
cleanup was changed. Normal workload behavior and Cosmos/Durable
execution on production remain unproven by host discovery. The selected
four-hour RPO/24-hour RTO are still targets, not demonstrated recovery
capabilities; the actual backup restore and legacy rollback handoff
remain incomplete.

Before any production write, complete the recovery/source-handoff
decisions and separately approve source starter blocking and drain,
the exact bounded canary inputs, deadlines, observation and numeric
abort limits. Do not enable the replacement schedule or retire the legacy
app under this code-only approval. The seven-day legacy retention clock
starts after the separately approved cutover, not this deployment.

Evidence: session `prod-functions-code-promotion-run870-completion.json`,
`prod-functions-code-promotion-run870-timeline.json`,
`prod-functions-code-promotion-run870-production-evidence.json`, and
`prod-functions-post-code-verification.json`. The execution record is
local/uncommitted; no git publication is implied.

### Recovery rehearsal and legacy rollback preflight

**Status:** Planning and read-only inventory. The operator requested the
next steps after the disabled production deployment. Prepare the isolated
dev periodic-backup restore rehearsal and complete the legacy rollback
inventory before proposing production writes or cutover.

Use the existing Visual Studio Enterprise subscription
`e1a26719-3504-42e4-bc8c-05aa63259e4b`. Assess dev Cosmos in its actual
write region, West US 3, separately from the Functions hosting region.
Refresh backup/throughput/storage metadata, supported restore procedure,
target naming/isolation and cost. Inventory the legacy production
artifact, starters, timer, known callers and rollback dependencies without
changing them. Do not equate missing ARM deployment history or quiet
telemetry with absence of an artifact, callers or active work.

No Support request, backup-policy change, restored account, access grant,
document snapshot, source starter change, sync or cleanup is authorized
by this preflight. Present the concrete scope and required decisions
before any such action. The four-hour RPO/24-hour RTO remain targets,
and production replacement starters must remain disabled.

**Read-only findings (31 December 2026 UTC):**

- At `16:49Z`, dev Cosmos still uses periodic Geo backups every 240
  minutes, retained for eight hours. Its one database,
  `gamer-uncle-dev-cosmos-container`, has shared autoscale capped at
  1,000 RU/s and contains `Games` and the TTL recovery container.
  The source write region is West US 3. The restore must include the
  whole shared-throughput database; expired TTL documents are not a
  suitable comparison fixture.
- Latest hourly storage samples (`15:52Z`) report 15,564,800 data bytes
  and 5,787,648 index bytes in `Games`, with zero reported for the TTL
  container. These are averages, not an exact backup size. Source free
  tier does not establish a free restored account.
- West US 3 autoscale retail pricing is $0.012 per 100 RU/s-hour.
  At the full 1,000 RU/s ceiling, 48 hours is $5.76 for throughput alone;
  storage, additional backups, networking and any applicable Support
  charges are additional. The periodic Snapshot backup meter is
  $0.12/GB-month; do not substitute the unrelated DocumentDB GRS or
  continuous/PITR meters. Propose a separate $10 incremental rehearsal
  planning threshold, not an Azure spending cap. Stop for another
  decision if Support proposes greater throughput, additional regions,
  a paid support-plan purchase, or longer target retention.
- The proposed account `gamer-uncle-dev-restore-20261231` is available
  and `gamer-uncle-dev-recovery-rg` does not exist. This does not reserve
  either name. Ask Support to confirm the new RG/account scope before
  creation; do not precreate a Cosmos account.

**Legacy rollback artifact recovered:** Although both ARM and direct
Entra-authenticated SCM deployment history returned no entries, the
source's existing package pointer identified an actual deployment ZIP.
The original blob was downloaded read-only, not rebuilt or repacked:
35,897,915 bytes, SHA-256
`e63fa64e4077e8127d0c2964d31846be799fc14a11d33e0b33b0eeb9e14b8c3a`.
Its runtime configuration says `net8.0`, its metadata matches all 13
source function names, and its host configuration names
`DurableFunctionsHub`. The archive is retained only in the session as
`legacy-prod-net8-function.zip`; no code was executed. SAS credentials,
tokens and full signed URLs were not persisted in the evidence.

Legacy production metadata at `16:49Z` confirms three Function-authenticated
POST starters and both timer bindings enabled, with Production environment
and no timezone/hub/disable override. The production cron remains
`0 0 0 1 */6 *`, nominally `2027-01-01T00:00:00Z` (4 p.m. Pacific today);
the dev-named timer's environment guard must also be preserved.

Known manual starter scripts are `trigger-prod-durable-function.ps1`,
`test-prod-function.ps1`, and `Monitor-DurableFunction.ps1 -TriggerSync`.
They can change `SyncGameCount` and invoke the legacy app, with master-key
fallback; they must not be used during a source-start freeze.
`quick-function-fix.ps1` can change identities/settings/roles and restart
the app, so it is not a read-only monitoring tool. The pipeline's alert
resource lookup still names the legacy app; `sourceAppName` references
in the Flex templates are isolation checks, not sync callers.
No script was run or changed. A sanitized 30-day source-role request
query returned no matching rows; that does not prove there are no external
callers. Operator confirmation of other schedulers, runbooks, users and
key holders remains required.

**Proposed next approved scope:**

1. Change only dev Cosmos periodic retention from 8 to 168 hours, preserving
   the 240-minute interval, Geo redundancy, and all other source settings.
   Microsoft's guidance recommends at least seven days before requesting
   periodic restoration. Reducing retention afterward requires its own
   approval; do not do that automatically.
2. Read only dev `Games` documents `bgg-420033` and `bgg-421006`, with their
   existing `/id` partition keys, before and after the agreed backup
   window and for comparison with the restored copies. Store bodies and
   ETags privately outside the repository/logs. Existing operator data
   access is already present; no source role or key is needed. Stop on
   missing/changed samples rather than modifying or silently replacing
   them. Choose the exact clean UTC backup point with Support only after
   the evidence window is established.
3. Prepare the Support request below for operator contact review and
   submission. Request a new, network-disabled, single-region West US 3
   account using the same shared autoscale ceiling, not an in-place
   restore or a precreated target. Confirm the exact snapshot and target
   properties before Support begins restoration. Do not point any app
   at the restored account. Target data roles and temporary read networking
   require separate approval after its actual state is known.
4. Propose observing a $10 incremental rehearsal threshold and reviewing
   target retention no later than 48 hours after it becomes available.
   No automatic deletion, source repair, policy rollback, production
   starter change or cutover is included. Measure complete wall-clock
   recovery, including Support and access setup; report unmet RPO/RTO
   targets rather than assuming success.

**Support request draft (not sent):** Planned periodic-backup restore
rehearsal; no outage, deletion or corruption is being reported. Service
`Cosmos DB`, category `Backup and Restore / Restore data for my account`
(`d9516a10-74b5-45f4-943d-a5281d7cf1bb` /
`5d796926-9097-ca55-3e36-5389266c8a14`). Source is
`gamer-uncle-dev-cosmos` in `gamer-uncle-dev-rg`, subscription
`e1a26719-3504-42e4-bc8c-05aa63259e4b`. Restore the complete
`gamer-uncle-dev-cosmos-container` database to proposed new account
`gamer-uncle-dev-restore-20261231`, proposed new RG
`gamer-uncle-dev-recovery-rg`, West US 3, without network access.
Retain the 1,000 RU/s shared autoscale ceiling and single region;
do not assume free tier. Agree an exact clean UTC backup point before
restoring. No source modification, application repointing or data copy-back
is requested. Four-hour RPO/24-hour RTO are rehearsal targets to measure,
not promised service levels. Do not attach document bodies or credentials.

Evidence: session `recovery-preflight-cosmos-20261231.json`,
`recovery-preflight-legacy-20261231.json`,
`recovery-preflight-legacy-artifact-20261231.json`,
`recovery-preflight-legacy-package-proof.json`,
`recovery-preflight-storage-metrics.json`,
`recovery-preflight-retail-prices.json`,
`recovery-preflight-snapshot-read-access.json` and
`recovery-preflight-legacy-caller-telemetry.json`.

### Approved dev recovery preparation

**Status:** Retention and initial private snapshots complete; Support request
prepared for operator submission. On 31 December 2026 Pacific time, the operator explicitly
approved extending dev Cosmos retention from 8 to 168 hours, reading the
two named dev game documents, preparing the Support request for their
final portal submission, and a $10 additional rehearsal planning
threshold. Other legacy callers/key holders are unknown; production
cutover must remain blocked.

Fresh preflight on 1 January 2027 UTC still reports Periodic/240-minute/Geo
backups with eight-hour retention on `gamer-uncle-dev-cosmos`, West US 3.
The approved target name remains available. Change retention only,
preserve the other settings, and do not reduce it automatically.
Capture initial private document snapshots now and re-read them across
the eventual Support-confirmed backup window before comparing restored
copies. Do not invent a backup timestamp from the four-hour cadence.
No Support submission, restore, target access, cleanup, production
starter change or cutover is authorized.

**Executed on 1 January 2027 UTC:** The single approved
`az cosmosdb update --backup-retention 168` completed on the dev account
and an independent readback reported provisioning `Succeeded`. At
`03:15:33Z`, retention was 168 hours, with Periodic mode, the 240-minute
interval, Geo redundancy and selected consistency/region/network/free-tier/
identity settings unchanged. No production resource was changed.
The approved $10 threshold remains advisory; retention was not reduced
automatically.

Both approved dev `Games` documents, `bgg-420033` and `bgg-421006`, were
read once with existing Entra data access at `03:16:38Z`. HTTP 200, exact
IDs and present ETags were verified. Bodies and ETags were persisted in
the session's restricted `private-dev-recovery-samples` directory, with
access limited to the current Windows principal and SYSTEM; they were
not printed, added to source control or attached to the Support draft.
No documents, permissions or keys were changed.

Initial samples alone do not establish a clean completed backup or an
unchanged backup window. The operator must submit the prepared request
and agree a retained completed periodic backup after the initial capture.
Re-read these same two samples after that Support-confirmed backup point,
confirm they are unchanged across the window, and stop on changes rather
than substituting or modifying them. Do not invent the point from backup
cadence or claim the four-hour RPO/24-hour RTO achieved.

The request is ready in session
`dev-periodic-restore-support-request.txt`, marked as a planned drill with
no outage/corruption. It preserves the approved proposed account
`gamer-uncle-dev-restore-20261231` and RG `gamer-uncle-dev-recovery-rg`,
single-region West US 3, whole shared-throughput database, network-disabled
target, and shared autoscale maximum 1,000 RU/s. Neither name existed
when rechecked. The operator will provide contact details and perform
final portal submission. **No ticket was submitted and no restored
account was created.** Support must confirm feasibility, cost, exact
backup point and target controls before restoration proceeds. Target
access/network changes and cleanup remain separately gated.

Other legacy production callers/key holders remain **unknown**, as
explicitly confirmed by the operator. Production cutover remains blocked;
the previously recorded nominal legacy timer time is now in the past,
not evidence that it ran, completed or drained. No production starter,
schedule, data or caller was changed by this recovery preparation.

Sanitized evidence: session `recovery-dev-retention-update.json` and
`dev-recovery-samples-initial-summary.json`. The existing execution record
remains local/uncommitted. The next action is the operator's Support
submission, not another deployment or live production sync.

### Operator-controlled recovery path approved

The operator requested continued progress without a dependency on external
Support. No Support ticket has been submitted; pause that proposal.
Support is required to restore the existing Cosmos periodic backups, not
for the .NET upgrade or document-scoped snapshot/ETag repair.

The operator explicitly approved deferring the whole-database backup-restore rehearsal and using
the already-passed isolated dev selective-repair evidence plus private
per-ID pre-write snapshots for a separately approved bounded production
canary. This narrower coverage does not establish whole-account recovery
or achieved four-hour RPO/24-hour RTO. The operator explicitly accepted that limitation as the narrower recovery
gate for preparing a separately approved bounded canary.

This amendment approves planning only; all production write/cutover gates remain intact.
Unknown legacy callers/key holders, source starter isolation/drain, canary
inputs and observation/abort limits remain unresolved. No backup-mode
conversion, Support submission, retention reduction, new resource, key
rotation, starter change or production write is authorized by this proposal.
The seven-day dev retention remains in effect pending a separate reduction
decision. Continue with operator-controlled source/cutover preparation,
not another dev fault test or full-account restore.

The primary migration specification now records the approved recovery-scope
amendment. No Support submission or whole-database restore rehearsal is
required to continue this preparation. Keep private snapshots for every
approved production canary ID and use ETag-guarded, separately approved
repairs if needed. Full-database recovery and RPO/RTO remain unverified.
No cloud configuration or production data was changed by the amendment.

### Source isolation and drain preparation

**Status:** Read-only preparation. The operator requested the next steps
under the approved Support-independent recovery plan. Refresh actual
legacy Durable state and starter/ingress configuration, and determine how
to prevent both ordinary and master-key HTTP starts while retaining
orchestration/activity processing. Unknown callers must not be silently
assumed absent or harmless.

Prepare the exact source-only changes, status-read mechanism, drain
deadline, and stop/recovery conditions before seeking execution approval.
No source starter, ingress, key, worker, schedule, production document or
replacement setting is changed by this preparation. Keep replacement
starters disabled. No canary or cutover is authorized yet.

**Live source findings (1 January 2027 UTC):** Fully paginated filtered
Durable GETs found one Running legacy instance at `03:29:35Z`:
`d5a11d20dc7848d6acc11d5ba7d22fbe`, `DurableRankedSyncOrchestrator`,
created at `00:00:00Z`. The Flex hub had zero nonterminal instances at
`03:29:43Z`. Source timer telemetry confirms activity at the scheduled
time; source-role page-fetch telemetry reached page 22 at `03:28:29Z`
within the configured 70-page run. This is not a durable checkpoint or
completion forecast. The instance has no custom-status checkpoint.
Do not change the source settings or terminate/restart it while this
work remains active.

The legacy main and SCM sites currently allow all inbound traffic; there
are no private endpoints. All five source starter flags are absent, while
the five replacement flags remain true. Function disable flags do not
block master-key starts, and Durable system-key holders can use direct
orchestration-start webhooks independently of the three custom starters.
Unknown holders therefore require a technical ingress quarantine, not
an assumption that disabled flags alone establish isolation.

Changing source app settings restarts the app. Changing Linux
`publicNetworkAccess` also triggers a restart, so do not use that property
as a shortcut. Propose waiting for the current run and any other source
work to become terminal, then adding priority-100 IPv4/IPv6 deny-all rules
to **both** legacy main and SCM ingress, preserving existing rules, and
setting only the five source disable flags to true. Keep the source app
Running with its original code, storage, hub, identities and
orchestration/activity functions. Setting the flags may recycle the host
after the verified terminal boundary; no explicit app stop is proposed.

**Post-quarantine status access:** The ARM hostruntime status proxy returned
a Forbidden extensions response and is not a viable monitor. The signed-in
operator's existing subscription Owner role does not provide Entra table
data reads. Source storage binding and ARM metadata independently confirm
the actual `gameruncleprofuncstorage` /
`DurableFunctionsHubInstances` table.

Propose one `Storage Table Data Reader` grant
(`76199698-9eea-4c19-bc75-cec21354c6b6`) to the already-verified operator
principal `a6e945ef-c160-4f19-9282-c6c8f933cbd7`, scoped only to
`/subscriptions/e1a26719-3504-42e4-bc8c-05aa63259e4b/resourceGroups/gamer-uncle-prod-rg/providers/Microsoft.Storage/storageAccounts/gameruncleprofuncstorage/tableServices/default/tables/DurableFunctionsHubInstances`.
This allows status inspection without opening source HTTP ingress,
using account keys, or granting account-wide data access. Verify a read
of the known active instance against the HTTP inventory before trusting
the table as the drain monitor. Do not grant History, Queue, Blob or
Cosmos access. Removal of this reader grant requires separate approval.

After verified ingress denial and disabled flags, exhaust the Instances
table's status pagination and confirm no nonterminal instances. Probe
main/SCM with non-starting GETs for expected access denial and verify no
private bypass, unchanged worker/hub configuration and disabled Flex
starters. Unknown caller identities remain an operational handoff
limitation; verified technical quarantine is proposed as the source-start
block for a separately approved bounded canary, not automatic full cutover.
Stop on unexpected configuration, denied status access, active work,
incomplete inventory or failed isolation checks. Do not auto-enable
anything, terminate/purge instances, delete resources, or perform a sync.

Approval can cover the one reader grant now and conditional source
quarantine only after an immediately verified terminal boundary. A
bounded wait of 30 minutes is proposed; if work remains active, report
the state and make no source changes. Do not leave an automation to apply
the freeze later without a fresh live check. Canary inputs and writes
remain separately gated.

Evidence: session `prod-source-isolation-active-inventory.json`,
`prod-source-isolation-running-checkpoint.json`,
`prod-source-isolation-page-progress.json`,
`prod-source-isolation-timer-traces.json`,
`prod-source-isolation-table-metadata.json`, and
`prod-source-isolation-storage-binding.json`. No source change or grant
has been applied by this preparation.

**Operator approval:** The operator explicitly approved the one
table-scoped reader grant and conditional source quarantine, with a
maximum 30-minute read-only wait in this turn. Apply no source freeze
while any work is nonterminal. The grant must be verified first, and
every freeze action requires an immediate complete source-state check.
No canary, write, schedule switch, instance termination or cleanup is
included.

**Reader access verified:** The one approved grant was created at
`2027-01-01T03:43:19Z`, assignment
`81629475-6341-437e-9760-49a638b3604c`. Live ARM readback confirmed
the exact operator, Table Data Reader role, and single Instances-table
scope. Entra table GET returned the known source instance with status
Running at `03:43:55Z`, matching the HTTP inventory. No account keys,
write permissions or other data-role grants were used.

The bounded read-only monitor is running with a fixed
`2027-01-01T04:13:13Z` deadline. It queries only nonterminal instance IDs,
statuses and timestamps, exhausts pagination, and performs no source
mutations. Source configuration and ingress rules were saved before any
freeze; they remain unchanged while the scheduled run is active.
Conditional freeze is still pending, not executed. A terminal or timed-out
result must be inspected before proceeding; no automatic later
automation or blind retry is authorized.

### Streamlined finish strategy for operator decision

The operator requested a level-set and a less conservative path to the
migration outcome. The engineering/build, representative dev workload
validation, exact-artifact promotion, and disabled production code release
are complete. Do not repeat them or introduce another Support-dependent
recovery gate. The remaining work is the operational switch, not further
runtime implementation.

Propose one consolidated change window: verified legacy-start quarantine
and accounted-for source work; one bounded production ranked canary that
also proves the expected document write and unchanged API readback;
a proposed 15-minute post-completion observation with zero unexpected
changes/failures/duplicate starts; then the necessary operational
caller/monitoring/scheduling switch. A quiet observation period alone does
not prove the workload. Exact canary inputs and the write/switch scope
still need the consolidated execution approval.

Verified technical ingress quarantine can block unknown key holders;
an exhaustive caller identity investigation is not proposed as another
prerequisite. Unknown identities remain documented for the handoff.
Full-database recovery and four-hour RPO/24-hour RTO remain unverified,
as already accepted for the narrower recovery path. Preserve document
snapshots/ETag safeguards and seven-day disabled legacy retention.

At `2027-01-01T04:02:10Z`, the existing read-only monitor still reports
one Running source instance, `d5a11d20dc7848d6acc11d5ba7d22fbe`, created
at `00:00:00Z`. The operator must choose between natural completion and
an expedited, explicitly approved termination of this seasonal run after
blocking new starts. Termination leaves previous writes intact and does
not cancel already-running activities; verify those have quiesced before
any replacement write. Do not assume termination is a synchronous drain.

The existing bounded monitor remains read-only through its previously
approved deadline. Hold source mutations while this strategy is being
reconsidered. No termination, canary or operational switch is authorized
by this proposal.

**Selected strategy:** The operator chose to preserve the current seasonal
source run and let it finish naturally. Do not terminate, suspend or
deliberately recycle it. Do not extend polling or reopen recovery drills
to compensate for this legitimate workload wait.

Prepare one consolidated operational finish plan, including both dev and
production source/replacement references so the migration is not declared
complete while a source app still owns scheduling. Reuse completed
validation and the retained rollback ZIP. Propose one bounded ranked
production canary plus its API/document readback and short observation,
then the required caller/monitoring/scheduling handoff. Collect one
consolidated approval for the exact remaining production-write and
operational-change scope, rather than asking to advance each routine step.
The canary inputs and shorter observation are not approved by the
strategy selection alone.

**Monitor completion/follow-up:** The bounded source monitor ended with
HTTP 401 from its cached storage credential and performed no source
freeze. A single fresh-credential read at `2027-01-01T04:48:25Z` succeeded
with HTTP 200 and exhausted pagination: the same seasonal instance
`d5a11d20dc7848d6acc11d5ba7d22fbe` was still Running and updating its
status. This is a monitoring-authentication failure, not evidence of a
failed source orchestration or lost table grant.

The read-only helper now checks credential lifetime and refreshes it
before expiry; it has not been restarted, and its original deadline
remains expired. No new wait loop, access change, source restart,
termination, freeze or canary was performed. Preserve the operator's
selected natural-completion strategy and consolidated finish plan.
Evidence: session `prod-source-monitor-auth-followup.json` and the
existing read-only monitor journal.

### Legacy source quarantine completed

**Status:** Verified. The seasonal source instance completed naturally.
Two fresh fully paginated checks at `2027-01-01T08:36:12Z` and
`08:36:17Z` found zero nonterminal instances. No instance was terminated,
suspended, purged or deliberately recycled.

The first quarantine submission at `08:37Z` failed before changing Azure
because a PowerShell argument wrapper malformed the CLI call. A live
inspection at `08:38:02Z` confirmed no partial effect: both sites still
allowed traffic and no starter flags existed. After two new empty checks
at `08:38:21Z` and `08:38:26Z`, the corrected approved submission ran
once. No uncertain mutation was replayed without reconciliation.

Verification completed at `08:41:46Z`:

- The legacy main and SCM sites each have priority-100 IPv4
  (`0.0.0.0/0`) and IPv6 (`::/0`) Deny rules. Azure normalized the
  terminal unmatched rule from `Allow all` to `Deny all` when explicit
  rules were added. Public GET probes to both sites return HTTP 403.
- Exactly the five legacy HTTP/timer starter flags are `true`. The five
  replacement starter flags also remain `true`.
- A fresh Entra table query exhausted pagination and found zero
  nonterminal source instances after the settings update.
- The legacy app remains Running on `DOTNET-ISOLATED|8.0`; its plan,
  identity, nonstarter settings, storage/hub configuration and retained
  rollback ZIP remain unchanged. The retained ZIP SHA-256 is
  `e63fa64e4077e8127d0c2964d31846be799fc14a11d33e0b33b0eeb9e14b8c3a`.
- No canary, schedule switch, replacement change, key rotation, resource
  cleanup or production data operation occurred.

The 30-minute session automation was cleared after successful
quarantine. Unknown caller identities remain documented, but technical
public ingress quarantine now blocks their starts. The next action is
one consolidated approval for the bounded production canary, 15-minute
observation, and the explicitly enumerated operational caller,
monitoring and scheduling switch. Do not execute those actions from this
quarantine approval.

Evidence: session `prod-source-terminal-double-check.json`,
`prod-source-terminal-double-check-retry1.json`,
`prod-source-quarantine-failure-inspection.json`,
`prod-source-quarantine-normalization-inspection.json`,
`prod-source-quarantine-execution-retry1.json`, and
`prod-source-quarantine-verification.json`.

### Consolidated production canary and operational switch proposal

**Status:** Prepared for one explicit execution decision. Source quarantine
is complete; both source and replacement hubs have no nonterminal work,
and both apps' five starters are disabled. No canary or scheduling switch
has occurred.

**Selected canary:** A bounded read-only BGG/API search of IDs
421007–421106 using the production code's exact filters found one
qualifying game missing from the unchanged production API:
`bgg-421041`, **Evil Dead 2: 1% – A Groovy Game of Strategic Chance**,
77 votes and average 6.91169. API preflight returned 404. With temporary
replacement `IdsPerPage=1`, ranked page 421041 scans exactly this one BGG
ID. No other candidate or production write was performed.

The operator currently has no production Cosmos data-plane assignment.
For private body/ETag evidence, propose temporary Cosmos DB Built-in Data
Reader (`00000000-0000-0000-0000-000000000001`) for the existing operator
principal `a6e945ef-c160-4f19-9282-c6c8f933cbd7`, scoped only to
`/dbs/gamer-uncle-prod-cosmos-container/colls/Games`. No contributor,
account key or broader scope is needed. Remove this temporary assignment
after final canary/observation evidence in the same approved window; the
existing source Instances-table reader remains through the seven-day
rollback-retention period and cleanup decision.

**Canary execution:**

1. Reconfirm source quarantine/empty hub, replacement readiness/empty hub,
   candidate API 404, private point-read 404, all five replacement flags,
   and original `IdsPerPage=1000`. Save absence evidence privately.
2. Set only replacement `IdsPerPage=1`. Invoke the disabled
   `GameSyncRankedStart` with the app master key and body
   `{ "StartPage": 421041, "EndPage": 421041 }`. This is one explicit
   production write authorization, not permission for other starters or
   direct Durable starts.
3. Require terminal completion within ten minutes, exactly ID 421041
   scanned, at most one fetch/upsert, zero failed/terminated/unaccounted
   work, zero unexpected document IDs, no Cosmos 429/unhandled error and
   no source activity. Restore `IdsPerPage=1000` only after terminal state
   is reconciled; keep all starters disabled.
4. Privately point-read `bgg-421041`, record its body/ETag and verify the
   unchanged API returns ID/name with HTTP 200. Stop for separately
   approved ETag-guarded correction on any mismatch; do not delete,
   overwrite or start another instance automatically.
5. Observe for 15 minutes after successful completion. Require no new
   source or replacement instance, unexpected write/error/duplicate,
   API regression or trigger. This short observation was selected as the
   streamlined migration gate; it is not long-term workload proof.

**Conditional operational switch after the canary/observation passes:**

- Set only replacement
  `AzureWebJobs.GameSyncTimerTriggerProd.Disabled=false`. Keep its three
  HTTP starters and dev timer disabled. Source ingress and all five source
  flags remain quarantined. Verify no past-due execution starts during
  the setting update; the next nominal six-month schedule is the intended
  production workload.
- Retarget the one live metric alert
  `gamer-uncle-prod-function-failures` from the source Function App ID to
  the Flex Function App ID, preserving its enabled state, criteria,
  actions and name. Log-search alerts use the shared workspace and need
  no Function resource-scope change.
- Update repository operational references so future alert deployments
  select `gamer-uncle-prod-function-flex`, and safe production
  trigger/status/monitor defaults target Flex. Do not repoint
  `quick-function-fix.ps1` without refactoring its system-identity/write
  behavior. Validate the precise diff and related tests.
- Start the seven-day legacy retention clock at successful operational
  switch. Keep the source Running/quarantined with its rollback ZIP and
  history. Cleanup, reader-grant removal for rollback monitoring, and
  advisory closure remain separate decisions.

**Abort:** On any uncertainty or failed check, keep both schedules
disabled, source quarantined, restore the replacement cap where safely
reconciled, retain evidence, and stop. Do not retry a start, enable a
timer, retarget monitoring, repair/delete data or switch operational
references automatically.

This approval may also authorize a new `users/rajsin/v4.0.17` branch,
validated commit/push, and GitHub pull request for the operational
reference/spec changes after the cloud window succeeds. It does not
authorize merging the PR or seven-day cleanup.

Read-only evidence: session `prod-canary-final-candidate.json`,
`prod-canary-api-candidate-preflight.json`,
`prod-canary-reader-preflight.json`, and
`prod-operational-alert-inventory.json`.

**Operator approval:** The operator explicitly approved the complete
consolidated window: temporary Games-scoped Cosmos Data Reader with
same-window removal, the single-ID canary and 15-minute observation,
the conditional Flex timer/metric-alert switch, and post-success
repository publication on `users/rajsin/v4.0.17` without merge.

**Status:** Validated. Validate the exact live state, role
scope, canary input/hash/configuration, alert before/after contract,
abort/restoration logic, and repository reference scope before any
canary write. No additional dev test matrix, rebuild or recovery drill
is required. The canary and switch must execute sequentially with
fail-closed journals; an uncertain start or write must be reconciled
before any retry.

**Validation checklist for the consolidated window:**
- [x] All validation checks pass.
  - [x] Source quarantine and both hubs are empty; replacement runtime,
    artifact functions, five flags and original cap are intact.
  - [x] Candidate `bgg-421041` still qualifies and remains API 404.
    The first deployment action must confirm private Cosmos 404 after the
    approved reader propagates and before changing the cap or starting work.
  - [x] Temporary role is the built-in Data Reader at Games scope only;
    creation and same-window removal commands are exact.
  - [x] Canary input maps to exactly ID 421041 with `IdsPerPage=1`;
    completion/telemetry/API/ETag/restore-cap/observation checks fail closed.
  - [x] Timer switch enables only replacement production timer and
    verifies no past-due orchestration start; source remains quarantined.
  - [x] Metric alert replacement changes only its scope and preserves
    all other properties.
  - [x] Repository edits are limited to durable operational references
    and migration evidence; targeted tests and git publication follow
    existing conventions.

**Consolidated validation proof:** At `2027-01-01T09:00:53Z`, live
read-only validation reconfirmed the source quarantined/empty, the Flex
hub empty, .NET 10 runtime Running, 13 functions, five disabled starters,
`IdsPerPage=1000`, and candidate API 404. The immutable release remains
run 870 / commit
`2a3a115b92b68a8dee249fecf877846238d82d6d`, ZIP SHA-256
`894242ad6e467d7864e9026e276c585eb803da337c2dccae7ea5fc1b15b4aaa4`;
no rebuild is appropriate for this cloud canary.

Static role verification at `09:02:01Z` found no operator production
Cosmos assignment and confirmed only Built-in Data Reader
`00000000-0000-0000-0000-000000000001` at the Games container scope,
with same-window removal and no other role change. The live metric alert
is enabled and source-scoped. Session before/after payloads are identical
except the one scope changing to Flex. Applicable subscription policies
and .NET-only runtime are unchanged from the completed production
deployment validation. The first mutation phase must verify private
Cosmos 404 after reader propagation; no canary start is allowed before it.

Evidence: session `prod-canary-switch-validation.json`,
`prod-canary-build-verification.json`,
`prod-canary-static-role-verification.json`,
`prod-function-alert-before.json`, and
`prod-function-alert-after.json`.

### Canary passed; monitoring compatibility blocked the final switch

**Canary result:** Passed. The temporary Games-scoped reader was created
and reconciled to Azure's full-path scope representation. Private point
read confirmed `bgg-421041` absent before the write. One ranked instance,
`32d0eadcc9ab4736b3829d6c4fcdb1e4`, ran from `09:07:17Z` to terminal
Completed at `09:07:34Z`. Telemetry proved exactly one page/ID scan, one
missing check, one upsert attempt and one successful upsert, with zero
other upserts, errors or exceptions. `IdsPerPage=1000` was restored.
Private Cosmos body/ETag and the unchanged production API both verified
the expected game.

The approved 15-minute observation passed from `09:09:14Z` through
`09:24:39Z`: 15 samples found both hubs empty, the candidate ETag and API
response unchanged, and zero unexpected starts, writes, errors or
exceptions. All five replacement starters remained disabled.

**Partial operational switch and fail-closed recovery:** Enabling only the
replacement production timer succeeded, but Azure rejected changing the
legacy metric alert's scope because Flex exposes no `Http5xx` metric.
Actual Flex metric definitions contain execution-count/units, memory and
CPU signals but no failure/HTTP metric. The alert remained enabled and
source-scoped. No target instance started. The approved abort restored
the production timer flag to `true`; all five replacement starters are
disabled again, both hubs are empty, source quarantine is intact, and the
temporary Cosmos reader was removed and verified absent.

The existing source metric alert should remain during seven-day rollback
retention. The smallest compatible replacement is one new prod-only
scheduled-query alert on the existing Log Analytics workspace/action
group, scoped in KQL to `AppRoleName == "gamer-uncle-prod-function-flex"`
and firing on `AppExceptions` or error-severity `AppTraces`. This monitors
Durable/background failures more accurately than the unavailable HTTP
metric. It is a new Azure Monitor resource with recurring alert-evaluation
cost, so it requires a focused approval before creation. After validation
and creation, re-enable only the Flex production timer and verify no
past-due instance; then continue the already-approved repository
publication. Do not weaken monitoring or enable scheduling before this
decision.

**Flex alert validation proof:** Session Bicep compiled and linted, and
the KQL executed successfully against the existing workspace with current
zero matching rows. Provider validation/Incremental what-if at
`2027-01-01T18:58:48Z` showed exactly one Create:
`gamer-uncle-prod-function-flex-failures`; zero modifications/deletions.
Compiled SHA-256 is
`4f821f1628180f64838cd099308c7300f91044690e198b7c9e9c163287b3dbaa`.
The production timer remained disabled. The alert reuses only the existing
workspace/action group and creates no identity or role assignment. No
Node.js or application build is involved.

Evidence: session `prod-flex-failure-alert-validation.json`,
`prod-flex-failure-alert-what-if.json`,
`prod-flex-failure-alert-build-verification.json`, and
`prod-flex-failure-alert-role-verification.json`.

### Operational switch completed

**Status:** Verified. Deployment
`prod-flex-failure-alert-20270101` created exactly one scheduled-query
alert at `2027-01-01T19:01:12Z`, using compiled template SHA-256
`4f821f1628180f64838cd099308c7300f91044690e198b7c9e9c163287b3dbaa`.
Live readback confirmed severity 2, five-minute evaluation, 15-minute
window, existing workspace/action group, and KQL limited to Flex
`AppExceptions` or error-severity `AppTraces`.

At `19:02:28Z`, only
`AzureWebJobs.GameSyncTimerTriggerProd.Disabled` changed to `false` on
the Flex app. The other four replacement starters remain disabled.
After a two-minute readiness window, the Flex hub remained empty, proving
that no past-due orchestration was started. Source ingress remains HTTP
403 and all five source flags remain true.

Operational verification completed at `19:04:46Z`. This timestamp starts
the approved seven-day legacy retention period; retain the source and
its reader/rollback evidence through `2027-01-08T19:04:46Z` unless a
separate rollback decision extends it. No cleanup was performed.

The original source-scoped `Http5xx` metric alert remains enabled during
rollback retention. Future repository alert deployments must omit that
incompatible prod metric resource and preserve the new role-scoped log
alert. Evidence: session `prod-flex-failure-alert-deployment.json` and
`prod-operational-switch-resume1.json`.

### Repository operational alignment

**Status:** Validated for publication. Branch
`users/rajsin/v4.0.17` updates the prod alert pipeline lookup to Flex,
keeps the incompatible `Http5xx` metric alert dev-only, and defines the
live prod Flex failure KQL alert in the normal alert Bicep. Safe
production diagnostics/status/monitoring default to Flex. Explicit manual
trigger scripts use the master key in an HTTP header and pass bounded
request bodies instead of changing `SyncGameCount` app settings. The
legacy `quick-function-fix.ps1` remains source-specific because its
identity/settings/role mutations are not safe for Flex.

Validation:

- Full alert Bicep lint/build passed. The pre-existing unused
  `appInsightsId` warning remains unchanged.
- Full prod alert provider validation passed. What-if showed no
  creates/deletes after the live alert creation; 12 existing log-alert
  criteria arrays appeared as provider-level modifications, a known
  full-template representation difference. No full alert deployment was
  executed from this branch.
- All 56 pipeline configuration tests passed, including three new
  regression tests for Flex alert lookup, role-scoped failure monitoring,
  and safe operational scripts.
- All seven modified PowerShell scripts parsed successfully; diff
  whitespace checks passed.

The live operational switch remains the authoritative current state:
source quarantined; Flex production timer enabled; four other Flex
starters disabled; compatible Flex failure alert enabled; both hubs empty
at switch verification. Repository publication does not redeploy or
repeat the canary.

### Post-merge status and dev operational cutover proposal

**Status:** PR #175 merged at `2027-01-01T22:11:46Z` as
`e7cb67e1291439295ff09e55566500c3c97ac532`. Production remains in the
verified cutover state and awaits only the January 8 rollback-retention
cleanup decision.

Read-only refresh at `22:15Z` found the remaining advisory scope in dev:

- `gamer-uncle-dev-function` is Running on Linux Y1/.NET 8, with public
  main/SCM ingress and no starter-disable flags.
- `gamer-uncle-dev-function-flex` is Running on FC1/.NET 10 isolated,
  uses the existing dev UAMI, and has all five starters disabled.
- Both `DurableFunctionsHub` and `GamerUncleDevNet10Flex` returned fully
  paginated zero-nonterminal inventories.
- The current dev failure metric alert is enabled and source-scoped to
  the .NET 8 app. Flex has the same metric limitation as production.

No additional dev workload/canary is proposed. The exact artifact and
real dev write/readback, ranked, continuation, failure, worker-recovery,
payload and API validation already passed before production promotion.

**Proposed consolidated dev finish:**

1. Validate/create one dev Flex failure scheduled-query alert using the
   existing dev Log Analytics workspace and action group. Scope KQL only
   to `gamer-uncle-dev-function-flex` exceptions/error traces. Keep the
   source metric alert through rollback retention.
2. Reconfirm both dev hubs empty twice. Add priority-100 IPv4/IPv6
   Deny rules to the dev source main and SCM sites, then set only its five
   starter flags true. Keep the source Running and preserve its code,
   identity, storage/hub and nonstarter settings.
3. Enable only
   `AzureWebJobs.GameSyncTimerTriggerDev.Disabled=false` on dev Flex.
   Keep its three HTTP starters and production timer disabled. Wait two
   minutes and require no past-due orchestration, both hubs empty, source
   ingress HTTP 403 and all source flags true.
4. Start a seven-day dev rollback-retention clock. Cleanup remains a
   separate destructive decision. No data write, code deployment, key
   rotation, source instance termination or production change is included.
5. Publish a follow-up `users/rajsin/v4.0.18` PR that generalizes the
   role-scoped Flex failure alert to both environments, removes the
   incompatible Function `Http5xx` metric resource and now-unused
   Function resource lookup from future templates, updates migration evidence and
   adds regression coverage. Do not merge automatically.

This plan introduces one recurring-cost Azure Monitor alert and performs
the dev scheduling/ingress switch. It requires one explicit approval;
no repeated engineering or recovery gates follow it.

**Operator approval:** The operator explicitly approved the complete dev
operational cutover and post-success `users/rajsin/v4.0.18` PR
publication, without merge or cleanup.

**Status:** Validated. Require the alert preview to show one
Create/no modifications/deletions, KQL limited to the dev Flex role, and
existing workspace/action group reuse. Reconfirm source/target hub
emptiness, exact five-flag states, source baseline and timer-only switch
contract. Fail closed on any active work, unexpected state or uncertain
mutation.

**Validation checklist:**

- [x] One dev Flex failure scheduled-query alert only; no RBAC/identity.
- [x] Both dev hubs empty with complete pagination.
- [x] Source Running/net8 with public ingress and no flags before switch.
- [x] Target Running/net10/13 functions/five disabled starters before switch.
- [x] Source quarantine changes only main/SCM deny rules and five flags.
- [x] Target switch changes only dev timer to false; no past-due instance.
- [x] Repository follow-up is limited to dev/prod Flex alert generalization,
  obsolete Function alert-lookup removal, regression tests and migration evidence.

**Dev cutover validation proof:** Alert Bicep lint/build and KQL execution
passed. ARM provider validation/what-if showed exactly one Create,
`gamer-uncle-dev-function-flex-failures`, with zero
modifications/deletions; compiled SHA-256 is
`4b41111058fac717398583cf01720c39fd0a9593195aead16172d64280087060`.
The template reuses the existing dev workspace/action group and contains
no identity/RBAC or Node.js runtime.

At `2027-01-02T01:33:00Z`, the dev source was Running/net8/public with no
disable flags; Flex was Running/net10 with 13 functions, five disabled
starters and `IdsPerPage=1000`. Fully filtered Durable inventories were
empty and complete for both hubs. No cloud mutation occurred during
validation.

Evidence: session `dev-flex-failure-alert-what-if.json`,
`dev-operational-state-validation.json`, and compiled
`dev-flex-failure-alert.json`.

### Dev operational cutover completed

**Status:** Verified. Deployment `dev-flex-failure-alert-20270102`
created exactly the approved role-scoped alert. Two complete source/target
hub checks at `2027-01-02T01:37:51Z` and `01:38:05Z` were empty.

The dev source main/SCM sites were quarantined with priority-100 IPv4/IPv6
Deny rules and all five source starters disabled. Only
`AzureWebJobs.GameSyncTimerTriggerDev.Disabled=false` was set on dev Flex;
its other four starters remain disabled. The source remains Running on
.NET 8 with plan/identity/nonstarter configuration preserved. Source
main/SCM probes return HTTP 403. An authoritative source Instances-table
query and the Flex Durable endpoint both report zero nonterminal work,
so no past-due orchestration started.

Cutover verification completed at `2027-01-02T01:45:22Z`; the approved
seven-day dev rollback-retention period ends at
`2027-01-09T01:45:22Z`. No data write, code deployment, key rotation,
instance termination or cleanup occurred. Evidence: session
`dev-flex-failure-alert-deployment.json`,
`dev-operational-cutover.json`, and
`dev-source-post-quarantine-table.json`.

**Security follow-up:** The first post-cutover verifier incorrectly
serialized legacy dev nonstarter setting values into the session journal,
including storage connection material. The journal was redacted at
`01:45:55Z`; 15 sensitive/nonessential values were replaced while the
verified outcome was retained. No secret was committed, attached to the
Support draft, or sent to an external service, but the value appeared in
private session tool output. Rotate the exposed dev source storage key
and update only the two legacy source settings that use it, subject to
explicit approval. Keep source quarantine/flags and rollback viability
intact; do not rotate the unexposed second key.

**Operator approval and key preflight:** The operator explicitly approved
the focused rotation. Read-only matching at `2027-01-02T02:00:21Z`
confirmed both `AzureWebJobsStorage` and
`WEBSITE_CONTENTAZUREFILECONNECTIONSTRING` use storage account
`gameruncledevfuncstorage` **key1**. Key2 is not used by these settings
and must not be rotated. No key value was persisted by this preflight.

**Status:** Validated. Reconfirm source quarantine/empty hub
and exact setting/account/key-name mapping. Regenerate only key1, build
the two replacement connection strings in memory, update only those two
legacy source settings, and verify both now match new key1 while old key1
no longer appears. Preserve key2, all nonconnection settings, source
Running/net8/ingress/flags, target state and both empty hubs. Never print
or persist either key/connection string.

**Key-rotation validation proof:** At `2027-01-02T02:01:27Z`, focused
validation reconfirmed key1 is the sole key used by exactly the two
approved legacy source settings; key2 remains available and unreferenced
by them. The source remains Running/quarantined with five flags and zero
nonterminal work; Flex remains unchanged/idle. No application/Node.js
build, identity, RBAC, resource or target setting is involved. No key or
connection-string value was persisted.

Evidence: session `dev-source-key-rotation-preflight.json` and
`dev-source-key-rotation-validation.json`.

**Key rotation result:** Verified. At `2027-01-02T02:03:40Z`, only
`gameruncledevfuncstorage` key1 was regenerated. The two approved legacy
source settings were updated in memory and submitted at `02:03:59Z`.
Verification at `02:05:28Z` confirmed both settings use new key1, old
key1 is absent, key2 is unchanged, and no key/connection value was
persisted.

The quarantined dev source remains Running/net8 with five disabled
starters, IPv4/IPv6 main/SCM deny rules and zero nonterminal instances.
The new key can read its Instances table. Flex was not changed.
Evidence: session `dev-source-key1-rotation.json`.

### Dev repository alignment

**Status:** Validated for the approved `users/rajsin/v4.0.18` follow-up.
Generalize the role-scoped Flex failure KQL by environment, deploy it for
both dev and prod in future alert runs, remove the incompatible Function
`Http5xx` metric resource and its obsolete Function App lookup from future
templates. Existing source metric alerts
remain live during retention because deployments are Incremental.

Update regression tests and migration evidence only. Validate Bicep/KQL
and provider previews against both live environments; no additional
cloud deployment, workload, key change or schedule switch is part of
repository publication.

Validation completed:

- Full alert Bicep lint/build passed after using deterministic query-template
  substitution for environment-specific Flex role names. The existing
  unused `appInsightsId` warning remains unchanged.
- All 56 pipeline configuration tests passed.
- ARM provider validation/what-if passed against both live environments:
  zero creates/deletes; existing scheduled-query criteria arrays appeared
  as eight dev and 13 prod provider-level modifications. No alert
  deployment was executed from this branch.
- Compiled SHA-256 is
  `be6d09c433ff9e36d97a4d451c36136e5c5cd317aacdbf5f71c02ca77fe49031`.
  The obsolete `functionAppId` parameter/lookup is absent.

Evidence: session `dev-prod-alert-repo-validation.json`.

Evidence: session `prod-ranked-canary-journal.json`,
`prod-ranked-canary-observation-result.json`,
`prod-operational-switch-failure-inspection.json`,
`prod-operational-switch-abort.json`,
`prod-operational-switch-abort-verification.json`, and
`prod-flex-metric-definitions.json`.

**Operator approval:** The operator explicitly approved creating one
prod-only Flex failure scheduled-query alert with recurring evaluation
cost, reusing the existing Log Analytics workspace and action group.
Keep the source metric alert through rollback retention. After validation
and successful alert creation, complete the previously approved timer
switch and repository publication.

**Status:** Validated. Require the new alert preview to show
exactly one create and no modification/deletion. Its KQL must select only
`gamer-uncle-prod-function-flex` exceptions and error-severity traces.
Verify the existing workspace/action group, query syntax, alert cadence,
severity and fail-closed timer state before creation. No other monitoring,
starter, schedule or source change is included.
