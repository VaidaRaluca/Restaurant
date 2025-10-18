using Restaurant.DAL;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Restaurant.BLL
{
    public class FoodItemBLL
    {
        private readonly FoodItemDAL foodItemDAL;

        public ObservableCollection<FoodItem> FoodItemList { get; private set; } = new();

        public Action<string> OnError { get; set; } = msg => { };

        public FoodItemBLL()
        {
            foodItemDAL = new FoodItemDAL();
        }

        public async Task LoadAllItems()
        {
            var list = await foodItemDAL.GetAllItemsAsync();
            FoodItemList = new ObservableCollection<FoodItem>(list);
        }

        public async Task<List<FoodItem>> GetItemsByCategoryId(int categoryId)
        {
            return await foodItemDAL.GetItemsByCategoryIdAsync(categoryId);
        }

        public async Task<FoodItem?> GetItemById(int id)
        {
            if (!await foodItemDAL.ItemExistsByIdAsync(id))
            {
                OnError?.Invoke("Item does not exist.");
                return null;
            }

            return await foodItemDAL.GetItemByIdAsync(id);
        }

        public async Task<bool> AddItem(FoodItem item)
        {
            if (string.IsNullOrWhiteSpace(item.FoodItemName))
            {
                OnError?.Invoke("Item name is required.");
                return false;
            }

            if (await foodItemDAL.ItemExistsByNameAsync(item.FoodItemName))
            {
                OnError?.Invoke("An item with this name already exists.");
                return false;
            }

            await foodItemDAL.AddItemAsync(item);
            FoodItemList.Add(item);
            return true;
        }

        public async Task<bool> UpdateItem(FoodItem item)
        {
            if (!await foodItemDAL.ItemExistsByIdAsync(item.FoodItemID))
            {
                OnError?.Invoke("Item does not exist.");
                return false;
            }

            await foodItemDAL.UpdateItemAsync(item);
            return true;
        }

        public async Task<bool> DeleteItem(FoodItem item)
        {
            if (!await foodItemDAL.ItemExistsByIdAsync(item.FoodItemID))
            {
                OnError?.Invoke("Item does not exist.");
                return false;
            }

            await foodItemDAL.DeleteItemAsync(item);
            FoodItemList.Remove(item);
            return true;
        }

        public async Task UpdateFoodItemQuantityAsync(int foodItemId, double newQuantity)
        {
            var item = await foodItemDAL.GetItemByIdAsync(foodItemId);
            item.FoodItemTotalQuantity = newQuantity;
            await foodItemDAL.UpdateItemAsync(item);
        }


    }
}
