using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace wm_be.Migrations
{
    /// <inheritdoc />
    public partial class AddWarehouseTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExpiredItemHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZoneItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpiredItemHistories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InboundOrders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Signed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InboundOrders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InternalTransfers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SourceWarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZoneItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReceiverWarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReceiverZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternalTransfers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OutboundOrders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Signed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboundOrders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaxCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TempMin = table.Column<double>(type: "float", nullable: false),
                    TempMax = table.Column<double>(type: "float", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InboundOrderItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InboundOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpiredDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InboundOrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InboundOrderItems_InboundOrders_InboundOrderId",
                        column: x => x.InboundOrderId,
                        principalTable: "InboundOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OutboundOrderItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OutboundOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZoneItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboundOrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OutboundOrderItems_OutboundOrders_OutboundOrderId",
                        column: x => x.OutboundOrderId,
                        principalTable: "OutboundOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpiredDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Items_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Role = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Avatar = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    AssignedWarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Warehouses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalCapacity = table.Column<double>(type: "float", nullable: false),
                    CurrentCapacity = table.Column<double>(type: "float", nullable: false),
                    ManageById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Warehouses_Users_ManageById",
                        column: x => x.ManageById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Zones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TempMin = table.Column<double>(type: "float", nullable: false),
                    TempMax = table.Column<double>(type: "float", nullable: false),
                    TotalCapacity = table.Column<double>(type: "float", nullable: false),
                    CurrentCapacity = table.Column<double>(type: "float", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Zones_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ZoneItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZoneItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ZoneItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ZoneItems_Zones_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "Zones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "DeletedAt", "IsApproved", "Name", "Reason", "Status", "UpdatedAt", "UpdatedById" },
                values: new object[,]
                {
                    { new Guid("32c8a117-c941-425f-8548-193eef13fd20"), new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(7237), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, true, "Đồ khô", "seed", 0, new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(7237), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9") },
                    { new Guid("426bc3aa-de09-4d83-9534-dd7fd7acd206"), new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(6090), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, true, "Thịt", "seed", 0, new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(6092), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9") },
                    { new Guid("68f991d7-a987-4dc8-949b-231bfb95df5c"), new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(7231), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, true, "Rau củ", "seed", 0, new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(7233), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9") }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address", "CreatedAt", "DeletedAt", "IsApproved", "Name", "Phone", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("22b9585d-7626-44ab-9552-f3b595fee828"), "Địa chỉ KH 3", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(6647), null, true, "Khách hàng 3", "0998888803", 0, new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(6648) },
                    { new Guid("57f51864-6a7f-4d72-b5dc-61adf4dd07ef"), "Địa chỉ KH 1", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(5717), null, true, "Khách hàng 1", "0998888801", 0, new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(5721) },
                    { new Guid("750ffd41-024d-4604-9b24-d246fe937e6c"), "Địa chỉ KH 2", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(6636), null, true, "Khách hàng 2", "0998888802", 0, new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(6638) },
                    { new Guid("cccc7903-e00e-43e0-9411-843a58d24d08"), "Địa chỉ KH 4", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(6656), null, true, "Khách hàng 4", "0998888804", 0, new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(6657) },
                    { new Guid("ea0f6623-5ab1-4ff7-9ec4-717161832568"), "Địa chỉ KH 5", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(6660), null, true, "Khách hàng 5", "0998888805", 0, new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(6660) }
                });

            migrationBuilder.InsertData(
                table: "ExpiredItemHistories",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Note", "UpdatedAt", "ZoneItemId" },
                values: new object[,]
                {
                    { new Guid("0f5de019-4cde-4134-8a96-2a891f11af6e"), new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(6602), null, "Item 3 kiểm kê hết hạn", new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(6602), new Guid("c4dde8f0-6a68-4ac6-8361-1d2884b02e12") },
                    { new Guid("69af672f-6bf1-4c13-a49e-9734f039cf7b"), new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(6593), null, "Item 2 kiểm kê hết hạn", new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(6595), new Guid("aac582cd-0789-4699-b1e5-d90f516a315d") },
                    { new Guid("83abac67-95a7-48a5-956e-5b5adec236e0"), new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(5898), null, "Item 1 kiểm kê hết hạn", new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(5901), new Guid("8e9439dc-7d59-448c-be7a-bc0032361219") },
                    { new Guid("d0a511f7-008d-4e4d-9c8e-871626744e88"), new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(6608), null, "Item 5 kiểm kê hết hạn", new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(6608), new Guid("4738c77b-7823-4061-b157-3c1c5a08899d") },
                    { new Guid("f473e143-1e94-4d0c-9125-9f2aa0c599d4"), new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(6605), null, "Item 4 kiểm kê hết hạn", new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(6605), new Guid("fd3f65fa-1de4-4158-be1f-ee65e5f86ec2") }
                });

            migrationBuilder.InsertData(
                table: "InboundOrders",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "DeletedAt", "Signed", "SupplierId", "UpdatedAt", "ZoneId" },
                values: new object[,]
                {
                    { new Guid("0584d29e-1b28-466e-8d0c-96b767879cce"), new DateTime(2025, 5, 22, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(191), new Guid("8a634df0-8bf0-45fe-9e3d-ae440d289bb1"), null, "Người nhận 4", new Guid("f13e83d6-3479-4189-ac3a-454c73e77e57"), new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(190), new Guid("861b7ff2-3af6-4836-8621-45d3325aa384") },
                    { new Guid("0670bf70-06e9-42d8-8137-784f1ed933b9"), new DateTime(2025, 5, 19, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(9561), new Guid("d9601ebc-53f8-4396-a25d-3e8b78431a65"), null, "Người nhận 1", new Guid("3c3ce48c-565d-427e-b41c-e39671fc151f"), new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(8900), new Guid("8a6b8b5b-10d6-4543-90be-0b7262847016") },
                    { new Guid("0e78e094-9ef4-49ae-a0ef-680be3d90ad5"), new DateTime(2025, 5, 21, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(188), new Guid("dd4c3c9e-8fcf-49ca-bf2c-bfe3e9f0a6c1"), null, "Người nhận 3", new Guid("3552d0f5-6540-40d8-87d5-791195494beb"), new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(186), new Guid("d8f91005-1da4-4a0f-99cf-390a41144d02") },
                    { new Guid("1a022c1e-3ae8-4f56-b0e3-97ba4924c3d8"), new DateTime(2025, 5, 20, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(178), new Guid("d9158b40-9f61-4480-b6a9-be37eff9de56"), null, "Người nhận 2", new Guid("f03fa4fd-d457-4422-b212-8203e0a5a8a2"), new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(170), new Guid("1af5c6bf-fed0-42a9-ac6a-898741b5e8b0") },
                    { new Guid("f61fa4a8-faef-4cb4-9049-a5e74d49b6db"), new DateTime(2025, 5, 23, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(195), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, "Người nhận 5", new Guid("a58fbb93-392b-498f-8111-964e83874f41"), new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(194), new Guid("12245e66-0edf-4038-8ab9-3526f2e1b773") }
                });

            migrationBuilder.InsertData(
                table: "InternalTransfers",
                columns: new[] { "Id", "CreatedAt", "Quantity", "Reason", "ReceiverWarehouseId", "ReceiverZoneId", "SourceWarehouseId", "Status", "ZoneItemId" },
                values: new object[,]
                {
                    { new Guid("2f0f34f6-2804-4d37-86b1-cdfd953467fc"), new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(3659), 21, "Điều chuyển định kỳ", new Guid("6f41667f-604a-40fa-966f-23176b32514d"), new Guid("8a6b8b5b-10d6-4543-90be-0b7262847016"), new Guid("2e6449ad-2f0f-4ee1-8967-202d79068ab3"), 1, new Guid("aac582cd-0789-4699-b1e5-d90f516a315d") },
                    { new Guid("506a14b7-c2fb-421d-8d77-816318dc99a2"), new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(3827), 24, "Điều chuyển định kỳ", new Guid("6f41667f-604a-40fa-966f-23176b32514d"), new Guid("8a6b8b5b-10d6-4543-90be-0b7262847016"), new Guid("2e6449ad-2f0f-4ee1-8967-202d79068ab3"), 1, new Guid("4738c77b-7823-4061-b157-3c1c5a08899d") },
                    { new Guid("904d5a43-19dd-472e-b4d9-b2e22b279dc2"), new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(3829), 25, "Điều chuyển định kỳ", new Guid("6f41667f-604a-40fa-966f-23176b32514d"), new Guid("8a6b8b5b-10d6-4543-90be-0b7262847016"), new Guid("2e6449ad-2f0f-4ee1-8967-202d79068ab3"), 1, new Guid("8e9439dc-7d59-448c-be7a-bc0032361219") },
                    { new Guid("cab0ce74-0b2c-40c4-b04f-965a0a3d92aa"), new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(3825), 23, "Điều chuyển định kỳ", new Guid("6f41667f-604a-40fa-966f-23176b32514d"), new Guid("8a6b8b5b-10d6-4543-90be-0b7262847016"), new Guid("2e6449ad-2f0f-4ee1-8967-202d79068ab3"), 1, new Guid("fd3f65fa-1de4-4158-be1f-ee65e5f86ec2") },
                    { new Guid("e878bbfe-e9ca-4642-b472-2268b6cefc6e"), new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(3821), 22, "Điều chuyển định kỳ", new Guid("6f41667f-604a-40fa-966f-23176b32514d"), new Guid("8a6b8b5b-10d6-4543-90be-0b7262847016"), new Guid("2e6449ad-2f0f-4ee1-8967-202d79068ab3"), 1, new Guid("c4dde8f0-6a68-4ac6-8361-1d2884b02e12") }
                });

            migrationBuilder.InsertData(
                table: "OutboundOrders",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "CustomerId", "DeletedAt", "Quantity", "Signed", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("501cbd62-2740-4d11-a21c-0a01beaea835"), new DateTime(2025, 5, 30, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(7181), new Guid("8a634df0-8bf0-45fe-9e3d-ae440d289bb1"), new Guid("ea0f6623-5ab1-4ff7-9ec4-717161832568"), null, 120, "Người xuất 4", new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(7175) },
                    { new Guid("5931d921-54e9-477b-b810-265c035d3399"), new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(7163), new Guid("d9158b40-9f61-4480-b6a9-be37eff9de56"), new Guid("22b9585d-7626-44ab-9552-f3b595fee828"), null, 110, "Người xuất 2", new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(7160) },
                    { new Guid("c2614293-3f83-4a71-b111-a7d29461fd20"), new DateTime(2025, 5, 27, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(6488), new Guid("d9601ebc-53f8-4396-a25d-3e8b78431a65"), new Guid("750ffd41-024d-4604-9b24-d246fe937e6c"), null, 105, "Người xuất 1", new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(5965) },
                    { new Guid("c2db966d-84b4-4f40-b1f2-7776ab61a050"), new DateTime(2025, 5, 29, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(7172), new Guid("dd4c3c9e-8fcf-49ca-bf2c-bfe3e9f0a6c1"), new Guid("cccc7903-e00e-43e0-9411-843a58d24d08"), null, 115, "Người xuất 3", new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(7171) },
                    { new Guid("c76087c8-1f72-48f5-b7f7-f9386d86f537"), new DateTime(2025, 5, 31, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(7184), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), new Guid("57f51864-6a7f-4d72-b5dc-61adf4dd07ef"), null, 125, "Người xuất 5", new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(7183) }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "Address", "CreatedAt", "DeletedAt", "Email", "IsApproved", "Name", "Phone", "Status", "TaxCode", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("3552d0f5-6540-40d8-87d5-791195494beb"), "Địa chỉ NCC 4", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(3656), null, "supplier4@mail.com", true, "Nhà cung cấp 4", "0912345604", 0, "TAX0004", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(3656) },
                    { new Guid("3c3ce48c-565d-427e-b41c-e39671fc151f"), "Địa chỉ NCC 2", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(3636), null, "supplier2@mail.com", true, "Nhà cung cấp 2", "0912345602", 0, "TAX0002", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(3639) },
                    { new Guid("a58fbb93-392b-498f-8111-964e83874f41"), "Địa chỉ NCC 1", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(2375), null, "supplier1@mail.com", true, "Nhà cung cấp 1", "0912345601", 0, "TAX0001", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(2378) },
                    { new Guid("f03fa4fd-d457-4422-b212-8203e0a5a8a2"), "Địa chỉ NCC 3", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(3651), null, "supplier3@mail.com", true, "Nhà cung cấp 3", "0912345603", 0, "TAX0003", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(3651) },
                    { new Guid("f13e83d6-3479-4189-ac3a-454c73e77e57"), "Địa chỉ NCC 5", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(3664), null, "supplier5@mail.com", true, "Nhà cung cấp 5", "0912345605", 0, "TAX0005", new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(3665) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AssignedWarehouseId", "Avatar", "CreatedAt", "DeletedAt", "Email", "FirstName", "LastName", "Password", "Phone", "Role", "Status", "UpdatedAt", "Username" },
                values: new object[,]
                {
                    { new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, "", new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(653), null, "user1@warehouse.com", "User", "1", "hashed123", "0900000001", 2, 0, new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(814), "user1" },
                    { new Guid("8a634df0-8bf0-45fe-9e3d-ae440d289bb1"), null, "", new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(1028), null, "user5@warehouse.com", "User", "5", "hashed123", "0900000005", 2, 0, new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(1028), "user5" },
                    { new Guid("d9158b40-9f61-4480-b6a9-be37eff9de56"), null, "", new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(1017), null, "user3@warehouse.com", "User", "3", "hashed123", "0900000003", 2, 0, new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(1017), "user3" },
                    { new Guid("d9601ebc-53f8-4396-a25d-3e8b78431a65"), null, "", new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(1009), null, "user2@warehouse.com", "User", "2", "hashed123", "0900000002", 2, 0, new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(1010), "user2" },
                    { new Guid("dd4c3c9e-8fcf-49ca-bf2c-bfe3e9f0a6c1"), null, "", new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(1022), null, "user4@warehouse.com", "User", "4", "hashed123", "0900000004", 2, 0, new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(1023), "user4" }
                });

            migrationBuilder.InsertData(
                table: "InboundOrderItems",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "ExpiredDate", "InboundOrderId", "ProductId", "Quantity", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("3c463baf-c332-4577-9869-11a79e4b6699"), new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(3734), null, new DateTime(2025, 8, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(3740), new Guid("f61fa4a8-faef-4cb4-9049-a5e74d49b6db"), new Guid("b136a11e-bb01-49df-a926-eb5cf17098aa"), 240, new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(3735) },
                    { new Guid("64dd2fb6-2eb7-4599-997d-7d7356cdc0ee"), new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(2380), null, new DateTime(2025, 8, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(3223), new Guid("0670bf70-06e9-42d8-8137-784f1ed933b9"), new Guid("f8fda835-322e-43f1-9c27-8688a8c5fb5b"), 200, new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(2383) },
                    { new Guid("6f111c24-9511-45df-8723-780727424a2c"), new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(3728), null, new DateTime(2025, 8, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(3730), new Guid("0e78e094-9ef4-49ae-a0ef-680be3d90ad5"), new Guid("44b1d810-6eb5-477b-916d-5f639bf7f257"), 220, new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(3728) },
                    { new Guid("a5664abb-3202-4ebf-b8db-cf16773d9bf8"), new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(3717), null, new DateTime(2025, 8, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(3721), new Guid("1a022c1e-3ae8-4f56-b0e3-97ba4924c3d8"), new Guid("e0236484-22c0-471d-aeab-0532a9add518"), 210, new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(3719) },
                    { new Guid("d7cac226-7c50-4748-816f-9009d2dceaba"), new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(3731), null, new DateTime(2025, 8, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(3733), new Guid("0584d29e-1b28-466e-8d0c-96b767879cce"), new Guid("fc41bb28-ac5a-4211-a67a-62081554bb0b"), 230, new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(3732) }
                });

            migrationBuilder.InsertData(
                table: "OutboundOrderItems",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "OutboundOrderId", "Quantity", "UpdatedAt", "ZoneItemId" },
                values: new object[,]
                {
                    { new Guid("3e6acf81-ac69-49d7-9f33-bee610063272"), new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(321), null, new Guid("c2db966d-84b4-4f40-b1f2-7776ab61a050"), 70, new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(322), new Guid("c4dde8f0-6a68-4ac6-8361-1d2884b02e12") },
                    { new Guid("45be3644-450b-44c9-8332-39513a195dc0"), new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(9204), null, new Guid("c2614293-3f83-4a71-b111-a7d29461fd20"), 50, new DateTime(2025, 5, 28, 22, 7, 14, 648, DateTimeKind.Local).AddTicks(9207), new Guid("8e9439dc-7d59-448c-be7a-bc0032361219") },
                    { new Guid("abfa0355-4ea6-48f7-951c-8968dfbb5849"), new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(328), null, new Guid("501cbd62-2740-4d11-a21c-0a01beaea835"), 80, new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(329), new Guid("fd3f65fa-1de4-4158-be1f-ee65e5f86ec2") },
                    { new Guid("af2ddc90-179b-487e-ae34-831ee579c30a"), new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(315), null, new Guid("5931d921-54e9-477b-b810-265c035d3399"), 60, new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(317), new Guid("aac582cd-0789-4699-b1e5-d90f516a315d") },
                    { new Guid("ecffeb90-001e-4d80-80a6-dc15ea049171"), new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(331), null, new Guid("c76087c8-1f72-48f5-b7f7-f9386d86f537"), 90, new DateTime(2025, 5, 28, 22, 7, 14, 649, DateTimeKind.Local).AddTicks(331), new Guid("4738c77b-7823-4061-b157-3c1c5a08899d") }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "CreatedById", "DeletedAt", "Image", "Name", "TempMax", "TempMin", "UpdatedAt", "UpdatedById" },
                values: new object[,]
                {
                    { new Guid("0588fb3d-2769-4036-8021-68e3419fcd55"), new Guid("426bc3aa-de09-4d83-9534-dd7fd7acd206"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(919), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, "default.jpg", "Sản phẩm 6", 8.0, 2.0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(919), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9") },
                    { new Guid("2785c0b9-f9d3-416f-8053-69aa8ae306b4"), new Guid("426bc3aa-de09-4d83-9534-dd7fd7acd206"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(926), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, "default.jpg", "Sản phẩm 9", 8.0, 2.0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(927), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9") },
                    { new Guid("44b1d810-6eb5-477b-916d-5f639bf7f257"), new Guid("426bc3aa-de09-4d83-9534-dd7fd7acd206"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(902), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, "default.jpg", "Sản phẩm 3", 8.0, 2.0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(902), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9") },
                    { new Guid("7a1fe4a2-8be3-41ea-a51c-5f181e5a1697"), new Guid("68f991d7-a987-4dc8-949b-231bfb95df5c"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(931), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, "default.jpg", "Sản phẩm 10", 8.0, 2.0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(931), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9") },
                    { new Guid("b136a11e-bb01-49df-a926-eb5cf17098aa"), new Guid("32c8a117-c941-425f-8548-193eef13fd20"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(912), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, "default.jpg", "Sản phẩm 5", 8.0, 2.0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(913), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9") },
                    { new Guid("df597af5-f3a3-4a44-9474-87ef290e0334"), new Guid("32c8a117-c941-425f-8548-193eef13fd20"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(924), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, "default.jpg", "Sản phẩm 8", 8.0, 2.0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(924), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9") },
                    { new Guid("e0236484-22c0-471d-aeab-0532a9add518"), new Guid("32c8a117-c941-425f-8548-193eef13fd20"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(890), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, "default.jpg", "Sản phẩm 2", 8.0, 2.0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(892), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9") },
                    { new Guid("f8fda835-322e-43f1-9c27-8688a8c5fb5b"), new Guid("68f991d7-a987-4dc8-949b-231bfb95df5c"), new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(9447), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, "default.jpg", "Sản phẩm 1", 8.0, 2.0, new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(9450), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9") },
                    { new Guid("fc41bb28-ac5a-4211-a67a-62081554bb0b"), new Guid("68f991d7-a987-4dc8-949b-231bfb95df5c"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(909), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, "default.jpg", "Sản phẩm 4", 8.0, 2.0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(909), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9") },
                    { new Guid("fd860d6e-d977-4721-8396-e49808eef14e"), new Guid("68f991d7-a987-4dc8-949b-231bfb95df5c"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(921), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"), null, "default.jpg", "Sản phẩm 7", 8.0, 2.0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(922), new Guid("429a577b-2530-4f77-bfe7-084d310cccd9") }
                });

            migrationBuilder.InsertData(
                table: "Warehouses",
                columns: new[] { "Id", "Address", "CreatedAt", "CurrentCapacity", "DeletedAt", "ManageById", "Name", "Status", "TotalCapacity", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("2e6449ad-2f0f-4ee1-8967-202d79068ab3"), "Địa chỉ kho 1", new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(8543), 2500.0, null, new Guid("d9601ebc-53f8-4396-a25d-3e8b78431a65"), "Kho Vùng 1", 0, 5000.0, new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(8750) },
                    { new Guid("6f41667f-604a-40fa-966f-23176b32514d"), "Địa chỉ kho 2", new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(8917), 5000.0, null, new Guid("d9158b40-9f61-4480-b6a9-be37eff9de56"), "Kho Vùng 2", 0, 10000.0, new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(8918) },
                    { new Guid("7ab9ad3c-a1a8-41ce-abcb-1b14a501c389"), "Địa chỉ kho 3", new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(8923), 7500.0, null, new Guid("dd4c3c9e-8fcf-49ca-bf2c-bfe3e9f0a6c1"), "Kho Vùng 3", 0, 15000.0, new DateTime(2025, 5, 28, 22, 7, 14, 644, DateTimeKind.Local).AddTicks(8923) }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "ExpiredDate", "ProductId", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("01cdf9b7-80f1-4a13-a152-cbd6f4fa7fec"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4474), null, new DateTime(2025, 9, 2, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4475), new Guid("df597af5-f3a3-4a44-9474-87ef290e0334"), 0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4474) },
                    { new Guid("0d3ece83-fae9-4d22-a8ad-b07a0d0393c4"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4476), null, new DateTime(2025, 9, 3, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4477), new Guid("2785c0b9-f9d3-416f-8053-69aa8ae306b4"), 0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4476) },
                    { new Guid("2227dad4-75b0-4796-af4a-d5e24d613bde"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4470), null, new DateTime(2025, 9, 1, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4473), new Guid("fd860d6e-d977-4721-8396-e49808eef14e"), 0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4470) },
                    { new Guid("4738c77b-7823-4061-b157-3c1c5a08899d"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4464), null, new DateTime(2025, 8, 30, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4465), new Guid("b136a11e-bb01-49df-a926-eb5cf17098aa"), 0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4464) },
                    { new Guid("59b4e3c0-16d9-46e0-8246-6acecbe6114f"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4479), null, new DateTime(2025, 9, 4, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4480), new Guid("7a1fe4a2-8be3-41ea-a51c-5f181e5a1697"), 0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4479) },
                    { new Guid("8e9439dc-7d59-448c-be7a-bc0032361219"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(3341), null, new DateTime(2025, 8, 26, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(3882), new Guid("f8fda835-322e-43f1-9c27-8688a8c5fb5b"), 0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(3344) },
                    { new Guid("aac582cd-0789-4699-b1e5-d90f516a315d"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4390), null, new DateTime(2025, 8, 27, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4393), new Guid("e0236484-22c0-471d-aeab-0532a9add518"), 0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4391) },
                    { new Guid("b6e7bdfd-7334-41aa-af5c-9a036cc43707"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4467), null, new DateTime(2025, 8, 31, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4469), new Guid("0588fb3d-2769-4036-8021-68e3419fcd55"), 0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4468) },
                    { new Guid("c4dde8f0-6a68-4ac6-8361-1d2884b02e12"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4453), null, new DateTime(2025, 8, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4459), new Guid("44b1d810-6eb5-477b-916d-5f639bf7f257"), 0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4453) },
                    { new Guid("fd3f65fa-1de4-4158-be1f-ee65e5f86ec2"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4461), null, new DateTime(2025, 8, 29, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4462), new Guid("fc41bb28-ac5a-4211-a67a-62081554bb0b"), 0, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(4461) }
                });

            migrationBuilder.InsertData(
                table: "Zones",
                columns: new[] { "Id", "CreatedAt", "CurrentCapacity", "DeletedAt", "Name", "Status", "TempMax", "TempMin", "TotalCapacity", "UpdatedAt", "WarehouseId" },
                values: new object[,]
                {
                    { new Guid("12245e66-0edf-4038-8ab9-3526f2e1b773"), new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(5378), 1000.0, null, "Zone 2 - Kho Vùng 3", 0, 10.0, -20.0, 2000.0, new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(5378), new Guid("7ab9ad3c-a1a8-41ce-abcb-1b14a501c389") },
                    { new Guid("1af5c6bf-fed0-42a9-ac6a-898741b5e8b0"), new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(5326), 1000.0, null, "Zone 1 - Kho Vùng 2", 0, 10.0, -20.0, 2000.0, new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(5327), new Guid("6f41667f-604a-40fa-966f-23176b32514d") },
                    { new Guid("861b7ff2-3af6-4836-8621-45d3325aa384"), new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(5370), 1000.0, null, "Zone 1 - Kho Vùng 3", 0, 10.0, -20.0, 2000.0, new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(5371), new Guid("7ab9ad3c-a1a8-41ce-abcb-1b14a501c389") },
                    { new Guid("8a6b8b5b-10d6-4543-90be-0b7262847016"), new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(5074), 1000.0, null, "Zone 2 - Kho Vùng 1", 0, 10.0, -20.0, 2000.0, new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(5077), new Guid("2e6449ad-2f0f-4ee1-8967-202d79068ab3") },
                    { new Guid("933e7109-2294-4d88-a35b-5594be786f36"), new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(3094), 1000.0, null, "Zone 1 - Kho Vùng 1", 0, 10.0, -20.0, 2000.0, new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(3097), new Guid("2e6449ad-2f0f-4ee1-8967-202d79068ab3") },
                    { new Guid("d8f91005-1da4-4a0f-99cf-390a41144d02"), new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(5338), 1000.0, null, "Zone 2 - Kho Vùng 2", 0, 10.0, -20.0, 2000.0, new DateTime(2025, 5, 28, 22, 7, 14, 645, DateTimeKind.Local).AddTicks(5338), new Guid("6f41667f-604a-40fa-966f-23176b32514d") }
                });

            migrationBuilder.InsertData(
                table: "ZoneItems",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "ItemId", "Quantity", "UpdatedAt", "ZoneId" },
                values: new object[,]
                {
                    { new Guid("00ef1120-2bfc-44de-b2fb-06144bd1383a"), new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(121), null, new Guid("4738c77b-7823-4061-b157-3c1c5a08899d"), 140, new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(121), new Guid("861b7ff2-3af6-4836-8621-45d3325aa384") },
                    { new Guid("47027191-3201-48d4-9a6e-5746db3f755d"), new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(115), null, new Guid("c4dde8f0-6a68-4ac6-8361-1d2884b02e12"), 120, new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(116), new Guid("1af5c6bf-fed0-42a9-ac6a-898741b5e8b0") },
                    { new Guid("564b2198-da29-4f14-98fe-12693b797f71"), new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(118), null, new Guid("fd3f65fa-1de4-4158-be1f-ee65e5f86ec2"), 130, new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(119), new Guid("d8f91005-1da4-4a0f-99cf-390a41144d02") },
                    { new Guid("e145a75f-323a-4369-940a-923f2a357593"), new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(8756), null, new Guid("8e9439dc-7d59-448c-be7a-bc0032361219"), 100, new DateTime(2025, 5, 28, 22, 7, 14, 646, DateTimeKind.Local).AddTicks(8760), new Guid("933e7109-2294-4d88-a35b-5594be786f36") },
                    { new Guid("f17a3d7d-2636-4eb4-9689-9d8160555352"), new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(107), null, new Guid("aac582cd-0789-4699-b1e5-d90f516a315d"), 110, new DateTime(2025, 5, 28, 22, 7, 14, 647, DateTimeKind.Local).AddTicks(110), new Guid("8a6b8b5b-10d6-4543-90be-0b7262847016") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_InboundOrderItems_InboundOrderId",
                table: "InboundOrderItems",
                column: "InboundOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_ProductId",
                table: "Items",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_OutboundOrderItems_OutboundOrderId",
                table: "OutboundOrderItems",
                column: "OutboundOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_AssignedWarehouseId",
                table: "Users",
                column: "AssignedWarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_ManageById",
                table: "Warehouses",
                column: "ManageById");

            migrationBuilder.CreateIndex(
                name: "IX_ZoneItems_ItemId",
                table: "ZoneItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ZoneItems_ZoneId",
                table: "ZoneItems",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_Zones_WarehouseId",
                table: "Zones",
                column: "WarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Warehouses_AssignedWarehouseId",
                table: "Users",
                column: "AssignedWarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Warehouses_AssignedWarehouseId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "ExpiredItemHistories");

            migrationBuilder.DropTable(
                name: "InboundOrderItems");

            migrationBuilder.DropTable(
                name: "InternalTransfers");

            migrationBuilder.DropTable(
                name: "OutboundOrderItems");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "ZoneItems");

            migrationBuilder.DropTable(
                name: "InboundOrders");

            migrationBuilder.DropTable(
                name: "OutboundOrders");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "Zones");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Warehouses");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
