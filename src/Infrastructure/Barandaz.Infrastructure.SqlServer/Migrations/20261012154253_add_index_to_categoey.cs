using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Barandaz.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class add_index_to_categoey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name_ParentId",
                table: "Categories",
                columns: new[] { "Name", "ParentId" },
                unique: true,
                filter: "[ParentId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Categories_Name_ParentId",
                table: "Categories");
        }
    }
}
