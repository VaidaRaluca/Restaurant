using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Restaurant.Models
{
    public class Menu
    {
        [Key]
        public int MenuID { get; set; }
        [MaxLength(50), Required]
        public string MenuName { get; set; } = "";
        public int FoodCategoryID { get; set; }

        public virtual FoodCategory? FoodCategory { get; set; }
        public virtual List<MenuFoodItem>? MenuFoodItems { get; set; } = new ();
        public double Discount { get; set; }

        public string ImagePath { get; set; } = "";

        [NotMapped]
        public double MenuPrice => CalculatePrice();

        private double CalculatePrice()
        {
            double totalPrice = 0.0f;
            foreach(var item in MenuFoodItems)
            {
                if (item.FoodItem?.FoodItemPrice != null)
                {
                    totalPrice += item.QuantityInMenu * item.FoodItem.FoodItemPrice.Value;
                }
            }
            return totalPrice-(Discount/100)*totalPrice;
        }
    }
}
