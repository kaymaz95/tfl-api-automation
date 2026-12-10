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
public class CartsSteps
{
    private readonly ScenarioContext _scenarioContext;
    private readonly ApiScenarioState _state;

    private CreateCartRequest? _request;
    private CartResponse? _createdCart;

    private readonly Dictionary<int, ProductResponse>
        _expectedProducts = new();

    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public CartsSteps(
        ScenarioContext scenarioContext,
        ApiScenarioState state)
    {
        _scenarioContext = scenarioContext;
        _state = state;
    }

    private IAPIRequestContext ApiContext =>
        _scenarioContext.Get<IAPIRequestContext>();

    private CartsClient Client => new(ApiContext);

    private ProductsClient ProductsClient => new(ApiContext);

    [Given("five products with known prices and discounts")]
    public async Task GivenFiveKnownProducts()
    {
        _request = CartTestData.NewCart;

        Assert.That(_request.Products, Has.Count.EqualTo(5));

        Assert.That(
            _request.Products.Select(p => p.Id),
            Is.Unique);

        foreach (var item in _request.Products)
        {
            var response = await ProductsClient
                .GetProductAsync(item.Id);

            Assert.That(response.Status, Is.EqualTo(200),
                $"Failed to retrieve product {item.Id}.");

            var product =
                JsonSerializer.Deserialize<ProductResponse>(
                    await response.TextAsync(), JsonOptions);

            Assert.That(product, Is.Not.Null);

            Assert.Multiple(() =>
            {
                Assert.That(product!.Id,
                    Is.EqualTo(item.Id));

                Assert.That(product.Price,
                    Is.GreaterThan(0m));

                Assert.That(product.DiscountPercentage,
                    Is.InRange(0m, 100m));

                Assert.That(item.Quantity,
                    Is.GreaterThan(0));
            });

            _expectedProducts.Add(item.Id, product!);
        }
    }

    [When("I create a cart containing those products")]
    public async Task WhenICreateTheCart()
    {
        _state.Response =
            await Client.CreateCartAsync(_request!);
    }

    [Then("the cart should contain the requested products")]
    public async Task ThenTheCartContainsRequestedProducts()
    {
        _createdCart =
            JsonSerializer.Deserialize<CartResponse>(
                await _state.Response!.TextAsync(),
                JsonOptions);

        Assert.That(_createdCart?.Products, Is.Not.Null);

        var actualProducts = _createdCart!.Products!;

        Assert.Multiple(() =>
        {
            Assert.That(_createdCart.Id,
                Is.GreaterThan(0));

            Assert.That(_createdCart.UserId,
                Is.EqualTo(_request!.UserId));

            Assert.That(actualProducts,
                Has.Count.EqualTo(5));

            Assert.That(_createdCart.TotalProducts,
                Is.EqualTo(_request.Products.Count));

            Assert.That(_createdCart.TotalQuantity,
                Is.EqualTo(
                    _request.Products.Sum(p => p.Quantity)));

            Assert.That(actualProducts.Select(p => p.Id),
                Is.Unique);

            Assert.That(actualProducts.Select(p => p.Id),
                Is.EquivalentTo(
                    _request.Products.Select(p => p.Id)));
        });

        foreach (var requested in _request!.Products)
        {
            var actual = actualProducts.Single(
                p => p.Id == requested.Id);

            var expected = _expectedProducts[requested.Id];

            Assert.Multiple(() =>
            {
                Assert.That(actual.Quantity,
                    Is.EqualTo(requested.Quantity),
                    $"Incorrect quantity for product {actual.Id}.");

                Assert.That(actual.Price,
                    Is.EqualTo(expected.Price),
                    $"Incorrect price for product {actual.Id}.");

                Assert.That(actual.DiscountPercentage,
                    Is.EqualTo(expected.DiscountPercentage),
                    $"Incorrect discount for product {actual.Id}.");
            });
        }
    }

    [Then("the cart discount calculations should be correct")]
    public void ThenCartDiscountsShouldBeCorrect()
    {
        decimal expectedTotal = 0m;
        decimal expectedDiscountedTotal = 0m;
        decimal expectedPercentageSum = 0m;

        

        foreach (var requested in _request!.Products)
        {
            var expected = _expectedProducts[requested.Id];

            var actual = _createdCart!.Products!.Single(
                p => p.Id == requested.Id);

            decimal lineTotal =
                expected.Price!.Value * requested.Quantity;

            decimal percentage =
                expected.DiscountPercentage!.Value;

            decimal discountedLineTotal = Math.Round(
                lineTotal * (1m - percentage / 100m),
                0,
                MidpointRounding.AwayFromZero);

            expectedTotal += lineTotal;
            expectedDiscountedTotal += discountedLineTotal;
            expectedPercentageSum += percentage;

            Assert.Multiple(() =>
            {
                Assert.That(actual.Total,
                    Is.EqualTo(lineTotal),
                    $"Incorrect total for product {actual.Id}.");

                Assert.That(actual.DiscountedPrice,
                    Is.EqualTo(discountedLineTotal),
                    $"Incorrect discounted total for product {actual.Id}.");
            });
        }

        decimal actualPercentageSum =
            _createdCart!.Products!.Sum(
                p => p.DiscountPercentage!.Value);

        

        Assert.Multiple(() =>
        {
            Assert.That(actualPercentageSum,
                Is.EqualTo(expectedPercentageSum),
                "Incorrect sum of discount percentages.");

            Assert.That(_createdCart.Total,
                Is.EqualTo(expectedTotal).Within(0.000001m),
                "Incorrect cart total.");

            Assert.That(_createdCart.DiscountedTotal,
                Is.EqualTo(expectedDiscountedTotal),
                "Incorrect discounted cart total.");
        });

        decimal expectedEffectiveDiscount =
            (expectedTotal - expectedDiscountedTotal)
            / expectedTotal * 100m;

        decimal actualEffectiveDiscount =
            (_createdCart.Total!.Value -
             _createdCart.DiscountedTotal!.Value)
            / _createdCart.Total.Value * 100m;


        Assert.That(actualEffectiveDiscount,
            Is.EqualTo(expectedEffectiveDiscount)
                .Within(0.000001m),
            "Incorrect effective cart discount percentage.");

        TestContext.Out.WriteLine(
            $"Expected percentage sum: {expectedPercentageSum}%");

        TestContext.Out.WriteLine(
            $"Actual percentage sum: {actualPercentageSum}%");

        TestContext.Out.WriteLine(
            $"Effective cart discount: {actualEffectiveDiscount:F2}%");
    }

    [Given("an existing cart")]
    public async Task GivenAnExistingCart()
    {
        var response = await Client.GetCartAsync(
            CartTestData.ExistingCartId);

        Assert.That(response.Status, Is.EqualTo(200),
            "The cart must exist before deletion.");

        var cart = JsonSerializer.Deserialize<CartResponse>(
            await response.TextAsync(), JsonOptions);

        Assert.That(cart, Is.Not.Null);

        Assert.That(cart!.Id,
            Is.EqualTo(CartTestData.ExistingCartId));
    }

    [When("I delete the cart")]
    public async Task WhenIDeleteTheCart()
    {
        _state.Response = await Client.DeleteCartAsync(
            CartTestData.ExistingCartId);
    }

    [Then("the cart should be marked as deleted")]
    public async Task ThenTheCartIsMarkedAsDeleted()
    {
        var cart = JsonSerializer.Deserialize<CartResponse>(
            await _state.Response!.TextAsync(),
            JsonOptions);

        Assert.That(cart, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(cart!.Id,
                Is.EqualTo(CartTestData.ExistingCartId),
                "Incorrect cart returned.");

            Assert.That(cart.IsDeleted,
                Is.True,
                "Cart was not marked as deleted.");

            Assert.That(cart.DeletedOn,
                Is.Not.Null,
                "Deletion timestamp is missing.");

            Assert.That(cart.DeletedOn,
                Is.Not.EqualTo(default(DateTimeOffset)),
                "Invalid deletion timestamp.");
        });
    }
}