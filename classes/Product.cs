public class Product
{
    public int ProductId { get; }
    public string Name { get; }
    public int Quantity { get; set; }

    public Product(int productId, string name, int quantity = 0)
    {
        ProductId = productId;
        Name = name;
        Quantity = quantity;
    }
}