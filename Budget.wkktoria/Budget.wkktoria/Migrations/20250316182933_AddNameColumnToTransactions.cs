using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Budget.wkktoria.Migrations
{
    /// <inheritdoc />
    public partial class AddNameColumnToTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("155dd9f4-4980-41b3-b4e7-3a5cdbd464c8"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("3da73c5b-3cff-4c97-af2c-55835d699407"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("405b4fc8-f5fc-4ca9-977a-8028bfd1ce2b"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("9755777f-1662-4687-9395-c733a55f9a0d"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("c6c706d6-2b77-4641-8084-6af02854a041"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("daaf56c9-0569-417d-aef9-38df204eccb0"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("e45fdf9f-6828-46fd-b775-9d0ff113c79b"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f31d4f77-2629-4680-acfe-f0617cfcdb6d"));

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Transactions",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("14eaa5e7-5a3c-4e65-92d9-9da1188231a5"), "Utilities" },
                    { new Guid("1e51061f-cfdb-4b5f-a3ac-ce73a89bf9e7"), "Food" },
                    { new Guid("28eb8039-5a03-4b25-8018-3a659b9cb5e9"), "Savings" },
                    { new Guid("42f2def8-d4bb-4fd2-9d09-1c92190b1eb6"), "Debt Payments" },
                    { new Guid("82640d0e-1607-4ccd-97f3-4ea6d2060b33"), "Healthcare" },
                    { new Guid("9ca6c5a8-7c2b-4f0b-aa4a-06a7705e12bf"), "Entertainment" },
                    { new Guid("af20c3a4-18ae-4079-b13c-577b41efc11d"), "Transportation" },
                    { new Guid("f9783c37-0a52-49f0-aab4-fec6434d301b"), "Housing" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("14eaa5e7-5a3c-4e65-92d9-9da1188231a5"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("1e51061f-cfdb-4b5f-a3ac-ce73a89bf9e7"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("28eb8039-5a03-4b25-8018-3a659b9cb5e9"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("42f2def8-d4bb-4fd2-9d09-1c92190b1eb6"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("82640d0e-1607-4ccd-97f3-4ea6d2060b33"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("9ca6c5a8-7c2b-4f0b-aa4a-06a7705e12bf"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("af20c3a4-18ae-4079-b13c-577b41efc11d"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("f9783c37-0a52-49f0-aab4-fec6434d301b"));

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Transactions");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("155dd9f4-4980-41b3-b4e7-3a5cdbd464c8"), "Savings" },
                    { new Guid("3da73c5b-3cff-4c97-af2c-55835d699407"), "Transportation" },
                    { new Guid("405b4fc8-f5fc-4ca9-977a-8028bfd1ce2b"), "Debt Payments" },
                    { new Guid("9755777f-1662-4687-9395-c733a55f9a0d"), "Utilities" },
                    { new Guid("c6c706d6-2b77-4641-8084-6af02854a041"), "Healthcare" },
                    { new Guid("daaf56c9-0569-417d-aef9-38df204eccb0"), "Food" },
                    { new Guid("e45fdf9f-6828-46fd-b775-9d0ff113c79b"), "Entertainment" },
                    { new Guid("f31d4f77-2629-4680-acfe-f0617cfcdb6d"), "Housing" }
                });
        }
    }
}
