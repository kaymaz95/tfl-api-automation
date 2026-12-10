using System.Text.Json;
using Microsoft.Playwright;
using TflApiAutomation.Models;

namespace TflApiAutomation.Clients;

public class CartsClient
{
    private readonly IAPIRequestContext _apiContext;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public CartsClient(IAPIRequestContext apiContext)
    {
        _apiContext = apiContext;
    }

    public async Task<IAPIResponse> CreateCartAsync(
        CreateCartRequest request)
    {
        return await _apiContext.PostAsync(
            "/carts/add",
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

    public async Task<IAPIResponse> GetCartAsync(int cartId)
    {
        return await _apiContext.GetAsync(
            $"/carts/{cartId}");
    }

    public async Task<IAPIResponse> DeleteCartAsync(int cartId)
    {
        return await _apiContext.DeleteAsync(
            $"/carts/{cartId}");
    }
}