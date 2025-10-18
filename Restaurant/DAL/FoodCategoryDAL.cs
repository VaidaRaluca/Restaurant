using Microsoft.EntityFrameworkCore;
using Restaurant.Context;
using Restaurant.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Restaurant.DAL
{
    public class FoodCategoryDAL
    {
        private readonly RestaurantDBContext context;

        public FoodCategoryDAL()
        {
            context = new RestaurantDBContext();
        }

        //public async Task<List<FoodCategory>> GetAllCategoriesAsync() 
        //{
        //    return await context.FoodCategories
        //        .Include(fc => fc.FoodItems)
        //        .Include(fc => fc.Menus)
        //        .ToListAsync();
        //}

        public async Task<List<FoodCategory>> GetAllCategoriesAsync()
        {
            var categories = await context.FoodCategories
                .FromSqlRaw("EXEC GetAllFoodCategories")
                .ToListAsync();

            foreach (var category in categories)
            {
                category.FoodItems = await context.FoodItems
                    .FromSqlRaw("EXEC GetFoodItemsByCategoryId @p0", category.FoodCategoryID)
                    .ToListAsync();

                category.Menus = await context.Menus
                    .FromSqlRaw("EXEC GetMenusByCategoryId @p0", category.FoodCategoryID)
                    .ToListAsync();
            }

            return categories;
        }



        public async Task<FoodCategory> GetCategoryByIdAsync(int id)
        {
            return await context.FoodCategories
                .Include(fc => fc.FoodItems)
                .Include(fc => fc.Menus)
                .FirstOrDefaultAsync(fc => fc.FoodCategoryID == id);
        }

        public async Task<bool> CategoryExistsByIdAsync(int id)
        {
            return await context.FoodCategories.AnyAsync(c => c.FoodCategoryID == id);
        }

        public async Task<bool> CategoryExistsByNameAsync(string name)
        {
            return await context.FoodCategories.AnyAsync(c => c.FoodCategoryName == name);
        }

        public async Task AddCategoryAsync(FoodCategory category)
        {
            await context.FoodCategories.AddAsync(category);
            await context.SaveChangesAsync();
        }

        public async Task UpdateCategoryAsync(FoodCategory category)
        {
            context.FoodCategories.Update(category);
            await context.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(FoodCategory category)
        {
            context.FoodCategories.Remove(category);
            await context.SaveChangesAsync();
        }
    }
}
