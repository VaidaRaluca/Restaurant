using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class AddedImageToFoodCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_Roles_RoleId",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Accounts_AccountId",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "AccountId",
                table: "Orders",
                newName: "AccountID");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_AccountId",
                table: "Orders",
                newName: "IX_Orders_AccountID");

            migrationBuilder.RenameColumn(
                name: "RoleId",
                table: "Accounts",
                newName: "RoleID");

            migrationBuilder.RenameColumn(
                name: "AccountId",
                table: "Accounts",
                newName: "AccountID");

            migrationBuilder.RenameIndex(
                name: "IX_Accounts_RoleId",
                table: "Accounts",
                newName: "IX_Accounts_RoleID");

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "FoodCategories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 1,
                column: "ImagePath",
                value: "");

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 2,
                column: "ImagePath",
                value: "");

            migrationBuilder.UpdateData(
                table: "FoodCategories",
                keyColumn: "FoodCategoryID",
                keyValue: 3,
                column: "ImagePath",
                value: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_Roles_RoleID",
                table: "Accounts",
                column: "RoleID",
                principalTable: "Roles",
                principalColumn: "RoleId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Accounts_AccountID",
                table: "Orders",
                column: "AccountID",
                principalTable: "Accounts",
                principalColumn: "AccountID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_Roles_RoleID",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Accounts_AccountID",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "FoodCategories");

            migrationBuilder.RenameColumn(
                name: "AccountID",
                table: "Orders",
                newName: "AccountId");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_AccountID",
                table: "Orders",
                newName: "IX_Orders_AccountId");

            migrationBuilder.RenameColumn(
                name: "RoleID",
                table: "Accounts",
                newName: "RoleId");

            migrationBuilder.RenameColumn(
                name: "AccountID",
                table: "Accounts",
                newName: "AccountId");

            migrationBuilder.RenameIndex(
                name: "IX_Accounts_RoleID",
                table: "Accounts",
                newName: "IX_Accounts_RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_Roles_RoleId",
                table: "Accounts",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "RoleId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Accounts_AccountId",
                table: "Orders",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "AccountId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
