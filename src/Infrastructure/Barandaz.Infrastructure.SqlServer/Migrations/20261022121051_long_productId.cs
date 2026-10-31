using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Barandaz.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class long_productId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "ProductType_ProductId",
                table: "Offerings",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ProductType_ProductId",
                table: "Offerings",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");
        }
    }
}
