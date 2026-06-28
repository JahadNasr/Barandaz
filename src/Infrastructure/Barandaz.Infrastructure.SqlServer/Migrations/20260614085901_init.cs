using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Barandaz.Infrastructure.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Offerings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    SupplierId = table.Column<long>(type: "bigint", nullable: false),
                    SupplierBrokerId = table.Column<long>(type: "bigint", nullable: true),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ProductHSCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    QualityStandardId = table.Column<int>(type: "int", nullable: false),
                    QualityGradeName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PackagingTypeId = table.Column<int>(type: "int", nullable: false),
                    TotalWeightValue = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    TotalWeightUnit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SoldWeightValue = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    SoldWeightUnit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ReservedWeightValue = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    ReservedWeightUnit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MinimumOrderWeightValue = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    MinimumOrderWeightUnit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BasePriceAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BasePriceCurrency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeliveryTimeInDays = table.Column<int>(type: "int", nullable: false),
                    BrokerApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    InternalNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SupplyChannel = table.Column<int>(type: "int", nullable: false),
                    SourceReferenceId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TransportType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offerings", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Offerings_CreatedAt",
                table: "Offerings",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Offerings_Status",
                table: "Offerings",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Offerings_SupplierBrokerId",
                table: "Offerings",
                column: "SupplierBrokerId");

            migrationBuilder.CreateIndex(
                name: "IX_Offerings_SupplierId",
                table: "Offerings",
                column: "SupplierId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Offerings");
        }
    }
}
