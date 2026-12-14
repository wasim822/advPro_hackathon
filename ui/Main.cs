using System;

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
        invMgr.recommendProductTransfers(warehouse, new Warehouse(2, "Warehouse W2", new List<Product>()));
    }
}
