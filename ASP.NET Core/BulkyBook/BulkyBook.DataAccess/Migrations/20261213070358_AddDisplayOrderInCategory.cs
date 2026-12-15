using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
#pragma warning disable CA1707

namespace BulkyBook.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261213070358_AddDisplayOrderInCategory : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "DisplayOrder",
            table: "Categories",
            type: "int",
            nullable: false,
            defaultValue: 0);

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

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "DisplayOrder",
            table: "Categories");
    }
}
