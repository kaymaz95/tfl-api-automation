using System.Text.Json;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
using TflApiAutomation.Clients;
using TflApiAutomation.Context;
using TflApiAutomation.Models;
using TflApiAutomation.TestData;

namespace TflApiAutomation.StepDefinitions;

[Binding]
public class AuthenticationSteps
{
    private readonly ScenarioContext _scenarioContext;
    private readonly ApiScenarioState _state;
    private readonly CommonSteps _commonSteps;

    private string? _accessToken;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public AuthenticationSteps(
        ScenarioContext scenarioContext,
        ApiScenarioState state,
        CommonSteps commonSteps)
    {
        _scenarioContext = scenarioContext;
        _state = state;
        _commonSteps = commonSteps;
    }

    private AuthenticationClient Client =>
        new(_scenarioContext.Get<IAPIRequestContext>());

    [Given("a user with valid credentials")]
    public void GivenAUserWithValidCredentials()
    {
        Assert.That(AuthenticationTestData.Username,
            Is.Not.Empty);

        Assert.That(AuthenticationTestData.Password,
            Is.Not.Empty);
    }

    [When("the user authenticates")]
    public async Task WhenTheUserAuthenticates()
    {
        var request = new LoginRequest(
            AuthenticationTestData.Username,
            AuthenticationTestData.Password);

        _state.Response = await Client.LoginAsync(request);
    }

    [Then("a non-empty access token should be returned")]
    public async Task ThenAnAccessTokenShouldBeReturned()
    {
        var loginResponse =
            JsonSerializer.Deserialize<LoginResponse>(
                await _state.Response!.TextAsync(),
                JsonOptions);

        Assert.That(
            string.IsNullOrWhiteSpace(loginResponse?.AccessToken),
            Is.False,
            "Login did not return a valid non-blank access token.");

        _accessToken = loginResponse!.AccessToken;
    }

    [Given("a user has authenticated successfully")]
    public async Task GivenAUserHasAuthenticatedSuccessfully()
    {
        await WhenTheUserAuthenticates();

        _commonSteps.ThenTheResponseStatusShouldBe(200);

        await ThenAnAccessTokenShouldBeReturned();
    }

    [When("the user requests their authenticated identity")]
    public async Task WhenTheUserRequestsTheirIdentity()
    {
        _state.Response = await Client.GetCurrentUserAsync(
            _accessToken!);
    }

    [Then("the returned identity should match the expected user")]
    public async Task ThenTheIdentityShouldMatch()
    {
        var user = JsonSerializer.Deserialize<AuthenticatedUser>(
            await _state.Response!.TextAsync(),
            JsonOptions);

        Assert.That(user, Is.Not.Null,
            "Authenticated user response was missing.");

        Assert.Multiple(() =>
        {
            Assert.That(user!.Id,
                Is.EqualTo(AuthenticationTestData.ExpectedUserId),
                "Unexpected user ID.");

            Assert.That(user.FirstName,
                Is.EqualTo(AuthenticationTestData.ExpectedFirstName),
                "Unexpected first name.");

            Assert.That(user.LastName,
                Is.EqualTo(AuthenticationTestData.ExpectedLastName),
                "Unexpected last name.");
        });
    }
}