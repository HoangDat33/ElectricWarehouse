using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace wm_be.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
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
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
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
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InboundOrders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<double>(type: "float", nullable: false),
                    ExpectedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReceivedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApprovedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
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
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedByID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApprovedBy = table.Column<int>(type: "int", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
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
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<double>(type: "float", nullable: false),
                    ShippingAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShippedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApprovedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboundOrders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPerson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                name: "Zones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Capacity = table.Column<double>(type: "float", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SKU = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Barcode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BatchTracking = table.Column<bool>(type: "bit", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    ZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true)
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
                name: "InternalTransferItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InternalTransferId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FormZoneID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ToZoneID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Batch = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternalTransferItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InternalTransferItems_InternalTransfers_InternalTransferId",
                        column: x => x.InternalTransferId,
                        principalTable: "InternalTransfers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OutboundOrderItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OutboundOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RoleID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleID",
                        column: x => x.RoleID,
                        principalTable: "Roles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProductLocations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductLocations_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductLocations_Zones_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "Zones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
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

            migrationBuilder.CreateTable(
                name: "UserZoneAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssignedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserZoneAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserZoneAssignments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserZoneAssignments_Zones_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "Zones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Description", "Name", "ParentId", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Danh mục dược phẩm", "Dược phẩm", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("11111111-1111-1111-1111-111111111112"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Danh mục thực phẩm", "Thực phẩm", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("11111111-1111-1111-1111-111111111113"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Danh mục vật tư y tế", "Vật tư y tế", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("11111111-1111-1111-1111-111111111114"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Danh mục thực phẩm chức năng", "Thực phẩm chức năng", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("11111111-1111-1111-1111-111111111115"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Danh mục mỹ phẩm", "Mỹ phẩm", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("11111111-1111-1111-1111-111111111116"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Danh mục giày dép", "Giày dép", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("11111111-1111-1111-1111-111111111117"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Danh mục sách", "Sách", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("11111111-1111-1111-1111-111111111118"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Danh mục đồ chơi", "Đồ chơi", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("11111111-1111-1111-1111-111111111119"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Danh mục hóa chất", "Hóa chất", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("11111111-1111-1111-1111-111111111120"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Danh mục thiết bị điện tử", "Thiết bị điện tử", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address", "CreatedAt", "DeletedAt", "Email", "Name", "Phone", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-333333333333"), "Hà Nội", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "a@mail.com", "Nguyễn Văn A", "0901000001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("33333333-3333-3333-3333-333333333334"), "Hồ Chí Minh", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "b@mail.com", "Trần Thị B", "0901000002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("33333333-3333-3333-3333-333333333335"), "Đà Nẵng", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "c@mail.com", "Lê Thị C", "0901000003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("33333333-3333-3333-3333-333333333336"), "Cần Thơ", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "d@mail.com", "Phan Văn D", "0901000004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("33333333-3333-3333-3333-333333333337"), "Huế", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "e@mail.com", "Nguyễn Thị E", "0901000005", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("33333333-3333-3333-3333-333333333338"), "Quảng Ninh", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "f@mail.com", "Trần Văn F", "0901000006", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("33333333-3333-3333-3333-333333333339"), "Bắc Giang", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "g@mail.com", "Lê Văn G", "0901000007", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("33333333-3333-3333-3333-333333333340"), "Hải Phòng", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "h@mail.com", "Phan Thị H", "0901000008", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("33333333-3333-3333-3333-333333333341"), "Hà Tĩnh", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "i@mail.com", "Nguyễn Văn I", "0901000009", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("33333333-3333-3333-3333-333333333342"), "Bến Tre", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "j@mail.com", "Trần Thị J", "0901000010", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "InboundOrderItems",
                columns: new[] { "Id", "BatchNumber", "ExpiryDate", "InboundOrderId", "ProductId", "Quantity", "UnitPrice", "ZoneId" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Batch001", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bbbb1111-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("44444444-4444-4444-4444-444444444444"), 100, 12345.67m, new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("22222222-2222-2222-2222-222222222223"), "Batch002", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bbbb2222-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("44444444-4444-4444-4444-444444444445"), 200, 12345.67m, new Guid("77777777-7777-7777-7777-777777777778") },
                    { new Guid("22222222-2222-2222-2222-222222222224"), "Batch003", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bbbb3333-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("44444444-4444-4444-4444-444444444446"), 150, 12345.67m, new Guid("77777777-7777-7777-7777-777777777779") },
                    { new Guid("22222222-2222-2222-2222-222222222225"), "Batch004", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bbbb4444-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("44444444-4444-4444-4444-444444444447"), 250, 12345.67m, new Guid("77777777-7777-7777-7777-777777777780") },
                    { new Guid("22222222-2222-2222-2222-222222222226"), "Batch005", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bbbb5555-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("44444444-4444-4444-4444-444444444448"), 300, 12345.67m, new Guid("77777777-7777-7777-7777-777777777781") },
                    { new Guid("22222222-2222-2222-2222-222222222227"), "Batch006", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bbbb6666-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("44444444-4444-4444-4444-444444444449"), 120, 12345.67m, new Guid("77777777-7777-7777-7777-777777777782") },
                    { new Guid("22222222-2222-2222-2222-222222222228"), "Batch007", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bbbb7777-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("44444444-4444-4444-4444-444444444444"), 400, 12345.67m, new Guid("77777777-7777-7777-7777-777777777783") },
                    { new Guid("22222222-2222-2222-2222-222222222229"), "Batch008", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bbbb8888-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("44444444-4444-4444-4444-444444444445"), 500, 12345.67m, new Guid("77777777-7777-7777-7777-777777777784") },
                    { new Guid("22222222-2222-2222-2222-222222222230"), "Batch009", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bbbb9999-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("44444444-4444-4444-4444-444444444446"), 550, 12345.67m, new Guid("77777777-7777-7777-7777-777777777785") },
                    { new Guid("22222222-2222-2222-2222-222222222231"), "Batch010", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bbbb0000-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("44444444-4444-4444-4444-444444444447"), 600, 12345.67m, new Guid("77777777-7777-7777-7777-777777777786") }
                });

            migrationBuilder.InsertData(
                table: "InboundOrders",
                columns: new[] { "Id", "ApprovedAt", "ApprovedById", "Code", "CreatedAt", "CreatedById", "ExpectedDate", "Note", "ReceivedDate", "Status", "SupplierId", "TotalAmount", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("88888888-8888-8888-8888-888888888888"), null, null, "IN001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("63a797f2-3fb3-40e0-ad4a-68668f80d5e0"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập hàng từ nhà cung cấp A", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, new Guid("44444444-4444-4444-4444-444444444444"), 1000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("88888888-8888-8888-8888-888888888889"), null, null, "IN002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("e3b319d4-21d5-4cb0-afb0-c7653959364a"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập hàng từ nhà cung cấp B", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new Guid("44444444-4444-4444-4444-444444444445"), 2000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("88888888-8888-8888-8888-888888888890"), null, null, "IN003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("22abd37d-4ba9-4653-9d9c-2f2172c00187"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập hàng từ nhà cung cấp C", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new Guid("44444444-4444-4444-4444-444444444446"), 1500.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("88888888-8888-8888-8888-888888888891"), null, null, "IN004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("763c9e4d-08e6-49a8-8cb8-4d2858a85a47"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập hàng từ nhà cung cấp D", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, new Guid("44444444-4444-4444-4444-444444444447"), 1800.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("88888888-8888-8888-8888-888888888892"), null, null, "IN005", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("cf7619fa-16b4-4838-86ae-eb4b019d7fd2"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập hàng từ nhà cung cấp E", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new Guid("44444444-4444-4444-4444-444444444448"), 2100.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("88888888-8888-8888-8888-888888888893"), null, null, "IN006", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("0e21804e-c6c6-4b03-9a8b-b995ba47db42"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập hàng từ nhà cung cấp F", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, new Guid("44444444-4444-4444-4444-444444444449"), 1200.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("88888888-8888-8888-8888-888888888894"), null, null, "IN007", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("8ea0799b-28e1-4974-a5b3-61d4206b7fc3"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập hàng từ nhà cung cấp G", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new Guid("44444444-4444-4444-4444-444444444450"), 2400.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("88888888-8888-8888-8888-888888888895"), null, null, "IN008", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("af918c45-5c3a-458d-b6dd-cfd0c4647456"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập hàng từ nhà cung cấp H", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new Guid("44444444-4444-4444-4444-444444444451"), 1300.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("88888888-8888-8888-8888-888888888896"), null, null, "IN009", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c64b9c5a-268f-4926-9dfa-e0b46e5ca7d4"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập hàng từ nhà cung cấp I", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, new Guid("44444444-4444-4444-4444-444444444452"), 2200.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("88888888-8888-8888-8888-888888888897"), null, null, "IN010", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("3294cdf8-79b3-4004-beb3-c5106b4e41a7"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập hàng từ nhà cung cấp J", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new Guid("44444444-4444-4444-4444-444444444453"), 2800.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "InternalTransfers",
                columns: new[] { "Id", "ApprovedAt", "ApprovedBy", "Code", "CreatedAt", "CreatedByID", "Note", "Status", "TransferDate", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("66666666-6666-6666-6666-666666666666"), null, null, "IT001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("397774d2-c3a2-48fd-bc91-4e850bcaa1aa"), "Chuyển hàng từ kho A đến kho B", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("66666666-6666-6666-6666-666666666667"), null, null, "IT002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("b194f0b9-c5cb-4892-8a77-306a72577717"), "Chuyển hàng từ kho B đến kho C", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("66666666-6666-6666-6666-666666666668"), null, null, "IT003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("807162a8-5ec2-4602-9c94-e7da0156fa9f"), "Chuyển hàng từ kho C đến kho D", 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("66666666-6666-6666-6666-666666666669"), null, null, "IT004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("2bee7cc1-e4f2-4622-a536-16bb347ed2de"), "Chuyển hàng từ kho D đến kho A", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("66666666-6666-6666-6666-666666666670"), null, null, "IT005", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("4f20cd8c-9af4-4443-9903-fc1dae872e9f"), "Chuyển hàng từ kho E đến kho F", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("66666666-6666-6666-6666-666666666671"), null, null, "IT006", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("2f557b44-976d-447b-b62b-ad109f92a7a8"), "Chuyển hàng từ kho F đến kho G", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("66666666-6666-6666-6666-666666666672"), null, null, "IT007", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("6a84e77c-acd8-41de-ace1-5beea52cf6b8"), "Chuyển hàng từ kho G đến kho H", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("66666666-6666-6666-6666-666666666673"), null, null, "IT008", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("e78da25a-6043-478b-820b-972ccd97fdd7"), "Chuyển hàng từ kho H đến kho A", 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("66666666-6666-6666-6666-666666666674"), null, null, "IT009", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("fe2dc3de-55d0-4794-808c-35b382b47cbb"), "Chuyển hàng từ kho I đến kho J", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("66666666-6666-6666-6666-666666666675"), null, null, "IT010", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("57cec3a7-e4b3-4a3f-853e-e8aa331305d7"), "Chuyển hàng từ kho J đến kho A", 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "OutboundOrderItems",
                columns: new[] { "Id", "BatchNumber", "OutboundOrderId", "ProductId", "Quantity", "UnitPrice", "ZoneId" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "Batch001", new Guid("aaaa1111-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("44444444-4444-4444-4444-444444444444"), 100, 12345.67m, new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("11111111-1111-1111-1111-111111111112"), "Batch002", new Guid("aaaa2222-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("44444444-4444-4444-4444-444444444445"), 200, 12345.67m, new Guid("77777777-7777-7777-7777-777777777778") },
                    { new Guid("11111111-1111-1111-1111-111111111113"), "Batch003", new Guid("aaaa3333-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("44444444-4444-4444-4444-444444444446"), 150, 12345.67m, new Guid("77777777-7777-7777-7777-777777777779") },
                    { new Guid("11111111-1111-1111-1111-111111111114"), "Batch004", new Guid("aaaa4444-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("44444444-4444-4444-4444-444444444447"), 250, 12345.67m, new Guid("77777777-7777-7777-7777-777777777780") },
                    { new Guid("11111111-1111-1111-1111-111111111115"), "Batch005", new Guid("aaaa5555-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("44444444-4444-4444-4444-444444444448"), 300, 12345.67m, new Guid("77777777-7777-7777-7777-777777777781") },
                    { new Guid("11111111-1111-1111-1111-111111111116"), "Batch006", new Guid("aaaa6666-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("44444444-4444-4444-4444-444444444449"), 120, 12345.67m, new Guid("77777777-7777-7777-7777-777777777782") },
                    { new Guid("11111111-1111-1111-1111-111111111117"), "Batch007", new Guid("aaaa7777-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("44444444-4444-4444-4444-444444444444"), 400, 12345.67m, new Guid("77777777-7777-7777-7777-777777777783") },
                    { new Guid("11111111-1111-1111-1111-111111111118"), "Batch008", new Guid("aaaa8888-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("44444444-4444-4444-4444-444444444445"), 500, 12345.67m, new Guid("77777777-7777-7777-7777-777777777784") },
                    { new Guid("11111111-1111-1111-1111-111111111119"), "Batch009", new Guid("aaaa9999-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("44444444-4444-4444-4444-444444444446"), 550, 12345.67m, new Guid("77777777-7777-7777-7777-777777777785") },
                    { new Guid("11111111-1111-1111-1111-111111111120"), "Batch010", new Guid("aaaa0000-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("44444444-4444-4444-4444-444444444447"), 600, 12345.67m, new Guid("77777777-7777-7777-7777-777777777786") }
                });

            migrationBuilder.InsertData(
                table: "OutboundOrders",
                columns: new[] { "Id", "ApprovedAt", "ApprovedById", "Code", "CreatedAt", "CreatedById", "CustomerId", "Note", "ShippedDate", "ShippingAddress", "Status", "TotalAmount", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("99999999-9999-9999-9999-999999999990"), null, null, "OUT010", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("3802e347-e392-47c8-bc53-77a22a001e3e"), new Guid("33333333-3333-3333-3333-333333333342"), "Giao hàng cho khách J", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bến Tre", 1, 11000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("99999999-9999-9999-9999-999999999991"), null, null, "OUT009", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("67d29c7e-cbb0-4068-948a-3edd2ff2c2d3"), new Guid("33333333-3333-3333-3333-333333333341"), "Giao hàng cho khách I", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hà Tĩnh", 0, 9500.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("99999999-9999-9999-9999-999999999992"), null, null, "OUT008", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("b13a6e81-9f62-4ca2-9029-871693450ebd"), new Guid("33333333-3333-3333-3333-333333333340"), "Giao hàng cho khách H", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hải Phòng", 2, 3500.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("99999999-9999-9999-9999-999999999993"), null, null, "OUT007", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bf513f7d-82f3-4e5d-bcf5-80c4ee38e076"), new Guid("33333333-3333-3333-3333-333333333339"), "Giao hàng cho khách G", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bắc Giang", 1, 9000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("99999999-9999-9999-9999-999999999994"), null, null, "OUT006", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("225ffeef-3ada-4e39-85d0-7114f8d47e35"), new Guid("33333333-3333-3333-3333-333333333338"), "Giao hàng cho khách F", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quảng Ninh", 0, 8000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("99999999-9999-9999-9999-999999999995"), null, null, "OUT005", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("6c813133-ba26-4b4c-8279-9d093d156dd9"), new Guid("33333333-3333-3333-3333-333333333337"), "Giao hàng cho khách E", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Huế", 1, 7000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("99999999-9999-9999-9999-999999999996"), null, null, "OUT004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("28db592f-7e1b-4c55-bd54-2957930a5011"), new Guid("33333333-3333-3333-3333-333333333336"), "Giao hàng cho khách D", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cần Thơ", 0, 5500.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("99999999-9999-9999-9999-999999999997"), null, null, "OUT003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("89f2db69-b9df-4101-8218-05e81851d21e"), new Guid("33333333-3333-3333-3333-333333333335"), "Giao hàng cho khách C", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đà Nẵng", 2, 4000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("99999999-9999-9999-9999-999999999998"), null, null, "OUT002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("df35f32e-dfbd-4d5d-a1ec-ff77727e6189"), new Guid("33333333-3333-3333-3333-333333333334"), "Giao hàng cho khách B", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hồ Chí Minh", 1, 6000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("99999999-9999-9999-9999-999999999999"), null, null, "OUT001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("285fd443-6c7f-4566-9c7b-51eaace2c312"), new Guid("33333333-3333-3333-3333-333333333333"), "Giao hàng cho khách A", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hà Nội", 0, 5000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "ProductLocations",
                columns: new[] { "Id", "ProductId", "Quantity", "UpdateAt", "ZoneId" },
                values: new object[,]
                {
                    { new Guid("88888888-8888-8288-8888-888888888888"), new Guid("44444444-4444-4444-4444-444444444444"), 100, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("88888888-8888-8288-8888-888888888889"), new Guid("44444444-4444-4444-4444-444444444445"), 200, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777778") },
                    { new Guid("88888888-8888-8288-8888-888888888890"), new Guid("44444444-4444-4444-4444-444444444446"), 150, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777779") },
                    { new Guid("88888888-8888-8288-8888-888888888891"), new Guid("44444444-4444-4444-4444-444444444447"), 250, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777780") },
                    { new Guid("88888888-8888-8288-8888-888888888892"), new Guid("44444444-4444-4444-4444-444444444448"), 300, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777781") },
                    { new Guid("88888888-8888-8288-8888-888888888893"), new Guid("44444444-4444-4444-4444-444444444449"), 120, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777782") },
                    { new Guid("88888888-8888-8288-8888-888888888894"), new Guid("44444444-4444-4444-4444-444444444444"), 400, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777783") },
                    { new Guid("88888888-8888-8288-8888-888888888895"), new Guid("44444444-4444-4444-4444-444444444445"), 500, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777784") },
                    { new Guid("88888888-8888-8288-8888-888888888896"), new Guid("44444444-4444-4444-4444-444444444446"), 550, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777785") },
                    { new Guid("88888888-8888-8288-8888-888888888897"), new Guid("44444444-4444-4444-4444-444444444447"), 600, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777786") }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Barcode", "BatchTracking", "CategoryId", "CreatedAt", "DeletedAt", "Description", "ExpiryDate", "Name", "SKU", "Unit", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("55555555-5555-5555-5555-555555555555"), "123456789", true, new Guid("77777777-7777-7777-7777-777777777777"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Mô tả sản phẩm A", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sản phẩm A", "P001", "Cái", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("55555555-5555-5555-5555-555555555556"), "987654321", false, new Guid("77777777-7777-7777-7777-777777777778"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Mô tả sản phẩm B", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sản phẩm B", "P002", "Hộp", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("55555555-5555-5555-5555-555555555557"), "111223344", true, new Guid("77777777-7777-7777-7777-777777777779"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Mô tả sản phẩm C", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sản phẩm C", "P003", "Kg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("55555555-5555-5555-5555-555555555558"), "333444555", false, new Guid("77777777-7777-7777-7777-777777777780"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Mô tả sản phẩm D", new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sản phẩm D", "P004", "Cái", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("55555555-5555-5555-5555-555555555559"), "667788990", true, new Guid("77777777-7777-7777-7777-777777777781"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Mô tả sản phẩm E", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sản phẩm E", "P005", "Chai", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("55555555-5555-5555-5555-555555555560"), "223344556", false, new Guid("77777777-7777-7777-7777-777777777782"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Mô tả sản phẩm F", new DateTime(2024, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sản phẩm F", "P006", "Cái", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("55555555-5555-5555-5555-555555555561"), "556677889", true, new Guid("77777777-7777-7777-7777-777777777783"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Mô tả sản phẩm G", new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sản phẩm G", "P007", "Lít", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("55555555-5555-5555-5555-555555555562"), "998877665", false, new Guid("77777777-7777-7777-7777-777777777784"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Mô tả sản phẩm H", new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sản phẩm H", "P008", "Cái", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("55555555-5555-5555-5555-555555555563"), "223344667", true, new Guid("77777777-7777-7777-7777-777777777785"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Mô tả sản phẩm I", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sản phẩm I", "P009", "Bộ", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("55555555-5555-5555-5555-555555555564"), "334455667", false, new Guid("77777777-7777-7777-7777-777777777786"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Mô tả sản phẩm J", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sản phẩm J", "P010", "Kg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Description", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Quản trị hệ thống", "Admin", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Quản lý kho", "Manager", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Nhân viên kho", "Staff", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Nhà cung cấp", "Supplier", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Khách hàng", "Customer", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Quản lý kho hàng", "Warehouse", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("ffffffff-ffff-ffff-ffff-fffffffffffa"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Nhân viên bán hàng", "Sales", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("ffffffff-ffff-ffff-ffff-fffffffffffb"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kế toán", "Accountant", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("ffffffff-ffff-ffff-ffff-fffffffffffc"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Quản lý vận chuyển", "Logistics", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Quản lý tồn kho", "Inventory", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "Address", "ContactPerson", "CreatedAt", "DeletedAt", "Email", "IsApproved", "Name", "Note", "Phone", "Status", "TaxCode", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("44444444-4444-4444-4444-444444444444"), "Hà Nội", "Nguyễn Văn A", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "supplierA@mail.com", true, "Nhà cung cấp A", null, "0902000001", 0, "123456789", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("44444444-4444-4444-4444-444444444445"), "Hồ Chí Minh", "Trần Thị B", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "supplierB@mail.com", true, "Nhà cung cấp B", null, "0902000002", 0, "987654321", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("44444444-4444-4444-4444-444444444446"), "Đà Nẵng", "Lê Thị C", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "supplierC@mail.com", true, "Nhà cung cấp C", null, "0902000003", 0, "112233445", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("44444444-4444-4444-4444-444444444447"), "Cần Thơ", "Phan Văn D", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "supplierD@mail.com", false, "Nhà cung cấp D", null, "0902000004", 1, "556677889", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("44444444-4444-4444-4444-444444444448"), "Huế", "Nguyễn Thị E", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "supplierE@mail.com", true, "Nhà cung cấp E", null, "0902000005", 0, "665544332", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("44444444-4444-4444-4444-444444444449"), "Quảng Ninh", "Trần Văn F", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "supplierF@mail.com", true, "Nhà cung cấp F", null, "0902000006", 0, "998877665", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("44444444-4444-4444-4444-444444444450"), "Bắc Giang", "Lê Văn G", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "supplierG@mail.com", true, "Nhà cung cấp G", null, "0902000007", 0, "112233556", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("44444444-4444-4444-4444-444444444451"), "Hải Phòng", "Phan Thị H", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "supplierH@mail.com", false, "Nhà cung cấp H", null, "0902000008", 1, "667788990", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("44444444-4444-4444-4444-444444444452"), "Hà Tĩnh", "Nguyễn Văn I", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "supplierI@mail.com", true, "Nhà cung cấp I", null, "0902000009", 0, "223344556", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("44444444-4444-4444-4444-444444444453"), "Bến Tre", "Trần Thị J", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "supplierJ@mail.com", true, "Nhà cung cấp J", null, "0902000010", 0, "332211445", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Email", "FullName", "Password", "Phone", "RoleID", "Status", "UpdatedAt", "Username" },
                values: new object[,]
                {
                    { new Guid("00000001-0001-0000-0000-000000000000"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user1@mail.com", "Nguyễn Văn A", "hashedPassword1", null, new Guid("11111111-1111-1111-1111-111111111111"), 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "user1" },
                    { new Guid("00000001-0002-0000-0000-000000000000"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user2@mail.com", "Trần Thị B", "hashedPassword2", null, new Guid("22222222-2222-2222-2222-222222222222"), 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "user2" },
                    { new Guid("00000001-0003-0000-0000-000000000000"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user3@mail.com", "Lê Thị C", "hashedPassword3", null, new Guid("33333333-3333-3333-3333-333333333333"), 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "user3" },
                    { new Guid("00000001-0004-0000-0000-000000000000"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user4@mail.com", "Phan Văn D", "hashedPassword4", null, new Guid("44444444-4444-4444-4444-444444444444"), 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "user4" },
                    { new Guid("00000001-0005-0000-0000-000000000000"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user5@mail.com", "Nguyễn Thị E", "hashedPassword5", null, new Guid("55555555-5555-5555-5555-555555555555"), 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "user5" },
                    { new Guid("00000001-0006-0000-0000-000000000000"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user6@mail.com", "Trần Văn F", "hashedPassword6", null, new Guid("66666666-6666-6666-6666-666666666666"), 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "user6" },
                    { new Guid("00000001-0007-0000-0000-000000000000"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user7@mail.com", "Lê Văn G", "hashedPassword7", null, new Guid("77777777-7777-7777-7777-777777777777"), 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "user7" },
                    { new Guid("00000001-0008-0000-0000-000000000000"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user8@mail.com", "Phan Thị H", "hashedPassword8", null, new Guid("88888888-8888-8888-8888-888888888888"), 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "user8" },
                    { new Guid("00000001-0010-0000-0000-000000000000"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user10@mail.com", "Trần Thị J", "hashedPassword10", null, new Guid("10101010-1010-1010-1010-101010101010"), 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "user10" }
                });

            migrationBuilder.InsertData(
                table: "Zones",
                columns: new[] { "Id", "Capacity", "CreatedAt", "DeletedAt", "Description", "Name", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("77777777-7777-7277-7777-777777777777"), 1000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho chứa dược phẩm", "Kho A", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7277-7777-777777777778"), 1200.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho chứa thực phẩm", "Kho B", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7277-7777-777777777779"), 1500.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho chứa mỹ phẩm", "Kho C", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7277-7777-777777777780"), 2000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho chứa hóa chất", "Kho D", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7277-7777-777777777781"), 1800.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho chứa thiết bị điện tử", "Kho E", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7277-7777-777777777782"), 1000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho chứa thực phẩm chức năng", "Kho F", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7277-7777-777777777783"), 1500.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho chứa dược phẩm", "Kho G", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7277-7777-777777777784"), 1200.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho chứa sách", "Kho H", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7277-7777-777777777785"), 1400.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho chứa giày dép", "Kho I", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7277-7777-777777777786"), 1300.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho chứa đồ chơi", "Kho J", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "InternalTransferItems",
                columns: new[] { "Id", "Batch", "FormZoneID", "InternalTransferId", "ProductID", "Quantity", "ToZoneID" },
                values: new object[,]
                {
                    { new Guid("77777777-7777-7777-7777-777777777777"), "Batch001", new Guid("99999999-9999-9999-9999-999999999999"), new Guid("66666666-6666-6666-6666-666666666666"), new Guid("55555555-5555-5555-5555-555555555555"), 100, new Guid("99999999-9999-9999-9999-999999999998") },
                    { new Guid("77777777-7777-7777-7777-777777777778"), "Batch002", new Guid("99999999-9999-9999-9999-999999999997"), new Guid("66666666-6666-6666-6666-666666666667"), new Guid("55555555-5555-5555-5555-555555555556"), 200, new Guid("99999999-9999-9999-9999-999999999996") },
                    { new Guid("77777777-7777-7777-7777-777777777779"), "Batch003", new Guid("99999999-9999-9999-9999-999999999995"), new Guid("66666666-6666-6666-6666-666666666668"), new Guid("55555555-5555-5555-5555-555555555557"), 150, new Guid("99999999-9999-9999-9999-999999999994") },
                    { new Guid("77777777-7777-7777-7777-777777777780"), "Batch004", new Guid("99999999-9999-9999-9999-999999999993"), new Guid("66666666-6666-6666-6666-666666666669"), new Guid("55555555-5555-5555-5555-555555555558"), 250, new Guid("99999999-9999-9999-9999-999999999992") },
                    { new Guid("77777777-7777-7777-7777-777777777781"), "Batch005", new Guid("99999999-9999-9999-9999-999999999991"), new Guid("66666666-6666-6666-6666-666666666670"), new Guid("55555555-5555-5555-5555-555555555559"), 300, new Guid("99999999-9999-9999-9999-999999999990") },
                    { new Guid("77777777-7777-7777-7777-777777777782"), "Batch006", new Guid("99999999-9999-9999-9999-999999999989"), new Guid("66666666-6666-6666-6666-666666666671"), new Guid("55555555-5555-5555-5555-555555555560"), 350, new Guid("99999999-9999-9999-9999-999999999988") },
                    { new Guid("77777777-7777-7777-7777-777777777783"), "Batch007", new Guid("99999999-9999-9999-9999-999999999987"), new Guid("66666666-6666-6666-6666-666666666672"), new Guid("55555555-5555-5555-5555-555555555561"), 400, new Guid("99999999-9999-9999-9999-999999999986") },
                    { new Guid("77777777-7777-7777-7777-777777777784"), "Batch008", new Guid("99999999-9999-9999-9999-999999999985"), new Guid("66666666-6666-6666-6666-666666666673"), new Guid("55555555-5555-5555-5555-555555555562"), 450, new Guid("99999999-9999-9999-9999-999999999984") },
                    { new Guid("77777777-7777-7777-7777-777777777785"), "Batch009", new Guid("99999999-9999-9999-9999-999999999983"), new Guid("66666666-6666-6666-6666-666666666674"), new Guid("55555555-5555-5555-5555-555555555563"), 500, new Guid("99999999-9999-9999-9999-999999999982") }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "RoleId", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { new Guid("55555555-5555-5255-5555-555555555555"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("10101010-1010-1010-1010-101010101010"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000000") },
                    { new Guid("55555555-5555-5255-5555-555555555556"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("20202020-2020-2020-2020-202020202020"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0002-0000-0000-000000000000") },
                    { new Guid("55555555-5555-5255-5555-555555555557"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("30303030-3030-3030-3030-303030303030"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0003-0000-0000-000000000000") },
                    { new Guid("55555555-5555-5255-5555-555555555558"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("40404040-4040-4040-4040-404040404040"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0004-0000-0000-000000000000") },
                    { new Guid("55555555-5555-5255-5555-555555555559"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("50505050-5050-5050-5050-505050505050"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0005-0000-0000-000000000000") },
                    { new Guid("55555555-5555-5255-5555-555555555560"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("60606060-6060-6060-6060-606060606060"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0006-0000-0000-000000000000") },
                    { new Guid("55555555-5555-5255-5555-555555555561"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("70707070-7070-7070-7070-707070707070"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0007-0000-0000-000000000000") },
                    { new Guid("55555555-5555-5255-5555-555555555562"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("80808080-8080-8080-8080-808080808080"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0008-0000-0000-000000000000") },
                    { new Guid("55555555-5555-5255-5555-555555555564"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("10101010-1010-1010-1010-101010101010"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0010-0000-0000-000000000000") }
                });

            migrationBuilder.InsertData(
                table: "UserZoneAssignments",
                columns: new[] { "Id", "AssignedById", "CreatedAt", "EndDate", "IsActive", "Note", "StartDate", "UpdatedAt", "UserId", "ZoneId" },
                values: new object[,]
                {
                    { new Guid("66666666-6666-6266-6666-666666666666"), new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Phân công kho A", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000000"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("66666666-6666-6266-6666-666666666667"), new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Phân công kho B", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0002-0000-0000-000000000000"), new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("66666666-6666-6266-6666-666666666668"), new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Phân công kho C", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0003-0000-0000-000000000000"), new Guid("33333333-3333-3333-3333-333333333333") },
                    { new Guid("66666666-6666-6266-6666-666666666669"), new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Phân công kho D", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0004-0000-0000-000000000000"), new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("66666666-6666-6266-6666-666666666670"), new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Phân công kho E", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0005-0000-0000-000000000000"), new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("66666666-6666-6266-6666-666666666671"), new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Phân công kho F", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0006-0000-0000-000000000000"), new Guid("66666666-6666-6666-6666-666666666666") },
                    { new Guid("66666666-6666-6266-6666-666666666672"), new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Phân công kho G", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0007-0000-0000-000000000000"), new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("66666666-6666-6266-6666-666666666673"), new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Phân công kho H", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0008-0000-0000-000000000000"), new Guid("88888888-8888-8888-8888-888888888888") },
                    { new Guid("66666666-6666-6266-6666-666666666675"), new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Phân công kho J", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0010-0000-0000-000000000000"), new Guid("00000000-0000-0000-0000-000000000000") }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Email", "FullName", "Password", "Phone", "RoleID", "Status", "UpdatedAt", "Username" },
                values: new object[] { new Guid("00000001-0009-0000-0000-000000000000"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user9@mail.com", "Nguyễn Văn I", "hashedPassword9", null, new Guid("99999999-9999-9999-9999-999999999999"), 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "user9" });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "RoleId", "UpdatedAt", "UserId" },
                values: new object[] { new Guid("55555555-5555-5255-5555-555555555563"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("90909090-9090-9090-9090-909090909090"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0009-0000-0000-000000000000") });

            migrationBuilder.InsertData(
                table: "UserZoneAssignments",
                columns: new[] { "Id", "AssignedById", "CreatedAt", "EndDate", "IsActive", "Note", "StartDate", "UpdatedAt", "UserId", "ZoneId" },
                values: new object[] { new Guid("66666666-6666-6266-6666-666666666674"), new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Phân công kho I", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0009-0000-0000-000000000000"), new Guid("99999999-9999-9999-9999-999999999999") });

            migrationBuilder.CreateIndex(
                name: "IX_InboundOrderItems_InboundOrderId",
                table: "InboundOrderItems",
                column: "InboundOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalTransferItems_InternalTransferId",
                table: "InternalTransferItems",
                column: "InternalTransferId");

            migrationBuilder.CreateIndex(
                name: "IX_OutboundOrderItems_OutboundOrderId",
                table: "OutboundOrderItems",
                column: "OutboundOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductLocations_ProductId",
                table: "ProductLocations",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductLocations_ZoneId",
                table: "ProductLocations",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UserId",
                table: "UserRoles",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleID",
                table: "Users",
                column: "RoleID");

            migrationBuilder.CreateIndex(
                name: "IX_UserZoneAssignments_UserId",
                table: "UserZoneAssignments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserZoneAssignments_ZoneId",
                table: "UserZoneAssignments",
                column: "ZoneId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "InboundOrderItems");

            migrationBuilder.DropTable(
                name: "InternalTransferItems");

            migrationBuilder.DropTable(
                name: "OutboundOrderItems");

            migrationBuilder.DropTable(
                name: "ProductLocations");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "UserZoneAssignments");

            migrationBuilder.DropTable(
                name: "InboundOrders");

            migrationBuilder.DropTable(
                name: "InternalTransfers");

            migrationBuilder.DropTable(
                name: "OutboundOrders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Zones");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
