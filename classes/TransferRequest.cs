using System;
using System.Collections.Generic;
using classes;

public interface IProduct
{
    int ProductId { get; }
    string Name { get; }
    int Quantity { get; set; }
    int Id { get; set; }
    int Amount { get; set; }
}

public class TransferProduct : IProduct
{
    public int Id { get; set; }
    public int Amount { get; set; }
    public int ProductId => Id;
    public string Name { get; set; } = "";

    public int Quantity
    {
        get => Amount;
        set => Amount = value;
    }

    public TransferProduct(int id, int quantity)
    {
        Id = id;
        Amount = quantity;
    }
}

public class TransferRequest
{
    private Warehouse w_coming;
    private Warehouse w_going;
    private List<TransferProduct> products = new();

    public int Quantity { get; private set; }
    public bool IsApproved { get; private set; }
    public string Status { get; private set; } = "Pending";

    public TransferRequest(Warehouse w_coming, Warehouse w_going,
        IEnumerable<IProduct> products)
    {
        if (w_coming == null || w_going == null)
            throw new Exception("Warehouse cannot be null");

        if (w_coming.WarehouseId == w_going.WarehouseId)
            throw new Exception("Cannot transfer to same warehouse");

        if (products == null)
            throw new Exception("No products selected");

        this.w_coming = w_coming;
        this.w_going = w_going;

        foreach (IProduct p in products)
        {
            if (p == null || p.ProductId <= 0 || p.Quantity <= 0)
                throw new Exception("Invalid product or quantity");

            if (p.Quantity > int.MaxValue - Quantity)
                throw new Exception("Quantity too large");

            Quantity += p.Quantity;

            TransferProduct? existing =
                this.products.Find(x => x.Id == p.ProductId);

            if (existing != null)
                existing.Quantity += p.Quantity;
            else
                this.products.Add(
                    new TransferProduct(p.ProductId, p.Quantity));
        }

        if (this.products.Count == 0)
            throw new Exception("No products selected");
    }

    public bool AcceptTransfer(TransferHistory history)
    {
        if (history == null)
            throw new Exception("Transfer history is required");

        if (Status != "Pending")
            throw new Exception("Transfer already processed");

        foreach (TransferProduct p in products)
        {
            if (p.Quantity > w_coming.GetAvailableQuantity(p.Id) ||
                p.Quantity > int.MaxValue -
                w_going.GetAvailableQuantity(p.Id))
            {
                Status = "Rejected";
                SaveHistory(history);
                return false;
            }
        }

        foreach (TransferProduct p in products)
        {
            Product source = w_coming.FindProduct(p.Id)!;
            Product receiving = new Product
            {
                Id = source.Id,
                Name = source.Name,
                Quantity = p.Quantity
            };

            w_going.AddItem(receiving);
            w_coming.RemoveItem(p.Id, p.Quantity);
        }

        IsApproved = true;
        Status = "Accepted";
        SaveHistory(history);
        return true;
    }

    private void SaveHistory(TransferHistory history)
    {
        foreach (TransferProduct p in products)
        {
            history.Records.Add(new TransferRecord
            {
                From = w_coming.WarehouseId,
                To = w_going.WarehouseId,
                ProductId = p.Id,
                Quantity = p.Quantity,
                Status = Status
            });
        }
    }
}

public class TransferRecord
{
    public int From { get; set; }
    public int To { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public string Status { get; set; } = "Pending";
}

public class TransferHistory
{
    public List<TransferRecord> Records { get; } = new();
}