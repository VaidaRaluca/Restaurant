using Restaurant.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Restaurant.ViewModels
{
    public class FoodItemVM : BaseVM
    {
        public FoodItem SelectedItem { get; }

        public FoodItemVM(FoodItem item)
        {
            SelectedItem = item;
        }

        public string FoodCategoryName
        {
            get => SelectedItem?.FoodCategory?.FoodCategoryName ?? string.Empty;
            set
            {
                if (SelectedItem?.FoodCategory != null && SelectedItem.FoodCategory.FoodCategoryName != value)
                {
                    SelectedItem.FoodCategory.FoodCategoryName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string FoodItemName
        {
            get => SelectedItem.FoodItemName;
            set
            {
                if (SelectedItem.FoodItemName != value)
                {
                    SelectedItem.FoodItemName = value;
                    OnPropertyChanged();
                }
            }
        }

        public double? FoodItemPrice
        {
            get => SelectedItem.FoodItemPrice;
            set
            {
                if (SelectedItem.FoodItemPrice != value)
                {
                    SelectedItem.FoodItemPrice = value;
                    OnPropertyChanged();
                }
            }
        }

        public double? FoodItemQuantity
        {
            get => SelectedItem.FoodItemQuantity;
            set
            {
                if (SelectedItem.FoodItemQuantity != value)
                {
                    SelectedItem.FoodItemQuantity = value;
                    OnPropertyChanged();
                }
            }
        }

        public double? FoodItemTotalQuantity
        {
            get => SelectedItem.FoodItemTotalQuantity;
            set
            {
                if (SelectedItem.FoodItemTotalQuantity != value)
                {
                    SelectedItem.FoodItemTotalQuantity = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ImagePath
        {
            get => SelectedItem.ImagePath;
            set
            {
                if (SelectedItem.ImagePath != value)
                {
                    SelectedItem.ImagePath = value;
                    OnPropertyChanged();
                }
            }
        }

       // public int FoodItemID => SelectedItem.FoodItemID;
    }
}
