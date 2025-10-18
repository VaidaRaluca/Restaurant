using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class FixedImagePath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 1,
                column: "ImagePath",
                value: "/Images/FoodCategories/appetizers.jpg");

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 2,
                column: "ImagePath",
                value: "/Images/FoodCategories/soups.jpg");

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

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 5,
                column: "ImagePath",
                value: "/Images/FoodCategories/drinks.jpg");

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 6,
                column: "ImagePath",
                value: "/Images/FoodCategories/desserts.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 1,
                column: "ImagePath",
                value: "Images/FoodCategories/appetizers.jpg");

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 2,
                column: "ImagePath",
                value: "Images/FoodCategories/soups.jpg");

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 3,
                column: "ImagePath",
                value: "Images/FoodCategories/main_dish.jpg");

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 4,
                column: "ImagePath",
                value: "Images/FoodCategories/side_dish.jpg");

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 5,
                column: "ImagePath",
                value: "Images/FoodCategories/drinks.jpg");

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 6,
                column: "ImagePath",
                value: "Images/FoodCategories/desserts.jpg");
        }
    }
}
