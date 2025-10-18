using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class AddedFoodData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "FoodItems",
                columns: new[] { "FoodItemID", "FoodCategoryID", "FoodItemName", "FoodItemPrice", "FoodItemQuantity", "FoodItemTotalQuantity", "ImagePath" },
                values: new object[,]
                {
                    { 5, 4, "Potato Fries", 3.9900000000000002, 0.40000000000000002, 8.0, "/Images/FoodCategories/potatofries.jpg" },
                    { 6, 4, "Rice", 2.9900000000000002, 0.29999999999999999, 8.0, "/Images/FoodCategories/rice.jpg" }
                });

            migrationBuilder.InsertData(
                table: "MenuFoodItems",
                columns: new[] { "FoodItemID", "MenuID", "QuantityInMenu" },
                values: new object[,]
                {
                    { 5, 1, 1.0 },
                    { 6, 2, 1.0 },
                    { 5, 3, 1.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MenuFoodItems",
                keyColumns: new[] { "FoodItemID", "MenuID" },
                keyValues: new object[] { 5, 1 });

            migrationBuilder.DeleteData(
                table: "MenuFoodItems",
                keyColumns: new[] { "FoodItemID", "MenuID" },
                keyValues: new object[] { 6, 2 });

            migrationBuilder.DeleteData(
                table: "MenuFoodItems",
                keyColumns: new[] { "FoodItemID", "MenuID" },
                keyValues: new object[] { 5, 3 });

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 6);
        }
    }
}
