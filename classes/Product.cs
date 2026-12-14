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

    private Product(int productId, string name, int quantity)
    {
        ProductId = productId;
        Name = name;
        Quantity = quantity;
    }

    internal Product CopyWithQuantity(int quantity) => new Product(ProductId, Name, quantity);
}