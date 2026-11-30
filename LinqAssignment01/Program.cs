List<Product> products = SampleData.ProductList;
List<Customer> customers = SampleData.CustomerList;

Console.WriteLine("1. Seafood products");
var seafood = products.Where(product => product.Category == "Seafood");
foreach (Product product in seafood)
    Console.WriteLine($"{product.ProductName}: {product.UnitPrice:0.00}");

Console.WriteLine("2. Product names");
var productNames = products.Select(product => product.ProductName).ToList();
foreach (string name in productNames)
    Console.WriteLine(name);

Console.WriteLine("3. Products by price (ascending)");
var byPrice = products.OrderBy(product => product.UnitPrice);
foreach (Product product in byPrice)
    Console.WriteLine($"{product.ProductName}: {product.UnitPrice:0.00}");

Console.WriteLine("4. Products priced from 10 to 30");
var betweenTenAndThirty = products.Where(product => product.UnitPrice >= 10m && product.UnitPrice <= 30m);
foreach (Product product in betweenTenAndThirty)
    Console.WriteLine($"{product.ProductName}: {product.UnitPrice:0.00}");

Console.WriteLine("5. Condiments in stock");
var condimentsInStock = products.Where(product => product.Category == "Condiments" && product.UnitsInStock > 0);
foreach (Product product in condimentsInStock)
    Console.WriteLine($"{product.ProductName}: {product.UnitsInStock} in stock");

Console.WriteLine("6. Anonymous product summary");
var summaries = products.Select(product => new
{
    Name = product.ProductName,
    Price = product.UnitPrice,
    StockStatus = product.UnitsInStock > 0 ? "Available" : "Out of Stock"
});
foreach (var summary in summaries)
    Console.WriteLine($"{summary.Name} | {summary.Price:0.00} | {summary.StockStatus}");

Console.WriteLine("7. Product positions");
var numberedProducts = products.Select((product, index) => new { Position = index + 1, product.ProductName });
foreach (var item in numberedProducts)
    Console.WriteLine($"{item.Position}. {item.ProductName}");

Console.WriteLine("8. Category ascending, price descending");
var byCategoryAndPrice = products.OrderBy(product => product.Category)
                                 .ThenByDescending(product => product.UnitPrice);
foreach (Product product in byCategoryAndPrice)
    Console.WriteLine($"{product.Category} | {product.ProductName}: {product.UnitPrice:0.00}");

Console.WriteLine("9. Beverages by stock (descending)");
var beveragesByStock = products.Where(product => product.Category == "Beverages")
                               .OrderByDescending(product => product.UnitsInStock);
foreach (Product product in beveragesByStock)
    Console.WriteLine($"{product.ProductName}: {product.UnitsInStock}");

Console.WriteLine("10. Orders placed in 1997 or later");
var recentOrders = from customer in customers
                   from order in customer.Orders
                   where order.OrderDate.Year >= 1997
                   select new { customer.CustomerID, order.OrderDate };
foreach (var order in recentOrders)
    Console.WriteLine($"{order.CustomerID}: {order.OrderDate:yyyy-MM-dd}");

Console.WriteLine("11. Position alongside ProductName");
var namesWithPositions = products.Select((product, index) => new { Position = index + 1, product.ProductName });
foreach (var item in namesWithPositions)
    Console.WriteLine($"{item.Position}. {item.ProductName}");

Console.WriteLine("12. Words by length, then case-insensitive alphabetical order");
string[] words = ["aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry"];
var sortedWords = words.OrderBy(word => word.Length)
                       .ThenBy(word => word, StringComparer.OrdinalIgnoreCase);
foreach (string word in sortedWords)
    Console.WriteLine(word);

Console.WriteLine("13. Digits with 'i' as the second letter, reversed");
string[] digits = ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"];
List<string> reversedMatches = digits.Where(digit => digit.Length > 1 && digit[1] == 'i')
                                     .Reverse()
                                     .ToList();
foreach (string digit in reversedMatches)
    Console.WriteLine(digit);
