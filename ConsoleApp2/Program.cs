using System.Collections;
using System.Net.NetworkInformation;
using System.Numerics;
using System.Reflection.Emit;

Using IEnumerable(in‑memory)
    // Imagine we already loaded products into memory
List<Product> products = new List<Product>
{
    new Product { Id = 1, Name = "Laptop", Price = 1000 },
    new Product { Id = 2, Name = "Phone", Price = 500 },
    new Product { Id = 3, Name = "Shoes", Price = 100 }
};

// IEnumerable works in memory
IEnumerable<Product> query = products.Where(p => p.Price > 300);

foreach (var p in query)
    Console.WriteLine($"{p.Name} - {p.Price}");
Laptop - 1000
Phone - 500
Using IQueryable(database)
csharp
// Imagine we have a DbContext with Products table
using (var db = new MyDbContext())
{
    IQueryable<Product> query = db.Products.Where(p => p.Price > 300);

    foreach (var p in query)
        Console.WriteLine($"{p.Name} - {p.Price}");
}
SELECT* FROM Products WHERE Price > 300;
Output(same as IEnumerable example, but filtered at DB level):

Code
Laptop - 1000
Phone - 500
    What is a Lambda Expression?
    var products = new[]
{
    new { Id = 1, Name = "Laptop", Price = 1000 },
    new { Id = 2, Name = "Phone", Price = 500 },
    new { Id = 3, Name = "Shoes", Price = 100 }
};
Basic Lambda
csharp
Func<int, int> square = x => x * x;
Console.WriteLine(square(5)); // Output: 25
Lambda with LINQ Where
csharp
var expensive = products.Where(p => p.Price > 300);
foreach (var p in expensive)
    Console.WriteLine(p.Name);
Output:

Code
Laptop
Phone
    Deferred Execution
    var query = products.Where(p => p.Price > 500); // not executed yet
foreach (var p in query) Console.WriteLine(p.Name); // executed here
Immediate Execution
Happens when you use operators like ToList(), ToArray(), Count(), Sum().

Example:

csharp
var expensive = products.Where(p => p.Price > 500).ToList(); // executed immediately
SQL Translation(Entity Framework)
With IQueryable, LINQ expressions are converted into SQL.

Example:

csharp
var query = db.Products.Where(p => p.Price > 500);
Generates SQL:

sql
SELECT * FROM Products WHERE Price > 500;