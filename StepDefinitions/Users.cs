using System.Text.Json;
using Reqnroll;
using RestSharp;

namespace DummyJsonBdd.StepDefinitions;

[Binding]
public class UserSteps(ScenarioContext context)
{
    private readonly RestClient client = new("https://dummyjson.com/");
    private DataTableRow row = null!;
    private JsonElement body;

     private RestResponse response = null!;

    private JsonElement responseBody; 

     [Given("I have the following user details")]
    public void GivenIHaveTheFollowingUserDetails(DataTable table)
    {
        row = table.Rows[0];

        foreach (var column in table.Header)
{
    TestContext.Out.WriteLine($" values are {row[column]}");
}
    }

      [When("I add the user")]
    public async Task WhenIAddTheUser()
    {
        var request = new RestRequest("users/add", Method.Post);
        request.AddJsonBody(new
        {
            firstName = row["FirstName"],
            lastName = row["LastName"],
            age = int.Parse(row["Age"]),
            gender = row["Gender"],
            hair = new { color = row["HairColour"], type = row["Type"] },
            address = new
            {
                address = row["Address"],
                city = row["City"],
                state = row["State"],
                postalCode = row["PostCode"],
                country = row["Country"]
            }
        });

        response = await client.ExecuteAsync(request);
        context["response"] = response; 
        responseBody = JsonDocument.Parse(response.Content!).RootElement;
    }


    [Then("the response should contain the user details")]
    public void ThenTheResponseShouldContainTheUserDetails()
    {
        Assert.That(responseBody.GetProperty("firstName").GetString(), Is.EqualTo(row["FirstName"]));
        Assert.That(responseBody.GetProperty("lastName").GetString(), Is.EqualTo(row["LastName"]));
        Assert.That(responseBody.GetProperty("age").GetInt32(), Is.EqualTo(int.Parse(row["Age"])));
        Assert.That(responseBody.GetProperty("gender").GetString(), Is.EqualTo(row["Gender"]));
        Assert.That(responseBody.GetProperty("hair").GetProperty("color").GetString(), Is.EqualTo(row["HairColour"]));
        Assert.That(responseBody.GetProperty("address").GetProperty("city").GetString(), Is.EqualTo(row["City"]));
        Assert.That(responseBody.GetProperty("id").GetInt32(), Is.GreaterThan(0));
    }

    [When("I search for users with hair colour {string}")]
public async Task WhenISearchForUsersWithHairColour(string colour)
{
    var request = new RestRequest("users/filter", Method.Get);
    request.AddQueryParameter("key", "hair.color");
    request.AddQueryParameter("value", colour);
    request.AddQueryParameter("limit", "0");

    var response = await client.ExecuteAsync(request);
    context["response"] = response;
    responseBody = JsonDocument.Parse(response.Content!).RootElement;
}

[Then("the total should match the number of users returned")]
public void ThenTheTotalShouldMatchTheNumberOfUsersReturned()
{
    var total = responseBody.GetProperty("total").GetInt32();
    var returned = responseBody.GetProperty("users").GetArrayLength();

    TestContext.Out.WriteLine($"Users with red hair: {total}");
    TestContext.Out.WriteLine($"total number of users: {returned}");
    Assert.That(total, Is.GreaterThan(0));
    Assert.That(returned, Is.EqualTo(total));
}

[Then("every returned user should have {string} hair")]
public void ThenEveryReturnedUserShouldHaveHair(string colour)
{
    foreach (
        
        var user in responseBody.GetProperty("users").EnumerateArray())
    {
        Assert.That(user.GetProperty("hair").GetProperty("color").GetString(), Is.EqualTo(colour));
    }
}
}

