using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DotnetLogistics.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderProductInfoUnits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Units",
                table: "userOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Units",
                table: "userOrders");
        }
    }
}
