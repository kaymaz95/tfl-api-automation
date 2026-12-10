namespace TflApiAutomation.Configuration;

public static class ApiConfiguration
{
    public static string BaseUrl =>
        Environment.GetEnvironmentVariable("API_BASE_URL")
        ?? "https://dummyjson.com";
}