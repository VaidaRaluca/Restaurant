using Restaurant.Views;
using System.Windows.Controls;
using System.Windows.Input;
using Restaurant.Commands;
using Restaurant.Models;
using Restaurant.Helpers;
namespace Restaurant.ViewModels
{
    public class MainWindowVM : BaseVM
    {
        private UserControl currentView;

        private OptionsVM optionsVM;
        private SignInVM signInVM;
        private SignUpVM signUpVM;
        private MenuVisualizerVM menuVisualizerVM;
        private FoodCategoryVM foodCategoryVM;
        private FoodItemDetailVM foodItemDetailVM;
        private MenuItemDetailVM menuItemDetailVM;
        private CurrentOrderVM currentOrderVM;
        private OrderHistoryVM orderHistoryVM;
        private AdminSettingsVM adminSettingsVM;
        private EditCategoryVM editCategoryVM;
        private EditFoodItemVM editFoodItemVM;
        private EditAllergenVM editAllergenVM;
        public ICommand SwitchToSignInViewCommand { get; set; }
        public ICommand SwitchToSignUpViewCommand { get; set; }
        public ICommand SwitchToOptionsViewCommand { get; set; }

        public UserControl CurrentView
        {
            get
            {
                return currentView;
            }
            set
            {
                if (value != currentView)
                {
                    currentView = value;
                    OnPropertyChanged();
                }
            }
        }

        public MainWindowVM()
        {
            optionsVM = new OptionsVM();
            signInVM = new SignInVM();
            signUpVM = new SignUpVM();
            menuVisualizerVM = new MenuVisualizerVM();
            adminSettingsVM = new AdminSettingsVM();

            optionsVM.NavigateToSignInRequested += SwitchToSignInView;
            optionsVM.NavigateToSignUpRequested += SwitchToSignUpView;
            optionsVM.NavigateToMenuVisualizerRequested += SwitchToMenuVisualizerView;

            signUpVM.NavigateToOptionsRequested += SwitchToOptionsView;

            signInVM.NavigateToOptionsRequested += SwitchToOptionsView;
            signInVM.NavigateToMenuVisualizerRequested += SwitchToMenuVisualizerView;
            signInVM.NavigateToAdminSettingsRequested += SwitchToAdminSettingsView;

            menuVisualizerVM.NavigateToOptionsRequested += SwitchToOptionsView;
            menuVisualizerVM.NavigateToCategoryRequested += OnNavigateToCategoryRequested;
            //menuVisualizerVM.NavigateToFoodItemDetailRequested += OnNavigateToFoodItemDetailRequested;
           // menuVisualizerVM.NavigateToMenuItemDetailRequested += OnNavigateToMenuItemDetailRequested;
            
            menuVisualizerVM.NavigateToFoodItemDetailRequested += (foodItem) =>
            {
                foodItemDetailVM = new FoodItemDetailVM(foodItem, SwitchToMenuVisualizerView, currentOrderVM);
                CurrentView = new FoodItemDetailControl
                {
                    DataContext = foodItemDetailVM
                };
            };
            menuVisualizerVM.NavigateToMenuItemDetailRequested += (menuItem) =>
             {
                 menuItemDetailVM = new MenuItemDetailVM(menuItem, SwitchToMenuVisualizerView, currentOrderVM);
                 menuItemDetailVM.NavigateToFoodItemDetailRequested += OnNavigateToFoodItemDetailRequested;

                 CurrentView = new MenuItemDetailControl
                 {
                     DataContext = menuItemDetailVM
                 };
             };

            menuVisualizerVM.NavigateToCurrentOrderRequested += OnNavigateToCurrentOrderRequested;
            menuVisualizerVM.NavigateToOrderHistoryRequested += OnNavigateToOrderHistoryRequested;


            currentOrderVM = new CurrentOrderVM();

            currentOrderVM.NavigateBackToMenuVisualizerRequested += SwitchToMenuVisualizerView;

            orderHistoryVM = new OrderHistoryVM(SessionManager.CurrentUser);

            adminSettingsVM.ModifyCategoryRequested += OnModifyCategoryRequested;
            adminSettingsVM.ModifyFoodItemRequested += OnModifyFoodItemRequested;
            adminSettingsVM.NavigateToOptionsRequested += SwitchToOptionsView;
            adminSettingsVM.ModifyAllergenRequested += OnModifyAllergenRequested;

            CurrentView = new OptionsControl
            {
                DataContext = optionsVM
            };

           SwitchToSignInViewCommand = new RelayCommand(SwitchToSignInView);
           SwitchToOptionsViewCommand = new RelayCommand(SwitchToOptionsView);
           SwitchToSignUpViewCommand = new RelayCommand(SwitchToSignUpView);
        }

        private void SwitchToSignInView()
        {
            CurrentView = new SignInControl
            {
                DataContext = signInVM
            };
        }

        private void SwitchToSignUpView()
        {
            CurrentView = new SignUpControl
            {
                DataContext = signUpVM
            };
        }

        private void SwitchToOptionsView()
        {
            CurrentView = new OptionsControl
            {
                DataContext = optionsVM
            };
        }

        private void SwitchToAdminSettingsView()
        {
            CurrentView = new AdminSettingsControl
            {
                DataContext = adminSettingsVM
            };
        }

        private void SwitchToMenuVisualizerView()
        {
            CurrentView = new MenuVisualizerControl
            {
                DataContext = menuVisualizerVM
            };
        }

        private void OnNavigateToCategoryRequested(FoodCategory category)
        {
            foodCategoryVM = new FoodCategoryVM(category);
            foodCategoryVM.NavigateBackToMenuRequested += SwitchToMenuVisualizerView;
            foodCategoryVM.NavigateToFoodItemDetailsRequested += OnNavigateToFoodItemDetailRequested;
            foodCategoryVM.NavigateToMenuDetailsRequested += OnNavigateToMenuItemDetailRequested;
            CurrentView = new FoodCategoryControl
            {
                DataContext = foodCategoryVM
            };
        }

        private void OnNavigateToFoodItemDetailRequested(FoodItem foodItem)
        {
            foodItemDetailVM = new FoodItemDetailVM(foodItem, SwitchToFoodCategoryView, currentOrderVM);
            //    foodItemDetailVM = new FoodItemDetailVM(foodItem);
            //    foodItemDetailVM.NavigateBackToFoodCategoryRequested += SwitchToFoodCategoryView;
            CurrentView = new FoodItemDetailControl
            {
                DataContext = foodItemDetailVM
            };
        }

        private void OnNavigateToCurrentOrderRequested()
        {
            CurrentView = new CurrentOrderControl
            {
                DataContext = currentOrderVM
            };
        }


        private void OnNavigateToOrderHistoryRequested()
        {
            var user = SessionManager.CurrentUser;
            if (user != null)
            {
                orderHistoryVM = new OrderHistoryVM(user);
                orderHistoryVM.NavigateBackToMenuVisualizerRequested += SwitchToMenuVisualizerView;
                CurrentView = new OrderHistoryControl
                {
                    DataContext = orderHistoryVM
                };
            }
        }

        private void SwitchToFoodCategoryView()
        {
            CurrentView = new FoodCategoryControl
            {
                DataContext = foodCategoryVM
            };
        }

        private void OnNavigateToMenuItemDetailRequested(Models.Menu menuItem)
        {
            //menuItemDetailVM = new MenuItemDetailVM(menuItem);
            //menuItemDetailVM.NavigateBackToFoodCategoryRequested += SwitchToFoodCategoryView;
            //menuItemDetailVM.NavigateToFoodItemDetailRequested += OnNavigateToFoodItemDetailRequested;
            menuItemDetailVM = new MenuItemDetailVM(menuItem, SwitchToFoodCategoryView, currentOrderVM);
            menuItemDetailVM.NavigateToFoodItemDetailRequested += OnNavigateToFoodItemDetailRequested;

            CurrentView = new MenuItemDetailControl
            {
                DataContext = menuItemDetailVM
            };
        }

        private void OnModifyCategoryRequested(FoodCategory category)
        {
            var editCategoryVM = new EditCategoryVM(category);

            editCategoryVM.RequestClose += async (bool isOk) =>
            {
                if (isOk)
                {
                    category.FoodCategoryName = editCategoryVM.FoodCategoryName;
                    await adminSettingsVM.ModifyCategoryAsync(category); // call update method

                    await adminSettingsVM.LoadFoodCategoriesAsync();

                    SwitchToAdminSettingsView();
                }
                else
                {
                    SwitchToAdminSettingsView();
                }
            };

            CurrentView = new EditCategoryControl
            {
                DataContext = editCategoryVM
            };
        }

        private void OnModifyFoodItemRequested(FoodItem item)
        {
            var editFoodItemVM = new EditFoodItemVM(item);

            editFoodItemVM.RequestClose += async (bool isOk) =>
            {
                if (isOk)
                {
                    item.FoodItemName = editFoodItemVM.FoodItemName;
                    await adminSettingsVM.ModifyFoodItemAsync(item); 

                    await adminSettingsVM.LoadFoodItemsAsync(); // Reload food items

                    SwitchToAdminSettingsView();
                }
                else
                {
                    SwitchToAdminSettingsView();
                }
            };

            CurrentView = new EditFoodItemControl
            {
                DataContext = editFoodItemVM
            };
        }

        private void OnModifyAllergenRequested(Allergen allergen)
        {
            var editAllergenVM = new EditAllergenVM(allergen);

            editAllergenVM.RequestClose += async (bool isOk) =>
            {
                if (isOk)
                {
                    allergen.AllergenName = editAllergenVM.AllergenName;
                    await adminSettingsVM.ModifyAllergenAsync(allergen); 

                    await adminSettingsVM.LoadAllergensAsync();

                    SwitchToAdminSettingsView();
                }
                else
                {
                    SwitchToAdminSettingsView();
                }
            };

            CurrentView = new EditAllergenControl
            {
                DataContext = editAllergenVM
            };
        }


    }
}
