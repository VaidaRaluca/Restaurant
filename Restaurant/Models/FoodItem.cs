using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant.Models
{
    public class FoodItem
    {
        [Key]
        public int FoodItemID{get;set;}

        public int FoodCategoryID { get; set; }

        [MaxLength(50), Required]
        public string FoodItemName { get; set; } = "";

        public double? FoodItemPrice { get; set; }

        public double? FoodItemQuantity { get; set; }

        public double? FoodItemTotalQuantity { get; set; }

        public virtual FoodCategory? FoodCategory { get; set; }

        public virtual List<FoodItemAllergen>? FoodItemAllergens { get; set; } = new();

        public virtual List<MenuFoodItem>? MenuFoodItems { get; set; } = new();
        public string ImagePath { get; set; } = "";
    }
}