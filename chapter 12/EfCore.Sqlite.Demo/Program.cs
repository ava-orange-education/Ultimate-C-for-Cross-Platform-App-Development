using EfCore.Sqlite.Demo;

using var db = new AppDbContext();



db.Products.Add(new Product { Name = "Laptop Pro 14", Price = 1999.00m, Sku = "LP14-2025" });
db.SaveChanges();





if (!db.Products.Any())
{
    db.Products.AddRange(
        new Product { Name = "Laptop Pro 14", Price = 1999.00m, Sku = "LP14-2025" },
        new Product { Name = "Mechanical Keyboard", Price = 149.90m, Sku = "MK-001" },
        new Product { Name = "USB-C Hub", Price = 79.00m, Sku = "HUB-C2025" }
    );

    db.SaveChanges();
}

// Query
var premium = db.Products
    .Where(p => p.Price >= 500m)
    .OrderByDescending(p => p.Price)
    .ToList();

Console.WriteLine("Premium products:");
foreach (var p in premium)
{
    Console.WriteLine($"#{p.Id} {p.Name} - {p.Price:C}");
}