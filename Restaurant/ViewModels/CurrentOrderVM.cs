using Restaurant.BLL;
using Restaurant.Commands;
using Restaurant.Helpers;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Restaurant.ViewModels
{
    public class CurrentOrderVM : BaseVM
    {
        private readonly OrderBLL orderBLL = new OrderBLL();
        private readonly OrderMenuBLL orderMenuBLL = new OrderMenuBLL();
        private readonly OrderFoodItemBLL orderFoodItemBLL = new OrderFoodItemBLL();

        public Order CurrentOrder { get; private set; }

        public ObservableCollection<MenuWithQuantity> Menus { get; private set; } = new();
        public ObservableCollection<FoodItemWithQuantity> FoodItems { get; private set; } = new();
        public ICommand NavigateBackCommand { get; }
        public event Action NavigateBackToMenuVisualizerRequested = delegate { };

        public double TotalOrderPrice =>
       Menus.Sum(m => m.TotalPrice) + FoodItems.Sum(f => f.TotalPrice);

        public CurrentOrderVM()
        {
            StartNewOrder();
            NavigateBackCommand = new RelayCommand(() => NavigateBackToMenuVisualizerRequested?.Invoke());
        }

        public void StartNewOrder()
        {
            CurrentOrder = new Order
            {
                CreatedAt = DateTime.Now,
                Status = Order.OrderStatus.Registered,
                UniqueCode = Guid.NewGuid().ToString(),
                OrderMenus = new List<OrderMenu>(),
                OrderFoodItems = new List<OrderFoodItem>()
            };

            Menus.Clear();
            FoodItems.Clear();
            OnPropertyChanged(nameof(Menus));
            OnPropertyChanged(nameof(FoodItems));
            OnPropertyChanged(nameof(TotalOrderPrice));
        }

        public void AddMenu(Models.Menu menu)
        {
            var existing = Menus.FirstOrDefault(m => m.Menu.MenuID == menu.MenuID);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                Menus.Add(new MenuWithQuantity { Menu = menu, Quantity = 1 });
            }
            SyncMenusToOrder();
            OnPropertyChanged(nameof(Menus));
            OnPropertyChanged(nameof(TotalOrderPrice));
        }

        public void AddFoodItem(FoodItem foodItem)
        {
            var existing = FoodItems.FirstOrDefault(f => f.FoodItem.FoodItemID == foodItem.FoodItemID);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                FoodItems.Add(new FoodItemWithQuantity { FoodItem = foodItem, Quantity = 1 });
            }
            SyncFoodItemsToOrder();
            OnPropertyChanged(nameof(FoodItems));
            OnPropertyChanged(nameof(TotalOrderPrice));
        }

        private void SyncMenusToOrder()
        {
            CurrentOrder.OrderMenus.Clear();
            foreach (var menuWithQty in Menus)
            {
                CurrentOrder.OrderMenus.Add(new OrderMenu
                {
                    MenuID = menuWithQty.Menu.MenuID,
                    QuantityMenuOnOrder = menuWithQty.Quantity,
                    // Optionally: other fields here
                });
            }
        }

        private void SyncFoodItemsToOrder()
        {
            CurrentOrder.OrderFoodItems.Clear();
            foreach (var foodWithQty in FoodItems)
            {
                CurrentOrder.OrderFoodItems.Add(new OrderFoodItem
                {
                    FoodItemID = foodWithQty.FoodItem.FoodItemID,
                    QuantityFoodItemOnOrder = foodWithQty.Quantity,
                    // Optionally: other fields here
                });
            }
        }

        public async Task SaveOrderAsync(int accountId)
        {
            CurrentOrder.AccountID = accountId;

            SyncFoodItemsToOrder();
            SyncMenusToOrder();

            await orderBLL.AddOrder(CurrentOrder); 
        }



        public ICommand IncreaseFoodItemQuantityCommand => new RelayCommand(obj =>
        {
            if (obj is FoodItemWithQuantity item)
            {
                item.Quantity++;
                SyncFoodItemsToOrder();
                OnPropertyChanged(nameof(TotalOrderPrice));
            }
        });

        public ICommand DecreaseFoodItemQuantityCommand => new RelayCommand(obj =>
        {
            if (obj is FoodItemWithQuantity item)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    FoodItems.Remove(item);
                }
                SyncFoodItemsToOrder();
                OnPropertyChanged(nameof(TotalOrderPrice));
            }
        });

        public ICommand IncreaseMenuQuantityCommand => new RelayCommand(obj =>
        {
            if (obj is MenuWithQuantity item)
            {
                item.Quantity++;
                SyncMenusToOrder();
                OnPropertyChanged(nameof(TotalOrderPrice));
            }
        });

        public ICommand DecreaseMenuQuantityCommand => new RelayCommand(obj =>
        {
            if (obj is MenuWithQuantity item)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    Menus.Remove(item);
                }
                SyncMenusToOrder();
                OnPropertyChanged(nameof(TotalOrderPrice));
            }
        });

        public ICommand ConfirmOrderCommand => new RelayCommand(async obj =>
        {
            int accountId = Helpers.SessionManager.CurrentUser.AccountID;
            await SaveOrderAsync(accountId);

            MessageBox.Show("Order confirmed successfully!");
            NavigateBackToMenuVisualizerRequested?.Invoke();
        });

    }
}
