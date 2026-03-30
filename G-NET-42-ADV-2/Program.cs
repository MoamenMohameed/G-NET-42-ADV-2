using G_NET_42_ADV_2;

namespace Task
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Task01
            List<Product> catalog = new()
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },

            };

            // Filter By Category Electronics

            List<Product> electronic = Smart_Product_Search.SearchProducts(catalog, Smart_Product_Search.FilterCategorey);
            Console.WriteLine("\n-- Electronics  --");
            foreach (var product in electronic)
            {
                Console.WriteLine(product);
            }
            // Filter By Price under $50

            List<Product> under50 = Smart_Product_Search.SearchProducts(catalog, Smart_Product_Search.FilterPriceUnder50);
            Console.WriteLine("\n-- Under $50  --");
            foreach (var product in under50)
            {
                Console.WriteLine(product);
            }
            // Filter By Stock
            List<Product> stock = Smart_Product_Search.SearchProducts(catalog, Smart_Product_Search.FilterStock);
            Console.WriteLine("\n-- Stock > 0  --");
            foreach (var product in stock)
            {
                Console.WriteLine(product);
            }

            // Filter By Price under $100

            List<Product> under100 = Smart_Product_Search.SearchProducts(catalog, Smart_Product_Search.FilterPriceUnder100);
            Console.WriteLine("\n-- Under $100  --");
            foreach (var product in under100)
            {
                Console.WriteLine(product);
            }
            #endregion

            #region Task02
            Console.WriteLine("\n-- Report --");

            Console.WriteLine("\n Short Report");
            Report.PrinbtReport(catalog, product => Console.WriteLine($"{product.Name}, ${product.Price}"));

            Console.WriteLine("\n Detailed Report");
            Report.PrinbtReport(catalog, product => Console.WriteLine($"[{product.Category}] | {product.Name} | ${product.Price} | {product.Stock}"));

            // Summary List

            Console.WriteLine("\n-- Summary List --");
            List<string> summary = Transform.SummaryList(catalog, Transform.transform);
            summary.ForEach(Console.WriteLine);

            // Price Label 
            Console.WriteLine("\n-- Price Label --");
            List<string> pricelabel = Transform.PriceLabel(catalog, Transform.CheckPrice);
            pricelabel.ForEach(Console.WriteLine);
            Console.WriteLine("\n-- Low-Stock Alert --");
            List<Product> lowStock = StockAlert.FilterProducts(catalog, StockAlert.checkStock);
            lowStock.ForEach(product => Console.WriteLine($"[LOW STOCK] {product.Name}:only {product.Stock} left!"));
            #endregion
        }
    }
}