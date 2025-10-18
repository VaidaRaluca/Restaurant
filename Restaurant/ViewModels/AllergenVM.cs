using Restaurant.Models;

namespace Restaurant.ViewModels
{
    public class AllergenVM : BaseVM
    {
        public Allergen SelectedAllergen { get; }

        public AllergenVM(Allergen allergen)
        {
            SelectedAllergen = allergen;
        }

        public string AllergenName
        {
            get => SelectedAllergen?.AllergenName;
            set
            {
                if (SelectedAllergen != null && SelectedAllergen.AllergenName != value)
                {
                    SelectedAllergen.AllergenName = value;
                    OnPropertyChanged();
                }
            }
        }

        public int AllergenID => SelectedAllergen.AllergenID;
    }
}
