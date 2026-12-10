using Microsoft.Playwright;
using Reqnroll;
using TflApiAutomation.Configuration;

namespace TflApiAutomation.Hooks;

[Binding]
public class ApiHooks
{
    private readonly ScenarioContext _scenarioContext;
    private IPlaywright? _playwright;
    private IAPIRequestContext? _apiContext;

    public ApiHooks(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    [BeforeScenario]
    public async Task SetUp()
    {
        _playwright = await Playwright.CreateAsync();

        _apiContext = await _playwright.APIRequest.NewContextAsync(
            new APIRequestNewContextOptions
            {
                BaseURL = ApiConfiguration.BaseUrl,
                Timeout = 30000
            });

        _scenarioContext.Set<IAPIRequestContext>(_apiContext);
    }

    [AfterScenario]
    public async Task TearDown()
    {
        try
        {
            if (_apiContext is not null)
            {
                await _apiContext.DisposeAsync();
            }
        }
        finally
        {
            _playwright?.Dispose();
        }
    }
}