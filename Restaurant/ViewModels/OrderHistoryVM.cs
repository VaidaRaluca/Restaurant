using Microsoft.Identity.Client;
using Restaurant.BLL;
using Restaurant.Commands;
using Restaurant.DAL;
using Restaurant.Helpers;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Restaurant.ViewModels
{
    public class OrderHistoryVM : BaseVM
    {
        private readonly OrderBLL orderBLL = new OrderBLL();
        private readonly OrderMenuBLL orderMenuBLL = new OrderMenuBLL();
        private readonly OrderFoodItemBLL orderFoodItemBLL = new OrderFoodItemBLL();

        private readonly Account currentUser;
        public ObservableCollection<OrderDisplay> Orders { get; set; } = new();
        public ICommand NavigateBackCommand { get; }
        public event Action NavigateBackToMenuVisualizerRequested = delegate { };
        public OrderHistoryVM(Account currentUser)
        {
            _ = LoadUserOrdersAsync();
            this.currentUser = currentUser;
            NavigateBackCommand = new RelayCommand(() => NavigateBackToMenuVisualizerRequested?.Invoke());
        }

        private async Task LoadUserOrdersAsync()
        {
            var currentUser = SessionManager.CurrentUser;
            if (currentUser == null)
                return;
            var allOrders = await orderBLL.GetOrdersByAccountId(currentUser.AccountID);
            Orders.Clear();


            foreach (var order in allOrders)
            {
                order.UpdateStatusBasedOnTime();
                await orderBLL.UpdateOrder(order);

                var foodItems = await orderFoodItemBLL.GetItemsByOrderIdAsync(order.OrderID);
                var menus = await orderMenuBLL.GetMenusByOrderIdAsync(order.OrderID);
               // MessageBox.Show(order.Status.ToString());

                string itemsText = string.Join(", ",
             foodItems.Select(f => $"{f.FoodItem.FoodItemName} x{f.QuantityFoodItemOnOrder}")
             .Concat(menus.Select(m => $"{m.Menu.MenuName} x{m.QuantityMenuOnOrder}")));

                double total = foodItems.Sum(f => (double)f.FoodItem.FoodItemPrice * f.QuantityFoodItemOnOrder) +
               menus.Sum(m => (double)m.Menu.MenuPrice * m.QuantityMenuOnOrder);

                var orderDisplay = new OrderDisplay
                {
                    UniqueCode = order.UniqueCode?.Substring(0, Math.Min(6, order.UniqueCode.Length)),
                    CreatedAt = order.CreatedAt,
                    Items = itemsText,
                    TotalPrice = total,
                    CurrentStatus = order.ComputedStatus,
                    ExpectedDeliveryTime = order.CreatedAt.AddMinutes(40)
                };

                orderDisplay.CancelOrderRequested += async (od) =>
                {
                    await CancelOrderAsync(order, od);
                };

                Orders.Add(orderDisplay);
            }

            OnPropertyChanged(nameof(Orders));
        }

        private async Task CancelOrderAsync(Order order, OrderDisplay orderDisplay)
        {
            if (order.Status == Order.OrderStatus.Cancelled)
                return;

            order.Status = Order.OrderStatus.Cancelled;

            await orderBLL.UpdateOrder(order);

            orderDisplay.UpdateStatus(Order.OrderStatus.Cancelled);

        }
    }
}
