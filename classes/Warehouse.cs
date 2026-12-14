using System.Net.Http.Headers;

public class Warehouse
{
    private int warehouse_id;
    private string name;
    private List<Product> inventory;
    public Warehouse(int warehouse_id, string name, List<Product> inventory)
    {
        this.warehouse_id = warehouse_id;
        this.name = name;
        this.inventory = inventory;
    }
}