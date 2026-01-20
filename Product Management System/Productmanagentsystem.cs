using System;
using System.Collections.Generic;
using System.Text;



namespace ProductManagementSystem   
    {
        // 1️⃣ Enum – Product Category
        public enum ProductCategory
        {
            Grocery,
            Electronics,
            Clothing,
            Others
        }

        // 2️⃣ Class: Product
        public class Product
        {
            // Private Fields
            private int productId;
            private string productName;
            private double price;
            private int quantity;
            private ProductCategory category;

            // Public Properties (Required to access data safely)
            public string ProductName { get { return productName; } }
            public double Price { get { return price; } }
            public int Quantity { get { return quantity; } }
            public ProductCategory Category { get { return category; } }

            // Constructor to initialize values
            public Product(int id, string name, double price, int qty, ProductCategory cat)
            {
                this.productId = id;
                this.productName = name;
                this.price = price;
                this.quantity = qty;
                this.category = cat;
            }

            // Method: GetDetails
            public void GetDetails()
            {
                Console.WriteLine($"ID: {productId} | Name: {productName} | Price: {price:C} | Stock: {quantity} | Category: {category}");
            }

            // Method: UpdateQuantity
            public void UpdateQuantity(int qtyPurchased)
            {
                quantity = quantity - qtyPurchased;
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                // 3️⃣ Store Products Using Array (Fixed size of 10 for demo)
                Product[] inventory = new Product[10];
                int productCount = 0;
                bool running = true;

                // 6️⃣ Loops Usage (Continuous Menu)
                while (running)
                {
                    // 5️⃣ Menu System
                    Console.WriteLine("\n==============================");
                    Console.WriteLine("    STORE MANAGEMENT SYSTEM   ");
                    Console.WriteLine("==============================");
                    Console.WriteLine("1. Add Product");
                    Console.WriteLine("2. View All Products");
                    Console.WriteLine("3. Purchase Product");
                    Console.WriteLine("4. Check Product Category");
                    Console.WriteLine("5. Exit");
                    Console.Write("Select an option: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            if (productCount < inventory.Length)
                            {
                                Console.WriteLine("\n--- Add New Product ---");

                                Console.Write("Enter ID: ");
                                int id = int.Parse(Console.ReadLine());

                                Console.Write("Enter Name: ");
                                string name = Console.ReadLine();

                                Console.Write("Enter Price: ");
                                double price = double.Parse(Console.ReadLine());

                                Console.Write("Enter Quantity: ");
                                int qty = int.Parse(Console.ReadLine());

                                Console.WriteLine("Select Category (0: Grocery, 1: Electronics, 2: Clothing, 3: Others): ");
                                int catType = int.Parse(Console.ReadLine());
                                ProductCategory category = (ProductCategory)catType;

                                // Initialize Object and Store in Array
                                inventory[productCount] = new Product(id, name, price, qty, category);
                                productCount++;

                                Console.WriteLine("Product Added Successfully!");
                            }
                            else
                            {
                                Console.WriteLine("Inventory Full!");
                            }
                            break;

                        case "2":
                            Console.WriteLine("\n--- Product List ---");
                            // 6️⃣ Loop to display all products
                            if (productCount == 0)
                            {
                                Console.WriteLine("No products available.");
                            }
                            else
                            {
                                for (int i = 0; i < productCount; i++)
                                {
                                    inventory[i].GetDetails();
                                }
                            }
                            break;

                        case "3":
                            Console.WriteLine("\n--- Purchase Product ---");
                            Console.Write("Enter Product Name to Buy: ");
                            string searchName = Console.ReadLine();

                            // 7️⃣ String Handling (Trim + ToUpper)
                            string cleanSearch = searchName.Trim().ToUpper();
                            bool found = false;

                            // 6️⃣ Loop to search product
                            for (int i = 0; i < productCount; i++)
                            {
                                // String Comparison
                                if (inventory[i].ProductName.Trim().ToUpper() == cleanSearch)
                                {
                                    found = true;
                                    Console.Write($"Available Stock: {inventory[i].Quantity}. Enter Quantity to buy: ");
                                    int buyQty = int.Parse(Console.ReadLine());

                                    // 4️⃣ Billing Logic (Logical Operators)
                                    if (buyQty > 0 && buyQty <= inventory[i].Quantity)
                                    {
                                        // Arithmetic Operators
                                        double total = inventory[i].Price * buyQty;
                                        double discount = 0;
                                        double finalAmount = 0;

                                        // ✨ Discount Rules (If / Else)
                                        if (total >= 5000)
                                        {
                                            discount = total * 0.20; // 20%
                                            Console.WriteLine("Discount Applied: 20%");
                                        }
                                        else if (total >= 2000)
                                        {
                                            discount = total * 0.10; // 10%
                                            Console.WriteLine("Discount Applied: 10%");
                                        }
                                        else if (total >= 1000)
                                        {
                                            discount = total * 0.05; // 5%
                                            Console.WriteLine("Discount Applied: 5%");
                                        }
                                        else
                                        {
                                            Console.WriteLine("No Discount Applied.");
                                        }

                                        finalAmount = total - discount;

                                        // Update Stock
                                        inventory[i].UpdateQuantity(buyQty);

                                        // Output Bill
                                        Console.WriteLine("------------------------------");
                                        Console.WriteLine($"Original Total: {total:C}");
                                        Console.WriteLine($"Discount Amount: -{discount:C}");
                                        Console.WriteLine($"Final Bill: {finalAmount:C}");
                                        Console.WriteLine("------------------------------");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Error: Invalid Quantity or Out of Stock.");
                                    }
                                    break; // Stop loop once product is found
                                }
                            }

                            if (!found)
                            {
                                Console.WriteLine("Product not found!");
                            }
                            break;

                        case "4":
                            Console.WriteLine("\n--- Check Category ---");
                            Console.Write("Enter Product Name: ");
                            string catSearch = Console.ReadLine().Trim().ToUpper();
                            bool catFound = false;

                            for (int i = 0; i < productCount; i++)
                            {
                                if (inventory[i].ProductName.Trim().ToUpper() == catSearch)
                                {
                                    Console.WriteLine($"The category of {inventory[i].ProductName} is: {inventory[i].Category}");
                                    catFound = true;
                                    break;
                                }
                            }
                            if (!catFound) Console.WriteLine("Product not found.");
                            break;

                        case "5":
                            running = false;
                            Console.WriteLine("Exiting... Thank you!");
                            break;

                        default:
                            Console.WriteLine("Invalid Option. Please try again.");
                            break;
                    }
                }
            }
        }
    }


