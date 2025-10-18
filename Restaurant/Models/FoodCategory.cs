using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Models
{
    public class FoodCategory
    {
        [Key]
        public int FoodCategoryID { get; set; }

        [MaxLength(50), Required]
        public string FoodCategoryName { get; set; } = "";

        public virtual List<FoodItem> FoodItems { get; set; } = new();
        public virtual List<Menu> Menus { get; set; } = new();

        public string ImagePath { get; set; } = "";
    }
}
