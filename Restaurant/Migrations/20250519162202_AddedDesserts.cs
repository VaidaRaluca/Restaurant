using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class AddedDesserts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Allergens",
                columns: new[] { "AllergenID", "AllergenName" },
                values: new object[] { 5, "Eggs" });

            migrationBuilder.InsertData(
                table: "FoodItems",
                columns: new[] { "FoodItemID", "FoodCategoryID", "FoodItemName", "FoodItemPrice", "FoodItemQuantity", "FoodItemTotalQuantity", "ImagePath" },
                values: new object[,]
                {
                    { 11, 6, "Pancakes", 7.0, 0.40000000000000002, 10.0, "/Images/FoodItems/pancakes.jpg" },
                    { 12, 6, "Pancakes", 9.0, 0.40000000000000002, 9.0, "/Images/FoodItems/cheesecake.jpg" }
                });

            migrationBuilder.InsertData(
                table: "FoodItemAllergens",
                columns: new[] { "AllergenID", "FoodItemID" },
                values: new object[,]
                {
                    { 3, 11 },
                    { 5, 11 },
                    { 3, 12 },
                    { 5, 12 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "FoodItemAllergens",
                keyColumns: new[] { "AllergenID", "FoodItemID" },
                keyValues: new object[] { 3, 11 });

            migrationBuilder.DeleteData(
                table: "FoodItemAllergens",
                keyColumns: new[] { "AllergenID", "FoodItemID" },
                keyValues: new object[] { 5, 11 });

            migrationBuilder.DeleteData(
                table: "FoodItemAllergens",
                keyColumns: new[] { "AllergenID", "FoodItemID" },
                keyValues: new object[] { 3, 12 });

            migrationBuilder.DeleteData(
                table: "FoodItemAllergens",
                keyColumns: new[] { "AllergenID", "FoodItemID" },
                keyValues: new object[] { 5, 12 });

            migrationBuilder.DeleteData(
                table: "Allergens",
                keyColumn: "AllergenID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 12);
        }
    }
}
