using System;
using System.Collections.Generic;
#region Starter Code
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; } 
    public double Price { get; set; }
    public int Stock { get; set; }
}
#endregion
class Program
{
    #region Task 01 Method
    static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
    {
        List<Product> result = new List<Product>();
        foreach (Product p in products)
        {
            if (filter(p))
                result.Add(p);
        }
        return result;
    }
    #endregion

    #region Task 03 Methods
    static void PrintReport(List<Product> products, Action<Product> action)
    {
        foreach (Product p in products)
            action(p);
    }

    static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
    {
        List<string> result = new List<string>();
        foreach (Product p in products)
            result.Add(transform(p));
        return result;
    }
    static List<Product> FilterProducts(List<Product> products, Predicate<Product> match)
    {
        List<Product> result = new List<Product>();
        foreach (Product p in products)
        {
            if (match(p))
                result.Add(p);
        }
        return result;
    }
    #endregion
    static void PrintProducts(List<Product> products)
    {
        foreach (Product p in products)
            Console.WriteLine(p.Name + " - $" + p.Price + " (Stock: " + p.Stock + ")");
    }

    static void Main()
    {
        #region Catalog
        List<Product> catalog = new()
        {
            new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
            new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
            new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
            new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
            new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
            new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
            new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
            new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
            new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
            new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
        };
        #endregion

        #region Task 01: Smart Product Search
        Console.WriteLine("--- Electronics ---");
        PrintProducts(SearchProducts(catalog, p => p.Category == "Electronics"));

        Console.WriteLine("\n--- Under $50 ---");
        PrintProducts(SearchProducts(catalog, p => p.Price < 50));

        Console.WriteLine("\n--- In Stock ---");
        PrintProducts(SearchProducts(catalog, p => p.Stock > 0));

        Console.WriteLine("\n--- Clothing Under $100 ---");
        PrintProducts(SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100));
        #endregion

        #region Task 03.1: Print Reports
        Console.WriteLine("\n--- Short Report ---");
        PrintReport(catalog, p => Console.WriteLine(p.Name + " - $" + p.Price));

        Console.WriteLine("\n--- Detailed Report ---");
        PrintReport(catalog, p => Console.WriteLine(
            "[" + p.Category + "] " + p.Name + " | Price: $" + p.Price + " | Stock: " + p.Stock));
        #endregion

        #region Task 03.2: Transform Products
        Console.WriteLine("\n--- Summary List ---");
        List<string> summary = TransformProducts(catalog, p => p.Name + " ($" + p.Price + ")");
        foreach (string s in summary)
            Console.WriteLine(s);

        Console.WriteLine("\n--- Price Labels ---");
        List<string> labels = TransformProducts(catalog, p => p.Price > 100 ? "Expensive!" : "Affordable");
        for (int i = 0; i < catalog.Count; i++)
            Console.WriteLine(catalog[i].Name + ": " + labels[i]);
        #endregion

        #region Task 03.3: Filter Products
        Console.WriteLine("\n--- Low-Stock Alert ---");
        List<Product> lowStock = FilterProducts(catalog, p => p.Stock < 20);
        foreach (Product p in lowStock)
            Console.WriteLine("[LOW STOCK] " + p.Name + ": only " + p.Stock + " left!");
        #endregion
    }
}
