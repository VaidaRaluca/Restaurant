using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class AddedDrinksData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "FoodItems",
                columns: new[] { "FoodItemID", "FoodCategoryID", "FoodItemName", "FoodItemPrice", "FoodItemQuantity", "FoodItemTotalQuantity", "ImagePath" },
                values: new object[,]
                {
                    { 3, 5, "Lemonade", 5.9900000000000002, 0.34999999999999998, 3.0, "/Images/Drinks/lemonade.jpg" },
                    { 4, 5, "Lemonade", 2.9900000000000002, 0.25, 5.0, "/Images/Drinks/tea.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 4);
        }
    }
}
