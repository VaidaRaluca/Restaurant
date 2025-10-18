using Microsoft.EntityFrameworkCore;
using Restaurant.Context;
using Restaurant.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Restaurant.DAL
{
    public class AllergenDAL
    {
        private readonly RestaurantDBContext context;

        public AllergenDAL()
        {
            context = new RestaurantDBContext();
        }

        //public async Task<List<Allergen>> GetAllAllergensAsync() // this
        //{
        //    return await context.Allergens
        //        .Include(a => a.FoodItemAllergens)
        //        .ThenInclude(fia => fia.FoodItem)
        //        .ToListAsync();
        //}

        public async Task<List<Allergen>> GetAllAllergensAsync() //stored
        {
            var allergens = new List<Allergen>();

            using (var connection = context.Database.GetDbConnection())
            {
                await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "GetAllAllergensWithFoodItems";
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        Allergen? currentAllergen = null;
                        int? lastAllergenId = null;

                        while (await reader.ReadAsync())
                        {
                            var allergenId = reader.GetInt32(reader.GetOrdinal("AllergenID"));

                            // New Allergen detected - create and add to list
                            if (lastAllergenId == null || allergenId != lastAllergenId)
                            {
                                currentAllergen = new Allergen
                                {
                                    AllergenID = allergenId,
                                    AllergenName = reader.GetString(reader.GetOrdinal("AllergenName")),
                                    FoodItemAllergens = new List<FoodItemAllergen>()
                                };

                                allergens.Add(currentAllergen);
                                lastAllergenId = allergenId;
                            }

                            // If there's a related FoodItem (not null), add it to the current allergen's FoodItemAllergens
                            if (!reader.IsDBNull(reader.GetOrdinal("FoodItemID")))
                            {
                                var foodItem = new FoodItem
                                {
                                    FoodItemID = reader.GetInt32(reader.GetOrdinal("FoodItemID")),
                                    FoodItemName = reader.GetString(reader.GetOrdinal("FoodItemName")),
                                    FoodCategoryID = reader.GetInt32(reader.GetOrdinal("FoodCategoryID")),
                                    FoodItemPrice = reader.IsDBNull(reader.GetOrdinal("FoodItemPrice")) ? null : reader.GetDouble(reader.GetOrdinal("FoodItemPrice")),
                                    FoodItemQuantity = reader.IsDBNull(reader.GetOrdinal("FoodItemQuantity")) ? null : reader.GetDouble(reader.GetOrdinal("FoodItemQuantity")),
                                    FoodItemTotalQuantity = reader.IsDBNull(reader.GetOrdinal("FoodItemTotalQuantity")) ? null : reader.GetDouble(reader.GetOrdinal("FoodItemTotalQuantity")),
                                    ImagePath = reader.GetString(reader.GetOrdinal("ImagePath"))
                                };

                                currentAllergen.FoodItemAllergens.Add(new FoodItemAllergen
                                {
                                    AllergenID = currentAllergen.AllergenID,
                                    FoodItemID = foodItem.FoodItemID,
                                    FoodItem = foodItem
                                });
                            }
                        }
                    }
                }
            }

            return allergens;
        }

        public async Task<Allergen> GetAllergenByIdAsync(int id)
        {
            return await context.Allergens
                .Include(a => a.FoodItemAllergens)
                .ThenInclude(fia => fia.FoodItem)
                .FirstOrDefaultAsync(a => a.AllergenID == id);
        }
        //public async Task<Allergen> GetAllergenByNameAsync(string name)
        //{
        //    return await context.Allergens
        //        .Include(a => a.FoodItemAllergens)
        //        .ThenInclude(fia => fia.FoodItem)
        //        .FirstOrDefaultAsync(a => a.AllergenName == name);
        //}

        public async Task<Allergen?> GetAllergenByNameAsync(string name) // Stored
        {
            var result = new List<Allergen>();

            using (var connection = context.Database.GetDbConnection())
            {
                await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "GetAllergenWithFoodItemsByName";
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    var param = command.CreateParameter();
                    param.ParameterName = "@Name";
                    param.Value = name;
                    command.Parameters.Add(param);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        Allergen? allergen = null;
                        var foodItemAllergens = new List<FoodItemAllergen>();

                        while (await reader.ReadAsync())
                        {
                            if (allergen == null)
                            {
                                allergen = new Allergen
                                {
                                    AllergenID = reader.GetInt32(reader.GetOrdinal("AllergenID")),
                                    AllergenName = reader.GetString(reader.GetOrdinal("AllergenName")),
                                    FoodItemAllergens = new List<FoodItemAllergen>()
                                };
                            }

                            if (!reader.IsDBNull(reader.GetOrdinal("FoodItemID")))
                            {
                                var foodItem = new FoodItem
                                {
                                    FoodItemID = reader.GetInt32(reader.GetOrdinal("FoodItemID")),
                                    FoodItemName = reader.GetString(reader.GetOrdinal("FoodItemName")),
                                    FoodCategoryID = reader.GetInt32(reader.GetOrdinal("FoodCategoryID")),
                                    FoodItemPrice = reader.IsDBNull(reader.GetOrdinal("FoodItemPrice")) ? null : reader.GetDouble(reader.GetOrdinal("FoodItemPrice")),
                                    FoodItemQuantity = reader.IsDBNull(reader.GetOrdinal("FoodItemQuantity")) ? null : reader.GetDouble(reader.GetOrdinal("FoodItemQuantity")),
                                    FoodItemTotalQuantity = reader.IsDBNull(reader.GetOrdinal("FoodItemTotalQuantity")) ? null : reader.GetDouble(reader.GetOrdinal("FoodItemTotalQuantity")),
                                    ImagePath = reader.GetString(reader.GetOrdinal("ImagePath"))
                                };

                                allergen.FoodItemAllergens.Add(new FoodItemAllergen
                                {
                                    FoodItemID = foodItem.FoodItemID,
                                    AllergenID = allergen.AllergenID,
                                    FoodItem = foodItem
                                });
                            }
                        }

                        return allergen;
                    }
                }
            }
        }



        public async Task<bool> AllergenExistsByIdAsync(int id)
        {
            return await context.Allergens.AnyAsync(a => a.AllergenID == id);
        }

        public async Task<bool> AllergenExistsByNameAsync(string name)
        {
            return await context.Allergens.AnyAsync(a => a.AllergenName == name);
        }

        public async Task AddAllergenAsync(Allergen allergen)
        {
            await context.Allergens.AddAsync(allergen);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAllergenAsync(Allergen allergen)
        {
            context.Allergens.Update(allergen);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAllergenAsync(Allergen allergen)
        {
            context.Allergens.Remove(allergen);
            await context.SaveChangesAsync();
        }
    }
}
