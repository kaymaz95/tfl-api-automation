using TflApiAutomation.Models;

namespace TflApiAutomation.TestData;

public static class UserTestData
{
    public static CreateUserRequest NewUser => new(
        FirstName: "Alex",
        LastName: "Morgan",
        Age: 30,
        Gender: "male",
        Hair: new HairDetails(
            Color: "Brown",
            Type: "Curly"
        ),
        Address: new AddressDetails(
            Address: "10 Test Street",
            City: "London",
            State: "Greater London",
            StateCode: "LND",
            PostalCode: "SE18 1AA",
            Coordinates: new Coordinates(
                Lat: 51.49m,
                Lng: 0.07m
            ),
            Country: "United Kingdom"
        )
    );
}