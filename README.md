# DummyJSON API Test Automation Framework

API test automation for [DummyJSON](https://dummyjson.com), written in C# with BDD (Gherkin) scenarios covering Auth, Users, Products and Cart.

## Tech stack
- .NET 10, C#
- **Reqnroll** (Gherkin / BDD) on **NUnit**
- **RestSharp** for HTTP requests
- **System.Text.Json** for reading responses
- **JsonSchema.Net** for JSON schema validation
- **ExtentReports** for the HTML report

### Steps
```bash
# 1. Clone the repository
git clone https://github.com/rajmurugan183/DummyJSON_CodingChallenge.git

# 2. Restore dependencies
dotnet restore

# 3. Build
dotnet build

# 4. Run all tests
dotnet test

### Report
After a run, open the Extent report:
start bin\Debug\net10.0\Reports\index.html

## Project structure
```
DummyJsonBdd/
  Features/         Gherkin scenarios (functional and schema features)
  StepDefinitions/  Step bindings per resource + CommonSteps (shared steps)
  Schemas/          JSON schemas used for response validation
  Hooks/            Extent report setup


## Scenarios covered as per the Coding Challenge
| Auth | Log in and store the access token; validate id and name of the user |
| Users | Count users with red hair; add a new user with full address |
| Products | Price of iPhone 13 Pro; 15th product via limit/skip; update title of product 121 |
| Cart | Add 5 products and validate the total discount percentage; delete a cart |


## JSON schema validation (additionally added)
The brief asks for validation of status codes, payloads and response attributes. Beyond the nine required scenarios, I added JSON schema validation (`Schemas/*.json`, checked with JsonSchema.Net) for the login, add user, products and cart responses. This checks the structure and data types of each response (required fields, types, allowed ranges), which catches contract changes 

## Design decisions
- **Stateless API:** As mentioned in the instruction document,DummyJSON simulates write operations and doesn't save them. Tests assert on the request, the status code and the **response payload** of each call and never expect data to persist between requests.
- **Schemas:** each schema requires only the fields the tests rely on, so harmless extra fields don't break the tests.


## Use of AI
I used Claude (Anthropic) as a coding assistant while building this project, mainly to [explain C# and Reqnroll concepts compared with my JavaScript / Playwright background, suggest approaches and snippets for the Products, Cart, schema and reporting parts, and help diagnose errors].