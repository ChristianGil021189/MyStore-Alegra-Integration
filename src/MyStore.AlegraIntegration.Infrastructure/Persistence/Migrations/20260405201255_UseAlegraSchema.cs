using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyStore.AlegraIntegration.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UseAlegraSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "alegra");

            migrationBuilder.RenameTable(
                name: "Warehouses",
                newName: "Warehouses",
                newSchema: "alegra");

            migrationBuilder.RenameTable(
                name: "Stations",
                newName: "Stations",
                newSchema: "alegra");

            migrationBuilder.RenameTable(
                name: "Sellers",
                newName: "Sellers",
                newSchema: "alegra");

            migrationBuilder.RenameTable(
                name: "SalesInvoices",
                newName: "SalesInvoices",
                newSchema: "alegra");

            migrationBuilder.RenameTable(
                name: "SalesInvoicePayments",
                newName: "SalesInvoicePayments",
                newSchema: "alegra");

            migrationBuilder.RenameTable(
                name: "SalesInvoiceItems",
                newName: "SalesInvoiceItems",
                newSchema: "alegra");

            migrationBuilder.RenameTable(
                name: "PrintingTemplates",
                newName: "PrintingTemplates",
                newSchema: "alegra");

            migrationBuilder.RenameTable(
                name: "PriceLists",
                newName: "PriceLists",
                newSchema: "alegra");

            migrationBuilder.RenameTable(
                name: "NumberTemplates",
                newName: "NumberTemplates",
                newSchema: "alegra");

            migrationBuilder.RenameTable(
                name: "Clients",
                newName: "Clients",
                newSchema: "alegra");

            migrationBuilder.RenameTable(
                name: "ClientIdentifications",
                newName: "ClientIdentifications",
                newSchema: "alegra");

            migrationBuilder.RenameTable(
                name: "ClientAddresses",
                newName: "ClientAddresses",
                newSchema: "alegra");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Warehouses",
                schema: "alegra",
                newName: "Warehouses");

            migrationBuilder.RenameTable(
                name: "Stations",
                schema: "alegra",
                newName: "Stations");

            migrationBuilder.RenameTable(
                name: "Sellers",
                schema: "alegra",
                newName: "Sellers");

            migrationBuilder.RenameTable(
                name: "SalesInvoices",
                schema: "alegra",
                newName: "SalesInvoices");

            migrationBuilder.RenameTable(
                name: "SalesInvoicePayments",
                schema: "alegra",
                newName: "SalesInvoicePayments");

            migrationBuilder.RenameTable(
                name: "SalesInvoiceItems",
                schema: "alegra",
                newName: "SalesInvoiceItems");

            migrationBuilder.RenameTable(
                name: "PrintingTemplates",
                schema: "alegra",
                newName: "PrintingTemplates");

            migrationBuilder.RenameTable(
                name: "PriceLists",
                schema: "alegra",
                newName: "PriceLists");

            migrationBuilder.RenameTable(
                name: "NumberTemplates",
                schema: "alegra",
                newName: "NumberTemplates");

            migrationBuilder.RenameTable(
                name: "Clients",
                schema: "alegra",
                newName: "Clients");

            migrationBuilder.RenameTable(
                name: "ClientIdentifications",
                schema: "alegra",
                newName: "ClientIdentifications");

            migrationBuilder.RenameTable(
                name: "ClientAddresses",
                schema: "alegra",
                newName: "ClientAddresses");
        }
    }
}
