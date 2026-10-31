using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Barandaz.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class add_Credits_table_ : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_BrokerCredits_BrokerId",
                table: "BrokerCredits",
                column: "BrokerId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BrokerCredits_Brokers_BrokerId",
                table: "BrokerCredits",
                column: "BrokerId",
                principalTable: "Brokers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BrokerCredits_Brokers_BrokerId",
                table: "BrokerCredits");

            migrationBuilder.DropIndex(
                name: "IX_BrokerCredits_BrokerId",
                table: "BrokerCredits");
        }
    }
}
