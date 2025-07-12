using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wm_be.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BatchNumber",
                table: "OutboundOrderItems");

            migrationBuilder.DropColumn(
                name: "BatchNumber",
                table: "InboundOrderItems");

            migrationBuilder.DropColumn(
                name: "WarrantyPeriod",
                table: "InboundOrderItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BatchNumber",
                table: "OutboundOrderItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BatchNumber",
                table: "InboundOrderItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "WarrantyPeriod",
                table: "InboundOrderItems",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "BatchNumber", "WarrantyPeriod" },
                values: new object[] { "Batch001", null });

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222223"),
                columns: new[] { "BatchNumber", "WarrantyPeriod" },
                values: new object[] { "Batch002", null });

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222224"),
                columns: new[] { "BatchNumber", "WarrantyPeriod" },
                values: new object[] { "Batch003", null });

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222225"),
                columns: new[] { "BatchNumber", "WarrantyPeriod" },
                values: new object[] { "Batch004", null });

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222226"),
                columns: new[] { "BatchNumber", "WarrantyPeriod" },
                values: new object[] { "Batch005", null });

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222227"),
                columns: new[] { "BatchNumber", "WarrantyPeriod" },
                values: new object[] { "Batch006", null });

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222228"),
                columns: new[] { "BatchNumber", "WarrantyPeriod" },
                values: new object[] { "Batch007", null });

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222229"),
                columns: new[] { "BatchNumber", "WarrantyPeriod" },
                values: new object[] { "Batch008", null });

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222230"),
                columns: new[] { "BatchNumber", "WarrantyPeriod" },
                values: new object[] { "Batch009", null });

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222231"),
                columns: new[] { "BatchNumber", "WarrantyPeriod" },
                values: new object[] { "Batch010", null });

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "BatchNumber",
                value: "Batch001");
        }
    }
}
