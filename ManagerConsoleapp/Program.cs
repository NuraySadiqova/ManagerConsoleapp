using System;

namespace ManagerConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; 

            Manager<Product> productManager = new Manager<Product>();

            productManager.Add(new Product { Id = 1, Name = "Laptop", Price = 2500 });
            productManager.Add(new Product { Id = 2, Name = "Telefon", Price = 1500 });
            productManager.Add(new Product { Id = 1, Name = "Mouse", Price = 50 }); 

            Console.WriteLine("\n--- Bütün məhsullar ---");
            productManager.GetAll();

            productManager.Update(new Product { Id = 2, Name = "Smartfon", Price = 1600 });

            productManager.GetById(2);

        
            productManager.Remove(1);

            Console.WriteLine("\n--- Yenilənmiş siyahı ---");
            productManager.GetAll();

            Console.WriteLine("\nProqram bitdi. Çıxmaq üçün Enter bas...");
            Console.ReadLine();
        }
    }
}
