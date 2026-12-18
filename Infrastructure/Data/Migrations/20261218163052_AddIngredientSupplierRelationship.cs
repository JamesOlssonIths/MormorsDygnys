using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261218163052_AddIngredientSupplierRelationship : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Ingredients_SupplierId",
            table: "Ingredients");

        migrationBuilder.CreateIndex(
            name: "IX_Ingredients_SupplierId",
            table: "Ingredients",
            column: "SupplierId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Ingredients_SupplierId",
            table: "Ingredients");

        migrationBuilder.CreateIndex(
            name: "IX_Ingredients_SupplierId",
            table: "Ingredients",
            column: "SupplierId",
            unique: true);
    }
}
