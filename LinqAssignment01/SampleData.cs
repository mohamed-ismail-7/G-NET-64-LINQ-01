public static class SampleData
{
    // The assignment does not include ProductList or order data, so these examples make it runnable.
    public static List<Product> ProductList =>
    [
        new("Chai", "Beverages", 18m, 39),
        new("Chang", "Beverages", 19m, 17),
        new("Aniseed Syrup", "Condiments", 10m, 13),
        new("Cajun Seasoning", "Condiments", 22m, 53),
        new("Gumbo Mix", "Condiments", 21.35m, 0),
        new("Boysenberry Spread", "Condiments", 25m, 120),
        new("Ikura", "Seafood", 31m, 20),
        new("Konbu", "Seafood", 6m, 24),
        new("Inlagd Sill", "Seafood", 19m, 112),
        new("Gravad lax", "Seafood", 26m, 11),
        new("Outback Lager", "Beverages", 15m, 0),
        new("Tofu", "Produce", 23.25m, 35)
    ];

    public static List<Customer> CustomerList =>
    [
        new("C001", [new(new DateTime(1996, 8, 12)), new(new DateTime(1997, 3, 5))]),
        new("C002", [new(new DateTime(1997, 11, 20)), new(new DateTime(1998, 1, 9))]),
        new("C003", [new(new DateTime(1995, 6, 1))])
    ];
}
