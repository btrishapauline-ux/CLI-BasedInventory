using System;
using System.Collections.Generic;
using System.Linq;

namespace InventorySystem
{
    // ================= MODELS =================

    class Category
    {
        public int Id { get; }
        public string Name { get; set; }

        public Category(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }

    class Supplier
    {
        public int Id { get; }
        public string Name { get; set; }

        public Supplier(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }

    class Product
    {
        private int stock;

        public int Id { get; }
        public string Name { get; set; }
        public Category Category { get; set; }
        public Supplier Supplier { get; set; }

        public int Stock
        {
            get { return stock; }
            set
            {
                if (value < 0)
                    throw new Exception("Stock cannot be negative!");
                stock = value;
            }
        }

        public double Price { get; set; }

        public Product(int id, string name, Category category, Supplier supplier, int stock, double price)
        {
            Id = id;
            Name = name;
            Category = category;
            Supplier = supplier;
            Stock = stock;
            Price = price;
        }
    }

    class User
    {
        public string Username { get; }

        public User(string username)
        {
            Username = username;
        }
    }

    class TransactionRecord
    {
        public string ProductName { get; }
        public string Type { get; }
        public int Quantity { get; }
        public DateTime Date { get; }

        public TransactionRecord(string productName, string type, int quantity)
        {
            ProductName = productName;
            Type = type;
            Quantity = quantity;
            Date = DateTime.Now;
        }
    }

    // ================= MAIN PROGRAM =================

    class Program
    {
        static List<Category> categories = new List<Category>();
        static List<Supplier> suppliers = new List<Supplier>();
        static List<Product> products = new List<Product>();
        static List<TransactionRecord> transactions = new List<TransactionRecord>();

        const int LOW_STOCK_LIMIT = 5;

        static void Main(string[] args)
        {
            while (true)
            {
                try
                {
                    ShowMenu();
                    int choice = ReadInt("Choose: ");

                    switch (choice)
                    {
                        case 1: AddCategory(); break;
                        case 2: AddSupplier(); break;
                        case 3: AddProduct(); break;
                        case 4: ViewProducts(); break;
                        case 5: SearchProduct(); break;
                        case 6: UpdateProduct(); break;
                        case 7: DeleteProduct(); break;
                        case 8: RestockProduct(); break;
                        case 9: DeductStock(); break;
                        case 10: ViewTransactions(); break;
                        case 11: ShowLowStock(); break;
                        case 12: ShowTotalValue(); break;
                        case 0: return;
                        default: Console.WriteLine("Invalid choice."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // ================= MENU =================

        static void ShowMenu()
        {
            Console.WriteLine("\n==============================");
            Console.WriteLine(" INVENTORY MANAGEMENT SYSTEM");
            Console.WriteLine("==============================");
            Console.WriteLine("[1] Add Category");
            Console.WriteLine("[2] Add Supplier");
            Console.WriteLine("[3] Add Product");
            Console.WriteLine("[4] View Products");
            Console.WriteLine("[5] Search Product");
            Console.WriteLine("[6] Update Product");
            Console.WriteLine("[7] Delete Product");
            Console.WriteLine("[8] Restock Product");
            Console.WriteLine("[9] Deduct Stock");
            Console.WriteLine("[10] Transaction History");
            Console.WriteLine("[11] Low Stock Items");
            Console.WriteLine("[12] Total Inventory Value");
            Console.WriteLine("[0] Exit");
        }

        // ================= INPUT HELPERS =================

        static int ReadInt(string message)
        {
            int value;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Invalid number!");
            }
        }

        static double ReadDouble(string message)
        {
            double value;
            while (true)
            {
                Console.Write(message);
                if (double.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Invalid number!");
            }
        }

        // ================= FEATURES =================

        static void AddCategory()
        {
            Console.Write("Category Name: ");
            string name = Console.ReadLine();

            categories.Add(new Category(categories.Count + 1, name));
            Console.WriteLine("Category added!");
        }

        static void AddSupplier()
        {
            Console.Write("Supplier Name: ");
            string name = Console.ReadLine();

            suppliers.Add(new Supplier(suppliers.Count + 1, name));
            Console.WriteLine("Supplier added!");
        }

        static void AddProduct()
        {
            if (categories.Count == 0 || suppliers.Count == 0)
            {
                Console.WriteLine("Add category and supplier first!");
                return;
            }

            Console.Write("Product Name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Select Category:");
            foreach (var c in categories)
                Console.WriteLine($"{c.Id}. {c.Name}");
            int catId = ReadInt("Category ID: ");

            Console.WriteLine("Select Supplier:");
            foreach (var s in suppliers)
                Console.WriteLine($"{s.Id}. {s.Name}");
            int supId = ReadInt("Supplier ID: ");

            int stock = ReadInt("Stock: ");
            double price = ReadDouble("Price: ");

            var category = categories.FirstOrDefault(c => c.Id == catId);
            var supplier = suppliers.FirstOrDefault(s => s.Id == supId);

            if (category == null || supplier == null)
                throw new Exception("Invalid category or supplier!");

            products.Add(new Product(products.Count + 1, name, category, supplier, stock, price));
            Console.WriteLine("Product added!");
        }

        static void ViewProducts()
        {
            Console.WriteLine("\n=== PRODUCTS ===");

            if (products.Count == 0)
            {
                Console.WriteLine("No products available.");
                return;
            }

            foreach (var p in products)
            {
                Console.WriteLine($"{p.Id} | {p.Name} | {p.Category.Name} | {p.Supplier.Name} | Stock: {p.Stock} | Price: {p.Price}");
            }
        }

        static void SearchProduct()
        {
            Console.Write("Search name: ");
            string keyword = Console.ReadLine();

            var results = products
                .Where(p => p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("No product found.");
                return;
            }

            foreach (var p in results)
                Console.WriteLine($"{p.Id} | {p.Name} | Stock: {p.Stock}");
        }

        static void UpdateProduct()
        {
            int id = ReadInt("Product ID: ");

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                throw new Exception("Product not found!");

            Console.Write("New Name: ");
            product.Name = Console.ReadLine();

            product.Price = ReadDouble("New Price: ");

            Console.WriteLine("Product updated!");
        }

        static void DeleteProduct()
        {
            int id = ReadInt("Product ID: ");

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                throw new Exception("Product not found!");

            products.Remove(product);
            Console.WriteLine("Product deleted!");
        }

        static void RestockProduct()
        {
            int id = ReadInt("Product ID: ");
            int qty = ReadInt("Quantity: ");

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                throw new Exception("Product not found!");

            product.Stock += qty;
            transactions.Add(new TransactionRecord(product.Name, "Restock", qty));

            Console.WriteLine("Restocked successfully!");
        }

        static void DeductStock()
        {
            int id = ReadInt("Product ID: ");
            int qty = ReadInt("Quantity: ");

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                throw new Exception("Product not found!");

            if (product.Stock < qty)
                throw new Exception("Insufficient stock!");

            product.Stock -= qty;
            transactions.Add(new TransactionRecord(product.Name, "Deduct", qty));

            Console.WriteLine("Stock deducted!");
        }

        static void ViewTransactions()
        {
            Console.WriteLine("\n=== TRANSACTIONS ===");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet.");
                return;
            }

            foreach (var t in transactions)
            {
                Console.WriteLine($"[{t.Date}] {t.ProductName} - {t.Type} ({t.Quantity})");
            }
        }

        static void ShowLowStock()
        {
            Console.WriteLine("\n=== LOW STOCK ITEMS ===");

            var low = products.Where(p => p.Stock < LOW_STOCK_LIMIT).ToList();

            if (low.Count == 0)
            {
                Console.WriteLine("No low stock items.");
                return;
            }

            foreach (var p in low)
                Console.WriteLine($"{p.Name} - Stock: {p.Stock}");
        }

        static void ShowTotalValue()
        {
            double total = products.Sum(p => p.Stock * p.Price);
            Console.WriteLine($"\nTotal Inventory Value: {total:C}");
        }
    }
}