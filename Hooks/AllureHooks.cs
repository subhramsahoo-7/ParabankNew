using Reqnroll;
using Allure.Net.Commons;
using Microsoft.Playwright;
using NUnit.Framework;

namespace PARABANK.TEST.Hooks
{
    [Binding]
    public class AllureHooks
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly FeatureContext _featureContext;

        public static IPage? TestPage { get; set; }

        public AllureHooks(ScenarioContext scenarioContext, FeatureContext featureContext)
        {
            _scenarioContext = scenarioContext;
            _featureContext = featureContext;
        }

        [BeforeScenario(Order = 0)]
        public void BeforeScenario()
        {
            var uuid = Guid.NewGuid().ToString();

            var testResult = new TestResult
            {
                uuid = uuid,
                name = _scenarioContext.ScenarioInfo.Title,
                labels = new List<Label>
                {
                    Label.Suite(_featureContext.FeatureInfo.Title),
                    Label.ParentSuite("Parabank Application")
                }
            };

            AllureLifecycle.Instance.StartTestCase(testResult);
        }

        [AfterScenario(Order = 100)]
        public async Task AfterScenario()
        {
         
            if (_scenarioContext.TestError != null && TestPage != null)
            {
                var screenshotPath = Path.Combine(
                    TestContext.CurrentContext.WorkDirectory,
                    $"{_scenarioContext.ScenarioInfo.Title}.png"
                );

                await TestPage.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath });
                AllureApi.AddAttachment("Screenshot", "image/png", screenshotPath);
            }

            // Finalize test case
            AllureLifecycle.Instance.StopTestCase();
            AllureLifecycle.Instance.WriteTestCase();
        }
    }
}