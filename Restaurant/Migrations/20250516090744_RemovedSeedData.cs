using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class RemovedSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Allergens",
                keyColumn: "AllergenID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Allergens",
                keyColumn: "AllergenID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "FoodItemAllergens",
                keyColumns: new[] { "AllergenID", "FoodItemID" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "FoodItemAllergens",
                keyColumns: new[] { "AllergenID", "FoodItemID" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "FoodItemAllergens",
                keyColumns: new[] { "AllergenID", "FoodItemID" },
                keyValues: new object[] { 2, 3 });

            migrationBuilder.DeleteData(
                table: "MenuFoodItems",
                keyColumns: new[] { "FoodItemID", "MenuID" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "MenuFoodItems",
                keyColumns: new[] { "FoodItemID", "MenuID" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "Allergens",
                keyColumn: "AllergenID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Allergens",
                keyColumn: "AllergenID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Allergens",
                keyColumn: "AllergenID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "MenuID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Allergens",
                columns: new[] { "AllergenID", "AllergenName" },
                values: new object[,]
                {
                    { 1, "Gluten" },
                    { 2, "Peanuts" },
                    { 3, "Dairy" },
                    { 4, "Soy" },
                    { 5, "Eggs" }
                });

            migrationBuilder.InsertData(
                table: "FoodCategories",
                columns: new[] { "FoodCategoryID", "FoodCategoryName", "ImagePath" },
                values: new object[,]
                {
                    { 1, "Appetizers", "" },
                    { 2, "Main Course", "" },
                    { 3, "Desserts", "" }
                });

            migrationBuilder.InsertData(
                table: "FoodItems",
                columns: new[] { "FoodItemID", "FoodCategoryID", "FoodItemName", "FoodItemPrice", "FoodItemQuantity", "FoodItemTotalQuantity", "ImagePath" },
                values: new object[,]
                {
                    { 1, 2, "Spaghetti Bolognese", 12.99, 50.0, 50.0, "" },
                    { 2, 1, "Caesar Salad", 7.9900000000000002, 30.0, 30.0, "" },
                    { 3, 3, "Chocolate Cake", 5.9900000000000002, 20.0, 20.0, "" }
                });

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "MenuID", "Discount", "FoodCategoryID", "ImagePath", "MenuName" },
                values: new object[] { 1, 10.0, 2, "", "Spring Menu" });

            migrationBuilder.InsertData(
                table: "FoodItemAllergens",
                columns: new[] { "AllergenID", "FoodItemID" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 3, 2 },
                    { 2, 3 }
                });

            migrationBuilder.InsertData(
                table: "MenuFoodItems",
                columns: new[] { "FoodItemID", "MenuID", "QuantityInMenu" },
                values: new object[,]
                {
                    { 1, 1, 0.0 },
                    { 3, 1, 0.0 }
                });
        }
    }
}
