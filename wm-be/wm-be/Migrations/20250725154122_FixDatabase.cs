using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wm_be.Migrations
{
    /// <inheritdoc />
    public partial class FixDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Suppliers");

            migrationBuilder.RenameColumn(
                name: "Batch",
                table: "InternalTransferItems",
                newName: "ItemNote");

            migrationBuilder.AddColumn<string>(
                name: "PersonCode",
                table: "Suppliers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "Suppliers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "InternalTransferItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ContactPerson",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PersonCode",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Customers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TaxCode",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "Customers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333340"),
                columns: new[] { "ContactPerson", "Note", "PersonCode", "Status", "TaxCode", "Type" },
                values: new object[] { "Nguyễn Văn A", "Khách hàng lớn tại miền Nam", "P001", 0, "TGD123456", 0 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333341"),
                columns: new[] { "ContactPerson", "Note", "PersonCode", "Status", "TaxCode", "Type" },
                values: new object[] { "Trần Thị B", "Đối tác chiến lược miền Bắc", "P002", 0, "FPT987654", 1 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333342"),
                columns: new[] { "ContactPerson", "Note", "PersonCode", "Status", "TaxCode", "Type" },
                values: new object[] { "Lê Văn C", "Khách hàng thường xuyên miền Trung", "P003", 0, "CPS567890", 2 });

            migrationBuilder.UpdateData(
                table: "InternalTransferItems",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"),
                columns: new[] { "ItemNote", "Status" },
                values: new object[] { "Seeded item", 0 });

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444450"),
                columns: new[] { "Note", "PersonCode", "Type" },
                values: new object[] { "Nhà cung cấp chiến lược", "ID123456", 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PersonCode",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "InternalTransferItems");

            migrationBuilder.DropColumn(
                name: "ContactPerson",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "PersonCode",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "TaxCode",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Customers");

            migrationBuilder.RenameColumn(
                name: "ItemNote",
                table: "InternalTransferItems",
                newName: "Batch");

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Suppliers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "InternalTransferItems",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"),
                column: "Batch",
                value: "Batch001");

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444450"),
                columns: new[] { "IsApproved", "Note" },
                values: new object[] { true, null });
        }
    }
}
