using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DotnetLogistics.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderProductInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductID",
                table: "userOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_userOrders_ProductID",
                table: "userOrders",
                column: "ProductID");

            migrationBuilder.AddForeignKey(
                name: "FK_userOrders_InventoryProduct_ProductID",
                table: "userOrders",
                column: "ProductID",
                principalTable: "InventoryProduct",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_userOrders_InventoryProduct_ProductID",
                table: "userOrders");

            migrationBuilder.DropIndex(
                name: "IX_userOrders_ProductID",
                table: "userOrders");

            migrationBuilder.DropColumn(
                name: "ProductID",
                table: "userOrders");
        }
    }
}
