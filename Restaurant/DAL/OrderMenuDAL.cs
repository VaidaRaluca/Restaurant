using Microsoft.EntityFrameworkCore;
using Restaurant.Context;
using Restaurant.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Restaurant.DAL
{
    public class OrderMenuDAL
    {
        private readonly RestaurantDBContext context;

        public OrderMenuDAL()
        {
            context = new RestaurantDBContext();
        }

        public async Task AddAsync(OrderMenu orderMenu)
        {
            await context.OrderMenus.AddAsync(orderMenu);
            await context.SaveChangesAsync();
        }

        public async Task<List<OrderMenu>> GetByOrderIdAsync(int orderId)
        {
            return await context.OrderMenus
                .Include(om => om.Menu)
                .Where(om => om.OrderID == orderId)
                .ToListAsync();
        }

        public async Task<OrderMenu?> GetMenuAsync(int orderId, int menuId)
        {
            return await context.OrderMenus
                .FirstOrDefaultAsync(om => om.OrderID == orderId && om.MenuID == menuId);
        }

        public async Task UpdateAsync(OrderMenu orderMenu)
        {
            context.OrderMenus.Update(orderMenu);
            await context.SaveChangesAsync();
        }

        public async Task<List<OrderMenu>> GetMenusByOrderIdAsync(int orderId)
        {
            return await context.OrderMenus
                .Where(om => om.OrderID == orderId)
                .Include(om => om.Menu) 
                .ToListAsync();
        }


        public async Task DeleteAsync(OrderMenu orderMenu)
        {
            context.OrderMenus.Remove(orderMenu);
            await context.SaveChangesAsync();
        }
    }
}
