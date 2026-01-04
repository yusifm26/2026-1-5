using ExtensionMethod.Models;

namespace ExtensionMethod.Data
{
    namespace ExtensionMethod.Data
    {
        internal class AppDbContex
        {
            public Product[] GetAllProducts()
            {
                Product pr1 = new()
                {
                    Id = 1,
                    Name = "Iphone",
                    Description = "description 1",
                    Price = 3000
                };

                Product pr2 = new()
                {
                    Id = 2,
                    Name = "Samsung",
                    Description = "description 2",
                    Price = 2500
                };

                Product pr3 = new()
                {
                    Id = 3,
                    Name = "Xiomi",
                    Description = "description 3",
                    Price = 2000
                };

                Product pr4 = new()
                {
                    Id = 4,
                    Name = "Honor",
                    Description = "description 4",
                    Price = 1600
                };

                Product pr5 = new()
                {
                    Id = 5,
                    Name = "Nokia",
                    Description = "description 5",
                    Price = 800
                };

                Product[] products = { pr1, pr2, pr3, pr4, pr5 };
                return products;
            }
        }
    }

}
