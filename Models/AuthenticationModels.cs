namespace TflApiAutomation.Models;

public record LoginRequest(
    string Username,
    string Password
);

public record LoginResponse(
    string? AccessToken
);

public record AuthenticatedUser(
    int Id,
    string? FirstName,
    string? LastName
);