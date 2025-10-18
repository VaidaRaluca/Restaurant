using Restaurant.BLL;
using Restaurant.Commands;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Restaurant.Views;
namespace Restaurant.ViewModels
{
    public class FoodCategoryVM : BaseVM
    {
        private readonly FoodItemBLL foodItemBLL;
        private readonly MenuBLL menuBLL;
        public ICommand ShowFoodItemDetailCommand { get; }
        public ICommand ShowMenuDetailCommand { get; }
        public FoodCategory SelectedCategory { get; }

        private FoodItem selectedFoodItem;
        public FoodItem SelectedFoodItem
        {
            get => selectedFoodItem;
            set
            {
                selectedFoodItem = value;
                OnPropertyChanged();
            }
        }
        public string FoodCategoryName
        {
            get => SelectedCategory?.FoodCategoryName ?? string.Empty;
            set
            {
                if (SelectedCategory != null && SelectedCategory.FoodCategoryName != value)
                {
                    SelectedCategory.FoodCategoryName = value;
                    OnPropertyChanged();
                }
            }
        }


        private ObservableCollection<FoodItem> foodItems;
        public ObservableCollection<FoodItem> FoodItems
        {
            get => foodItems;
            set
            {
                foodItems = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<Menu> menus;
        public ObservableCollection<Menu> Menus
        {
            get => menus;
            set
            {
                menus = value;
                OnPropertyChanged();
            }
        }

        public ICommand NavigateBackCommand { get; }

        public event Action NavigateBackToMenuRequested = delegate { };

        public FoodCategoryVM(FoodCategory selectedCategory)
        {
            SelectedCategory = selectedCategory;
            foodItemBLL = new FoodItemBLL();
            menuBLL = new MenuBLL();
            _ = LoadCategoryDetails();
            NavigateBackCommand = new RelayCommand(() => NavigateBackToMenuRequested?.Invoke());

            NavigateToFoodItemDetailsCommand = new RelayCommand(param =>
            {
                if (param is FoodItem foodItem)
                {
                    NavigateToFoodItemDetailsRequested?.Invoke(foodItem);
                }
            });

            NavigateToMenuItemDetailsCommand = new RelayCommand(param =>
            {
                if (param is Menu menuItem)
                {
                    NavigateToMenuDetailsRequested?.Invoke(menuItem);
                }
            });
        }

        private bool showFoodItems;
        public bool ShowFoodItems
        {
            get => showFoodItems;
            set
            {
                if (showFoodItems != value)
                {
                    showFoodItems = value;
                    if (value) ShowMenus = false; 
                    OnPropertyChanged();
                }
            }
        }

        private bool showMenus;
        public bool ShowMenus
        {
            get => showMenus;
            set
            {
                if (showMenus != value)
                {
                    showMenus = value;
                    if (value) ShowFoodItems = false;  
                    OnPropertyChanged();
                }
            }
        }

        private async Task LoadCategoryDetails()
        {
            var items = await foodItemBLL.GetItemsByCategoryId(SelectedCategory.FoodCategoryID);
            var categoryMenus = await menuBLL.GetMenusByCategoryId(SelectedCategory.FoodCategoryID);

            FoodItems = new ObservableCollection<FoodItem>(items);
            Menus = new ObservableCollection<Menu>(categoryMenus);
        }


        public ICommand NavigateToFoodItemDetailsCommand { get; }

        public event Action<FoodItem> NavigateToFoodItemDetailsRequested = delegate { };

        public ICommand NavigateToMenuItemDetailsCommand { get; }

        public event Action<Menu> NavigateToMenuDetailsRequested = delegate { };

    }
}
