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
public class ProductsSteps
{
    private readonly ScenarioContext _scenarioContext;
    private readonly ApiScenarioState _state;

    private ProductResponse? _expectedProduct;
    private int _expectedTotal;
    private UpdateProductRequest? _updateRequest;

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public ProductsSteps(
        ScenarioContext scenarioContext,
        ApiScenarioState state)
    {
        _scenarioContext = scenarioContext;
        _state = state;
    }

    private ProductsClient Client =>
        new(_scenarioContext.Get<IAPIRequestContext>());

    [When("I search for the iPhone 13 Pro")]
    public async Task WhenISearchForTheIPhone()
    {
        _state.Response = await Client.SearchProductsAsync(
            ProductTestData.ExpectedIPhoneTitle);
    }

    [Then("the iPhone 13 Pro should have the expected price")]
    public async Task ThenTheIPhoneShouldHaveExpectedPrice()
    {
        var result = JsonSerializer.Deserialize<ProductsResponse>(
            await _state.Response!.TextAsync(),
            JsonOptions);

        Assert.That(result?.Products, Is.Not.Null);

        var matches = result!.Products
            .Where(p => p.Title ==
                ProductTestData.ExpectedIPhoneTitle)
            .ToList();

        Assert.That(matches, Has.Count.EqualTo(1),
            "Expected exactly one matching iPhone 13 Pro.");

        var product = matches.Single();

        Assert.Multiple(() =>
        {
            Assert.That(product.Id,
                Is.EqualTo(ProductTestData.ExpectedIPhoneId),
                "Incorrect product ID.");

            Assert.That(product.Price,
                Is.EqualTo(ProductTestData.ExpectedIPhonePrice),
                "Incorrect iPhone 13 Pro price.");
        });
    }

    [Given("the first fifteen products are available")]
    public async Task GivenTheFirstFifteenProducts()
    {
        var response = await Client.GetProductsAsync(
            ProductTestData.ProductPosition);

        Assert.That(response.Status, Is.EqualTo(200),
            "Failed to retrieve baseline products.");

        var baseline = JsonSerializer.Deserialize<ProductsResponse>(
            await response.TextAsync(),
            JsonOptions);

        Assert.That(baseline?.Products, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(baseline!.Products,
                Has.Count.EqualTo(
                    ProductTestData.ProductPosition));

            Assert.That(baseline.Skip, Is.Zero);

            Assert.That(baseline.Total,
                Is.GreaterThanOrEqualTo(
                    ProductTestData.ProductPosition));

            Assert.That(
                baseline.Products.Select(p => p.Id),
                Is.Unique);
        });

        _expectedProduct = baseline!.Products[
            ProductTestData.ProductPosition - 1];

        _expectedTotal = baseline.Total;

        Assert.Multiple(() =>
        {
            Assert.That(_expectedProduct.Id,
                Is.GreaterThan(0));

            Assert.That(
                string.IsNullOrWhiteSpace(_expectedProduct.Title),
                Is.False);

            Assert.That(_expectedProduct.Price,
                Is.Not.Null);

            Assert.That(_expectedProduct.Price,
                Is.GreaterThanOrEqualTo(0m));
        });
    }

    [When("I retrieve the fifteenth product using pagination")]
    public async Task WhenIRetrieveTheFifteenthProduct()
    {
        _state.Response = await Client.GetProductsAsync(
            limit: 1,
            skip: ProductTestData.ProductPosition - 1);
    }

    [Then("only the expected fifteenth product should be returned")]
    public async Task ThenOnlyTheExpectedProductIsReturned()
    {
        var result = JsonSerializer.Deserialize<ProductsResponse>(
            await _state.Response!.TextAsync(),
            JsonOptions);

        Assert.That(result?.Products, Is.Not.Null);

        Assert.That(result!.Products, Has.Count.EqualTo(1),
            "Pagination must return exactly one product.");

        var actual = result.Products.Single();

        Assert.Multiple(() =>
        {
            Assert.That(result.Skip,
                Is.EqualTo(
                    ProductTestData.ProductPosition - 1));

            Assert.That(result.Limit, Is.EqualTo(1));

            Assert.That(result.Total,
                Is.EqualTo(_expectedTotal));

            Assert.That(actual.Id,
                Is.EqualTo(_expectedProduct!.Id),
                "Incorrect paginated product ID.");

            Assert.That(actual.Title,
                Is.EqualTo(_expectedProduct.Title),
                "Incorrect paginated product title.");

            Assert.That(actual.Price,
                Is.EqualTo(_expectedProduct.Price),
                "Incorrect paginated product price.");
        });
    }

    [Given("a product title update request")]
    public void GivenAProductTitleUpdateRequest()
    {
        _updateRequest = ProductTestData.TitleUpdate;
    }

    [When("I submit the product title update")]
    public async Task WhenISubmitTheProductTitleUpdate()
    {
        _state.Response = await Client.UpdateProductAsync(
            ProductTestData.ProductIdToUpdate,
            _updateRequest!);
    }

    [Then("the returned product should contain the updated title")]
    public async Task ThenTheProductContainsTheUpdatedTitle()
    {
        var product = JsonSerializer.Deserialize<ProductResponse>(
            await _state.Response!.TextAsync(),
            JsonOptions);

        Assert.That(product, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(product!.Id,
                Is.EqualTo(
                    ProductTestData.ProductIdToUpdate),
                "The wrong product was updated.");

            Assert.That(product.Title,
                Is.EqualTo(_updateRequest!.Title),
                "The returned title does not match the request.");
        });
    }
}