using Microsoft.EntityFrameworkCore;
using Restaurant.Context;
using Restaurant.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Restaurant.DAL
{
    public class OrderDAL
    {
        private readonly RestaurantDBContext context;

        public OrderDAL()
        {
            context = new RestaurantDBContext();
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await context.Orders
                .Include(o => o.OrderFoodItems)
                    .ThenInclude(ofi => ofi.FoodItem)
                .Include(o => o.OrderMenus)
                    .ThenInclude(om => om.Menu)
                .Include(o => o.Owner)
                .ToListAsync(); 
        }

        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            return await context.Orders
                .Include(o => o.OrderFoodItems)
                    .ThenInclude(ofi => ofi.FoodItem)
                .Include(o => o.OrderMenus)
                    .ThenInclude(om => om.Menu)
                .Include(o => o.Owner)
                .FirstOrDefaultAsync(o => o.OrderID == id);
        }

        public async Task<List<Order>> GetOrdersByAccountIdAsync(int accountId)
        {
            return await context.Orders
                .Include(o => o.OrderFoodItems)
                    .ThenInclude(ofi => ofi.FoodItem)
                .Include(o => o.OrderMenus)
                    .ThenInclude(om => om.Menu)
                .Include(o => o.Owner)
                .Where(o => o.AccountID == accountId)
                .ToListAsync();
        }


        public async Task AddOrderAsync(Order order)
        {
            try
            {
                await context.Orders.AddAsync(order); // Includes OrderFoodItems & OrderMenus if attached
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("DbUpdateException: " + ex.Message);
                Console.WriteLine("Inner: " + ex.InnerException?.Message);
                throw;
            }
        }

        public async Task UpdateOrderAsync(Order order)
        {
            context.Orders.Update(order);
            await context.SaveChangesAsync();
        }

        public async Task DeleteOrderAsync(Order order)
        {
            context.Orders.Remove(order);
            await context.SaveChangesAsync();
        }
    }
}
