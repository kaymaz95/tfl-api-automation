namespace TflApiAutomation.Models;

public record CartProductRequest(
    int Id,
    int Quantity
);

public record CreateCartRequest(
    int UserId,
    List<CartProductRequest> Products
);

public record CartProductResponse(
    int Id,
    decimal? Price,
    int Quantity,
    decimal? Total,
    decimal? DiscountPercentage,
    decimal? DiscountedPrice
);

public record CartResponse(
    int Id,
    List<CartProductResponse>? Products,
    decimal? Total,
    decimal? DiscountedTotal,
    int UserId,
    int TotalProducts,
    int TotalQuantity,
    bool? IsDeleted,
    DateTimeOffset? DeletedOn
);