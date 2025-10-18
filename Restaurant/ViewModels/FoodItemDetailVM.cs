using Restaurant.BLL;
using Restaurant.Commands;
using Restaurant.Helpers;
using Restaurant.Models;
using System.Windows.Input;

namespace Restaurant.ViewModels
{
    public class FoodItemDetailVM : BaseVM
    {
        private readonly FoodItemAllergenBLL foodItemAllergenBLL = new FoodItemAllergenBLL();

        private readonly CurrentOrderVM currentOrderVM;
        public bool IsClientLoggedIn => SessionManager.CurrentUser?.Role.RoleType == RoleType.Client;

        public ICommand AddFoodItemCommand { get; }
        public FoodItemDetailVM(FoodItem item, Action backNavigationAction, CurrentOrderVM orderVM)
        {
            FoodItemName = item.FoodItemName;
            Price = item.FoodItemPrice ?? 0.0;
            Quantity = item.FoodItemQuantity ?? 0.0;
            TotalQuantity = item.FoodItemTotalQuantity ?? 0.0;
            ImagePath = item.ImagePath;
            NavigateBackCommand = new RelayCommand(() => backNavigationAction?.Invoke());
            Allergens = "Loading...";
            LoadAllergensAsync(item.FoodItemID);

            currentOrderVM = orderVM;
            AddFoodItemCommand = new RelayCommand(
             () => currentOrderVM.AddFoodItem(item),
             () => IsClientLoggedIn && currentOrderVM != null
            );

        }

        private async void LoadAllergensAsync(int foodItemId)
        {
            var allergens = await foodItemAllergenBLL.GetAllAllergensByFoodItem(foodItemId);

            if (allergens != null && allergens.Any())
            {
                Allergens = string.Join(", ", allergens.Select(a => a.AllergenName ?? "Unknown"));
            }
            else
            {
                Allergens = "None";
            }
        }

        private string allergens;
        public string Allergens
        {
            get => allergens;
            private set
            {
                allergens = value;
                OnPropertyChanged(nameof(Allergens));
            }
        }

        public ICommand NavigateBackCommand { get; }

       // public event Action NavigateBackToFoodCategoryRequested = delegate { };
        public string FoodItemName { get; }
        public double Price { get; }
        public double Quantity { get; }
        public double TotalQuantity { get; }
        public string ImagePath { get; }
    }

}
