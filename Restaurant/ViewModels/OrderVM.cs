using Restaurant.Commands;
using Restaurant.Helpers;
using Restaurant.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace Restaurant.ViewModels
{
    public class OrderVM : BaseVM
    {
        private readonly Order order;
        public bool CanChangeStatus =>
    Status == Order.OrderStatus.Registered ||
    Status == Order.OrderStatus.Preparing ||
    Status == Order.OrderStatus.Delivering;

        public OrderVM(Order order)
        {
            this.order = order;

            FoodItemQuantities = new ObservableCollection<FoodItemWithQuantity>(
                order.OrderFoodItems.Select(ofi => new FoodItemWithQuantity
                {
                    FoodItem = ofi.FoodItem,
                    Quantity = ofi.QuantityFoodItemOnOrder
                }));

            MenuQuantities = new ObservableCollection<MenuWithQuantity>(
                order.OrderMenus.Select(om => new MenuWithQuantity
                {
                    Menu = om.Menu,
                    Quantity = om.QuantityMenuOnOrder
                }));



        }

        public ObservableCollection<FoodItemWithQuantity> FoodItemQuantities { get; }
        public ObservableCollection<MenuWithQuantity> MenuQuantities { get; }

        public string OrderCode
        {
            get
            {
                if (string.IsNullOrEmpty(order.UniqueCode))
                    return "";

                return order.UniqueCode.Length <= 6 ? order.UniqueCode : order.UniqueCode.Substring(0, 6);
            }
        }


        public DateTime CreatedAt => order.CreatedAt;

        public string Items
        {
            get
            {
                var foodItems = FoodItemQuantities.Select(fi => $"{fi.FoodItem?.FoodItemName ?? "Unknown"} x {fi.Quantity}");
                var menus = MenuQuantities.Select(mq => $"{mq.Menu?.MenuName ?? "Unknown"} x {mq.Quantity}");
                return string.Join(", ", foodItems.Concat(menus));
            }
        }

        public double TotalPrice
        {
            get
            {
                double foodItemsPrice = FoodItemQuantities.Sum(fi => fi.TotalPrice);
                double menusPrice = MenuQuantities.Sum(mq => mq.TotalPrice);
                return foodItemsPrice + menusPrice;
            }
        }

        public DateTime EstimatedDeliveryTime => order.CreatedAt.AddMinutes(40);

        public Order.OrderStatus Status
        {
            get => order.Status;
            set
            {
                if (order.Status != value)
                {
                    UpdateStatus(value);
                }
            }
        }


        public string ClientFirstName => order.Owner?.FirstName ?? "";

        public string ClientLastName => order.Owner?.LastName ?? "";

        public string PhoneNumber => order.Owner?.PhoneNumber ?? "";

        public string Address => order.Owner?.Address ?? "";

        public void Refresh()
        {
            OnPropertyChanged(nameof(OrderCode));
            OnPropertyChanged(nameof(CreatedAt));
            OnPropertyChanged(nameof(Items));
            OnPropertyChanged(nameof(TotalPrice));
            OnPropertyChanged(nameof(EstimatedDeliveryTime));
            OnPropertyChanged(nameof(Status));
            OnPropertyChanged(nameof(ClientFirstName));
            OnPropertyChanged(nameof(ClientLastName));
            OnPropertyChanged(nameof(PhoneNumber));
            OnPropertyChanged(nameof(Address));
            OnPropertyChanged(nameof(CanChangeStatus));

        }

        public void UpdateStatus(Order.OrderStatus newStatus)
        {
            order.Status = newStatus;
            Refresh();
        }
        public Order Model => order;

    }
}
