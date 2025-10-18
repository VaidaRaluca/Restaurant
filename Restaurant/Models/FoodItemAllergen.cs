using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Models
{
    public class FoodItemAllergen
    {
        public int FoodItemID { get; set; }

        [ForeignKey("FoodItemID")]
        public virtual FoodItem FoodItem { get; set; }

        public int AllergenID { get; set; }

        [ForeignKey("AllergenID")]
        public virtual Allergen Allergen { get; set; }
    }

}
