using Microsoft.Win32;
using Restaurant.BLL;
using Restaurant.Commands;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace Restaurant.ViewModels
{
    public class AdminSettingsVM : BaseVM
    {
        private readonly FoodCategoryBLL categoryBLL = new FoodCategoryBLL();
        public ObservableCollection<FoodCategoryVM> FoodCategories { get; private set; } = new();

        private string selectedSection;
        public string SelectedSection
        {
            get => selectedSection;
            set
            {
                selectedSection = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFoodCategoriesSelected));
                OnPropertyChanged(nameof(IsFoodItemsSelected));
                OnPropertyChanged(nameof(IsMenusSelected));
                OnPropertyChanged(nameof(IsAllergensSelected));
                OnPropertyChanged(nameof(IsOrdersSelected));
                _ = LoadSectionAsync();

            }
        }

        public ICommand DeleteCategoryCommand { get; }
        public ICommand ModifyCategoryCommand { get; }


        private string newCategoryName;
        public string NewCategoryName
        {
            get => newCategoryName;
            set
            {
                newCategoryName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanAddCategory));
            }
        }

        private string newCategoryImagePath;
        public string NewCategoryImagePath
        {
            get => newCategoryImagePath;
            set
            {
                newCategoryImagePath = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanAddCategory));
            }
        }
        public bool CanAddCategory => !string.IsNullOrWhiteSpace(NewCategoryName);

        public ICommand BrowseImageCommand { get; }
        public ICommand AddCategoryCommand { get; }


        public ICommand ShowFoodCategoriesCommand { get; }
        public event Action<FoodCategory> ModifyCategoryRequested;

        public ICommand NavigateBackCommand { get; }

        public event Action NavigateToOptionsRequested = delegate { };
        public AdminSettingsVM()
        {
            NavigateBackCommand = new RelayCommand(() => NavigateToOptionsRequested?.Invoke());

            BrowseImageCommand = new RelayCommand(() =>
            {
                var dlg = new OpenFileDialog();
                dlg.Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|All files (*.*)|*.*";

                if (dlg.ShowDialog() == true)
                {
                    NewCategoryImagePath = dlg.FileName;
                }
            });
            AddCategoryCommand = new RelayCommand(async () =>
            {
                var newCategory = new FoodCategory
                {
                    FoodCategoryName = NewCategoryName.Trim(),
                    ImagePath = NewCategoryImagePath ?? ""
                };

                await categoryBLL.AddCategory(newCategory);
                await LoadFoodCategoriesAsync();

                NewCategoryName = "";
                NewCategoryImagePath = "";

            }, () => CanAddCategory);
            ShowFoodCategoriesCommand = new RelayCommand(() =>
            {
                SelectedSection = "FoodCategories";
            });
            DeleteCategoryCommand = new RelayCommand(async param =>
            {
                if (param is FoodCategory category)
                    await DeleteCategoryAsync(category);
            });
            ModifyCategoryCommand = new RelayCommand(async param =>
            {
                if (param is FoodCategory category)
                    ModifyCategoryRequested?.Invoke(category);
            });

            ShowFoodItemsCommand = new RelayCommand(() =>
            {
                SelectedSection = "FoodItems";
            });
            DeleteFoodItemCommand = new RelayCommand(async param =>
            {
                if (param is FoodItem item)
                    await DeleteFoodItemAsync(item);
            });
            ModifyFoodItemCommand = new RelayCommand(async param =>
            {
                if (param is FoodItem item)
                    ModifyFoodItemRequested?.Invoke(item);
            });

            BrowseItemImageCommand = new RelayCommand(() =>
            {
                var dlg = new OpenFileDialog();
                dlg.Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|All files (*.*)|*.*";
                if (dlg.ShowDialog() == true)
                {
                    NewItemImagePath = dlg.FileName;
                }
            });
            AddItemCommand = new RelayCommand(async () =>
            {
                var category = SelectedCategoryForNewItem?.SelectedCategory;

                if (category == null)
                    return; // Or handle no category selected

                var newItem = new FoodItem
                {
                    FoodItemName = NewItemName.Trim(),
                    FoodItemPrice = NewItemPrice.Value,
                    FoodItemQuantity = NewItemQuantity,
                    FoodItemTotalQuantity = NewItemTotalQuantity,
                    FoodCategoryID = category.FoodCategoryID,
                    ImagePath = NewItemImagePath ?? ""
                };

                if (SelectedAllergenForNewItem != null)
                {
                    newItem.FoodItemAllergens = new List<FoodItemAllergen>
                    {
                       new FoodItemAllergen
                        {
                       AllergenID = SelectedAllergenForNewItem.SelectedAllergen.AllergenID,
                          FoodItem = newItem
                        }
                        };
                }


                await itemBLL.AddItem(newItem);
                await LoadFoodItemsAsync();

                NewItemName = "";
                NewItemPrice = null;
                NewItemQuantity = null;
                NewItemTotalQuantity = null;
                selectedAllergenForNewItem = null;
                NewItemImagePath = "";
                SelectedCategoryForNewItem = null;
            }, () => CanAddItem);


            ShowMenusCommand = new RelayCommand(() => SelectedSection = "Menus");

            ShowAllergensCommand = new RelayCommand(() => SelectedSection = "Allergens");
            DeleteAllergenCommand = new RelayCommand(async param =>
            {
                if (param is Allergen alg)
                    await DeleteAllergenAsync(alg);
            });
            ModifyAllergenCommand = new RelayCommand(async param =>
            {
                if (param is Allergen alg)
                    ModifyAllergenRequested?.Invoke(alg);
            });

            AddAllergenCommand = new RelayCommand(async () =>
            {
                var newAllergen = new Allergen
                {
                    AllergenName = NewAllergenName.Trim()
                };

                await allergenBLL.AddAllergen(newAllergen);
                await LoadAllergensAsync();

                NewAllergenName = "";
            }, () => CanAddAllergen);

            ShowOrdersCommand = new RelayCommand(() => SelectedSection = "Orders");

            UpdateOrderStatusCommand = new RelayCommand(async () =>
            {
                if (SelectedOrder == null)
                    return;

                var currentStatus = SelectedOrder.Status;

                Order.OrderStatus newStatus;

                switch (currentStatus)
                {
                    case Order.OrderStatus.Registered:
                        newStatus = Order.OrderStatus.Preparing;
                        break;
                    case Order.OrderStatus.Preparing:
                        newStatus = Order.OrderStatus.Delivering;
                        break;
                    case Order.OrderStatus.Delivering:
                        newStatus = Order.OrderStatus.Delivered;
                        break;
                    default:
                        newStatus = Order.OrderStatus.Registered;
                        break;
                }

                SelectedOrder.UpdateStatus(newStatus);

                await orderBLL.UpdateOrder(SelectedOrder.Model);

                SelectedOrder.Refresh();

            }, () => SelectedOrder != null );



        }
        public bool IsFoodCategoriesSelected => SelectedSection == "FoodCategories";

        private async Task LoadSectionAsync()
        {
            if (SelectedSection == "FoodCategories")
            {
                await LoadFoodCategoriesAsync();
            }
            else if (SelectedSection == "FoodItems")
            {
                await LoadFoodItemsAsync();
                await LoadAllergensAsync();
                await LoadFoodCategoriesAsync();
            }
            else if (SelectedSection == "Menus")
            {
                await LoadMenusAsync();
            }
            else if (SelectedSection == "Allergens")
            {
                await LoadAllergensAsync();
            }
            else if (SelectedSection == "Orders")
            {
                await LoadOrdersAsync();
            }
        }

        public async Task LoadFoodCategoriesAsync()
        {
            await categoryBLL.LoadCategories();
            FoodCategories.Clear();
            foreach (var cat in categoryBLL.FoodCategoryList)
            {
                FoodCategories.Add(new FoodCategoryVM(cat));
            }

        }


        private async Task DeleteCategoryAsync(FoodCategory category)
        {
            if (category == null) return;

            await categoryBLL.DeleteCategory(category);

            var vmToRemove = FoodCategories.FirstOrDefault(vm => vm.SelectedCategory == category);
            if (vmToRemove != null)
                FoodCategories.Remove(vmToRemove);


        }

        public async Task ModifyCategoryAsync(FoodCategory category)
        {
            if (category == null) return;
            await categoryBLL.UpdateCategory(category);
        }


        private readonly FoodItemBLL itemBLL = new FoodItemBLL();
        private readonly AllergenBLL allergenBLL = new AllergenBLL();
        public ObservableCollection<AllergenVM> Allergens { get; private set; } = new();

        public ObservableCollection<FoodItemVM> FoodItems { get; private set; } = new();

        public ICommand DeleteFoodItemCommand { get; }
        public ICommand ModifyFoodItemCommand { get; }
        public ICommand ShowFoodItemsCommand { get; }
        public event Action<FoodItem> ModifyFoodItemRequested;
        public bool IsFoodItemsSelected => SelectedSection == "FoodItems";

        public async Task LoadFoodItemsAsync()
        {
            await itemBLL.LoadAllItems();

            FoodItems.Clear();

            IEnumerable<FoodItem> filteredItems = ShowOnlyLowQuantityItems
                ? itemBLL.FoodItemList.Where(it => it.FoodItemTotalQuantity < 2)
                : itemBLL.FoodItemList;

            foreach (var it in filteredItems)
            {
                FoodItems.Add(new FoodItemVM(it));
            }
        }



        public async Task ModifyFoodItemAsync(FoodItem item)
        {
            if (item == null) return;
            await itemBLL.UpdateItem(item);
        }

        private async Task DeleteFoodItemAsync(FoodItem item)
        {
            if (item == null) return;

            await itemBLL.DeleteItem(item);

            var vmToRemove = FoodItems.FirstOrDefault(vm => vm.SelectedItem == item);
            if (vmToRemove != null)
                FoodItems.Remove(vmToRemove);


        }
        public ICommand AddItemCommand { get; }
        public ICommand BrowseItemImageCommand { get; }
        public bool CanAddItem =>
             !string.IsNullOrWhiteSpace(NewItemName)
             && SelectedCategoryForNewItem != null && selectedAllergenForNewItem != null
                && NewItemPrice.HasValue;


        private string newItemName;
        public string NewItemName
        {
            get => newItemName;
            set { newItemName = value; OnPropertyChanged(); OnPropertyChanged(nameof(CanAddItem)); }
        }

        private double? newItemPrice;
        public double? NewItemPrice
        {
            get => newItemPrice;
            set { newItemPrice = value; OnPropertyChanged(); OnPropertyChanged(nameof(CanAddItem)); }
        }

        private double? newItemQuantity;
        public double? NewItemQuantity
        {
            get => newItemQuantity;
            set { newItemQuantity = value; OnPropertyChanged(); }
        }

        private double? newItemTotalQuantity;
        public double? NewItemTotalQuantity
        {
            get => newItemTotalQuantity;
            set { newItemTotalQuantity = value; OnPropertyChanged(); }
        }

        private AllergenVM selectedAllergenForNewItem;
        public AllergenVM SelectedAllergenForNewItem
        {
            get => selectedAllergenForNewItem;
            set
            {
                selectedAllergenForNewItem = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanAddItem));


            }
        }

        private string newItemImagePath;
        public string NewItemImagePath
        {
            get => newItemImagePath;
            set { newItemImagePath = value; OnPropertyChanged(); }
        }

        private FoodCategoryVM selectedCategoryForNewItem;
        public FoodCategoryVM SelectedCategoryForNewItem
        {
            get => selectedCategoryForNewItem;
            set
            {
                selectedCategoryForNewItem = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanAddItem));


            }
        }

        public async Task LoadAllergensAsync()
        {
            await allergenBLL.LoadAllergens();
            Allergens.Clear();
            foreach (var al in allergenBLL.AllergenList)
            {
                Allergens.Add(new AllergenVM(al));
            }
        }

        private readonly MenuBLL menuBLL = new MenuBLL();
        public ObservableCollection<MenuVM> Menus { get; private set; } = new();
        public ICommand ShowMenusCommand { get; }

        public bool IsMenusSelected => SelectedSection == "Menus";

        public async Task LoadMenusAsync()
        {
            await menuBLL.LoadMenus();
            Menus.Clear();

            foreach (var menu in menuBLL.MenuList)
            {
                Menus.Add(new MenuVM(menu));
            }
        }

        public ICommand ShowAllergensCommand { get; }

        public bool IsAllergensSelected => SelectedSection == "Allergens";

        public ICommand DeleteAllergenCommand { get; }
        public ICommand ModifyAllergenCommand { get; }


        private string newAllergenName;
        public string NewAllergenName
        {
            get => newAllergenName;
            set
            {
                if (newAllergenName != value)
                {
                    newAllergenName = value;
                    OnPropertyChanged(nameof(NewAllergenName));
                    OnPropertyChanged(nameof(CanAddAllergen));
                }
            }
        }
        public bool CanAddAllergen => !string.IsNullOrWhiteSpace(NewAllergenName);

        public ICommand AddAllergenCommand { get; }

        public event Action<Allergen> ModifyAllergenRequested;

        public async Task ModifyAllergenAsync(Allergen item)
        {
            if (item == null) return;
            await allergenBLL.UpdateAllergen(item);
        }

        private async Task DeleteAllergenAsync(Allergen item)
        {
            if (item == null) return;

            await allergenBLL.DeleteAllergen(item);

            var vmToRemove = Allergens.FirstOrDefault(vm => vm.SelectedAllergen == item);
            if (vmToRemove != null)
                Allergens.Remove(vmToRemove);
        }

        private readonly OrderBLL orderBLL = new OrderBLL();
        public ObservableCollection<OrderVM> Orders { get; private set; } = new();

        public bool IsOrdersSelected => SelectedSection == "Orders";

        public ICommand ShowOrdersCommand { get; }
        private bool sortByCreatedAtDescending = false;
        public bool SortByCreatedAtDescending
        {
            get => sortByCreatedAtDescending;
            set
            {
                if (sortByCreatedAtDescending != value)
                {
                    sortByCreatedAtDescending = value;
                    OnPropertyChanged();
                    _ = LoadOrdersAsync(); // Reload orders on sorting change
                }
            }
        }

        public async Task LoadOrdersAsync()
        {
            await orderBLL.LoadOrders();

            Orders.Clear();

            IEnumerable<Order> filteredOrders = orderBLL.OrderList;

            if (ShowOnlyActiveOrders)
            {
                filteredOrders = filteredOrders.Where(o =>
                    o.Status == Order.OrderStatus.Registered
                    || o.Status == Order.OrderStatus.Preparing
                    || o.Status == Order.OrderStatus.Delivering);
            }

            if (SortByCreatedAtDescending)
            {
                filteredOrders = filteredOrders.OrderByDescending(o => o.CreatedAt);
            }
            else
            {
                filteredOrders = filteredOrders.OrderBy(o => o.CreatedAt);
            }

            foreach (var order in filteredOrders)
            {
                var orderVM = new OrderVM(order);
                Orders.Add(orderVM);
            }
        }

        private bool showOnlyActiveOrders = false;
        public bool ShowOnlyActiveOrders
        {
            get => showOnlyActiveOrders;
            set
            {
                if (showOnlyActiveOrders != value)
                {
                    showOnlyActiveOrders = value;
                    OnPropertyChanged();
                    _ = LoadOrdersAsync(); // Reload orders on filter change
                }
            }
        }
        public ICommand UpdateOrderStatusCommand { get; }
        private OrderVM selectedOrder;
        public OrderVM SelectedOrder
        {
            get => selectedOrder;
            set
            {
                selectedOrder = value;
                OnPropertyChanged();
                ((RelayCommand)UpdateOrderStatusCommand).RaiseCanExecuteChanged();
            }
        }
        public ObservableCollection<Order.OrderStatus> StatusOptions { get; } =
    new ObservableCollection<Order.OrderStatus>(
        Enum.GetValues(typeof(Order.OrderStatus)).Cast<Order.OrderStatus>());

        private bool showOnlyLowQuantityItems;
        public bool ShowOnlyLowQuantityItems
        {
            get => showOnlyLowQuantityItems;
            set
            {
                if (showOnlyLowQuantityItems != value)
                {
                    showOnlyLowQuantityItems = value;
                    OnPropertyChanged();
                    _ = LoadFoodItemsAsync();
                }
            }
        }


    }
}
