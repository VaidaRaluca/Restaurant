using Restaurant.DAL;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Restaurant.BLL
{
    public class FoodCategoryBLL
    {
        private readonly FoodCategoryDAL categoryDAL;
        public ObservableCollection<FoodCategory> FoodCategoryList { get; private set; } = new();
        public Action<string> OnError { get; set; } = msg => { };
        public FoodCategoryBLL()
        {
            categoryDAL = new FoodCategoryDAL();
        }

        public async Task LoadCategories()
        {
            var list = await categoryDAL.GetAllCategoriesAsync();
            FoodCategoryList = new ObservableCollection<FoodCategory>(list);
        }

        // CREATE
        public async Task AddCategory(FoodCategory category)
        {

            if (string.IsNullOrWhiteSpace(category.FoodCategoryName))
            {
                OnError?.Invoke("Category name cannot be empty");
                return;
            }

            if (await categoryDAL.CategoryExistsByNameAsync(category.FoodCategoryName))
            {
                OnError?.Invoke("Category already exists");
                return;
            }


            await categoryDAL.AddCategoryAsync(category);
            FoodCategoryList.Add(category);
        }

        // READ
        public async Task<FoodCategory> GetCategoryById(int id)
        {
            if (!await categoryDAL.CategoryExistsByIdAsync(id))
            {
                OnError?.Invoke("Category doesn't exist");
                return null;
            }

            return await categoryDAL.GetCategoryByIdAsync(id);
        }

        public async Task<List<FoodCategory>> GetAllCategories()
        {
            return await categoryDAL.GetAllCategoriesAsync();
        }

        // UPDATE
        public async Task UpdateCategory(FoodCategory category)
        {
            if (!await categoryDAL.CategoryExistsByIdAsync(category.FoodCategoryID))
            {
                OnError?.Invoke("Category doesn't exist");
                return;
            }
            await categoryDAL.UpdateCategoryAsync(category);
        }

        // DELETE
        public async Task DeleteCategory(FoodCategory category)
        {
            if (!await categoryDAL.CategoryExistsByIdAsync(category.FoodCategoryID))
            {
                OnError?.Invoke("Category doesn't exist");
                return;
            }
            await categoryDAL.DeleteCategoryAsync(category);
            FoodCategoryList.Remove(category);
        }
    }
}
