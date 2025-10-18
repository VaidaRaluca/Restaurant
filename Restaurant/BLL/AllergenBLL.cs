using Restaurant.DAL;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Restaurant.BLL
{
    public class AllergenBLL
    {
        private readonly AllergenDAL allergenDAL;
        public ObservableCollection<Allergen> AllergenList { get; set; } = new();

        public AllergenBLL()
        {
            allergenDAL = new AllergenDAL();
        }

        public async Task LoadAllergens()
        {
            var list = await allergenDAL.GetAllAllergensAsync();
            AllergenList = new ObservableCollection<Allergen>(list);
        }

        // CREATE
        public async Task AddAllergen(Allergen allergen)
        {
            if (allergen == null)
                throw new ArgumentNullException(nameof(allergen));

            if (string.IsNullOrWhiteSpace(allergen.AllergenName))
                throw new ArgumentException("Allergen name cannot be empty");

            if (await allergenDAL.AllergenExistsByNameAsync(allergen.AllergenName))
                throw new InvalidOperationException("Allergen already exists");

            await allergenDAL.AddAllergenAsync(allergen);
            AllergenList.Add(allergen);
        }


        // READ
        public async Task<Allergen> GetAllergenById(int id)
        {
            if (!await allergenDAL.AllergenExistsByIdAsync(id))
                throw new InvalidOperationException("Allergen doesn't exist");

            return await allergenDAL.GetAllergenByIdAsync(id);
        }

        public async Task<List<Allergen>> GetAllAllergens()
        {
            return await allergenDAL.GetAllAllergensAsync();
        }

        // UPDATE
        public async Task UpdateAllergen(Allergen allergen)
        {
            if (!await allergenDAL.AllergenExistsByIdAsync(allergen.AllergenID))
                throw new InvalidOperationException("Allergen doesn't exist");
            await allergenDAL.UpdateAllergenAsync(allergen);
        }

        // DELETE
        public async Task DeleteAllergen(Allergen allergen)
        {
            if (!await allergenDAL.AllergenExistsByIdAsync(allergen.AllergenID))
                throw new InvalidOperationException("Allergen doesn't exist");
            await allergenDAL.DeleteAllergenAsync(allergen);
            AllergenList.Remove(allergen);
        }
    }
}
