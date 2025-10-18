using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class AddedFoodItemAllergenToContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FoodItemAllergen_Allergens_AllergenID",
                table: "FoodItemAllergen");

            migrationBuilder.DropForeignKey(
                name: "FK_FoodItemAllergen_FoodItems_FoodItemID",
                table: "FoodItemAllergen");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FoodItemAllergen",
                table: "FoodItemAllergen");

            migrationBuilder.RenameTable(
                name: "FoodItemAllergen",
                newName: "FoodItemAllergens");

            migrationBuilder.RenameIndex(
                name: "IX_FoodItemAllergen_AllergenID",
                table: "FoodItemAllergens",
                newName: "IX_FoodItemAllergens_AllergenID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FoodItemAllergens",
                table: "FoodItemAllergens",
                columns: new[] { "FoodItemID", "AllergenID" });

            migrationBuilder.AddForeignKey(
                name: "FK_FoodItemAllergens_Allergens_AllergenID",
                table: "FoodItemAllergens",
                column: "AllergenID",
                principalTable: "Allergens",
                principalColumn: "AllergenID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FoodItemAllergens_FoodItems_FoodItemID",
                table: "FoodItemAllergens",
                column: "FoodItemID",
                principalTable: "FoodItems",
                principalColumn: "FoodItemID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FoodItemAllergens_Allergens_AllergenID",
                table: "FoodItemAllergens");

            migrationBuilder.DropForeignKey(
                name: "FK_FoodItemAllergens_FoodItems_FoodItemID",
                table: "FoodItemAllergens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FoodItemAllergens",
                table: "FoodItemAllergens");

            migrationBuilder.RenameTable(
                name: "FoodItemAllergens",
                newName: "FoodItemAllergen");

            migrationBuilder.RenameIndex(
                name: "IX_FoodItemAllergens_AllergenID",
                table: "FoodItemAllergen",
                newName: "IX_FoodItemAllergen_AllergenID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FoodItemAllergen",
                table: "FoodItemAllergen",
                columns: new[] { "FoodItemID", "AllergenID" });

            migrationBuilder.AddForeignKey(
                name: "FK_FoodItemAllergen_Allergens_AllergenID",
                table: "FoodItemAllergen",
                column: "AllergenID",
                principalTable: "Allergens",
                principalColumn: "AllergenID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FoodItemAllergen_FoodItems_FoodItemID",
                table: "FoodItemAllergen",
                column: "FoodItemID",
                principalTable: "FoodItems",
                principalColumn: "FoodItemID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
