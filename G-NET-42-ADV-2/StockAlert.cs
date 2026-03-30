using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_ADV_2
{
    internal class StockAlert
    {
        // use predicate to filter products with stock less than 20 and used it beacuse i need to return boolean value to check if the product is in stock or not
        public static List<Product> FilterProducts (List<Product> products, Predicate<Product> predicate)
        {
            List<Product> filteredProducts = new List<Product>();
            foreach (var product in products)
            {
                if (predicate(product))
                {
                    filteredProducts.Add(product);
                }
            }
            return filteredProducts;
        }

        public static bool checkStock(Product product) => product.Stock < 20;
    }
}
