using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class EstablishedFoodAllergenRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FoodItemContainingAllergens");

            migrationBuilder.CreateTable(
                name: "FoodItemAllergen",
                columns: table => new
                {
                    FoodItemID = table.Column<int>(type: "int", nullable: false),
                    AllergenID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodItemAllergen", x => new { x.FoodItemID, x.AllergenID });
                    table.ForeignKey(
                        name: "FK_FoodItemAllergen_Allergens_AllergenID",
                        column: x => x.AllergenID,
                        principalTable: "Allergens",
                        principalColumn: "AllergenID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FoodItemAllergen_FoodItems_FoodItemID",
                        column: x => x.FoodItemID,
                        principalTable: "FoodItems",
                        principalColumn: "FoodItemID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Allergens",
                columns: new[] { "AllergenID", "AllergenName" },
                values: new object[,]
                {
                    { 1, "Gluten" },
                    { 2, "Peanuts" },
                    { 3, "Dairy" },
                    { 4, "Soy" },
                    { 5, "Eggs" }
                });

            migrationBuilder.InsertData(
                table: "FoodCategories",
                columns: new[] { "FoodCategoryID", "FoodCategoryName" },
                values: new object[,]
                {
                    { 1, "Appetizers" },
                    { 2, "Main Course" },
                    { 3, "Desserts" }
                });

            migrationBuilder.InsertData(
                table: "FoodItems",
                columns: new[] { "FoodItemID", "FoodCategoryID", "FoodItemName", "FoodItemPrice", "FoodItemQuantity", "FoodItemTotalQuantity", "MenuID" },
                values: new object[,]
                {
                    { 1, 2, "Spaghetti Bolognese", 12.99, 50.0, 50.0, null },
                    { 2, 1, "Caesar Salad", 7.9900000000000002, 30.0, 30.0, null },
                    { 3, 3, "Chocolate Cake", 5.9900000000000002, 20.0, 20.0, null }
                });

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "MenuID", "Discount", "FoodCategoryID", "MenuName" },
                values: new object[] { 1, 10.0, 2, "Spring Menu" });

            migrationBuilder.InsertData(
                table: "FoodItemAllergen",
                columns: new[] { "AllergenID", "FoodItemID" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 3, 2 },
                    { 2, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_FoodItemAllergen_AllergenID",
                table: "FoodItemAllergen",
                column: "AllergenID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FoodItemAllergen");

            migrationBuilder.DeleteData(
                table: "Allergens",
                keyColumn: "AllergenID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Allergens",
                keyColumn: "AllergenID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Allergens",
                keyColumn: "AllergenID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Allergens",
                keyColumn: "AllergenID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Allergens",
                keyColumn: "AllergenID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "FoodItemID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "MenuID",
                keyValue: 1);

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
                name: "IX_FoodItemContainingAllergens_ListOfFoodItemsThatContainThisAllergenFoodItemID",
                table: "FoodItemContainingAllergens",
                column: "ListOfFoodItemsThatContainThisAllergenFoodItemID");
        }
    }
}
