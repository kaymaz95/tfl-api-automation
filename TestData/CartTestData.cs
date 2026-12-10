using TflApiAutomation.Models;

namespace TflApiAutomation.TestData;

public static class CartTestData
{
    public const int ExistingCartId = 1;

    public static CreateCartRequest NewCart => new(
        UserId: 1,
        Products: new List<CartProductRequest>
        {
            new(1, 1),
            new(2, 2),
            new(3, 1),
            new(4, 3),
            new(5, 1)
        }
    );
}