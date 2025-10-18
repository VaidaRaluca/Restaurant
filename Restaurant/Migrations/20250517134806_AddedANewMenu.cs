using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class AddedANewMenu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "FoodItems",
                columns: new[] { "FoodItemID", "FoodCategoryID", "FoodItemName", "FoodItemPrice", "FoodItemQuantity", "FoodItemTotalQuantity", "ImagePath" },
                values: new object[] { 2, 3, "Trout", 16.989999999999998, 0.45000000000000001, 5.0, "/Images/FoodItems/trout.jpg" });

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "MenuID", "Discount", "FoodCategoryID", "ImagePath", "MenuName" },
                values: new object[] { 3, 8.0, 3, "/Images/Menus/fishandchips.jpg", "Fish And Chips" });

            migrationBuilder.InsertData(
                table: "MenuFoodItems",
                columns: new[] { "FoodItemID", "MenuID", "QuantityInMenu" },
                values: new object[] { 2, 3, 1.0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MenuFoodItems",
                keyColumns: new[] { "FoodItemID", "MenuID" },
                keyValues: new object[] { 2, 3 });

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "MenuID",
                keyValue: 3);
        }
    }
}
