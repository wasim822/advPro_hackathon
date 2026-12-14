namespace classes
{
    public class Warehouse
    {
        public int WarehouseId { get; }
        public string Name { get; }
        public List<Product> Inventory { get; }
        public int Surplus { get; set; }
        public int Shortage { get; set; }

        public Warehouse(int warehouseId, string name, List<Product> inventory, int surplus, int shortage)
        {
            WarehouseId = warehouseId;
            Name = name;
            Inventory = inventory;
            Surplus = surplus;
            Shortage = shortage;
        }
    }
}

