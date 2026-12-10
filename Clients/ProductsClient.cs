using Microsoft.Playwright;
using TflApiAutomation.Models;

namespace TflApiAutomation.Clients;

public class ProductsClient
{
    private readonly IAPIRequestContext _apiContext;

    public ProductsClient(IAPIRequestContext apiContext)
    {
        _apiContext = apiContext;
    }

    public async Task<IAPIResponse> SearchProductsAsync(
        string query)
    {
        return await _apiContext.GetAsync(
            $"/products/search?q={Uri.EscapeDataString(query)}");
    }

    public async Task<IAPIResponse> GetProductsAsync(
        int limit, int skip = 0)
    {
        return await _apiContext.GetAsync(
            $"/products?limit={limit}&skip={skip}");
    }

    public async Task<IAPIResponse> GetProductAsync(
        int productId)
    {
        return await _apiContext.GetAsync(
            $"/products/{productId}");
    }

    public async Task<IAPIResponse> UpdateProductAsync(
        int productId,
        UpdateProductRequest request)
    {
        return await _apiContext.PutAsync(
            $"/products/{productId}",
            new APIRequestContextOptions
            {
                DataObject = new
                {
                    title = request.Title
                }
            });
    }
}