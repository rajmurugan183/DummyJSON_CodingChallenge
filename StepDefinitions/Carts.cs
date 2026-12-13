using System.Text.Json;
using NUnit.Framework;
using Reqnroll;
using RestSharp;

[Binding]
public class CartSteps(ScenarioContext context)
{
    private readonly RestClient client = new("https://dummyjson.com/");
    private RestResponse response = null!;
    private JsonElement responseBody;

    [When("I add a cart for user {int} with the following products")]
    public async Task WhenIAddACart(int userId, DataTable table)
    {
        var products = table.Rows
            .Select(r => new { id = int.Parse(r["id"]), quantity = int.Parse(r["quantity"]) })
            .ToList();
        var request = new RestRequest("carts/add", Method.Post).AddJsonBody(new { userId, products });
        await Send(request);
    }

   

    private async Task Send(RestRequest request)
    {
        response = await client.ExecuteAsync(request);
        context["response"] = response;
        responseBody = JsonDocument.Parse(response.Content!).RootElement;
    }

    [Then("the cart should contain {int} products")]
    public void ThenCartContains(int count) =>
        Assert.That(responseBody.GetProperty("products").GetArrayLength(), Is.EqualTo(count));

    [Then("the total discount percentage should match the product discounts")]
   [Then("the total discount percentage should match the product discounts")]
[Then("the total discount percentage should match the product discounts")]
public void ThenTotalDiscountPercentage()
{
    double total = responseBody.GetProperty("total").GetDouble();
    double discounted = responseBody.GetProperty("discountedTotal").GetDouble();
    double cartPercentage = Math.Round((total - discounted) / total * 100, 2);

    double sumTotal = 0, sumDiscounted = 0;
    foreach (var p in responseBody.GetProperty("products").EnumerateArray())
    {
        sumTotal += p.GetProperty("total").GetDouble();
        sumDiscounted += p.GetProperty("discountedPrice").GetDouble();
    }

    Assert.That(total, Is.EqualTo(sumTotal).Within(0.01));
    Assert.That(discounted, Is.EqualTo(sumDiscounted).Within(0.01));
    Assert.That(cartPercentage, Is.EqualTo(13.21).Within(0.01));
}

 [When("I delete cart {int}")]
    public async Task WhenIDeleteCart(int id) =>
        await Send(new RestRequest($"carts/{id}", Method.Delete));
    [Then("the cart should be marked as deleted")]
    public void ThenCartDeleted()
    {
        Assert.That(responseBody.GetProperty("isDeleted").GetBoolean(), Is.True);
        Assert.That(responseBody.TryGetProperty("deletedOn", out _), Is.True);
    }
}