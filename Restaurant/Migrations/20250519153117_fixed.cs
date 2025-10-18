using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class @fixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 5,
                column: "ImagePath",
                value: "/Images/FoodItems/potatofries.jpg");

            migrationBuilder.UpdateData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 6,
                column: "ImagePath",
                value: "/Images/FoodItems/rice.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 5,
                column: "ImagePath",
                value: "/Images/FoodCategories/potatofries.jpg");

            migrationBuilder.UpdateData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 6,
                column: "ImagePath",
                value: "/Images/FoodCategories/rice.jpg");
        }
    }
}
