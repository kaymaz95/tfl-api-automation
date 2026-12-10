namespace TflApiAutomation.Models;

public record HairDetails(
    string Color,
    string Type
);

public record Coordinates(
    decimal Lat,
    decimal Lng
);

public record AddressDetails(
    string Address,
    string City,
    string State,
    string StateCode,
    string PostalCode,
    Coordinates Coordinates,
    string Country
);

public record CreateUserRequest(
    string FirstName,
    string LastName,
    int Age,
    string Gender,
    HairDetails Hair,
    AddressDetails Address
);

public record UserResponse(
    int Id,
    string? FirstName,
    string? LastName,
    int Age,
    string? Gender,
    HairDetails? Hair,
    AddressDetails? Address
);

public record UsersResponse(
    List<UserResponse> Users,
    int Total,
    int Skip,
    int Limit
);