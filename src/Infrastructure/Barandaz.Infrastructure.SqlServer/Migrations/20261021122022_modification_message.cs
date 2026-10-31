using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Barandaz.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class modification_message : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ModificationMessage",
                table: "Offerings",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModificationMessage",
                table: "Offerings");
        }
    }
}
