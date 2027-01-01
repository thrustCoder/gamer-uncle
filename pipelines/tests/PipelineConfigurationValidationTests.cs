using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Text.RegularExpressions;

namespace GamerUncle.Pipeline.Tests
{
    [TestClass]
    public class PipelineConfigurationTests
    {
        private readonly string _pipelineConfigPath = Path.Combine("..", "..", "..", "..", "azure-pipelines.yml");

        [TestMethod]
        public void Pipeline_ShouldHaveValidationStageForPRs()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            Assert.IsTrue(pipelineContent.Contains("stage: Validation"), 
                "Pipeline should have a Validation stage");
            Assert.IsTrue(pipelineContent.Contains("condition: eq(variables['Build.Reason'], 'PullRequest')"), 
                "Validation stage should only run for PRs");
        }

        [TestMethod]
        public void Pipeline_ShouldHaveFunctionAppHealthCheck()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);
            var pipelineDirectory = Path.GetDirectoryName(_pipelineConfigPath)!;
            var template = File.ReadAllText(Path.Combine(pipelineDirectory, "templates", "deploy-functions-flex.yml"));
            var verification = File.ReadAllText(Path.Combine(pipelineDirectory, "scripts", "verify-functions-flex.ps1"));

            Assert.IsTrue(pipelineContent.Contains("template: templates/deploy-functions-flex.yml"),
                "Functions deployments should use the shared readiness template");
            Assert.IsTrue(template.Contains("arguments: '-VerifyHost'"),
                "The deployment template must run host and discovery verification");
            Assert.IsTrue(verification.Contains("/admin/host/status") &&
                          verification.Contains("$status.state -eq 'Running'"),
                "Readiness must require the actual host to be Running, not an arbitrary root response");
            Assert.IsTrue(verification.Contains("Compare-Object $expected $actual -CaseSensitive") &&
                          verification.Contains("$maxAttempts = 10"),
                "Readiness must compare complete artifact discovery with bounded retries");
        }

        [TestMethod]
        public void Pipeline_ShouldUseCIOptimizedNpmInstall()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            Assert.IsTrue(pipelineContent.Contains("npm ci --prefer-offline --no-audit"), 
                "Pipeline should use npm ci instead of npm install for better CI performance");
        }

        [TestMethod]
        public void Pipeline_ShouldHaveEnvironmentVariablesForE2ETests()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            Assert.IsTrue(pipelineContent.Contains("export CI=true"), 
                "E2E tests should set CI environment variable");
            Assert.IsTrue(pipelineContent.Contains("export NODE_ENV=test"), 
                "E2E tests should set NODE_ENV to test");
        }

        [TestMethod]
        public void Pipeline_ShouldHaveProductionDeploymentStages()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            Assert.IsTrue(pipelineContent.Contains("stage: ProdDeployApi"), 
                "Pipeline should have ProdDeployApi stage");
            Assert.IsTrue(pipelineContent.Contains("stage: ProdDeployFunctions"), 
                "Pipeline should have ProdDeployFunctions stage");
            Assert.IsTrue(pipelineContent.Contains("stage: ProdDeployMobile"), 
                "Pipeline should have ProdDeployMobile stage");
        }

        [TestMethod]
        public void Pipeline_ProductionStagesShouldBeGatedByDevTests()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            // Production stages should depend on FunctionalTestsDev succeeding
            Assert.IsTrue(pipelineContent.Contains("- FunctionalTestsDev"), 
                "Production deployment stages should depend on FunctionalTestsDev");
            Assert.IsTrue(pipelineContent.Contains("dependencies.FunctionalTestsDev.result, 'Succeeded'"), 
                "Production deployment stages should require FunctionalTestsDev to succeed");
                
            // Ensure E2E tests don't gate production deployments (they can be flaky)
            Assert.IsFalse(pipelineContent.Contains("dependencies.E2ETestsDev.result, 'Succeeded'"), 
                "Production deployment stages should not be gated by E2E tests as they can be flaky");
        }

        [TestMethod]
        public void Pipeline_ProductionStagesShouldOnlyRunOnMainBranch()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            // Check production stages exclude PRs and require main branch
            Assert.IsTrue(pipelineContent.Contains("stage: ProdDeployApi"), 
                "ProdDeployApi stage should exist");
            Assert.IsTrue(pipelineContent.Contains("stage: ProdDeployFunctions"), 
                "ProdDeployFunctions stage should exist");
            Assert.IsTrue(pipelineContent.Contains("stage: ProdDeployMobile"), 
                "ProdDeployMobile stage should exist");
                
            // Check that these stages have the correct conditions
            var prodApiSection = ExtractStageSection(pipelineContent, "ProdDeployApi");
            var prodFunctionsSection = ExtractStageSection(pipelineContent, "ProdDeployFunctions");
            var prodMobileSection = ExtractStageSection(pipelineContent, "ProdDeployMobile");
            
            Assert.IsTrue(prodApiSection.Contains("ne(variables['Build.Reason'], 'PullRequest')") &&
                         prodApiSection.Contains("eq(variables['Build.SourceBranch'], 'refs/heads/main')"), 
                "ProdDeployApi should only run on main branch and exclude PRs");
                         
            Assert.IsTrue(prodFunctionsSection.Contains("ne(variables['Build.Reason'], 'PullRequest')") &&
                         prodFunctionsSection.Contains("eq(variables['Build.SourceBranch'], 'refs/heads/main')"), 
                "ProdDeployFunctions should only run on main branch and exclude PRs");
                         
            Assert.IsTrue(prodMobileSection.Contains("ne(variables['Build.Reason'], 'PullRequest')") &&
                         prodMobileSection.Contains("eq(variables['Build.SourceBranch'], 'refs/heads/main')"), 
                "ProdDeployMobile should only run on main branch and exclude PRs");
        }
        
        private string ExtractStageSection(string content, string stageName)
        {
            var stageStart = content.IndexOf($"stage: {stageName}");
            if (stageStart == -1) return "";
            
            var nextStageStart = content.IndexOf("- stage:", stageStart + 1);
            if (nextStageStart == -1) nextStageStart = content.Length;
            
            return content.Substring(stageStart, nextStageStart - stageStart);
        }

        [TestMethod]
        public void Pipeline_ShouldHaveProductionTestingStages()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            Assert.IsTrue(pipelineContent.Contains("stage: FunctionalTestsProd"), 
                "Pipeline should have FunctionalTestsProd stage");
            
            // Note: E2E tests have been removed due to reliability issues
            // Verify the comment exists indicating this decision
            Assert.IsTrue(pipelineContent.Contains("E2E Tests removed due to reliability issues"), 
                "Pipeline should document that E2E tests were removed due to reliability issues");
        }

        [TestMethod]
        public void Pipeline_ProductionTestsShouldUseCorrectEnvironmentVariables()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            Assert.IsTrue(pipelineContent.Contains("TEST_ENVIRONMENT=Prod"), 
                "Production functional tests should set TEST_ENVIRONMENT=Prod");
            Assert.IsTrue(pipelineContent.Contains("gamer-uncle-prod-endpoint-cgctf0csbzetb6eb.z03.azurefd.net"), 
                "Production tests should use production AFD URLs");
        }

        [TestMethod]
        public void Pipeline_ShouldHaveProductionServiceConnections()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            Assert.IsTrue(pipelineContent.Contains("gamer-uncle-prod-sc"), 
                "Production stages should use production service connection");
        }

        [TestMethod]
        public void Pipeline_ProductionResourcesShouldUseProdNamingConvention()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            Assert.IsTrue(pipelineContent.Contains("gamer-uncle-prod-rg"), 
                "Production should use prod resource group naming");
            Assert.IsTrue(pipelineContent.Contains("gamer-uncle-prod-app-svc"), 
                "Production should use prod app service naming");
            Assert.IsTrue(pipelineContent.Contains("gamer-uncle-prod-function"), 
                "Production should use prod function app naming");
            Assert.IsTrue(pipelineContent.Contains("gamer-uncle-prod-cosmos"), 
                "Production should use prod cosmos DB naming");
        }

        [TestMethod]
        public void Pipeline_ProductionAlertDeployment_ShouldTargetFlexFunction()
        {
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            Assert.IsTrue(
                pipelineContent.Contains("az functionapp show --name gamer-uncle-prod-function-flex --resource-group gamer-uncle-prod-rg"),
                "Production alert deployment should resolve the Flex Function App resource ID");
            Assert.IsFalse(
                pipelineContent.Contains("functionAppId=$(az functionapp show --name gamer-uncle-prod-function --resource-group gamer-uncle-prod-rg"),
                "Production alert deployment must not retarget alerts to the quarantined legacy app");
        }

        [TestMethod]
        public void Alerts_ProductionFunctionFailures_ShouldUseFlexRoleScopedLogs()
        {
            var repositoryRoot = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(_pipelineConfigPath)!, ".."));
            var metricAlerts = File.ReadAllText(Path.Combine(repositoryRoot, "infrastructure", "alerts", "metric-alerts.bicep"));
            var logAlerts = File.ReadAllText(Path.Combine(repositoryRoot, "infrastructure", "alerts", "log-alerts.bicep"));

            Assert.IsTrue(
                metricAlerts.Contains("resource functionFailureAlert 'Microsoft.Insights/metricAlerts@2018-03-01' = if (!isProd)"),
                "The legacy Http5xx metric alert should remain dev-only because Flex does not expose that metric");
            Assert.IsTrue(
                logAlerts.Contains("name: 'gamer-uncle-${environment}-function-flex-failures'") &&
                logAlerts.Contains("AppRoleName == \"gamer-uncle-prod-function-flex\"") &&
                logAlerts.Contains("AppExceptions") &&
                logAlerts.Contains("SeverityLevel >= 3"),
                "Production should monitor Flex failures through role-scoped exceptions and error traces");
        }

        [TestMethod]
        public void OperationalFunctionScripts_ShouldTargetFlexWithoutMutatingSyncSettings()
        {
            var repositoryRoot = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(_pipelineConfigPath)!, ".."));
            var trigger = File.ReadAllText(Path.Combine(repositoryRoot, "scripts", "trigger-prod-durable-function.ps1"));
            var test = File.ReadAllText(Path.Combine(repositoryRoot, "scripts", "test-prod-function.ps1"));
            var monitor = File.ReadAllText(Path.Combine(repositoryRoot, "scripts", "Monitor-DurableFunction.ps1"));
            var status = File.ReadAllText(Path.Combine(repositoryRoot, "scripts", "check-durable-function-status.ps1"));

            foreach (var script in new[] { trigger, test, monitor, status })
            {
                Assert.IsTrue(script.Contains("gamer-uncle-prod-function-flex"),
                    "Production operational scripts should default to the Flex app");
            }

            foreach (var script in new[] { trigger, test, monitor })
            {
                Assert.IsFalse(script.Contains("appsettings set"),
                    "Manual sync scripts should pass a bounded request body instead of restarting the app to change SyncGameCount");
                Assert.IsTrue(script.Contains("masterKey") && script.Contains("x-functions-key"),
                    "Disabled HTTP starters must be invoked explicitly with the master key in a header");
            }

            Assert.IsTrue(status.Contains("GamerUncleProdNet10Flex") &&
                          status.Contains("systemKeys.durabletask_extension") &&
                          status.Contains("x-functions-key"),
                "Status checks should target the isolated Flex hub with its Durable system key");
        }

        [TestMethod]
        public void Pipeline_ProductionE2ETestsShouldHaveStricterTimeout()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            // Check that production E2E tests have stricter timeout (25 minutes vs dev's 20)
            var devTimeoutMatch = Regex.Match(pipelineContent, @"displayName: 'Run E2E Tests Against Dev'.*?timeoutInMinutes: (\d+)", RegexOptions.Singleline);
            var prodTimeoutMatch = Regex.Match(pipelineContent, @"displayName: 'Run E2E Tests Against Prod'.*?timeoutInMinutes: (\d+)", RegexOptions.Singleline);
            
            if (devTimeoutMatch.Success && prodTimeoutMatch.Success)
            {
                var devTimeout = int.Parse(devTimeoutMatch.Groups[1].Value);
                var prodTimeout = int.Parse(prodTimeoutMatch.Groups[1].Value);
                
                Assert.IsTrue(prodTimeout >= devTimeout, 
                    "Production E2E tests should have appropriate timeout settings");
            }
        }



        [TestMethod]
        public void Pipeline_ShouldHaveValidBuildSteps()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            // Validate mobile build process
            Assert.IsTrue(pipelineContent.Contains("export NODE_ENV=production"), 
                "Mobile build should set NODE_ENV to production");
            
            // Validate API build process
            Assert.IsTrue(pipelineContent.Contains("dotnet build $(apiProject)"), 
                "Pipeline should build API project");
                
            // Validate function build process
            Assert.IsTrue(pipelineContent.Contains("dotnet build $(functionAppProject)"), 
                "Pipeline should build function project");
        }

        [TestMethod]
        public void Pipeline_ShouldHaveErrorHandlingInBuildSteps()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            Assert.IsTrue(pipelineContent.Contains("if [ ! -f \"app.json\" ]"), 
                "Mobile build should validate essential files exist");
            Assert.IsTrue(pipelineContent.Contains("echo \"❌"), 
                "Pipeline should have error indicators");
            Assert.IsTrue(pipelineContent.Contains("echo \"✅"), 
                "Pipeline should have success indicators");
        }

        [TestMethod]
        public void Pipeline_ShouldUseCorrectNodeVersion()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            Assert.IsTrue(pipelineContent.Contains("versionSpec: '20.x'"), 
                "Pipeline should use Node.js 20.x");
        }

        [TestMethod]
        public void Pipeline_ShouldHaveCorrectTriggerConfiguration()
        {
            // Arrange
            var pipelineContent = File.ReadAllText(_pipelineConfigPath);

            // Act & Assert
            Assert.IsTrue(pipelineContent.Contains("trigger:"), 
                "Pipeline should have trigger configuration");
            Assert.IsTrue(pipelineContent.Contains("pr:"), 
                "Pipeline should have PR trigger configuration");
            Assert.IsTrue(pipelineContent.Contains("- main"), 
                "Pipeline should trigger on main branch");
        }
    }
}
