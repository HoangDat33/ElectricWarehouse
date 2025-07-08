using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wm_be.Migrations
{
    /// <inheritdoc />
    public partial class fixDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "ProductLocations");

            migrationBuilder.AddColumn<string>(
                name: "SerialNumber",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Categories",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "DeletedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111112"),
                column: "DeletedAt",
                value: null);

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888888"),
                column: "UpdateAt",
                value: new DateTime(2025, 7, 2, 10, 50, 50, 490, DateTimeKind.Local).AddTicks(8473));

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888889"),
                column: "UpdateAt",
                value: new DateTime(2025, 7, 2, 10, 50, 50, 490, DateTimeKind.Local).AddTicks(8712));

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888890"),
                column: "UpdateAt",
                value: new DateTime(2025, 7, 2, 10, 50, 50, 490, DateTimeKind.Local).AddTicks(8715));

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888891"),
                column: "UpdateAt",
                value: new DateTime(2025, 7, 2, 10, 50, 50, 490, DateTimeKind.Local).AddTicks(8717));

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888892"),
                column: "UpdateAt",
                value: new DateTime(2025, 7, 2, 10, 50, 50, 490, DateTimeKind.Local).AddTicks(8720));

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888893"),
                column: "UpdateAt",
                value: new DateTime(2025, 7, 2, 10, 50, 50, 490, DateTimeKind.Local).AddTicks(8723));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                columns: new[] { "SerialNumber", "Status" },
                values: new object[] { "12806451208546", 1 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444445"),
                columns: new[] { "SerialNumber", "Status" },
                values: new object[] { "93486543650349", 1 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444446"),
                columns: new[] { "SerialNumber", "Status" },
                values: new object[] { "89346509143677", 1 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444447"),
                columns: new[] { "SerialNumber", "Status" },
                values: new object[] { "93486432809744", 1 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444448"),
                columns: new[] { "SerialNumber", "Status" },
                values: new object[] { "98341658943434", 1 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444449"),
                columns: new[] { "SerialNumber", "Status" },
                values: new object[] { "89436598712349", 1 });

            migrationBuilder.CreateIndex(
                name: "IX_OutboundOrders_CustomerId",
                table: "OutboundOrders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_InboundOrders_SupplierId",
                table: "InboundOrders",
                column: "SupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_InboundOrders_Suppliers_SupplierId",
                table: "InboundOrders",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OutboundOrders_Customers_CustomerId",
                table: "OutboundOrders",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InboundOrders_Suppliers_SupplierId",
                table: "InboundOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_OutboundOrders_Customers_CustomerId",
                table: "OutboundOrders");

            migrationBuilder.DropIndex(
                name: "IX_OutboundOrders_CustomerId",
                table: "OutboundOrders");

            migrationBuilder.DropIndex(
                name: "IX_InboundOrders_SupplierId",
                table: "InboundOrders");

            migrationBuilder.DropColumn(
                name: "SerialNumber",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Categories");

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "ProductLocations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888888"),
                columns: new[] { "Quantity", "UpdateAt" },
                values: new object[] { 100, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888889"),
                columns: new[] { "Quantity", "UpdateAt" },
                values: new object[] { 200, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888890"),
                columns: new[] { "Quantity", "UpdateAt" },
                values: new object[] { 150, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888891"),
                columns: new[] { "Quantity", "UpdateAt" },
                values: new object[] { 250, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888892"),
                columns: new[] { "Quantity", "UpdateAt" },
                values: new object[] { 300, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888893"),
                columns: new[] { "Quantity", "UpdateAt" },
                values: new object[] { 120, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }
    }
}
