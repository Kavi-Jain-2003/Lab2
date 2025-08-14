using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }

        private double price;
        public double Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Error: Price cannot be negative. Setting to 0.");
                    price = 0;
                }
                else
                {
                    price = value;
                }
            }
        }

        private int quantity;
        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Error: Quantity cannot be negative. Setting to 0.");
                    quantity = 0;
                }
                else
                {
                    quantity = value;
                }
            }
        }

        // Method to display product data
        public void Display()
        {
            Console.WriteLine($"ID: {ProductID}, Name: {ProductName}, Price: {Price}, Quantity: {Quantity}");
        }
    }

    internal class ProductExample
    {
        internal static void Run()
        {
            // Valid product
            Product p1 = new Product
            {
                ProductID = 1,
                ProductName = "Laptop",
                Price = 50000,
                Quantity = 5
            };

            // Invalid product
            Product p2 = new Product
            {
                ProductID = 2,
                ProductName = "Mouse",
                Price = -150,   // will trigger validation
                Quantity = -10  // will trigger validation
            };

            p1.Display();
            p2.Display();
        }
    }
}
