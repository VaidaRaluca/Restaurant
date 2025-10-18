using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Restaurant.Models;
using Restaurant.DAL;
using System.Windows;

namespace Restaurant.BLL
{
    public class OrderBLL
    {
        private readonly OrderDAL orderDAL;

        public ObservableCollection<Order> OrderList { get; set; } = new();

        public OrderBLL()
        {
            orderDAL = new OrderDAL();
        }

        public async Task LoadOrders()
        {
            var orders = await orderDAL.GetAllOrdersAsync();
            OrderList = new ObservableCollection<Order>(orders);
        }

        public async Task AddOrder(Order order)
        {
            if ((order.OrderFoodItems == null || !order.OrderFoodItems.Any()) &&
                    (order.OrderMenus == null || !order.OrderMenus.Any()))
            { 
                MessageBox.Show("Order must contain at least one food item or menu");
                return;
            }
            order.UniqueCode = Guid.NewGuid().ToString();
            await orderDAL.AddOrderAsync(order);
            OrderList.Add(order);
        }

        public async Task<List<Order>> GetOrdersByAccountId(int accountId)
        {
            return await orderDAL.GetOrdersByAccountIdAsync(accountId);
        }

        public async Task<Order?> GetOrderById(int id)
        {
            return await orderDAL.GetOrderByIdAsync(id);
        }

        public async Task<List<Order>> GetAllOrders()
        {
            return await orderDAL.GetAllOrdersAsync();
        }

        public async Task UpdateOrder(Order order)
        {
            await orderDAL.UpdateOrderAsync(order);
        }

        public async Task DeleteOrder(Order order)
        {
            await orderDAL.DeleteOrderAsync(order);
            OrderList.Remove(order);
        }
    }
}
