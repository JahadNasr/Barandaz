using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Barandaz.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class fix_deliveyLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DeliveryLocation",
                table: "Offerings",
                newName: "DeliveryProvince");

            migrationBuilder.AddColumn<string>(
                name: "DeliveryAddress",
                table: "Offerings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DeliveryCity",
                table: "Offerings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveryAddress",
                table: "Offerings");

            migrationBuilder.DropColumn(
                name: "DeliveryCity",
                table: "Offerings");

            migrationBuilder.RenameColumn(
                name: "DeliveryProvince",
                table: "Offerings",
                newName: "DeliveryLocation");
        }
    }
}
