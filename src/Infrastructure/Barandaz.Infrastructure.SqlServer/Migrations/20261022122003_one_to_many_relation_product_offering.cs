using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Barandaz.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class one_to_many_relation_product_offering : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Offerings_ProductId",
                table: "Offerings");

            migrationBuilder.CreateIndex(
                name: "IX_Offerings_ProductId",
                table: "Offerings",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Offerings_ProductId",
                table: "Offerings");

            migrationBuilder.CreateIndex(
                name: "IX_Offerings_ProductId",
                table: "Offerings",
                column: "ProductId",
                unique: true);
        }
    }
}
