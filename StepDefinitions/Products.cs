using System.Text.Json;
using RestSharp;
using Reqnroll;
using NUnit.Framework;

[Binding]
public class ProductSteps(ScenarioContext context)
{
    private readonly RestClient client = new("https://dummyjson.com/");
    private RestResponse response = null!;
    private JsonElement responseBody;

    [When("I search products for {string}")]
    public async Task WhenISearchProductsFor(string query)
    {
        var request = new RestRequest("products/search").AddQueryParameter("q", query);
        await Send(request);
    }

    [When("I request products with limit {int} and skip {int} selecting {string}")]
    public async Task WhenIRequestProducts(int limit, int skip, string select)
    {
        var request = new RestRequest("products")
            .AddQueryParameter("limit", limit)
            .AddQueryParameter("skip", skip)
            .AddQueryParameter("select", select);
        await Send(request);
    }

    [When("I update product {int} with title {string}")]
    public async Task WhenIUpdateProduct(int id, string title)
    {
        var request = new RestRequest($"products/{id}", Method.Put).AddJsonBody(new { title });
        await Send(request);
    }

    // one helper so the three When steps don't repeat these lines
    private async Task Send(RestRequest request)
    {
        response = await client.ExecuteAsync(request);
        context["response"] = response;
        responseBody = JsonDocument.Parse(response.Content!).RootElement;
    }

    [Then("the first product title should be {string}")]
    public void ThenFirstProductTitle(string title) =>
        Assert.That(responseBody.GetProperty("products")[0].GetProperty("title").GetString(), Is.EqualTo(title));

    [Then("the first product price should be {double}")]
    public void ThenFirstProductPrice(double price) =>
        Assert.That(responseBody.GetProperty("products")[0].GetProperty("price").GetDouble(), Is.EqualTo(price));

    [Then("the response should contain exactly {int} product")]
    public void ThenExactlyProducts(int count) =>
        Assert.That(responseBody.GetProperty("products").GetArrayLength(), Is.EqualTo(count));

    [Then("the product id should be {int}")]
    public void ThenProductId(int id) =>
        Assert.That(responseBody.GetProperty("products")[0].GetProperty("id").GetInt32(), Is.EqualTo(id));

    [Then("the product title should not be empty")]
    public void ThenTitleNotEmpty() =>
        Assert.That(responseBody.GetProperty("products")[0].GetProperty("title").GetString(), Is.Not.Empty);

    [Then("the product price should be greater than 0")]
    public void ThenPricePositive() =>
        Assert.That(responseBody.GetProperty("products")[0].GetProperty("price").GetDouble(), Is.GreaterThan(0));

    [Then("the response product title should be {string}")]
    public void ThenUpdatedTitle(string title) =>
        Assert.That(responseBody.GetProperty("title").GetString(), Is.EqualTo(title));
}