using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class AddedHummus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Allergens",
                columns: new[] { "AllergenID", "AllergenName" },
                values: new object[] { 4, "Sesame" });

            migrationBuilder.InsertData(
                table: "FoodItems",
                columns: new[] { "FoodItemID", "FoodCategoryID", "FoodItemName", "FoodItemPrice", "FoodItemQuantity", "FoodItemTotalQuantity", "ImagePath" },
                values: new object[] { 10, 1, "Hummus And Pita", 4.0, 0.40000000000000002, 10.0, "/Images/FoodItems/hummuspita.jpg" });

            migrationBuilder.InsertData(
                table: "FoodItemAllergens",
                columns: new[] { "AllergenID", "FoodItemID" },
                values: new object[,]
                {
                    { 3, 10 },
                    { 4, 10 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "FoodItemAllergens",
                keyColumns: new[] { "AllergenID", "FoodItemID" },
                keyValues: new object[] { 3, 10 });

            migrationBuilder.DeleteData(
                table: "FoodItemAllergens",
                keyColumns: new[] { "AllergenID", "FoodItemID" },
                keyValues: new object[] { 4, 10 });

            migrationBuilder.DeleteData(
                table: "Allergens",
                keyColumn: "AllergenID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 10);
        }
    }
}
