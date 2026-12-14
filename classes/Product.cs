using System;

public class Product
{
    public int ProductId { get; }
    public string Name { get; }
    public int Quantity { get; set; }

    public Product(string name, int quantity)
    {
        Random random = new Random();
        ProductId = random.Next(1, 999999);
        Name = name;
        Quantity = quantity;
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