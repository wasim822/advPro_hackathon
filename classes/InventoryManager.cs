public class InventoryManager
{
    // terminal ui
    private List<Warehouse> warehouses;
    public InventoryManager()
    {

    }

    public void trackProductQuantities(Warehouse warehouse)
    {
        Inventory inventory = warehouse.inventory;
        for (int i = 0; i < inventory.products; i++)
        {
            Console.WriteLine(inventory.products(i).Count);
        }
    }
}