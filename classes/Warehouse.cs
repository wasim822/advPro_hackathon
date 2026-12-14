namespace classes
{
    public class Warehouse
    {
        public int WarehouseId { get; }
        public string Name { get; }
        public List<Product> Inventory { get; }

        public Warehouse(int warehouseId, string name, List<Product> inventory)
        {
            WarehouseId = warehouseId;
            Name = name;
            Inventory = inventory;
        }
    }
}

