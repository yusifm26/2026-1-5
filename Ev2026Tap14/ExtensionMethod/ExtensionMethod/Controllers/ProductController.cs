using ExtensionMethod.Data;
using ExtensionMethod.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ExtensionMethod.Controllers
{
    internal class ProductController
    {
        private readonly AppDbContex _context;
        public ProductController()
        {
            _context = new AppDbContex();
        }
        public void ShowDatas()
        {
            
            Product[] products = _context.GetAllProducts();
            ShowItems(products);
        }

        public void SearchByName()
        {
            
            Product[] products = _context.GetAllProducts();

            Console.WriteLine("Add search text:");
            string searchText = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                ShowItems(products);
                return;
            }

            var searchedProducts = Array.FindAll(products, m => m.Name.Trim().Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase));
            ShowItems(searchedProducts);
        }

        public void ShowById()
        {
            Product[] products = _context.GetAllProducts();

            Console.WriteLine("Add product id:");

        Id: string idStr = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(idStr))
            {
                Console.WriteLine("Can' be empty");
                goto Id;
            }

            int id = int.Parse(idStr);

            Product product = Array.Find(products, m => m.Id == id);

            if (product is null)
            {
                Console.WriteLine("Data notfound");
                goto Id;
            }

            string data = $"{product.Id} - {product.Name} - {product.Description} - {product.Price}";
            Console.WriteLine(data);
        }

        public void SortByPrice()
        {
            Product[] products = _context.GetAllProducts();
            Console.WriteLine("Add sort text : (asc/desc)");

        Sort: string sortText = Console.ReadLine();


            if (string.IsNullOrWhiteSpace(sortText))
            {
                ShowItems(products);
                return;
            }

            switch (sortText)
            {
                case "asc":
                    Array.Sort(products, (a, b) => a.Price.CompareTo(b.Price));
                    ShowItems(products);
                    break;

                case "desc":
                    Array.Sort(products, (a, b) => b.Price.CompareTo(a.Price));
                    ShowItems(products);
                    break;

                default:
                    ShowItems(products);
                    break;
            }



        }

        public void ShowSumOfPrices()
        {
            Product[] products = _context.GetAllProducts();

            double sum = 0;
            for (int i = 0; i < products.Length; i++)
            {
                sum += products[i].Price;
            }

            Console.WriteLine(sum);
        }

        public void ShowCount()
        {
            Product[] products = _context.GetAllProducts();
            Console.WriteLine(products.Length);
        }   






        private void ShowItems(Product[] datas)
        {
            foreach (var item in datas)
            {
                string data = $"{item.Id} - {item.Name.ToUpper()} - {item.Description} - {item.Price}";
                Console.WriteLine(data);
            }
        } 

    }
}
