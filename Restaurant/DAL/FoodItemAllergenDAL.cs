using Microsoft.EntityFrameworkCore;
using Restaurant.Context;
using Restaurant.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Restaurant.DAL
{
    public class FoodItemAllergenDAL
    {
        private readonly RestaurantDBContext context;

        public FoodItemAllergenDAL()
        {
            context = new RestaurantDBContext();
        }

        public async Task<bool> ExistsAsync(int foodItemId, int allergenId)
        {
            return await context.FoodItemAllergens
                .AnyAsync(fa => fa.FoodItemID == foodItemId && fa.AllergenID == allergenId);
        }

        public async Task AddAsync(FoodItemAllergen association)
        {
            await context.FoodItemAllergens.AddAsync(association);
            await context.SaveChangesAsync();
        }

        public async Task<FoodItemAllergen> GetItemAsync(int foodItemId, int allergenId)
        {
            return await context.FoodItemAllergens
                .FirstOrDefaultAsync(fa => fa.FoodItemID == foodItemId && fa.AllergenID == allergenId);
        }

        public async Task<List<Allergen>> GetAllAllergensByFoodItemAsync(int foodItemId)
        {
            return await context.FoodItemAllergens
                .Where(fa => fa.FoodItemID == foodItemId)
                .Select(fa => fa.Allergen)
                .ToListAsync();
        }

        public async Task<List<FoodItem>> GetAllFoodItemsByAllergenAsync(int allergenId)
        {
            return await context.FoodItemAllergens
                .Where(fa => fa.AllergenID == allergenId)
                .Select(fa => fa.FoodItem)
                .ToListAsync();
        }

        public async Task RemoveAsync(FoodItemAllergen association)
        {
            context.FoodItemAllergens.Remove(association);
            await context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
