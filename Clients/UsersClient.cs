using System.Text.Json;
using Microsoft.Playwright;
using TflApiAutomation.Models;

namespace TflApiAutomation.Clients;

public class UsersClient
{
    private readonly IAPIRequestContext _apiContext;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public UsersClient(IAPIRequestContext apiContext)
    {
        _apiContext = apiContext;
    }

    public async Task<IAPIResponse> GetAllUsersAsync()
    {
        return await _apiContext.GetAsync(
            "/users?limit=0");
    }

    public async Task<IAPIResponse> FilterByHairColourAsync(
        string colour)
    {
        return await _apiContext.GetAsync(
            $"/users/filter?key=hair.color&value={Uri.EscapeDataString(colour)}&limit=0");
    }

    public async Task<IAPIResponse> CreateUserAsync(
        CreateUserRequest request)
    {
        return await _apiContext.PostAsync(
            "/users/add",
            new APIRequestContextOptions
            {
                Data = JsonSerializer.Serialize(
                    request, JsonOptions),

                Headers = new Dictionary<string, string>
                {
                    ["Content-Type"] = "application/json"
                }
            });
    }
}