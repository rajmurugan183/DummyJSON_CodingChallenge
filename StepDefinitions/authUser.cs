

using System.Text.Json;
using RestSharp;
using Json.Schema;
using System.Text.Json.Nodes;

[Binding]

public class AuthUserSteps(ScenarioContext context){

    private readonly RestClient client = new("https://dummyjson.com/");

    private RestResponse response = null!;

    private JsonElement responseBody; 

    private string accessToken="";

        [Given("I log in with username {string} and password {string}")]
        public async Task GivenILogInWithUsernameAndPassword(string username, string password)
        {

        var request = new RestRequest("auth/login", Method.Post);
        request.AddJsonBody(
                new { username, password });
        response = await client.ExecuteAsync(request);
        context["response"] = response; 
        responseBody = JsonDocument.Parse(response.Content!).RootElement;
         }

        
            [Then("the user id should be {int}")]
        public void ThenTheUserIdShouldBe(int id)
        {
             
            Assert.That(responseBody.GetProperty("id").GetInt32(), Is.EqualTo(id));
        }

        [Then("the user first name should be {string}")]
        public void ThenTheUserFirstNameShouldBe(string username)
        {
            Assert.That(responseBody.GetProperty("username").GetString(), Is.EqualTo(username));
        }


        [Then("the access token should be stored")]

        public void StoreTheAcessToken()

        {
           accessToken= responseBody.GetProperty("accessToken").GetString()!;;

               
        }

        [Then("the access token should be string format")]
               public void ThenTheAccessTokenShouldBeStringFormat()
               {
                   Assert.That(accessToken, Is.TypeOf<string>()); 
               }

              
}


