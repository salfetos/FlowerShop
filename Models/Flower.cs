using System;
using System.Collections.Generic;
using System.Text;

namespace FlowerShop.Models
{
    public class Flower
    {
        public int FlowerID { get; set; }
        public string Name { get; set; } = "";
        public double Price { get; set; }
        public int Stock { get; set; }
        public int CategoryID { get; set; }
        public int SupplierID { get; set; }

        public override string ToString()
        {
            return $"{FlowerID} | {Name} | {Price} руб. | склад: {Stock}";
        }
    }
}