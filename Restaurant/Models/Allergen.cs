using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Restaurant.Models
{
    public class Allergen
    {
        [Key]
        public int AllergenID { get; set; }

        [MaxLength(50), Required]
        public string AllergenName { get; set; } = "";

        public virtual List<FoodItemAllergen>? FoodItemAllergens { get; set; } = new();

    }
}