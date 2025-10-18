using Microsoft.EntityFrameworkCore;
using Restaurant.Context;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Restaurant.DAL
{
    public class FoodItemDAL
    {
        private readonly RestaurantDBContext context;

        public FoodItemDAL()
        {
            context = new RestaurantDBContext();
        }

        public async Task<List<FoodItem>> GetAllItemsAsync()
        {
            return await context.FoodItems
                .Include(f => f.FoodCategory)
                .Include(f => f.FoodItemAllergens)
                .Include(f => f.MenuFoodItems)
                .ToListAsync();
        }

        public async Task<List<FoodItem>> GetItemsByCategoryIdAsync(int categoryId)
        {
            return await context.FoodItems
                .Where(fi => fi.FoodCategoryID == categoryId)
                .Include(f => f.FoodItemAllergens)
                .ToListAsync();
        }

        public async Task<FoodItem?> GetItemByIdAsync(int id)
        {
            return await context.FoodItems
                .Include(f => f.FoodCategory)
                .Include(f => f.FoodItemAllergens)
                .FirstOrDefaultAsync(f => f.FoodItemID == id);
        }

        public async Task AddItemAsync(FoodItem item)
        {
            context.FoodItems.Add(item);
            await context.SaveChangesAsync();
        }

        public async Task UpdateFoodItemQuantityAsync(int foodItemId, double newQuantity)
        {
            using (var context = new RestaurantDBContext())
            {
                var foodItem = await context.FoodItems.FindAsync(foodItemId);
                if (foodItem != null)
                {
                    foodItem.FoodItemTotalQuantity = newQuantity;
                    await context.SaveChangesAsync();
                }
            }
        }


        public async Task UpdateItemAsync(FoodItem item)
        {
            context.FoodItems.Update(item);
            await context.SaveChangesAsync();
        }

        public async Task DeleteItemAsync(FoodItem item)
        {
            context.FoodItems.Remove(item);
            await context.SaveChangesAsync();
        }

        public async Task<bool> ItemExistsByNameAsync(string name)
        {
            return await context.FoodItems.AnyAsync(f => f.FoodItemName == name);
        }

        public async Task<bool> ItemExistsByIdAsync(int id)
        {
            return await context.FoodItems.AnyAsync(f => f.FoodItemID == id);
        }
    }
}
