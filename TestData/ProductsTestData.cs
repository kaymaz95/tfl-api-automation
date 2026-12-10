using TflApiAutomation.Models;

namespace TflApiAutomation.TestData;

public static class ProductTestData
{
    public const int ExpectedIPhoneId = 123;

    public const string ExpectedIPhoneTitle =
        "iPhone 13 Pro";

    public const decimal ExpectedIPhonePrice = 1099.99m;

    public const int ProductPosition = 15;

    public const int ProductIdToUpdate = 121;

    public static UpdateProductRequest TitleUpdate =>
        new("TfL Updated Test Product");
}