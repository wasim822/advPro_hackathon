public class Product
{
    private int product_id;
    private string name;
    public Product(int product_id, string name)
    {
        this.product_id = product_id;
        this.name = name;
    }

    // Read-only access so other classes (like Warehouse) can see the id and name
    public int ProductId
    {
        get { return product_id; }
    }

    public string Name
    {
        get { return name; }
    }
}