using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261218150503_testdata : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Supplier",
            columns: new[] { "Id", "AddressId", "ContactInformation", "Email", "Name", "Phone" },
            values: new object[,]
            {
                { 1, 1, "Anna Svensson", "anna@bakerysupplies.se", "Bakery Supplies AB", "070-111 11 11" },
                { 2, 2, "Erik Lindberg", "erik@nordicflour.se", "Nordic Flour Co", "070-222 22 22" },
                { 3, 3, "Maria Olsson", "maria@sweetsugar.se", "Sweet Sugar HB", "070-333 33 33" },
                { 4, 4, "Johan Berg", "johan@dairyfresh.se", "Dairy Fresh AB", "070-444 44 44" },
                { 5, 5, "Lena Nilsson", "lena@berryfarm.se", "Berry Farm Sverige", "070-555 55 55" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Supplier",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Supplier",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Supplier",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Supplier",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Supplier",
            keyColumn: "Id",
            keyValue: 5);
    }
}
