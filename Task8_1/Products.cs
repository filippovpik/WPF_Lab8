using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task8_1
{
    public enum ProductTypes
    {
        Food,
        Electronic
    }
    public class Products
    {
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductImagePath { get; set; }   
        public ProductTypes ProductType { get; set; }

        public override string ToString()
        {
            return ProductName;
        }
    }
}
