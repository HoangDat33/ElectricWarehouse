using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wm_be.Migrations
{
    /// <inheritdoc />
    public partial class FixSeedStatic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "ProductInfoJson",
                value: "{\"SKU\": \"EL001\", \"Name\": \"iPhone 14 Pro\", \"Description\": \"Điện thoại Apple iPhone 14 Pro 128GB\", \"Unit\": \"Cái\", \"Price\": 15000, \"Barcode\": \"123456789\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222223"),
                column: "ProductInfoJson",
                value: "{\"SKU\": \"EL002\", \"Name\": \"Laptop Dell XPS 13\", \"Description\": \"Laptop Dell XPS 13 i7 16GB\", \"Unit\": \"Cái\", \"Price\": 25000, \"Barcode\": \"987654321\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222224"),
                column: "ProductInfoJson",
                value: "{\"SKU\": \"EL003\", \"Name\": \"Samsung Galaxy S23\", \"Description\": \"Điện thoại Samsung Galaxy S23 256GB\", \"Unit\": \"Cái\", \"Price\": 20000, \"Barcode\": \"123456780\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222225"),
                column: "ProductInfoJson",
                value: "{\"SKU\": \"EL004\", \"Name\": \"Tai nghe Sony WH-1000XM5\", \"Description\": \"Tai nghe không dây Sony WH-1000XM5\", \"Unit\": \"Cái\", \"Price\": 10000, \"Barcode\": \"987654322\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222226"),
                column: "ProductInfoJson",
                value: "{\"SKU\": \"EL005\", \"Name\": \"Oppo Find X5 Pro\", \"Description\": \"Điện thoại Oppo Find X5 Pro 256GB\", \"Unit\": \"Cái\", \"Price\": 23000, \"Barcode\": \"123456781\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222227"),
                column: "ProductInfoJson",
                value: "{\"SKU\": \"EL006\", \"Name\": \"Bàn phím Logitech MX Keys\", \"Description\": \"Bàn phím không dây Logitech MX Keys\", \"Unit\": \"Cái\", \"Price\": 5000, \"Barcode\": \"987654323\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222228"),
                column: "ProductInfoJson",
                value: "{\"SKU\": \"EL001\", \"Name\": \"iPhone 14 Pro\", \"Description\": \"Điện thoại Apple iPhone 14 Pro 128GB\", \"Unit\": \"Cái\", \"Price\": 15000, \"Barcode\": \"123456789\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222229"),
                column: "ProductInfoJson",
                value: "{\"SKU\": \"EL002\", \"Name\": \"Laptop Dell XPS 13\", \"Description\": \"Laptop Dell XPS 13 i7 16GB\", \"Unit\": \"Cái\", \"Price\": 25000, \"Barcode\": \"987654321\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222230"),
                column: "ProductInfoJson",
                value: "{\"SKU\": \"EL003\", \"Name\": \"Samsung Galaxy S23\", \"Description\": \"Điện thoại Samsung Galaxy S23 256GB\", \"Unit\": \"Cái\", \"Price\": 20000, \"Barcode\": \"123456780\"}");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222231"),
                column: "ProductInfoJson",
                value: "{\"SKU\": \"EL004\", \"Name\": \"Tai nghe Sony WH-1000XM5\", \"Description\": \"Tai nghe không dây Sony WH-1000XM5\", \"Unit\": \"Cái\", \"Price\": 10000, \"Barcode\": \"987654322\"}");

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "ProductInfoJson",
                value: "{\"SKU\": \"EL001\", \"Name\": \"iPhone 14 Pro\", \"Description\": \"Điện thoại Apple iPhone 14 Pro 128GB\", \"Unit\": \"Cái\", \"Price\": 15000, \"Barcode\": \"123456789\"}");

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888888"),
                column: "UpdateAt",
                value: new DateTime(2025, 7, 7, 9, 2, 54, 165, DateTimeKind.Local).AddTicks(2744));

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888889"),
                column: "UpdateAt",
                value: new DateTime(2025, 7, 7, 9, 2, 54, 165, DateTimeKind.Local).AddTicks(2995));

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888890"),
                column: "UpdateAt",
                value: new DateTime(2025, 7, 7, 9, 2, 54, 165, DateTimeKind.Local).AddTicks(2997));

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888891"),
                column: "UpdateAt",
                value: new DateTime(2025, 7, 7, 9, 2, 54, 165, DateTimeKind.Local).AddTicks(3000));

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888892"),
                column: "UpdateAt",
                value: new DateTime(2025, 7, 7, 9, 2, 54, 165, DateTimeKind.Local).AddTicks(3002));

            migrationBuilder.UpdateData(
                table: "ProductLocations",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888893"),
                column: "UpdateAt",
                value: new DateTime(2025, 7, 7, 9, 2, 54, 165, DateTimeKind.Local).AddTicks(3004));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
        }
    }
}
