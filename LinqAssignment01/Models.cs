public sealed record Product(string ProductName, string Category, decimal UnitPrice, int UnitsInStock);

public sealed record Order(DateTime OrderDate);

public sealed record Customer(string CustomerID, List<Order> Orders);
