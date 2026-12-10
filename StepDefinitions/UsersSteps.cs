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
public class UsersSteps
{
    private readonly ScenarioContext _scenarioContext;
    private readonly ApiScenarioState _state;

    private UsersResponse? _allUsers;
    private string? _hairColour;
    private CreateUserRequest? _newUser;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public UsersSteps(
        ScenarioContext scenarioContext,
        ApiScenarioState state)
    {
        _scenarioContext = scenarioContext;
        _state = state;
    }

    private UsersClient Client =>
        new(_scenarioContext.Get<IAPIRequestContext>());

    [Given("the complete users dataset is available")]
    public async Task GivenTheCompleteUsersDataset()
    {
        var response = await Client.GetAllUsersAsync();

        Assert.That(response.Status, Is.EqualTo(200),
            "Failed to retrieve the baseline users dataset.");

        _allUsers = JsonSerializer.Deserialize<UsersResponse>(
            await response.TextAsync(), JsonOptions);

        Assert.That(_allUsers?.Users, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(_allUsers!.Total, Is.GreaterThan(0));

            Assert.That(_allUsers.Users.Count,
                Is.EqualTo(_allUsers.Total),
                "Baseline dataset is incomplete.");

            Assert.That(_allUsers.Skip, Is.Zero);

            Assert.That(_allUsers.Users.Select(u => u.Id),
                Is.Unique,
                "Baseline contains duplicate user IDs.");

            Assert.That(_allUsers.Users.All(u =>
                u.Id > 0 &&
                !string.IsNullOrWhiteSpace(u.Hair?.Color)),
                Is.True,
                "Baseline contains invalid user IDs or hair data.");
        });
    }

    [When("I filter users by hair colour {string}")]
    public async Task WhenIFilterUsers(string colour)
    {
        _hairColour = colour;

        _state.Response =
            await Client.FilterByHairColourAsync(colour);
    }

    [Then("the returned users should match the expected filtered users")]
    public async Task ThenFilteredUsersShouldMatch()
    {
        var actual = JsonSerializer.Deserialize<UsersResponse>(
            await _state.Response!.TextAsync(), JsonOptions);

        Assert.That(actual?.Users, Is.Not.Null);

        var expectedUsers = _allUsers!.Users
            .Where(u => u.Hair?.Color == _hairColour)
            .ToList();

        Assert.That(expectedUsers, Is.Not.Empty,
            "Baseline contains no matching users.");

        var expectedIds = expectedUsers
            .Select(u => u.Id)
            .ToList();

        var actualIds = actual!.Users
            .Select(u => u.Id)
            .ToList();

        Assert.Multiple(() =>
        {
            Assert.That(actual.Total,
                Is.EqualTo(expectedUsers.Count),
                "Incorrect filtered total.");

            Assert.That(actual.Users.Count,
                Is.EqualTo(expectedUsers.Count),
                "Incorrect number of returned users.");

            Assert.That(actualIds, Is.Unique,
                "Filtered response contains duplicate IDs.");

            Assert.That(actualIds,
                Is.EquivalentTo(expectedIds),
                "Incorrect user IDs returned.");

            Assert.That(actual.Users.All(
                u => u.Hair?.Color == _hairColour),
                Is.True,
                "A returned user has an incorrect hair colour.");
        });
    }

    [Given("a valid new user request")]
    public void GivenAValidNewUserRequest()
    {
        _newUser = UserTestData.NewUser;
    }

    [When("I submit the new user request")]
    public async Task WhenISubmitTheNewUserRequest()
    {
        _state.Response =
            await Client.CreateUserAsync(_newUser!);
    }

    [Then("the created user should match the submitted details")]
    public async Task ThenCreatedUserShouldMatch()
    {
        var actual = JsonSerializer.Deserialize<UserResponse>(
            await _state.Response!.TextAsync(), JsonOptions);

        Assert.That(actual, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(actual!.Id, Is.GreaterThan(0),
                "No valid user ID was returned.");

            Assert.That(actual.FirstName,
                Is.EqualTo(_newUser!.FirstName));

            Assert.That(actual.LastName,
                Is.EqualTo(_newUser.LastName));

            Assert.That(actual.Age,
                Is.EqualTo(_newUser.Age));

            Assert.That(actual.Gender,
                Is.EqualTo(_newUser.Gender));

            Assert.That(actual.Hair,
                Is.EqualTo(_newUser.Hair),
                "Hair details do not match.");

            Assert.That(actual.Address,
                Is.EqualTo(_newUser.Address),
                "Address details do not match.");
        });
    }
}