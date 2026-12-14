using System;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Warehouse Management System");

        var laptop = new Product(1, "Laptop", 5);
        var mouse = new Product(2, "Mouse", 20);
        var warehouse = new Warehouse(
            1,
            "Warehouse W1",
            new List<Product> { laptop, mouse },
            0,
            0);

        DisplayWarehouseInfo(warehouse);
    }

    public static void DisplayWarehouseInfo(Warehouse warehouse)
    {
        Console.WriteLine($"Warehouse ID: {warehouse.WarehouseId}");
        Console.WriteLine($"Name: {warehouse.Name}");
        Console.WriteLine($"Surplus: {warehouse.Surplus}");
        Console.WriteLine($"Shortage: {warehouse.Shortage}");
        Console.WriteLine("Inventory:");

        foreach (var product in warehouse.Inventory)
        {
            Console.WriteLine($"- {product.Name}: {product.Quantity}");
        }
    }
}
 