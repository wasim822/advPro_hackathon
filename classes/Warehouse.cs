namespace classes
{
    public class Warehouse
    {
        // Public so other classes (like InventoryManager) can read them, but only Warehouse can change them
        public int WarehouseId { get; private set; }
        public string Name { get; private set; }
        public List<Product> Inventory { get; private set; }

        public Warehouse(int warehouse_id, string name, List<Product> inventory)
        {
            WarehouseId = warehouse_id;
            Name = name;
            Inventory = inventory;
        }

        // A function to add new product in the existing list of products
        public void addProduct()
        {
            Console.Write("New product name: ");
            string productName = (Console.ReadLine() ?? "").Trim();

            if (productName == "")
            {
                Console.WriteLine("Product name cannot be empty.");
                return;
            }

            // Check if the input product name exists in the database
            if (findProductByName(productName) != null)
            {
                Console.WriteLine("A product named \"" + productName + "\" already exists.");
                return;
            }

            int startingQuantity = readNumber("Starting quantity: ");
            if (startingQuantity < 0)
            {
                Console.WriteLine("Quantity cannot be negative.");
                return;
            }

            // Product picks its own id, so show it to the user
            Product newProduct = new Product(productName, startingQuantity);
            Inventory.Add(newProduct);
            Console.WriteLine("Added product " + newProduct.ProductId + " - " + newProduct.Name + " (" + newProduct.Quantity + " items).");
        }

        // A function to remove a product in the existing list of products
        public void removeProduct()
        {
            int inputID = readNumber("Remove product id: ");

            // Check if input ID matches with any current product ID in the database
            Product? product = findProductById(inputID);
            if (product == null)
            {
                Console.WriteLine("No product with id " + inputID + ".");
                return;
            }

            Inventory.Remove(product);
            Console.WriteLine("Removed product " + inputID + " - " + product.Name + ".");
        }

        // A function to add items of a product to a warehouse's inventory
        public void addQuantity()
        {
            int inputID = readNumber("Product id: ");

            Product? product = findProductById(inputID);
            if (product == null)
            {
                Console.WriteLine("No product with id " + inputID + ".");
                return;
            }

            int amount = readNumber("How many to add: ");
            if (amount <= 0)
            {
                Console.WriteLine("Amount must be more than 0.");
                return;
            }

            product.Quantity = product.Quantity + amount;
            Console.WriteLine(product.Name + " now has " + product.Quantity + " items.");
        }

        // A function to remove items of a product from a warehouse's inventory
        public void removeQuantity()
        {
            int inputID = readNumber("Product id: ");

            Product? product = findProductById(inputID);
            if (product == null)
            {
                Console.WriteLine("No product with id " + inputID + ".");
                return;
            }

            int amount = readNumber("How many to remove: ");
            if (amount <= 0)
            {
                Console.WriteLine("Amount must be more than 0.");
                return;
            }

            // Can't remove more than what's in stock
            if (amount > product.Quantity)
            {
                Console.WriteLine("Not enough stock. " + product.Name + " only has " + product.Quantity + " items.");
                return;
            }

            product.Quantity = product.Quantity - amount;
            Console.WriteLine(product.Name + " now has " + product.Quantity + " items.");
        }

        // ---------- Helper functions ----------

        // Keeps asking until the user types a whole number
        private int readNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int number))
                {
                    return number;
                }

                Console.WriteLine("Please enter a whole number.");
            }
        }

        // Returns the product with this id, or null if it doesn't exist
        private Product? findProductById(int id)
        {
            foreach (Product product in Inventory)
            {
                if (product.ProductId == id)
                {
                    return product;
                }
            }
            return null;
        }

        // Returns the product with this name (ignores upper/lower case), or null if it doesn't exist
        private Product? findProductByName(string productName)
        {
            foreach (Product product in Inventory)
            {
                if (product.Name.ToLower() == productName.ToLower())
                {
                    return product;
                }
            }
            return null;
        }
    }
}
