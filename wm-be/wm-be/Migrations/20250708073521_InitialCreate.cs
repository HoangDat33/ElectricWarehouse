using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace wm_be.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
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
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                name: "InternalTransfers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedByID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApprovedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternalTransfers", x => x.Id);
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
                    OccupiedCapacity = table.Column<double>(type: "float", nullable: false),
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
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SKU = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Barcode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    BatchTracking = table.Column<bool>(type: "bit", nullable: false),
                    WarrantyPeriod = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.ForeignKey(
                        name: "FK_OutboundOrders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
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
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RoleID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    table.ForeignKey(
                        name: "FK_InboundOrders_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductLocations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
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
                name: "OutboundOrderItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OutboundOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductInfoJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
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

            migrationBuilder.CreateTable(
                name: "InboundOrderItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InboundOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductInfoJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WarrantyPeriod = table.Column<DateTime>(type: "datetime2", nullable: true)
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

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Description", "Name", "ParentId", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Danh mục thiết bị điện thoại", "Điện thoại di động", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("11111111-1111-1111-1111-111111111112"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Danh mục máy tính và linh kiện", "Máy tính & Phụ kiện", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address", "CreatedAt", "DeletedAt", "Email", "Name", "Phone", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-333333333340"), "123 Nguyễn Huệ, TP.HCM", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "tgdd@mail.com", "Cửa hàng Thế Giới Di Động", "0901000008", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("33333333-3333-3333-3333-333333333341"), "45 Lê Lợi, Hà Nội", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "fptshop@mail.com", "Công ty FPT Shop", "0901000009", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("33333333-3333-3333-3333-333333333342"), "78 Trần Phú, Đà Nẵng", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "cellphones@mail.com", "Cửa hàng CellphoneS", "0901000010", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "InternalTransfers",
                columns: new[] { "Id", "ApprovedAt", "ApprovedBy", "Code", "CreatedAt", "CreatedByID", "Note", "Status", "TransferDate", "UpdatedAt" },
                values: new object[] { new Guid("66666666-6666-6666-6666-666666666666"), null, null, "IT001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000001"), "Chuyển lô tai nghe từ Kho Linh kiện sang Kho Sản phẩm hoàn thiện", 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Description", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Quản trị hệ thống kho điện tử", "Admin", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Quản lý kho hàng điện tử", "Manager", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "Address", "ContactPerson", "CreatedAt", "DeletedAt", "Email", "IsApproved", "Name", "Note", "Phone", "Status", "TaxCode", "UpdatedAt" },
                values: new object[] { new Guid("44444444-4444-4444-4444-444444444450"), "KCN Yên Phong, Bắc Ninh", "Trần Văn Hùng", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "samsungvn@mail.com", true, "Công ty TNHH Samsung Việt Nam", null, "0902000001", 0, "123456789", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "Zones",
                columns: new[] { "Id", "Capacity", "CreatedAt", "DeletedAt", "Description", "Name", "OccupiedCapacity", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("77777777-7777-7777-7777-777777777777"), 1000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho lưu trữ linh kiện điện tử", "Kho Linh kiện", 1.0, 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7777-7777-777777777778"), 1200.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho lưu trữ sản phẩm điện tử hoàn thiện", "Kho Sản phẩm hoàn thiện", 1.0, 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7777-7777-777777777779"), 800.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho lưu trữ điện thoại thông minh", "Kho Smartphone", 1.0, 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7777-7777-777777777780"), 900.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho lưu trữ phụ kiện điện tử", "Kho Phụ kiện", 1.0, 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7777-7777-777777777781"), 1100.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho lưu trữ máy tính xách tay", "Kho Laptop", 1.0, 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7777-7777-777777777782"), 1300.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho lưu trữ thiết bị âm thanh", "Kho Âm thanh", 1.0, 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7777-7777-777777777783"), 700.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho dự phòng cho sản phẩm điện tử", "Kho Dự phòng A", 0.0, 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7777-7777-777777777784"), 950.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho dự phòng cho phụ kiện điện tử", "Kho Dự phòng B", 0.0, 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7777-7777-777777777785"), 1000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho lưu trữ hàng điện tử mới nhập", "Kho Hàng mới", 0.0, 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("77777777-7777-7777-7777-777777777786"), 1200.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Kho chuẩn bị hàng điện tử xuất kho", "Kho Hàng xuất", 0.0, 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "InboundOrders",
                columns: new[] { "Id", "ApprovedAt", "ApprovedById", "Code", "CreatedAt", "CreatedById", "ExpectedDate", "Note", "ReceivedDate", "Status", "SupplierId", "TotalAmount", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("bbbb0000-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), null, null, "IN010", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập lô phụ kiện từ Logitech", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, new Guid("44444444-4444-4444-4444-444444444450"), 12345670.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("bbbb1111-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), null, null, "IN001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập lô điện thoại từ Samsung", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, new Guid("44444444-4444-4444-4444-444444444450"), 1234567.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("bbbb2222-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), null, null, "IN002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập lô laptop từ Dell", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, new Guid("44444444-4444-4444-4444-444444444450"), 2469134.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("bbbb3333-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), null, null, "IN003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập lô tai nghe từ Sony", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, new Guid("44444444-4444-4444-4444-444444444450"), 3703701.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("bbbb4444-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), null, null, "IN004", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập lô điện thoại từ Oppo", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, new Guid("44444444-4444-4444-4444-444444444450"), 4938268.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("bbbb5555-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), null, null, "IN005", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập lô bàn phím từ Logitech", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, new Guid("44444444-4444-4444-4444-444444444450"), 6172835.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("bbbb6666-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), null, null, "IN006", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập lô linh kiện từ Samsung", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, new Guid("44444444-4444-4444-4444-444444444450"), 7407402.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("bbbb7777-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), null, null, "IN007", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập lô phụ kiện từ Sony", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, new Guid("44444444-4444-4444-4444-444444444450"), 8641969.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("bbbb8888-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), null, null, "IN008", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập lô điện thoại từ Apple", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, new Guid("44444444-4444-4444-4444-444444444450"), 9876536.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("bbbb9999-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), null, null, "IN009", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhập lô laptop từ Dell", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, new Guid("44444444-4444-4444-4444-444444444450"), 11111103.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "InternalTransferItems",
                columns: new[] { "Id", "Batch", "FormZoneID", "InternalTransferId", "ProductID", "Quantity", "ToZoneID" },
                values: new object[] { new Guid("77777777-7777-7777-7777-777777777777"), "Batch001", new Guid("77777777-7777-7777-7777-777777777777"), new Guid("66666666-6666-6666-6666-666666666666"), new Guid("44444444-4444-4444-4444-444444444444"), 50, new Guid("77777777-7777-7777-7777-777777777778") });

            migrationBuilder.InsertData(
                table: "OutboundOrders",
                columns: new[] { "Id", "ApprovedAt", "ApprovedById", "Code", "CreatedAt", "CreatedById", "CustomerId", "Note", "ShippedDate", "ShippingAddress", "Status", "TotalAmount", "UpdatedAt" },
                values: new object[] { new Guid("99999999-9999-9999-9999-999999999999"), null, null, "OUT001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000001"), new Guid("33333333-3333-3333-3333-333333333340"), "Giao lô iPhone cho Thế Giới Di Động", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "123 Nguyễn Huệ, TP.HCM", 0, 5000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Barcode", "BatchTracking", "CategoryId", "CreatedAt", "DeletedAt", "Description", "Name", "Price", "SKU", "SerialNumber", "Status", "Unit", "UpdatedAt", "WarrantyPeriod" },
                values: new object[,]
                {
                    { new Guid("44444444-4444-4444-4444-444444444444"), "123456789", true, new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Điện thoại Apple iPhone 14 Pro 128GB", "iPhone 14 Pro", 20000m, "EL001", "SN1001-XYA", 1, "Cái", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { new Guid("44444444-4444-4444-4444-444444444445"), "987654321", false, new Guid("11111111-1111-1111-1111-111111111112"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Laptop Dell XPS 13 i7 16GB", "Laptop Dell XPS 13", 50000m, "EL002", "SN2024-ABC", 1, "Cái", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { new Guid("44444444-4444-4444-4444-444444444446"), "123456780", true, new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Điện thoại Samsung Galaxy S23 256GB", "Samsung Galaxy S23", 50000m, "EL003", "SN3012-XYZ", 1, "Cái", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { new Guid("44444444-4444-4444-4444-444444444447"), "987654322", false, new Guid("11111111-1111-1111-1111-111111111112"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Tai nghe không dây Sony WH-1000XM5", "Tai nghe Sony WH-1000XM5", 30000m, "EL004", "SN4455-QRS", 1, "Cái", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { new Guid("44444444-4444-4444-4444-444444444448"), "123456781", true, new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Điện thoại Oppo Find X5 Pro 256GB", "Oppo Find X5 Pro", 7000m, "EL005", "SN5067-DEF", 1, "Cái", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { new Guid("44444444-4444-4444-4444-444444444449"), "987654323", false, new Guid("11111111-1111-1111-1111-111111111112"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bàn phím không dây Logitech MX Keys", "Bàn phím Logitech MX Keys", 60000m, "EL006", "SN1231-XKA", 1, "Cái", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Email", "FullName", "Password", "Phone", "RoleID", "Status", "UpdatedAt", "Username" },
                values: new object[,]
                {
                    { new Guid("00000001-0001-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin@mail.com", "Lê Minh Tuấn", "$2a$11$zz64FtulBbQQZLEPGD6JSuOwUL/0QUezTkSzSyDCQvwVem8FQkjou", null, new Guid("99999999-9999-9999-9999-999999999999"), 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin" },
                    { new Guid("00000001-0001-0000-0000-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "manager@mail.com", "Nguyễn Thị Hồng", "$2a$11$zz64FtulBbQQZLEPGD6JSuOwUL/0QUezTkSzSyDCQvwVem8FQkjou", null, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "manager" }
                });

            migrationBuilder.InsertData(
                table: "InboundOrderItems",
                columns: new[] { "Id", "BatchNumber", "InboundOrderId", "ProductInfoJson", "Quantity", "UnitPrice", "WarrantyPeriod", "ZoneId" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Batch001", new Guid("bbbb1111-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "{\"SKU\":\"EL001\",\"Name\":\"iPhone 14 Pro\",\"Description\":\"\\u0110i\\u1EC7n tho\\u1EA1i Apple iPhone 14 Pro 128GB\",\"Unit\":\"C\\u00E1i\",\"Price\":15000,\"Barcode\":\"123456789\"}", 100, 12345.67m, null, new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("22222222-2222-2222-2222-222222222223"), "Batch002", new Guid("bbbb2222-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "{\"SKU\":\"EL002\",\"Name\":\"Laptop Dell XPS 13\",\"Description\":\"Laptop Dell XPS 13 i7 16GB\",\"Unit\":\"C\\u00E1i\",\"Price\":25000,\"Barcode\":\"987654321\"}", 200, 12345.67m, null, new Guid("77777777-7777-7777-7777-777777777778") },
                    { new Guid("22222222-2222-2222-2222-222222222224"), "Batch003", new Guid("bbbb3333-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "{\"SKU\":\"EL003\",\"Name\":\"Samsung Galaxy S23\",\"Description\":\"\\u0110i\\u1EC7n tho\\u1EA1i Samsung Galaxy S23 256GB\",\"Unit\":\"C\\u00E1i\",\"Price\":20000,\"Barcode\":\"123456780\"}", 150, 12345.67m, null, new Guid("77777777-7777-7777-7777-777777777779") },
                    { new Guid("22222222-2222-2222-2222-222222222225"), "Batch004", new Guid("bbbb4444-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "{\"SKU\":\"EL004\",\"Name\":\"Tai nghe Sony WH-1000XM5\",\"Description\":\"Tai nghe kh\\u00F4ng d\\u00E2y Sony WH-1000XM5\",\"Unit\":\"C\\u00E1i\",\"Price\":10000,\"Barcode\":\"987654322\"}", 250, 12345.67m, null, new Guid("77777777-7777-7777-7777-777777777780") },
                    { new Guid("22222222-2222-2222-2222-222222222226"), "Batch005", new Guid("bbbb5555-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "{\"SKU\":\"EL005\",\"Name\":\"Oppo Find X5 Pro\",\"Description\":\"\\u0110i\\u1EC7n tho\\u1EA1i Oppo Find X5 Pro 256GB\",\"Unit\":\"C\\u00E1i\",\"Price\":23000,\"Barcode\":\"123456781\"}", 300, 12345.67m, null, new Guid("77777777-7777-7777-7777-777777777781") },
                    { new Guid("22222222-2222-2222-2222-222222222227"), "Batch006", new Guid("bbbb6666-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "{\"SKU\":\"EL006\",\"Name\":\"B\\u00E0n ph\\u00EDm Logitech MX Keys\",\"Description\":\"B\\u00E0n ph\\u00EDm kh\\u00F4ng d\\u00E2y Logitech MX Keys\",\"Unit\":\"C\\u00E1i\",\"Price\":5000,\"Barcode\":\"987654323\"}", 120, 12345.67m, null, new Guid("77777777-7777-7777-7777-777777777782") },
                    { new Guid("22222222-2222-2222-2222-222222222228"), "Batch007", new Guid("bbbb7777-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "{\"SKU\":\"EL001\",\"Name\":\"iPhone 14 Pro\",\"Description\":\"\\u0110i\\u1EC7n tho\\u1EA1i Apple iPhone 14 Pro 128GB\",\"Unit\":\"C\\u00E1i\",\"Price\":15000,\"Barcode\":\"123456789\"}", 400, 12345.67m, null, new Guid("77777777-7777-7777-7777-777777777783") },
                    { new Guid("22222222-2222-2222-2222-222222222229"), "Batch008", new Guid("bbbb8888-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "{\"SKU\":\"EL002\",\"Name\":\"Laptop Dell XPS 13\",\"Description\":\"Laptop Dell XPS 13 i7 16GB\",\"Unit\":\"C\\u00E1i\",\"Price\":25000,\"Barcode\":\"987654321\"}", 500, 12345.67m, null, new Guid("77777777-7777-7777-7777-777777777784") },
                    { new Guid("22222222-2222-2222-2222-222222222230"), "Batch009", new Guid("bbbb9999-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "{\"SKU\":\"EL003\",\"Name\":\"Samsung Galaxy S23\",\"Description\":\"\\u0110i\\u1EC7n tho\\u1EA1i Samsung Galaxy S23 256GB\",\"Unit\":\"C\\u00E1i\",\"Price\":20000,\"Barcode\":\"123456780\"}", 550, 12345.67m, null, new Guid("77777777-7777-7777-7777-777777777785") },
                    { new Guid("22222222-2222-2222-2222-222222222231"), "Batch010", new Guid("bbbb0000-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "{\"SKU\":\"EL004\",\"Name\":\"Tai nghe Sony WH-1000XM5\",\"Description\":\"Tai nghe kh\\u00F4ng d\\u00E2y Sony WH-1000XM5\",\"Unit\":\"C\\u00E1i\",\"Price\":10000,\"Barcode\":\"987654322\"}", 600, 12345.67m, null, new Guid("77777777-7777-7777-7777-777777777786") }
                });

            migrationBuilder.InsertData(
                table: "OutboundOrderItems",
                columns: new[] { "Id", "BatchNumber", "OutboundOrderId", "ProductInfoJson", "Quantity", "UnitPrice", "ZoneId" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), "Batch001", new Guid("99999999-9999-9999-9999-999999999999"), "{\"SKU\":\"EL001\",\"Name\":\"iPhone 14 Pro\",\"Description\":\"\\u0110i\\u1EC7n tho\\u1EA1i Apple iPhone 14 Pro 128GB\",\"Unit\":\"C\\u00E1i\",\"Price\":15000,\"Barcode\":\"123456789\"}", 50, 700m, new Guid("77777777-7777-7777-7777-777777777777") });

            migrationBuilder.InsertData(
                table: "ProductLocations",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "ProductId", "UpdateAt", "ZoneId" },
                values: new object[,]
                {
                    { new Guid("88888888-8888-8888-8888-888888888888"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("88888888-8888-8888-8888-888888888889"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("44444444-4444-4444-4444-444444444445"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777778") },
                    { new Guid("88888888-8888-8888-8888-888888888890"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("44444444-4444-4444-4444-444444444446"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777779") },
                    { new Guid("88888888-8888-8888-8888-888888888891"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("44444444-4444-4444-4444-444444444447"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777780") },
                    { new Guid("88888888-8888-8888-8888-888888888892"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("44444444-4444-4444-4444-444444444448"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777781") },
                    { new Guid("88888888-8888-8888-8888-888888888893"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new Guid("44444444-4444-4444-4444-444444444449"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("77777777-7777-7777-7777-777777777782") }
                });

            migrationBuilder.InsertData(
                table: "UserZoneAssignments",
                columns: new[] { "Id", "AssignedById", "CreatedAt", "EndDate", "IsActive", "Note", "StartDate", "UpdatedAt", "UserId", "ZoneId" },
                values: new object[] { new Guid("66666666-6666-6666-6666-666666666666"), new Guid("00000001-0001-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Phân công quản lý Kho Linh kiện", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000001-0001-0000-0000-000000000001"), new Guid("77777777-7777-7777-7777-777777777777") });

            migrationBuilder.CreateIndex(
                name: "IX_InboundOrderItems_InboundOrderId",
                table: "InboundOrderItems",
                column: "InboundOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_InboundOrders_SupplierId",
                table: "InboundOrders",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalTransferItems_InternalTransferId",
                table: "InternalTransferItems",
                column: "InternalTransferId");

            migrationBuilder.CreateIndex(
                name: "IX_OutboundOrderItems_OutboundOrderId",
                table: "OutboundOrderItems",
                column: "OutboundOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OutboundOrders_CustomerId",
                table: "OutboundOrders",
                column: "CustomerId");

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
                name: "InboundOrderItems");

            migrationBuilder.DropTable(
                name: "InternalTransferItems");

            migrationBuilder.DropTable(
                name: "OutboundOrderItems");

            migrationBuilder.DropTable(
                name: "ProductLocations");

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
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
