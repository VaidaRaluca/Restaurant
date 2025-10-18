using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class FixingCycles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FoodItems_Menus_MenuID",
                table: "FoodItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Menus_FoodCategories_FoodCategoryID",
                table: "Menus");

            migrationBuilder.DropIndex(
                name: "IX_FoodItems_MenuID",
                table: "FoodItems");

            migrationBuilder.DropColumn(
                name: "MenuID",
                table: "FoodItems");

            migrationBuilder.CreateTable(
                name: "MenuFoodItems",
                columns: table => new
                {
                    MenuID = table.Column<int>(type: "int", nullable: false),
                    FoodItemID = table.Column<int>(type: "int", nullable: false),
                    QuantityInMenu = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuFoodItems", x => new { x.MenuID, x.FoodItemID });
                    table.ForeignKey(
                        name: "FK_MenuFoodItems_FoodItems_FoodItemID",
                        column: x => x.FoodItemID,
                        principalTable: "FoodItems",
                        principalColumn: "FoodItemID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MenuFoodItems_Menus_MenuID",
                        column: x => x.MenuID,
                        principalTable: "Menus",
                        principalColumn: "MenuID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MenuFoodItems_FoodItemID",
                table: "MenuFoodItems",
                column: "FoodItemID");

            migrationBuilder.AddForeignKey(
                name: "FK_Menus_FoodCategories_FoodCategoryID",
                table: "Menus",
                column: "FoodCategoryID",
                principalTable: "FoodCategories",
                principalColumn: "FoodCategoryID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Menus_FoodCategories_FoodCategoryID",
                table: "Menus");

            migrationBuilder.DropTable(
                name: "MenuFoodItems");

            migrationBuilder.AddColumn<int>(
                name: "MenuID",
                table: "FoodItems",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 1,
                column: "MenuID",
                value: null);

            migrationBuilder.UpdateData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 2,
                column: "MenuID",
                value: null);

            migrationBuilder.UpdateData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 3,
                column: "MenuID",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_FoodItems_MenuID",
                table: "FoodItems",
                column: "MenuID");

            migrationBuilder.AddForeignKey(
                name: "FK_FoodItems_Menus_MenuID",
                table: "FoodItems",
                column: "MenuID",
                principalTable: "Menus",
                principalColumn: "MenuID");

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
