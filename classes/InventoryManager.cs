using System;
using System.Collections.Generic;
using classes;

public class InventoryManager
{
    private List<Warehouse> warehouses = new();

    public TransferHistory TransferHistory { get; } = new();

    public void trackProductQuantities(Warehouse warehouse)
    {
        Console.WriteLine($"> Checking product quantities for {warehouse.Name}:");

        foreach (Product product in warehouse.Inventory)
        {
            Console.WriteLine($"- {product.Name}: {product.Quantity}");
        }
    }

    public void CheckForShortages(Warehouse warehouse)
    {
        Console.WriteLine("> Checking for shortages...");

        foreach (Product product in warehouse.Inventory)
        {
            if (product.Quantity < 5)
                Console.WriteLine($"Shortage: {product.Name} has {product.Quantity} units.");
            else
                Console.WriteLine($"{product.Name} is sufficiently stocked.");
        }
    }

    public void CheckForSurpluses(Warehouse warehouse)
    {
        Console.WriteLine("> Checking for surpluses...");

        foreach (Product product in warehouse.Inventory)
        {
            if (product.Quantity > 50)
                Console.WriteLine($"Surplus: {product.Name} has {product.Quantity} units.");
            else
                Console.WriteLine($"{product.Name} is within normal stock levels.");
        }
    }

    public void addWarehouse(Warehouse warehouse)
    {
        warehouses.Add(warehouse);
        Console.WriteLine($"Warehouse {warehouse.Name} added.");
    }

    public void recommendProductTransfers(Warehouse sourceWarehouse,
        Warehouse targetWarehouse)
    {
        Console.WriteLine($"> Transfers from {sourceWarehouse.Name} to {targetWarehouse.Name}:");

        foreach (Product product in sourceWarehouse.Inventory)
        {
            if (product.Quantity > 50)
            {
                int quantity = product.Quantity - 50;

                Console.WriteLine($"Recommend transferring {quantity} units of {product.Name}.");
            }
        }
    }

    public bool AcceptTransfer(TransferRequest request)
    {
        return request.AcceptTransfer(TransferHistory);
    }

    public void ViewTransferHistory()
    {
        Console.WriteLine("> Transfer History:");

        foreach (TransferRecord record in TransferHistory.Records)
        {
            Console.WriteLine(
                $"From: {record.From} | To: {record.To} | " +
                $"Product: {record.ProductId} | Quantity: {record.Quantity} | " +
                $"Status: {record.Status}");
        }
    }
}