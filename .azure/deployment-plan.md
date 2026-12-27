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
