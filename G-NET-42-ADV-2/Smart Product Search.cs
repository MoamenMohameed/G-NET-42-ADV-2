using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_ADV_2
{

    public class Smart_Product_Search
    {
        //use func to control in my input type and make it more flexible and reusable and control in my output  type
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();
            foreach (var product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }
            return result;

        }
        public static bool FilterCategorey(Product product) => product.Category == "Electronics";
        public static bool FilterPriceUnder50(Product product) => product.Price < 50;
        public static bool FilterStock(Product product) => product.Stock > 0;

        public static bool FilterPriceUnder100(Product product) => product.Price < 100;

    }
}
