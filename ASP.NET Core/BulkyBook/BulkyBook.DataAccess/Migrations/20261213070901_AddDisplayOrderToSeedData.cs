using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
#pragma warning disable CA1707

namespace BulkyBook.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261213070901_AddDisplayOrderToSeedData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Categories",
            keyColumn: "Id",
            keyValue: 1,
            column: "DisplayOrder",
            value: 1);

        migrationBuilder.UpdateData(
            table: "Categories",
            keyColumn: "Id",
            keyValue: 2,
            column: "DisplayOrder",
            value: 2);

        migrationBuilder.UpdateData(
            table: "Categories",
            keyColumn: "Id",
            keyValue: 3,
            column: "DisplayOrder",
            value: 3);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Categories",
            keyColumn: "Id",
            keyValue: 1,
            column: "DisplayOrder",
            value: 0);

        migrationBuilder.UpdateData(
            table: "Categories",
            keyColumn: "Id",
            keyValue: 2,
            column: "DisplayOrder",
            value: 0);

        migrationBuilder.UpdateData(
            table: "Categories",
            keyColumn: "Id",
            keyValue: 3,
            column: "DisplayOrder",
            value: 0);
    }
}
