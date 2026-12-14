using System.Net.Http.Headers;

public class Warehouse
{
    private int warehouse_id;
    private string name;
    public List<Product> inventory { get; private set; }
    private int surplus;
    private int shortage;

    public Warehouse(int warehouse_id, string name, List<Product> inventory, int surplus, int shortage)
    {
        this.warehouse_id = warehouse_id;
        this.name = name;
        this.inventory = inventory;
        this.surplus = surplus;
        this.shortage = shortage;
    }
}