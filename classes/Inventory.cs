public class Inventory
{
    private List<Product> products;
    private int product_limit;
    public Inventory(List<Product> products, int product_limit)
    {
        this.products = products;
        this.product_limit = product_limit;
    }
}