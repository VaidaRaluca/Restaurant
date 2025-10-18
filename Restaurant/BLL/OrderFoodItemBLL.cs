using Restaurant.DAL;
using Restaurant.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Restaurant.BLL
{
    public class OrderFoodItemBLL
    {
        private readonly OrderFoodItemDAL dal;

        public OrderFoodItemBLL()
        {
            dal = new OrderFoodItemDAL();
        }

        public Task AddOrderFoodItemAsync(OrderFoodItem item)
        {
            return dal.AddAsync(item);
        }


        public Task<List<OrderFoodItem>> GetItemsByOrderIdAsync(int orderId)
        {
            return dal.GetByOrderIdAsync(orderId);
        }

        public Task<OrderFoodItem?> GetItemAsync(int orderId, int foodItemId)
        {
            return dal.GetItemAsync(orderId, foodItemId);
        }

        public async Task UpdateQuantityAsync(int orderId, int foodItemId, int newQuantity)
        {
            var item = await dal.GetItemAsync(orderId, foodItemId);
            if (item != null)
            {
                await dal.UpdateQuantityAsync(item, newQuantity);
            }
        }

        public async Task DeleteOrderFoodItemAsync(int orderId, int foodItemId)
        {
            var item = await dal.GetItemAsync(orderId, foodItemId);
            if (item != null)
            {
                await dal.DeleteAsync(item);
            }
        }
    }
}
