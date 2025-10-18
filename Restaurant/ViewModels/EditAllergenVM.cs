using Restaurant.Commands;
using Restaurant.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Restaurant.ViewModels
{
    public class EditAllergenVM : BaseVM
    {
        private string allergenName;
        public string AllergenName
        {
            get => allergenName;
            set
            {
                if (allergenName != value)
                {
                    allergenName = value;
                    OnPropertyChanged();
                }
            }
        }
        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }

        public event Action<bool> RequestClose = delegate { };
        public Allergen OriginalAllergen { get; }

        public EditAllergenVM(Allergen allergen)
        {
            OriginalAllergen = allergen;
            AllergenName = allergen.AllergenName;
            OkCommand = new RelayCommand(OnOk);
            CancelCommand = new RelayCommand(OnCancel);
        }
        private void OnOk()
        {
            if (string.IsNullOrWhiteSpace(AllergenName))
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
