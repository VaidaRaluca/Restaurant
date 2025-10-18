using Restaurant.DAL;
using Restaurant.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Restaurant.BLL
{
    public class MenuFoodItemBLL
    {
        private readonly MenuFoodItemDAL menuFoodItemDAL;

        public MenuFoodItemBLL()
        {
            menuFoodItemDAL = new MenuFoodItemDAL();
        }

        public async Task AddMenuFoodItem(MenuFoodItem item)
        {
            await menuFoodItemDAL.AddMenuFoodItemAsync(item);
        }

        public async Task<List<MenuFoodItem>> GetItemsByMenuId(int menuId)
        {
            return await menuFoodItemDAL.GetItemsByMenuIdAsync(menuId);
        }

        public async Task<MenuFoodItem?> GetItem(int menuId, int foodItemId)
        {
            return await menuFoodItemDAL.GetItemAsync(menuId, foodItemId);
        }

        public async Task UpdateQuantity(int menuId, int foodItemId, double newQuantity)
        {
            var item = await menuFoodItemDAL.GetItemAsync(menuId, foodItemId);
            if (item != null)
            {
                item.QuantityInMenu = newQuantity;
                await menuFoodItemDAL.UpdateMenuFoodItemAsync(item);
            }
        }

        public async Task DeleteMenuFoodItem(int menuId, int foodItemId)
        {
            var item = await menuFoodItemDAL.GetItemAsync(menuId, foodItemId);
            if (item != null)
            {
                await menuFoodItemDAL.DeleteMenuFoodItemAsync(item);
            }
        }
    }
}
