namespace TflApiAutomation.Models;

public record ProductResponse(
    int Id,
    string? Title,
    decimal? Price,
    decimal? DiscountPercentage
);

public record ProductsResponse(
    List<ProductResponse> Products,
    int Total,
    int Skip,
    int Limit
);

public record UpdateProductRequest(
    string Title
);