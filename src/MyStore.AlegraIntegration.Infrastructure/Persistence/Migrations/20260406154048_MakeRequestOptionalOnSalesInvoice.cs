using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyStore.AlegraIntegration.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MakeRequestOptionalOnSalesInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SyncCheckpoints",
                schema: "alegra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcessName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastCompletedStart = table.Column<int>(type: "int", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SyncCheckpoints", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SyncCheckpoints_ProcessName",
                schema: "alegra",
                table: "SyncCheckpoints",
                column: "ProcessName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SyncCheckpoints",
                schema: "alegra");
        }
    }
}
