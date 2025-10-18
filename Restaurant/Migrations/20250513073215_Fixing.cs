using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class Fixing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Menus_FoodCategories_FoodCategoryID",
                table: "Menus");

            migrationBuilder.AddForeignKey(
                name: "FK_Menus_FoodCategories_FoodCategoryID",
                table: "Menus",
                column: "FoodCategoryID",
                principalTable: "FoodCategories",
                principalColumn: "FoodCategoryID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Menus_FoodCategories_FoodCategoryID",
                table: "Menus");

            migrationBuilder.AddForeignKey(
                name: "FK_Menus_FoodCategories_FoodCategoryID",
                table: "Menus",
                column: "FoodCategoryID",
                principalTable: "FoodCategories",
                principalColumn: "FoodCategoryID");
        }
    }
}
