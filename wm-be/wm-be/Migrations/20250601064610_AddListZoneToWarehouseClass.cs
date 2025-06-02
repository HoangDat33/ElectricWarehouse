using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wm_be.Migrations
{
    /// <inheritdoc />
    public partial class AddListZoneToWarehouseClass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "WarehouseId1",
                table: "Zones",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("00001771-0001-0000-0000-000000000000"),
                column: "WarehouseId1",
                value: null);

            migrationBuilder.UpdateData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("00001771-0002-0000-0000-000000000000"),
                column: "WarehouseId1",
                value: null);

            migrationBuilder.UpdateData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("00001771-0003-0000-0000-000000000000"),
                column: "WarehouseId1",
                value: null);

            migrationBuilder.UpdateData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("00001771-0004-0000-0000-000000000000"),
                column: "WarehouseId1",
                value: null);

            migrationBuilder.UpdateData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("00001771-0005-0000-0000-000000000000"),
                column: "WarehouseId1",
                value: null);

            migrationBuilder.UpdateData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("00001771-0006-0000-0000-000000000000"),
                column: "WarehouseId1",
                value: null);

            migrationBuilder.UpdateData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("00001771-0007-0000-0000-000000000000"),
                column: "WarehouseId1",
                value: null);

            migrationBuilder.UpdateData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("00001771-0008-0000-0000-000000000000"),
                column: "WarehouseId1",
                value: null);

            migrationBuilder.UpdateData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("00001771-0009-0000-0000-000000000000"),
                column: "WarehouseId1",
                value: null);

            migrationBuilder.UpdateData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("00001771-000a-0000-0000-000000000000"),
                column: "WarehouseId1",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Zones_WarehouseId1",
                table: "Zones",
                column: "WarehouseId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Zones_Warehouses_WarehouseId1",
                table: "Zones",
                column: "WarehouseId1",
                principalTable: "Warehouses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Zones_Warehouses_WarehouseId1",
                table: "Zones");

            migrationBuilder.DropIndex(
                name: "IX_Zones_WarehouseId1",
                table: "Zones");

            migrationBuilder.DropColumn(
                name: "WarehouseId1",
                table: "Zones");
        }
    }
}
