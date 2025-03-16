using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Budget.wkktoria.Migrations
{
    /// <inheritdoc />
    public partial class AddIdColumnToCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Categories_CategoryName",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_CategoryName",
                table: "Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categories",
                table: "Categories");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Name",
                keyValue: "Debt Payments");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Name",
                keyValue: "Entertainment");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Name",
                keyValue: "Food");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Name",
                keyValue: "Healthcare");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Name",
                keyValue: "Housing");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Name",
                keyValue: "Savings");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Name",
                keyValue: "Transportation");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Name",
                keyValue: "Utilities");

            migrationBuilder.DropColumn(
                name: "CategoryName",
                table: "Transactions");

            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId",
                table: "Transactions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "Categories",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categories",
                table: "Categories",
                column: "Id");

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

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_CategoryId",
                table: "Transactions",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Categories_CategoryId",
                table: "Transactions",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Categories_CategoryId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_CategoryId",
                table: "Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categories",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Categories_Name",
                table: "Categories");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("155dd9f4-4980-41b3-b4e7-3a5cdbd464c8"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("3da73c5b-3cff-4c97-af2c-55835d699407"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("405b4fc8-f5fc-4ca9-977a-8028bfd1ce2b"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("9755777f-1662-4687-9395-c733a55f9a0d"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("c6c706d6-2b77-4641-8084-6af02854a041"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("daaf56c9-0569-417d-aef9-38df204eccb0"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("e45fdf9f-6828-46fd-b775-9d0ff113c79b"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("f31d4f77-2629-4680-acfe-f0617cfcdb6d"));

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Categories");

            migrationBuilder.AddColumn<string>(
                name: "CategoryName",
                table: "Transactions",
                type: "nvarchar(25)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categories",
                table: "Categories",
                column: "Name");

            migrationBuilder.InsertData(
                table: "Categories",
                column: "Name",
                values: new object[]
                {
                    "Debt Payments",
                    "Entertainment",
                    "Food",
                    "Healthcare",
                    "Housing",
                    "Savings",
                    "Transportation",
                    "Utilities"
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_CategoryName",
                table: "Transactions",
                column: "CategoryName");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Categories_CategoryName",
                table: "Transactions",
                column: "CategoryName",
                principalTable: "Categories",
                principalColumn: "Name",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
