using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Models
{
    public class MenuFoodItem
    {
        public int MenuID { get; set; }

        [ForeignKey("MenuID")]
        public virtual Menu Menu { get; set; }

        public int FoodItemID { get; set; }

        [ForeignKey("FoodItemID")]
        public virtual FoodItem FoodItem { get; set; }

        public double QuantityInMenu { get; set; }

    }

}
