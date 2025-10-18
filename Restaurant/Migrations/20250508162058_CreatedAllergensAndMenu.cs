using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class CreatedAllergensAndMenu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FoodItems_FoodCategories_FoodCategoryID",
                table: "FoodItems");

            migrationBuilder.DropColumn(
                name: "ListOfAllergens",
                table: "FoodItems");

            migrationBuilder.AlterColumn<int>(
                name: "FoodCategoryID",
                table: "FoodItems",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MenuID",
                table: "FoodItems",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Allergens",
                columns: table => new
                {
                    AllergenID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AllergenName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Allergens", x => x.AllergenID);
                });

            migrationBuilder.CreateTable(
                name: "Menus",
                columns: table => new
                {
                    MenuID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MenuName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FoodCategoryID = table.Column<int>(type: "int", nullable: false),
                    Discount = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Menus", x => x.MenuID);
                    table.ForeignKey(
                        name: "FK_Menus_FoodCategories_FoodCategoryID",
                        column: x => x.FoodCategoryID,
                        principalTable: "FoodCategories",
                        principalColumn: "FoodCategoryID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FoodItemContainingAllergens",
                columns: table => new
                {
                    ListOfAllergensAllergenID = table.Column<int>(type: "int", nullable: false),
                    ListOfFoodItemsThatContainThisAllergenFoodItemID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodItemContainingAllergens", x => new { x.ListOfAllergensAllergenID, x.ListOfFoodItemsThatContainThisAllergenFoodItemID });
                    table.ForeignKey(
                        name: "FK_FoodItemContainingAllergens_Allergens_ListOfAllergensAllergenID",
                        column: x => x.ListOfAllergensAllergenID,
                        principalTable: "Allergens",
                        principalColumn: "AllergenID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FoodItemContainingAllergens_FoodItems_ListOfFoodItemsThatContainThisAllergenFoodItemID",
                        column: x => x.ListOfFoodItemsThatContainThisAllergenFoodItemID,
                        principalTable: "FoodItems",
                        principalColumn: "FoodItemID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FoodItems_MenuID",
                table: "FoodItems",
                column: "MenuID");

            migrationBuilder.CreateIndex(
                name: "IX_FoodItemContainingAllergens_ListOfFoodItemsThatContainThisAllergenFoodItemID",
                table: "FoodItemContainingAllergens",
                column: "ListOfFoodItemsThatContainThisAllergenFoodItemID");

            migrationBuilder.CreateIndex(
                name: "IX_Menus_FoodCategoryID",
                table: "Menus",
                column: "FoodCategoryID");

            migrationBuilder.AddForeignKey(
                name: "FK_FoodItems_FoodCategories_FoodCategoryID",
                table: "FoodItems",
                column: "FoodCategoryID",
                principalTable: "FoodCategories",
                principalColumn: "FoodCategoryID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FoodItems_Menus_MenuID",
                table: "FoodItems",
                column: "MenuID",
                principalTable: "Menus",
                principalColumn: "MenuID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FoodItems_FoodCategories_FoodCategoryID",
                table: "FoodItems");

            migrationBuilder.DropForeignKey(
                name: "FK_FoodItems_Menus_MenuID",
                table: "FoodItems");

            migrationBuilder.DropTable(
                name: "FoodItemContainingAllergens");

            migrationBuilder.DropTable(
                name: "Menus");

            migrationBuilder.DropTable(
                name: "Allergens");

            migrationBuilder.DropIndex(
                name: "IX_FoodItems_MenuID",
                table: "FoodItems");

            migrationBuilder.DropColumn(
                name: "MenuID",
                table: "FoodItems");

            migrationBuilder.AlterColumn<int>(
                name: "FoodCategoryID",
                table: "FoodItems",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "ListOfAllergens",
                table: "FoodItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_FoodItems_FoodCategories_FoodCategoryID",
                table: "FoodItems",
                column: "FoodCategoryID",
                principalTable: "FoodCategories",
                principalColumn: "FoodCategoryID");
        }
    }
}
