using System;
using System.Collections.Generic;
using classes;

public class InventoryManager
{
    // terminal ui
    private List<Warehouse> warehouses;
    public InventoryManager()
    {
        warehouses = new List<Warehouse>();
    }

    public void trackProductQuantities(Warehouse warehouse)
    {
        Console.WriteLine($"> Checking product quantities for {warehouse.Name}:");
        List<Product> inventory = warehouse.Inventory;
        for (int i = 0; i < inventory.Count; i++)
        {
            Console.WriteLine($"- {inventory[i].Name}: {inventory[i].Quantity}");
        }
    }
    public void CheckForShortages(Warehouse warehouse)
    {
        Console.WriteLine("> Checking for shortages...");
        foreach (var product in warehouse.Inventory)
        {
            if (product.Quantity < 5) // Assuming 5 is the threshold for shortage
            {
                Console.WriteLine($"[!] Shortage detected: {product.Name} has only {product.Quantity} units.");
            }
            else
            {
                Console.WriteLine($"[!] {product.Name} is sufficiently stocked with {product.Quantity} units.");
            }
        }
    }
    public void CheckForSurpluses(Warehouse warehouse)
    {
        Console.WriteLine("> Checking for surpluses...");
        foreach (var product in warehouse.Inventory)
        {
            if (product.Quantity > 50) // Assuming 50 is the threshold for surplus
            {
                Console.WriteLine($"[!] Surplus detected: {product.Name} has {product.Quantity} units.");
            }
            else
            {
                Console.WriteLine($"[!] {product.Name} is within normal stock levels with {product.Quantity} units.");
            }
        }
    }

    public void addWarehouse(Warehouse warehouse)
    {
        warehouses.Add(warehouse);
        Console.WriteLine($"[!] Warehouse {warehouse.Name} added to the inventory management system.");
    }

    public void recommendProductTransfers(Warehouse sourceWarehouse, Warehouse targetWarehouse)
    {
        Console.WriteLine($"> Recommending product transfers from {sourceWarehouse.Name} to {targetWarehouse.Name}:");
        foreach (var product in sourceWarehouse.Inventory)
        {
            if (product.Quantity > 50) // Assuming 50 is the threshold for surplus
            {
                int transferQuantity = product.Quantity - 50; // Transfer excess quantity
                Console.WriteLine($"[!] Recommend transferring {transferQuantity} units of {product.Name} from {sourceWarehouse.Name} to {targetWarehouse.Name}.");
            }
        }
    }
}
