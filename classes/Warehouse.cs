namespace classes
{
    public class Warehouse
    {
        private int warehouse_id;
        private string name;
        private List<Product> inventory;

        // How many items of each product this warehouse has.
        // Key = product id, Value = quantity
        private Dictionary<int, int> quantities;

        public Warehouse(int warehouse_id, string name, List<Product> inventory)
        {
            this.warehouse_id = warehouse_id;
            this.name = name;
            this.inventory = inventory;

            // Every product starts with 0 items
            quantities = new Dictionary<int, int>();
            foreach (Product product in inventory)
            {
                quantities[product.ProductId] = 0;
            }
        }

        // A function to add new product in the existing list of products
        public void addProduct()
        {
            int inputID = readNumber("New product id: ");

            // Check if the input ID exists in the database
            if (findProductById(inputID) != null)
            {
                Console.WriteLine("A product with id " + inputID + " already exists.");
                return;
            }

            // If the input ID is valid, ask for product name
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

            inventory.Add(new Product(inputID, productName));
            quantities[inputID] = 0;
            Console.WriteLine("Added product " + inputID + " - " + productName + ".");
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

            inventory.Remove(product);
            quantities.Remove(inputID);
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

            quantities[inputID] = quantities[inputID] + amount;
            Console.WriteLine(product.Name + " now has " + quantities[inputID] + " items.");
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
            if (amount > quantities[inputID])
            {
                Console.WriteLine("Not enough stock. " + product.Name + " only has " + quantities[inputID] + " items.");
                return;
            }

            quantities[inputID] = quantities[inputID] - amount;
            Console.WriteLine(product.Name + " now has " + quantities[inputID] + " items.");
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
            foreach (Product product in inventory)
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
            foreach (Product product in inventory)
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

