using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Models
{
    public class OrderFoodItem
    {
        public int OrderID { get; set; }
        public virtual Order Order { get; set; }

        public int FoodItemID { get; set; }
        public virtual FoodItem FoodItem { get; set; }

        public int QuantityFoodItemOnOrder { get; set; }
    }
}
