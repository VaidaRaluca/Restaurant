using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataInFoodItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "FoodItems",
                columns: new[] { "FoodItemID", "FoodCategoryID", "FoodItemName", "FoodItemPrice", "FoodItemQuantity", "FoodItemTotalQuantity", "ImagePath" },
                values: new object[] { 1, 3, "Grilled Chicken", 12.99, 0.29999999999999999, 3.0, "/Images/FoodItems/grilledchicken.jpg" });

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "MenuID", "Discount", "FoodCategoryID", "ImagePath", "MenuName" },
                values: new object[,]
                {
                    { 1, 5.0, 3, "/Images/Menus/chickenandfries.jpg", "Chicken and Fries" },
                    { 2, 8.0, 3, "/Images/Menus/chickenandrice.jpg", "Chicken and Rice" }
                });

            migrationBuilder.InsertData(
                table: "MenuFoodItems",
                columns: new[] { "FoodItemID", "MenuID", "QuantityInMenu" },
                values: new object[,]
                {
                    { 1, 1, 1.0 },
                    { 1, 2, 1.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MenuFoodItems",
                keyColumns: new[] { "FoodItemID", "MenuID" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "MenuFoodItems",
                keyColumns: new[] { "FoodItemID", "MenuID" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "MenuID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "MenuID",
                keyValue: 2);
        }
    }
}
