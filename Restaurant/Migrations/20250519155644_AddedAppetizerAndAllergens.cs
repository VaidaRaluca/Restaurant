using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class AddedAppetizerAndAllergens : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Allergens",
                columns: new[] { "AllergenID", "AllergenName" },
                values: new object[,]
                {
                    { 1, "Gluten" },
                    { 2, "Nuts" },
                    { 3, "Dairy" }
                });

            migrationBuilder.InsertData(
                table: "FoodItems",
                columns: new[] { "FoodItemID", "FoodCategoryID", "FoodItemName", "FoodItemPrice", "FoodItemQuantity", "FoodItemTotalQuantity", "ImagePath" },
                values: new object[] { 9, 1, "Bruschetta", 6.9900000000000002, 0.20000000000000001, 10.0, "/Images/FoodItems/bruschetta.jpg" });

            migrationBuilder.InsertData(
                table: "FoodItemAllergens",
                columns: new[] { "AllergenID", "FoodItemID" },
                values: new object[,]
                {
                    { 1, 9 },
                    { 2, 9 },
                    { 3, 9 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "FoodItemAllergens",
                keyColumns: new[] { "AllergenID", "FoodItemID" },
                keyValues: new object[] { 1, 9 });

            migrationBuilder.DeleteData(
                table: "FoodItemAllergens",
                keyColumns: new[] { "AllergenID", "FoodItemID" },
                keyValues: new object[] { 2, 9 });

            migrationBuilder.DeleteData(
                table: "FoodItemAllergens",
                keyColumns: new[] { "AllergenID", "FoodItemID" },
                keyValues: new object[] { 3, 9 });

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
                keyValue: 9);
        }
    }
}
