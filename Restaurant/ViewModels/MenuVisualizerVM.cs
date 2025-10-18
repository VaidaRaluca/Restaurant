using Restaurant.BLL;
using Restaurant.Commands;
using Restaurant.DAL;
using Restaurant.Helpers;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Restaurant.ViewModels
{
    public class MenuVisualizerVM : BaseVM
    {
        private readonly FoodCategoryBLL foodCategoryBLL;
        private readonly FoodItemBLL foodItemBLL;
        private readonly MenuBLL menuBLL;
        public ICommand NavigateBackCommand { get; }
        public ICommand NavigateToCategoryCommand { get; }

        public event Action NavigateToOptionsRequested = delegate { };

        public event Action<FoodCategory> NavigateToCategoryRequested = delegate { };

        private ObservableCollection<FoodCategory> foodCategories;
        public ObservableCollection<FoodCategory> FoodCategories
        {
            get => foodCategories;
            set
            {
                foodCategories = value;
                OnPropertyChanged();
            }
        }

        public bool IsClientLoggedIn => SessionManager.CurrentUser?.Role.RoleType == RoleType.Client; //client
        public bool IsAdminLoggedIn => SessionManager.CurrentUser?.Role.RoleType == RoleType.Admin; //admin


        public MenuVisualizerVM()
        {
            foodCategoryBLL = new FoodCategoryBLL();
            foodItemBLL = new FoodItemBLL();
            menuBLL = new MenuBLL();

            NavigateBackCommand = new RelayCommand(() => NavigateToOptionsRequested?.Invoke());
            NavigateToCategoryCommand = new RelayCommand(param =>
            {
                if (param is FoodCategory category)
                {
                    NavigateToCategoryRequested?.Invoke(category);
                }
            });
            _ = LoadCategories();

            SearchResults = new ObservableCollection<SearchResultItem>();

            NavigateToCurrentOrderCommand = new RelayCommand(() => NavigateToCurrentOrderRequested?.Invoke());

            NavigateToOrderHistoryCommand = new RelayCommand(() => NavigateToOrderHistoryRequested?.Invoke());

        }

        private async Task LoadCategories()
        {
            await foodCategoryBLL.LoadCategories();
            FoodCategories = foodCategoryBLL.FoodCategoryList;
        }

        public void RefreshAuthStatus()
        {
            OnPropertyChanged(nameof(IsClientLoggedIn));
            OnPropertyChanged(nameof(IsAdminLoggedIn));
        }

        public event Action<FoodItem> NavigateToFoodItemDetailRequested = delegate { };
        public event Action<Menu> NavigateToMenuItemDetailRequested = delegate { };


        private string searchText;
        public string SearchText
        {
            get => searchText;
            set
            {
                if (searchText != value)
                {
                    searchText = value;
                    OnPropertyChanged();
                    _ = UpdateSearchResultsAsync(searchText);
                }
            }
        }

        private ObservableCollection<SearchResultItem> searchResults;
        public ObservableCollection<SearchResultItem> SearchResults
        {
            get => searchResults;
            set
            {
                searchResults = value;
                OnPropertyChanged();
            }
        }

        private bool isSearchResultsVisible;
        public bool IsSearchResultsVisible
        {
            get => isSearchResultsVisible;
            set
            {
                isSearchResultsVisible = value;
                OnPropertyChanged();
            }
        }

        private SearchResultItem selectedSearchResult;
        public SearchResultItem SelectedSearchResult
        {
            get => selectedSearchResult;
            set
            {
                selectedSearchResult = value;
                OnPropertyChanged();
                if (selectedSearchResult != null)
                {
                    HandleSearchSelection(selectedSearchResult);
                }
            }
        }

        private async Task UpdateSearchResultsAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                SearchResults.Clear();
                IsSearchResultsVisible = false;
                return;
            }

            // Ensure categories loaded
            if (FoodCategories == null || FoodCategories.Count == 0)
                await LoadCategories();

            var results = new List<SearchResultItem>();

            // Search categories by name
            results.AddRange(FoodCategories
                .Where(c => c.FoodCategoryName.Contains(query, StringComparison.OrdinalIgnoreCase))
                .Select(c => new SearchResultItem
                {
                    ResultType = SearchResultItem.ResultTypeEnum.FoodCategory,
                    DisplayName = $"Category: {c.FoodCategoryName}",
                    FoodCategory = c
                }));

            // Load all food items and menus (cache if needed)
            var allFoodItems = new List<FoodItem>();
            var allMenus = new List<Menu>();

            foreach (var category in FoodCategories)
            {
                var items = await foodItemBLL.GetItemsByCategoryId(category.FoodCategoryID);
                var menus = await menuBLL.GetMenusByCategoryId(category.FoodCategoryID);

                allFoodItems.AddRange(items);
                allMenus.AddRange(menus);
            }

            // Search food items
            results.AddRange(allFoodItems
                .Where(fi => fi.FoodItemName.Contains(query, StringComparison.OrdinalIgnoreCase))
                .Select(fi => new SearchResultItem
                {
                    ResultType = SearchResultItem.ResultTypeEnum.FoodItem,
                    DisplayName = $"Food: {fi.FoodItemName}",
                    FoodItem = fi
                }));

            // Search menus
            results.AddRange(allMenus
                .Where(m => m.MenuName.Contains(query, StringComparison.OrdinalIgnoreCase))
                .Select(m => new SearchResultItem
                {
                    ResultType = SearchResultItem.ResultTypeEnum.Menu,
                    DisplayName = $"Menu: {m.MenuName}",
                    Menu = m
                }));

            SearchResults = new ObservableCollection<SearchResultItem>(results);
            IsSearchResultsVisible = SearchResults.Any();
        }

        // Called when user picks an item in the dropdown
        private void HandleSearchSelection(SearchResultItem selectedItem)
        {
            switch (selectedItem.ResultType)
            {
                case SearchResultItem.ResultTypeEnum.FoodCategory:
                    NavigateToCategoryRequested?.Invoke(selectedItem.FoodCategory);
                    break;
                case SearchResultItem.ResultTypeEnum.FoodItem:
                    NavigateToFoodItemDetailRequested?.Invoke(selectedItem.FoodItem);
                    break;
                case SearchResultItem.ResultTypeEnum.Menu:
                    NavigateToMenuItemDetailRequested?.Invoke(selectedItem.Menu);
                    break;
            }

            // Clear search input and hide results after navigation
            SearchText = string.Empty;
            SearchResults.Clear();
            IsSearchResultsVisible = false;
        }

        public event Action NavigateToCurrentOrderRequested = delegate { };
        public ICommand NavigateToCurrentOrderCommand { get; }

        public event Action NavigateToOrderHistoryRequested = delegate { };
        public ICommand NavigateToOrderHistoryCommand { get; }

    }
}
