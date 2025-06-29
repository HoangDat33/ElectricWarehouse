using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wm_be.Migrations
{
    /// <inheritdoc />
    public partial class updateDbSeeder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Roles_RoleID",
                table: "Users");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.AlterColumn<Guid>(
                name: "RoleID",
                table: "Users",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductInfoJson",
                table: "OutboundOrderItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProductInfoJson",
                table: "InboundOrderItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ProductInfoJson",
                value: "{\"SKU\":\"EL001\",\"Name\":\"iPhone 14 Pro\",\"Description\":\"\\u0110i\\u1EC7n tho\\u1EA1i Apple iPhone 14 Pro 128GB\",\"Unit\":\"C\\u00E1i\",\"Price\":15000,\"Barcode\":\"123456789\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222223"),
                column: "ProductInfoJson",
                value: "{\"SKU\":\"EL002\",\"Name\":\"Laptop Dell XPS 13\",\"Description\":\"Laptop Dell XPS 13 i7 16GB\",\"Unit\":\"C\\u00E1i\",\"Price\":25000,\"Barcode\":\"987654321\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222224"),
                column: "ProductInfoJson",
                value: "{\"SKU\":\"EL003\",\"Name\":\"Samsung Galaxy S23\",\"Description\":\"\\u0110i\\u1EC7n tho\\u1EA1i Samsung Galaxy S23 256GB\",\"Unit\":\"C\\u00E1i\",\"Price\":20000,\"Barcode\":\"123456780\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222225"),
                column: "ProductInfoJson",
                value: "{\"SKU\":\"EL004\",\"Name\":\"Tai nghe Sony WH-1000XM5\",\"Description\":\"Tai nghe kh\\u00F4ng d\\u00E2y Sony WH-1000XM5\",\"Unit\":\"C\\u00E1i\",\"Price\":10000,\"Barcode\":\"987654322\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222226"),
                column: "ProductInfoJson",
                value: "{\"SKU\":\"EL005\",\"Name\":\"Oppo Find X5 Pro\",\"Description\":\"\\u0110i\\u1EC7n tho\\u1EA1i Oppo Find X5 Pro 256GB\",\"Unit\":\"C\\u00E1i\",\"Price\":23000,\"Barcode\":\"123456781\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222227"),
                column: "ProductInfoJson",
                value: "{\"SKU\":\"EL006\",\"Name\":\"B\\u00E0n ph\\u00EDm Logitech MX Keys\",\"Description\":\"B\\u00E0n ph\\u00EDm kh\\u00F4ng d\\u00E2y Logitech MX Keys\",\"Unit\":\"C\\u00E1i\",\"Price\":5000,\"Barcode\":\"987654323\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222228"),
                column: "ProductInfoJson",
                value: "{\"SKU\":\"EL001\",\"Name\":\"iPhone 14 Pro\",\"Description\":\"\\u0110i\\u1EC7n tho\\u1EA1i Apple iPhone 14 Pro 128GB\",\"Unit\":\"C\\u00E1i\",\"Price\":15000,\"Barcode\":\"123456789\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222229"),
                column: "ProductInfoJson",
                value: "{\"SKU\":\"EL002\",\"Name\":\"Laptop Dell XPS 13\",\"Description\":\"Laptop Dell XPS 13 i7 16GB\",\"Unit\":\"C\\u00E1i\",\"Price\":25000,\"Barcode\":\"987654321\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222230"),
                column: "ProductInfoJson",
                value: "{\"SKU\":\"EL003\",\"Name\":\"Samsung Galaxy S23\",\"Description\":\"\\u0110i\\u1EC7n tho\\u1EA1i Samsung Galaxy S23 256GB\",\"Unit\":\"C\\u00E1i\",\"Price\":20000,\"Barcode\":\"123456780\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222231"),
                column: "ProductInfoJson",
                value: "{\"SKU\":\"EL004\",\"Name\":\"Tai nghe Sony WH-1000XM5\",\"Description\":\"Tai nghe kh\\u00F4ng d\\u00E2y Sony WH-1000XM5\",\"Unit\":\"C\\u00E1i\",\"Price\":10000,\"Barcode\":\"987654322\"}");

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ProductInfoJson",
                value: "{\"SKU\":\"EL001\",\"Name\":\"iPhone 14 Pro\",\"Description\":\"\\u0110i\\u1EC7n tho\\u1EA1i Apple iPhone 14 Pro 128GB\",\"Unit\":\"C\\u00E1i\",\"Price\":15000,\"Barcode\":\"123456789\"}");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Roles_RoleID",
                table: "Users",
                column: "RoleID",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Roles_RoleID",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ProductInfoJson",
                table: "OutboundOrderItems");

            migrationBuilder.DropColumn(
                name: "ProductInfoJson",
                table: "InboundOrderItems");

            migrationBuilder.AlterColumn<Guid>(
                name: "RoleID",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "RoleId", "UpdatedAt", "UserId" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555555"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000001") });

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UserId",
                table: "UserRoles",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Roles_RoleID",
                table: "Users",
                column: "RoleID",
                principalTable: "Roles",
                principalColumn: "Id");
        }
    }
}
