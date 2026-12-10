using Microsoft.Playwright;
using TflApiAutomation.Models;

namespace TflApiAutomation.Clients;

public class AuthenticationClient
{
    private readonly IAPIRequestContext _apiContext;

    public AuthenticationClient(
        IAPIRequestContext apiContext)
    {
        _apiContext = apiContext;
    }

    public async Task<IAPIResponse> LoginAsync(
        LoginRequest request)
    {
        return await _apiContext.PostAsync(
            "/auth/login",
            new APIRequestContextOptions
            {
                DataObject = new
                {
                    username = request.Username,
                    password = request.Password
                }
            });
    }

    public async Task<IAPIResponse> GetCurrentUserAsync(
        string accessToken)
    {
        return await _apiContext.GetAsync(
            "/auth/me",
            new APIRequestContextOptions
            {
                Headers = new Dictionary<string, string>
                {
                    ["Authorization"] = $"Bearer {accessToken}",
                    ["Cookie"] = ""
                }
            });
    }
}