using Restaurant.BLL;
using Restaurant.Commands;
using Restaurant.Models;
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Restaurant.ViewModels
{
    public class EditFoodItemVM : BaseVM
    {
        private readonly FoodCategoryBLL categoryBLL = new FoodCategoryBLL();
        private readonly AllergenBLL allergenBLL = new AllergenBLL();

        public ObservableCollection<FoodCategory> FoodCategories { get; } = new ObservableCollection<FoodCategory>();
        public ObservableCollection<Allergen> Allergens { get; } = new ObservableCollection<Allergen>();

        // Editable fields as properties
        private string foodItemName;
        private FoodCategory selectedCategory;
        private double? foodItemPrice;
        private double? foodItemQuantity;
        private double? foodItemTotalQuantity;
        private Allergen selectedAllergen;
        private string imagePath;

        // Commands
        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand BrowseImageCommand { get; }

        public event Action<bool> RequestClose = delegate { };

        public FoodItem OriginalFoodItem { get; }
        public async Task LoadDataAsync()
        {
            await categoryBLL.LoadCategories();
            FoodCategories.Clear();
            foreach (var category in categoryBLL.FoodCategoryList)
            {
                FoodCategories.Add(category);
            }

            await allergenBLL.LoadAllergens();
            Allergens.Clear();
            foreach (var allergen in allergenBLL.AllergenList)
            {
                Allergens.Add(allergen);
            }
        }

        public EditFoodItemVM(FoodItem item)
        {
            OriginalFoodItem = item;

            // Initialize editable fields from original item
            FoodItemName = item.FoodItemName;
            SelectedCategory = item.FoodCategory;
            FoodItemPrice = item.FoodItemPrice;
            FoodItemQuantity = item.FoodItemQuantity;
            FoodItemTotalQuantity = item.FoodItemTotalQuantity;
            SelectedAllergen = item.FoodItemAllergens?.Count > 0 ? item.FoodItemAllergens[0].Allergen : null;
            ImagePath = item.ImagePath;

            OkCommand = new RelayCommand(OnOk);
            CancelCommand = new RelayCommand(OnCancel);
            BrowseImageCommand = new RelayCommand(OnBrowseImage);
        }


        // Properties with OnPropertyChanged for binding

        public string FoodItemName
        {
            get => foodItemName;
            set { foodItemName = value; OnPropertyChanged(); }
        }

        public FoodCategory SelectedCategory
        {
            get => selectedCategory;
            set { selectedCategory = value; OnPropertyChanged(); }
        }

        public double? FoodItemPrice
        {
            get => foodItemPrice;
            set { foodItemPrice = value; OnPropertyChanged(); }
        }

        public double? FoodItemQuantity
        {
            get => foodItemQuantity;
            set { foodItemQuantity = value; OnPropertyChanged(); }
        }

        public double? FoodItemTotalQuantity
        {
            get => foodItemTotalQuantity;
            set { foodItemTotalQuantity = value; OnPropertyChanged(); }
        }

        public Allergen SelectedAllergen
        {
            get => selectedAllergen;
            set { selectedAllergen = value; OnPropertyChanged(); }
        }

        public string ImagePath
        {
            get => imagePath;
            set { imagePath = value; OnPropertyChanged(); }
        }

        // Command handlers
        private void OnOk()
        {
            if (string.IsNullOrWhiteSpace(FoodItemName))
            {
                System.Windows.MessageBox.Show("Item name cannot be empty.", "Validation Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }
            if (SelectedCategory == null)
            {
                System.Windows.MessageBox.Show("Category must be selected.", "Validation Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            // Apply changes to original item
            OriginalFoodItem.FoodItemName = FoodItemName;
            OriginalFoodItem.FoodCategory = SelectedCategory;
            OriginalFoodItem.FoodItemPrice = FoodItemPrice;
            OriginalFoodItem.FoodItemQuantity = FoodItemQuantity;
            OriginalFoodItem.FoodItemTotalQuantity = FoodItemTotalQuantity;
            OriginalFoodItem.ImagePath = ImagePath;

            // Update allergens (simplified: clear and add selected)
            OriginalFoodItem.FoodItemAllergens?.Clear();
            if (SelectedAllergen != null)
            {
                OriginalFoodItem.FoodItemAllergens = new System.Collections.Generic.List<FoodItemAllergen>
                {
                    new FoodItemAllergen
                    {
                        AllergenID = SelectedAllergen.AllergenID,
                        Allergen = SelectedAllergen,
                        FoodItemID = OriginalFoodItem.FoodItemID,
                        FoodItem = OriginalFoodItem
                    }
                };
            }

            RequestClose(true);
        }

        private void OnCancel()
        {
            RequestClose(false);
        }

        private void OnBrowseImage()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|All files (*.*)|*.*";
            if (dlg.ShowDialog() == true)
            {
                ImagePath = dlg.FileName;
            }
        }
    }
}
