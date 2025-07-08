using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wm_be.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
        }
    }
}
