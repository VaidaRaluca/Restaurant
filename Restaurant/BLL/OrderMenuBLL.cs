using Restaurant.DAL;
using Restaurant.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Restaurant.BLL
{
    public class OrderMenuBLL
    {
        private readonly OrderMenuDAL dal;

        public OrderMenuBLL()
        {
            dal = new OrderMenuDAL();
        }

        public Task AddOrderMenuAsync(OrderMenu orderMenu)
        {
            return dal.AddAsync(orderMenu);
        }

        public Task<List<OrderMenu>> GetMenusByOrderIdAsync(int orderId)
        {
            return dal.GetByOrderIdAsync(orderId);
        }

        public Task<OrderMenu?> GetMenuAsync(int orderId, int menuId)
        {
            return dal.GetMenuAsync(orderId, menuId);
        }

        public async Task UpdateQuantityAsync(int orderId, int menuId, int newQuantity)
        {
            var orderMenu = await dal.GetMenuAsync(orderId, menuId);
            if (orderMenu != null)
            {
                orderMenu.QuantityMenuOnOrder = newQuantity;
                await dal.UpdateAsync(orderMenu);
            }
        }

        public async Task DeleteOrderMenuAsync(int orderId, int menuId)
        {
            var orderMenu = await dal.GetMenuAsync(orderId, menuId);
            if (orderMenu != null)
            {
                await dal.DeleteAsync(orderMenu);
            }
        }
    }
}
