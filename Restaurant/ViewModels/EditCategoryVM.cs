using Restaurant.Commands;
using Restaurant.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Restaurant.ViewModels
{
    public class EditCategoryVM : BaseVM
    {
        private string foodCategoryName;
        public string FoodCategoryName
        {
            get => foodCategoryName;
            set
            {
                if (foodCategoryName != value)
                {
                    foodCategoryName = value;
                    OnPropertyChanged();
                }
            }
        }
        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }

        public event Action<bool> RequestClose = delegate { };
        public FoodCategory OriginalCategory { get; }

        public EditCategoryVM(FoodCategory category)
        {
            OriginalCategory = category;
            FoodCategoryName = category.FoodCategoryName;
            OkCommand = new RelayCommand(OnOk);
            CancelCommand = new RelayCommand(OnCancel);
        }
        private void OnOk()
        {
            if (string.IsNullOrWhiteSpace(FoodCategoryName))
            {
                System.Windows.MessageBox.Show("Category name cannot be empty.", "Validation Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }
            RequestClose(true);
        }

        private void OnCancel()
        {
            RequestClose(false);
        }
    }
}
