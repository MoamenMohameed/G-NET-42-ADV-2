using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_ADV_2
{
    public class Report
    {
        // use action because i just want a delegate and take one parameter and return nothing
        public static void PrinbtReport(List<Product> products, Action<Product> ShortReport)
        {
            foreach (var product in products)
            {
                 ShortReport(product);
            }
        }
    }
}
