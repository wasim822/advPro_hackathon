using System.Net.Http.Headers;

public class Warehouse
{
    private int warehouse_id;
    private string name;
    private List<Product> inventory;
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

    // A function to add new product in the existing list of products
    public void addProduct()
    {
        Console.Write("New product id:");
        int productID;

    }

    // A function to remove a product in the existing list of products
    public void removeProduct()
    {
        Console.Write("Remove product id:");
    }

    // A function to add items of a product to a warehouse's inventory
    public void addQuantity()
    {

    }

    // A function to remove items of a product to a warehouse's inventory
    public void removeQuantity()
}