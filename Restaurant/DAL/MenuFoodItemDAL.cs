using Microsoft.EntityFrameworkCore;
using Restaurant.Context;
using Restaurant.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Restaurant.DAL
{
    public class MenuFoodItemDAL
    {
        private readonly RestaurantDBContext context;

        public MenuFoodItemDAL()
        {
            context = new RestaurantDBContext();
        }

        public async Task AddMenuFoodItemAsync(MenuFoodItem item)
        {
            await context.MenuFoodItems.AddAsync(item);
            await context.SaveChangesAsync();
        }

        public async Task<List<MenuFoodItem>> GetItemsByMenuIdAsync(int menuId)
        {
            return await context.MenuFoodItems
                .Include(mfi => mfi.FoodItem)
                .Where(mfi => mfi.MenuID == menuId)
                .ToListAsync();
        }

        public async Task<MenuFoodItem?> GetItemAsync(int menuId, int foodItemId)
        {
            return await context.MenuFoodItems
                .FirstOrDefaultAsync(mfi => mfi.MenuID == menuId && mfi.FoodItemID == foodItemId);
        }

        public async Task UpdateMenuFoodItemAsync(MenuFoodItem item)
        {
            context.MenuFoodItems.Update(item);
            await context.SaveChangesAsync();
        }

        public async Task DeleteMenuFoodItemAsync(MenuFoodItem item)
        {
            context.MenuFoodItems.Remove(item);
            await context.SaveChangesAsync();
        }
    }
}
