using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class StillImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 3,
                column: "ImagePath",
                value: "/Images/FoodCategories/maindishes.jpg");

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 4,
                column: "ImagePath",
                value: "/Images/FoodCategories/sidedishes.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 3,
                column: "ImagePath",
                value: "/Images/FoodCategories/main_dish.jpg");

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 4,
                column: "ImagePath",
                value: "/Images/FoodCategories/side_dish.jpg");
        }
    }
}
