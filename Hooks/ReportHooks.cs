using AventStack.ExtentReports;
using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Gherkin;
using Reqnroll;

[Binding]
public class ReportHooks(ScenarioContext scenarioContext)
{
    private static ExtentReports extent = null!;
    private static ExtentTest featureTest = null!;
    private ExtentTest scenarioTest = null!;

    [BeforeTestRun]
    public static void InitReport()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Reports", "index.html");
        extent = new ExtentReports();
        extent.AttachReporter(new ExtentSparkReporter(path));
        Console.WriteLine("Report path: " + path);
    }

    [BeforeFeature]
    public static void BeforeFeature(FeatureContext featureContext) =>
        featureTest = extent.CreateTest<Feature>(featureContext.FeatureInfo.Title);

    [BeforeScenario]
    public void BeforeScenario() =>
        scenarioTest = featureTest.CreateNode<Scenario>(scenarioContext.ScenarioInfo.Title);

    [AfterStep]
    public void AfterStep()
    {
        var info = scenarioContext.StepContext.StepInfo;
        var step = scenarioTest.CreateNode(new GherkinKeyword(info.StepDefinitionType.ToString()), info.Text);

        if (scenarioContext.TestError == null) step.Pass("Passed");
        else step.Fail(scenarioContext.TestError.Message);
    }

    [AfterTestRun]
    public static void WriteReport() => extent.Flush();   
}