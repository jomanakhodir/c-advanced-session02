
using System;
using System.Collections.Generic;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
    public int Stock { get; set; }
}

class Program
{
    // Task 01: Func returns true or false to filter products
    static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
    {
        List<Product> result = new List<Product>();

        foreach (Product p in products)
        {
            if (filter(p))
            {
                result.Add(p);
            }
        }

        return result;
    }

    // Task 03.1: Action is used to print each product
    static void PrintReport(List<Product> products, Action<Product> action)
    {
        foreach (Product p in products)
        {
            action(p);
        }
    }

    // Task 03.2: Func transforms each product into another type
    static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
    {
        List<string> result = new List<string>();

        foreach (Product p in products)
        {
            result.Add(transform(p));
        }

        return result;
    }

    // Task 03.3: Predicate checks a condition and returns true or false
    static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
    {
        List<Product> result = new List<Product>();

        foreach (Product p in products)
        {
            if (condition(p))
            {
                result.Add(p);
            }
        }

        return result;
    }

    static void Main()
    {
        // Product Catalog
        List<Product> catalog = new List<Product>()
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
            new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
            new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
            new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
            new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
            new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
            new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
            new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
            new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
            new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
        };

        // Task 01: Smart Product Search

        Console.WriteLine("--- Electronics ---");
        var electronics = SearchProducts(catalog, p => p.Category == "Electronics");
        foreach (var p in electronics)
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

        Console.WriteLine("\n--- Under $50 ---");
        var cheap = SearchProducts(catalog, p => p.Price < 50);
        foreach (var p in cheap)
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

        Console.WriteLine("\n--- In Stock ---");
        var inStock = SearchProducts(catalog, p => p.Stock > 0);
        foreach (var p in inStock)
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

        Console.WriteLine("\n--- Clothing Under $100 ---");
        var clothing = SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
        foreach (var p in clothing)
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");


        // Task 03.1: Print Reports

        Console.WriteLine("\n--- Short Report ---");
        PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

        Console.WriteLine("\n--- Detailed Report ---");
        PrintReport(catalog, p =>
            Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));


        // Task 03.2: Transform Products

        Console.WriteLine("\n--- Summary List ---");
        var summary = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");

        foreach (var item in summary)
            Console.WriteLine(item);

        Console.WriteLine("\n--- Price Labels ---");
        var labels = TransformProducts(catalog,
            p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");

        foreach (var item in labels)
            Console.WriteLine(item);


        // Task 03.3: Filter Products

        Console.WriteLine("\n--- Low-Stock Alert ---");
        var lowStock = FilterProducts(catalog, p => p.Stock < 20);

        foreach (var p in lowStock)
        {
            Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
        }
    }
}
