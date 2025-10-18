using Restaurant.Commands;
using Restaurant.Helpers;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Restaurant.ViewModels
{
    public class MenuItemDetailVM : BaseVM
    {
        public string MenuName { get; }
        public double MenuPrice { get; }
        public string ImagePath { get; }
        public ObservableCollection<MenuFoodItem> FoodItems { get; }

        public ICommand FoodItemSelectedCommand { get; }
        public ICommand NavigateBackCommand { get; }

        public event Action NavigateBackToFoodCategoryRequested = delegate { };
        public event Action<FoodItem> NavigateToFoodItemDetailRequested = delegate { };


        private readonly CurrentOrderVM currentOrderVM;
        public bool IsClientLoggedIn => SessionManager.CurrentUser?.Role.RoleType == RoleType.Client;

        public ICommand AddMenuCommand { get; }
        public MenuItemDetailVM(Menu menu, Action backNavigationAction, CurrentOrderVM orderVM)
        {
            MenuName = menu.MenuName;
            MenuPrice = menu.MenuPrice;
            ImagePath = menu.ImagePath;
            var foodItems = menu.MenuFoodItems ?? new List<MenuFoodItem>();
            FoodItems = new ObservableCollection<MenuFoodItem>(foodItems);

            NavigateBackCommand = new RelayCommand(() => backNavigationAction?.Invoke());
            FoodItemSelectedCommand = new RelayCommand(param =>
            {
                if (param is MenuFoodItem menuFoodItem)
                {
                    NavigateToFoodItemDetailRequested?.Invoke(menuFoodItem.FoodItem);
                }
            });

            currentOrderVM = orderVM;
            AddMenuCommand = new RelayCommand(
             () => currentOrderVM.AddMenu(menu),
             () => IsClientLoggedIn && currentOrderVM != null
            );

        }

    }
}
