using Json.Schema;
using Reqnroll;
using RestSharp;
using System.Text.Json.Nodes;
using System.Text.Json;

namespace DummyJsonBdd.StepDefinitions;

[Binding]
public class CommonSteps(ScenarioContext context)
{
    [Then("the response status code should be {int}")]
    public void ThenStatusCodeShouldBe(int code)
    {
        var response = context.Get<RestResponse>("response");
        Assert.That((int)response.StatusCode, Is.EqualTo(code));
    }

    [Then("the response should match the {string} schema")]
public void ThenTheResponseShouldMatchTheSchema(string name)
{
    var response = context.Get<RestResponse>("response");
    var path = Path.Combine(AppContext.BaseDirectory, "Schemas", $"{name}.json");
    var schema = JsonSchema.FromText(File.ReadAllText(path));
    var json = JsonDocument.Parse(response.Content!).RootElement;
    var result = schema.Evaluate(json);
    Assert.That(result.IsValid, Is.True, response.Content);
}
}