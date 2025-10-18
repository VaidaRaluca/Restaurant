using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class AddedFoodCategoriesData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FoodItems_FoodCategories_FoodCategoryID",
                table: "FoodItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Menus_FoodCategories_FoodCategoryID",
                table: "Menus");

            migrationBuilder.InsertData(
                table: "FoodCategories",
                columns: new[] { "FoodCategoryID", "FoodCategoryName", "ImagePath" },
                values: new object[,]
                {
                    { 1, "Appetizers", "images/appetizers.jpg" },
                    { 2, "Soups", "images/soups.jpg" },
                    { 3, "Main Dish", "images/main_dish.jpg" },
                    { 4, "Side Dish", "images/side_dish.jpg" },
                    { 5, "Drinks", "images/drinks.jpg" },
                    { 6, "Desserts", "images/desserts.jpg" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_FoodItems_FoodCategories_FoodCategoryID",
                table: "FoodItems",
                column: "FoodCategoryID",
                principalTable: "FoodCategories",
                principalColumn: "FoodCategoryID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Menus_FoodCategories_FoodCategoryID",
                table: "Menus",
                column: "FoodCategoryID",
                principalTable: "FoodCategories",
                principalColumn: "FoodCategoryID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FoodItems_FoodCategories_FoodCategoryID",
                table: "FoodItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Menus_FoodCategories_FoodCategoryID",
                table: "Menus");

            migrationBuilder.DeleteData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 6);

            migrationBuilder.AddForeignKey(
                name: "FK_FoodItems_FoodCategories_FoodCategoryID",
                table: "FoodItems",
                column: "FoodCategoryID",
                principalTable: "FoodCategories",
                principalColumn: "FoodCategoryID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Menus_FoodCategories_FoodCategoryID",
                table: "Menus",
                column: "FoodCategoryID",
                principalTable: "FoodCategories",
                principalColumn: "FoodCategoryID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
