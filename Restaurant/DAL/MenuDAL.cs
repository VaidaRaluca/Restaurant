using Microsoft.EntityFrameworkCore;
using Restaurant.Context;
using Restaurant.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Restaurant.DAL
{
    public class MenuDAL
    {
        private readonly RestaurantDBContext context;

        public MenuDAL()
        {
            context = new RestaurantDBContext();
        }

        public async Task<List<Menu>> GetAllMenusAsync()
        {
            return await context.Menus
                .Include(m => m.FoodCategory)
                .Include(m => m.MenuFoodItems)
                    .ThenInclude(mfi => mfi.FoodItem)
                .ToListAsync();
        }

        public async Task<Menu> GetMenuByIdAsync(int id)
        {
            return await context.Menus
                .Include(m => m.MenuFoodItems)
                    .ThenInclude(mfi => mfi.FoodItem)
                .FirstOrDefaultAsync(m => m.MenuID == id);
        }

        //public async Task<List<Menu>> GetMenusByCategoryIdAsync(int categoryId) // this
        //{
        //    return await context.Menus
        //        .Where(m => m.FoodCategoryID == categoryId)
        //        .Include(m => m.FoodCategory)
        //        .Include(m => m.MenuFoodItems)
        //            .ThenInclude(mfi => mfi.FoodItem)
        //        .ToListAsync();
        //}
        public async Task<List<Menu>> GetMenusByCategoryIdAsync(int categoryId) // stored
        {
            var menus = await context.Menus
                .FromSqlRaw("EXEC GetMenusByCategoryId @p0", categoryId)
                .ToListAsync();

            foreach (var menu in menus)
            {
                menu.MenuFoodItems = await context.MenuFoodItems
                    .FromSqlRaw("EXEC GetMenuFoodItemsByMenuId @p0", menu.MenuID)
                    .ToListAsync();

                // Manually load FoodItem for each MenuFoodItem
                foreach (var menuFoodItem in menu.MenuFoodItems)
                {
                    menuFoodItem.FoodItem = await context.FoodItems.FindAsync(menuFoodItem.FoodItemID);
                }
            }

            return menus;
        }



        public async Task<bool> MenuExistsByIdAsync(int id)
        {
            return await context.Menus.AnyAsync(m => m.MenuID == id);
        }

        public async Task<bool> MenuExistsByNameAsync(string name)
        {
            return await context.Menus.AnyAsync(m => m.MenuName == name);
        }

        public async Task AddMenuAsync(Menu menu)
        {
            await context.Menus.AddAsync(menu);
            await context.SaveChangesAsync();
        }

        public async Task UpdateMenuAsync(Menu menu)
        {
            context.Menus.Update(menu);
            await context.SaveChangesAsync();
        }

        public async Task DeleteMenuAsync(Menu menu)
        {
            context.Menus.Remove(menu);
            await context.SaveChangesAsync();
        }
    }
}
