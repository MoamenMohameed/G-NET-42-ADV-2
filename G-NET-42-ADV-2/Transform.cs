using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_ADV_2
{
    internal class Transform
    {
        // use Func to control in input and output of the method, in this case we want to transform a list of products into a list of strings,
        // so we use Func<Product, string> to specify that the input is a Product and the output is a string.
        public static List<string> SummaryList(List<Product> products, Func<Product, string> transform)
        {
            List<string> result = new List<string>();
            foreach (var product in products)
            {
                result.Add(transform(product));
            }
            return result;
        }

        public static List<string> PriceLabel(List<Product> products, Func<Product, string> CheckPrice)
        {
            List<string> result = new List<string>();
            foreach (var product in products)
            {
                result.Add(CheckPrice(product));
            }
            return result;
        }
        public static string CheckPrice(Product product) => product.Price > 100 ? $"{product.Name} - (Expensive)" : $"{product.Name} - (Affordable)";
        public static string transform(Product product) => $"{product.Name} - ${product.Price}";
    }
}
