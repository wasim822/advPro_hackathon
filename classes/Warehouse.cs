using System;
using System.Collections.Generic;

namespace classes
{
    public class Warehouse
    {
        public int WarehouseId { get; }
        public int Id => WarehouseId;
        public string Name { get; }
        public List<Product> Inventory { get; }

        public int Surplus => Inventory.FindAll(p => p.Quantity > 50).Count;
        public int Shortage => Inventory.FindAll(p => p.Quantity < 5).Count;

        public Warehouse(int warehouseId, string name, List<Product> inventory)
        {
            WarehouseId = warehouseId;
            Name = name;
            Inventory = inventory;
        }

        public Product? FindProduct(int id)
        {
            return Inventory.Find(p => p.ProductId == id);
        }

        public int GetAvailableQuantity(int id)
        {
            return FindProduct(id)?.Quantity ?? 0;
        }

        public void AddItem(int id, int quantity)
        {
            if (id <= 0 || quantity <= 0)
                throw new Exception("Invalid ID or quantity");

            Product? product = FindProduct(id);

            if (product == null)
                throw new Exception("Product not found");

            if (quantity > int.MaxValue - product.Quantity)
                throw new Exception("Quantity too large");

            product.Quantity += quantity;
        }

        public void AddItem(Product product)
        {
            if (product.ProductId <= 0 || product.Quantity <= 0)
                throw new Exception("Invalid product or quantity");

            if (FindProduct(product.ProductId) != null)
                AddItem(product.ProductId, product.Quantity);
            else
                Inventory.Add(product);
        }

        public void RemoveItem(int id, int quantity)
        {
            Product? product = FindProduct(id);

            if (product == null)
                throw new Exception("Product not found");

            if (quantity <= 0 || quantity > product.Quantity)
                throw new Exception("Insufficient or invalid quantity");

            product.Quantity -= quantity;
        }
    }
}