using Microsoft.EntityFrameworkCore;
using Restaurant.Context;
using Restaurant.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Restaurant.DAL
{
    public class OrderFoodItemDAL
    {
        private readonly RestaurantDBContext context;

        public OrderFoodItemDAL()
        {
            context = new RestaurantDBContext();
        }

        public async Task AddAsync(OrderFoodItem item)
        {
            var existingItem = await context.OrderFoodItems
                .FirstOrDefaultAsync(ofi => ofi.OrderID == item.OrderID && ofi.FoodItemID == item.FoodItemID);

            if (existingItem == null)
            {
                await context.OrderFoodItems.AddAsync(item);
            }
            else
            {
                existingItem.QuantityFoodItemOnOrder += item.QuantityFoodItemOnOrder;
                context.OrderFoodItems.Update(existingItem);
            }

            await context.SaveChangesAsync();
        }


        //public async Task<List<OrderFoodItem>> GetByOrderIdAsync(int orderId) // this
        //{
        //    return await context.OrderFoodItems
        //        .Include(ofi => ofi.FoodItem)
        //        .Where(ofi => ofi.OrderID == orderId)
        //        .ToListAsync();
        //}

        public async Task<List<OrderFoodItem>> GetByOrderIdAsync(int orderId) // stored
        {
            var orderFoodItems = await context.OrderFoodItems
                .FromSqlRaw("EXEC GetOrderFoodItemsByOrderId @p0", orderId)
                .ToListAsync();

            foreach (var ofi in orderFoodItems)
            {
                ofi.FoodItem = await context.FoodItems.FindAsync(ofi.FoodItemID);
            }

            return orderFoodItems;
        }


        public async Task<OrderFoodItem?> GetItemAsync(int orderId, int foodItemId)
        {
            return await context.OrderFoodItems
                .FirstOrDefaultAsync(ofi => ofi.OrderID == orderId && ofi.FoodItemID == foodItemId);
        }



        public async Task UpdateQuantityAsync(OrderFoodItem item, int newQuantity)
        {
            item.QuantityFoodItemOnOrder = newQuantity;
            context.OrderFoodItems.Update(item);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(OrderFoodItem item)
        {
            context.OrderFoodItems.Remove(item);
            await context.SaveChangesAsync();
        }
    }
}
