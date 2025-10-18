using Restaurant.DAL;
using Restaurant.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Restaurant.BLL
{
    public class FoodItemAllergenBLL
    {
        private readonly FoodItemAllergenDAL foodItemAllergenDAL;
        private readonly AllergenDAL allergenDAL;

        public FoodItemAllergenBLL()
        {
            foodItemAllergenDAL = new FoodItemAllergenDAL();
            allergenDAL = new AllergenDAL();
        }

        public async Task AddFoodItemAllergen(int foodItemId, int allergenId)
        {
            if (!await foodItemAllergenDAL.ExistsAsync(foodItemId, allergenId))
            {
                var association = new FoodItemAllergen
                {
                    FoodItemID = foodItemId,
                    AllergenID = allergenId
                };

                await foodItemAllergenDAL.AddAsync(association);
            }
        }

 

        public async Task<List<Allergen>> GetAllAllergensByFoodItem(int foodItemId)
        {
            return await foodItemAllergenDAL.GetAllAllergensByFoodItemAsync(foodItemId);
        }

        public async Task<List<FoodItem>> GetAllFoodItemsByAllergen(int allergenId)
        {
            return await foodItemAllergenDAL.GetAllFoodItemsByAllergenAsync(allergenId);
        }

        public async Task UpdateFoodItemAllergen(int foodItemId, int allergenId)
        {
            var existingAssociation = await foodItemAllergenDAL.GetItemAsync(foodItemId, allergenId);

            if (existingAssociation != null)
            {
                await foodItemAllergenDAL.SaveChangesAsync();
            }
        }

        public async Task RemoveFoodItemAllergen(int foodItemId, int allergenId)
        {
            var association = await foodItemAllergenDAL.GetItemAsync(foodItemId, allergenId);

            if (association != null)
            {
                await foodItemAllergenDAL.RemoveAsync(association);
            }
        }
    }
}
