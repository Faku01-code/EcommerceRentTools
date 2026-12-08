using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcommerceRentTools.Migrations
{
    /// <inheritdoc />
    public partial class AgregarReservaDeStock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "StockReserved",
                table: "RentalRequests",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StockReserved",
                table: "RentalRequests");
        }
    }
}
