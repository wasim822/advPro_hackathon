using classes;

public class TransferRequest
{
    private Warehouse w_coming;
    private Warehouse w_going;
    private List<Product> products;
    public TransferRequest(Warehouse w_coming, Warehouse w_going, List<Product> products)
    {
        this.w_coming = w_coming;
        this.w_going = w_going;
        this.products = products;
    }
}