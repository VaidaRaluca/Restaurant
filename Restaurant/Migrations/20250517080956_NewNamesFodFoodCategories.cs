using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class NewNamesFodFoodCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 3,
                column: "FoodCategoryName",
                value: "Main Dishes");

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 4,
                column: "FoodCategoryName",
                value: "Side Dishes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 3,
                column: "FoodCategoryName",
                value: "Main Dish");

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 4,
                column: "FoodCategoryName",
                value: "Side Dish");
        }
    }
}
