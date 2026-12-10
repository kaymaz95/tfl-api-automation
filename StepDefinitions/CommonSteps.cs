using NUnit.Framework;
using Reqnroll;
using TflApiAutomation.Context;

namespace TflApiAutomation.StepDefinitions;

[Binding]
public class CommonSteps
{
    private readonly ApiScenarioState _state;

    public CommonSteps(ApiScenarioState state)
    {
        _state = state;
    }

    [Then("the response status should be {int}")]
    public void ThenTheResponseStatusShouldBe(
        int expectedStatus)
    {
        Assert.That(_state.Response, Is.Not.Null,
            "No API response was received.");

        Assert.That(_state.Response!.Status,
            Is.EqualTo(expectedStatus),
            $"Unexpected HTTP response status for " +
            $"{_state.Response.Url}. " +
            $"Expected: {expectedStatus}, " +
            $"Actual: {_state.Response.Status}.");
    }
}