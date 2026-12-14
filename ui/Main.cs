using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Warehouse Management System");

        var laptop = new Product("Laptop", 5);
        var mouse = new Product("Mouse", 20);
        var warehouse = new Warehouse(
            1,
            "Warehouse W1",
            new List<Product> { laptop, mouse });

        InventoryManager invMgr = new InventoryManager();
        invMgr.addWarehouse(warehouse);
        invMgr.trackProductQuantities(warehouse);
        invMgr.CheckForShortages(warehouse);
        invMgr.CheckForSurpluses(warehouse);
        DisplayWarehouseInfo(warehouse);
    }

    public static void DisplayWarehouseInfo(Warehouse warehouse)
    {
        Console.WriteLine($"Warehouse ID: {warehouse.WarehouseId}");
        Console.WriteLine($"Name: {warehouse.Name}");
        Console.WriteLine("Inventory:");

        foreach (var product in warehouse.Inventory)
        {
            Console.WriteLine($"- {product.Name}: {product.Quantity}");
        }
    }

    public static void Options()
    {
        Console.WriteLine("Options:");
        Console.WriteLine("1. View Warehouse Inventory");
        Console.WriteLine("2. Check for Shortages");
        Console.WriteLine("3. Check for Surpluses");
        Console.WriteLine("4. Transfer Stock");
        Console.WriteLine("5. Add Product to Warehouse");
        Console.WriteLine("6. Remove Product from Warehouse");
        Console.WriteLine("7. Exit");
    }

    public static void HandleUserInput(Warehouse warehouse)
    {
        while (true)
        {
            Options();
            Console.Write("Enter your choice: ");
            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    // View Warehouse Inventory
                    DisplayWarehouseInfo(warehouse);
                    break;
                case "2":
                    // Check for Shortages
                    CheckForShortages(warehouse);
                    break;
                case "3":
                    // Check for Surpluses
                    CheckForSurpluses(warehouse);
                    break;
                case "4":
                    // Transfer Stock

                    break;
                case "5":
                    // Add Product to Warehouse
                    break;
                case "6":
                    // Remove Product from Warehouse
                    break;
                case "7":
                    Console.WriteLine("Exiting the system.");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    public static void CheckForShortages(Warehouse warehouse)
    {
        Console.WriteLine("Checking for shortages...");
        foreach (var product in warehouse.Inventory)
        {
            if (product.Quantity < 5) // Assuming 5 is the threshold for shortage
            {
                Console.WriteLine($"Shortage detected: {product.Name} has only {product.Quantity} units.");
            }
        }
    }

    public static void CheckForSurpluses(Warehouse warehouse)
    {
        Console.WriteLine("Checking for surpluses...");
        foreach (var product in warehouse.Inventory)
        {
            if (product.Quantity > 50) // Assuming 50 is the threshold for surplus
            {
                Console.WriteLine($"Surplus detected: {product.Name} has {product.Quantity} units.");
            }
        }
    }
}
