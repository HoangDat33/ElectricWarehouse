using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wm_be.Migrations
{
    /// <inheritdoc />
    public partial class migrationDBseed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "UnitPrice",
                table: "OutboundOrderItems",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<int>(
                name: "UnitPrice",
                table: "InboundOrderItems",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "UnitPrice",
                value: 650);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222223"),
                column: "UnitPrice",
                value: 400);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222224"),
                column: "UnitPrice",
                value: 700);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222225"),
                column: "UnitPrice",
                value: 200);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222226"),
                column: "UnitPrice",
                value: 200);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222227"),
                column: "UnitPrice",
                value: 100);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222228"),
                column: "UnitPrice",
                value: 200);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222229"),
                column: "UnitPrice",
                value: 500);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222230"),
                column: "UnitPrice",
                value: 800);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222231"),
                column: "UnitPrice",
                value: 600);

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888888"),
                column: "CreatedById",
                value: new Guid("3dc9b142-6585-4030-9c62-b4975bd9d926"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888889"),
                column: "CreatedById",
                value: new Guid("21da9bad-73e8-4005-976c-2d8a70facf65"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888890"),
                column: "CreatedById",
                value: new Guid("c9c73e3c-22ae-455e-bd87-41846c65347a"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888891"),
                column: "CreatedById",
                value: new Guid("5df6a427-65eb-4cab-b0e1-a54688d62929"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888892"),
                column: "CreatedById",
                value: new Guid("92a6cd99-c87e-44f4-ab59-af10534c13e8"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888893"),
                column: "CreatedById",
                value: new Guid("05531343-3155-4c68-a45e-b5f2af5d65c4"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888894"),
                column: "CreatedById",
                value: new Guid("77da4651-368e-4440-9018-76bcd6fb4591"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888895"),
                column: "CreatedById",
                value: new Guid("0b5bf01a-b820-4acc-9bcb-a71bd29bb484"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888896"),
                column: "CreatedById",
                value: new Guid("803820a4-1088-4279-8067-c5577cd6cdca"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888897"),
                column: "CreatedById",
                value: new Guid("b68ddc27-e6e8-4668-8327-72a8e2cf9436"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                column: "CreatedByID",
                value: new Guid("6623fa0f-3b5c-41f8-a0b7-86dcbe57f19a"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666667"),
                column: "CreatedByID",
                value: new Guid("66098b22-a12c-4e8a-ba34-8091c2919f04"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666668"),
                column: "CreatedByID",
                value: new Guid("585b65a9-fde2-47c5-8bc8-8c77b78a7fb8"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666669"),
                column: "CreatedByID",
                value: new Guid("309f746d-6de9-4687-9b49-264058b81ed4"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666670"),
                column: "CreatedByID",
                value: new Guid("271b889a-9f39-4685-ae06-de78e26ff661"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666671"),
                column: "CreatedByID",
                value: new Guid("3b023d94-a301-40ae-a410-e0d5398fd15d"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666672"),
                column: "CreatedByID",
                value: new Guid("74d57bee-423d-4759-be9f-44a2fa099709"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666673"),
                column: "CreatedByID",
                value: new Guid("0ecc3970-3561-48fe-9eb2-a0e6610966e5"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666674"),
                column: "CreatedByID",
                value: new Guid("49764cb8-4c1d-4e2e-89dd-fcc2252ff5fe"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666675"),
                column: "CreatedByID",
                value: new Guid("cc18199a-e175-47f5-8b61-bb74b5b00c13"));

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "UnitPrice",
                value: 200);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111112"),
                column: "UnitPrice",
                value: 300);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111113"),
                column: "UnitPrice",
                value: 550);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111114"),
                column: "UnitPrice",
                value: 780);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111115"),
                column: "UnitPrice",
                value: 450);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111116"),
                column: "UnitPrice",
                value: 880);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111117"),
                column: "UnitPrice",
                value: 550);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111118"),
                column: "UnitPrice",
                value: 500);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111119"),
                column: "UnitPrice",
                value: 650);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111120"),
                column: "UnitPrice",
                value: 600);

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999990"),
                column: "CreatedById",
                value: new Guid("b35ca207-e1a4-4f92-8a5c-51219f681bd9"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999991"),
                column: "CreatedById",
                value: new Guid("ecc05c9b-68a9-42c9-8104-4ec134f0b1bc"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999992"),
                column: "CreatedById",
                value: new Guid("f3ee20db-6da7-4341-9108-2aa90223e217"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999993"),
                column: "CreatedById",
                value: new Guid("c8bdbff6-1f8f-4e2c-a648-2e89f0c9a9b8"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999994"),
                column: "CreatedById",
                value: new Guid("5fe58f1e-b89d-430d-84d8-4efda9c8d485"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999995"),
                column: "CreatedById",
                value: new Guid("3e83444b-0612-4245-9a8b-33ef47b55ac8"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999996"),
                column: "CreatedById",
                value: new Guid("294434c3-60a2-41bb-aa10-55496c31897e"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999997"),
                column: "CreatedById",
                value: new Guid("996501ab-0aae-4e34-a9eb-660ec26512b3"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999998"),
                column: "CreatedById",
                value: new Guid("b28b1a57-73d4-4a7d-abba-dab21bb42e73"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999999"),
                column: "CreatedById",
                value: new Guid("7bcbf7c3-b31d-46e2-8943-6089a7ec350a"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPrice",
                table: "OutboundOrderItems",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPrice",
                table: "InboundOrderItems",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222223"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222224"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222225"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222226"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222227"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222228"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222229"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222230"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222231"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888888"),
                column: "CreatedById",
                value: new Guid("63a797f2-3fb3-40e0-ad4a-68668f80d5e0"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888889"),
                column: "CreatedById",
                value: new Guid("e3b319d4-21d5-4cb0-afb0-c7653959364a"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888890"),
                column: "CreatedById",
                value: new Guid("22abd37d-4ba9-4653-9d9c-2f2172c00187"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888891"),
                column: "CreatedById",
                value: new Guid("763c9e4d-08e6-49a8-8cb8-4d2858a85a47"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888892"),
                column: "CreatedById",
                value: new Guid("cf7619fa-16b4-4838-86ae-eb4b019d7fd2"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888893"),
                column: "CreatedById",
                value: new Guid("0e21804e-c6c6-4b03-9a8b-b995ba47db42"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888894"),
                column: "CreatedById",
                value: new Guid("8ea0799b-28e1-4974-a5b3-61d4206b7fc3"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888895"),
                column: "CreatedById",
                value: new Guid("af918c45-5c3a-458d-b6dd-cfd0c4647456"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888896"),
                column: "CreatedById",
                value: new Guid("c64b9c5a-268f-4926-9dfa-e0b46e5ca7d4"));

            migrationBuilder.UpdateData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888897"),
                column: "CreatedById",
                value: new Guid("3294cdf8-79b3-4004-beb3-c5106b4e41a7"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                column: "CreatedByID",
                value: new Guid("397774d2-c3a2-48fd-bc91-4e850bcaa1aa"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666667"),
                column: "CreatedByID",
                value: new Guid("b194f0b9-c5cb-4892-8a77-306a72577717"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666668"),
                column: "CreatedByID",
                value: new Guid("807162a8-5ec2-4602-9c94-e7da0156fa9f"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666669"),
                column: "CreatedByID",
                value: new Guid("2bee7cc1-e4f2-4622-a536-16bb347ed2de"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666670"),
                column: "CreatedByID",
                value: new Guid("4f20cd8c-9af4-4443-9903-fc1dae872e9f"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666671"),
                column: "CreatedByID",
                value: new Guid("2f557b44-976d-447b-b62b-ad109f92a7a8"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666672"),
                column: "CreatedByID",
                value: new Guid("6a84e77c-acd8-41de-ace1-5beea52cf6b8"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666673"),
                column: "CreatedByID",
                value: new Guid("e78da25a-6043-478b-820b-972ccd97fdd7"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666674"),
                column: "CreatedByID",
                value: new Guid("fe2dc3de-55d0-4794-808c-35b382b47cbb"));

            migrationBuilder.UpdateData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666675"),
                column: "CreatedByID",
                value: new Guid("57cec3a7-e4b3-4a3f-853e-e8aa331305d7"));

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111112"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111113"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111114"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111115"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111116"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111117"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111118"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111119"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111120"),
                column: "UnitPrice",
                value: 12345.67m);

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999990"),
                column: "CreatedById",
                value: new Guid("3802e347-e392-47c8-bc53-77a22a001e3e"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999991"),
                column: "CreatedById",
                value: new Guid("67d29c7e-cbb0-4068-948a-3edd2ff2c2d3"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999992"),
                column: "CreatedById",
                value: new Guid("b13a6e81-9f62-4ca2-9029-871693450ebd"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999993"),
                column: "CreatedById",
                value: new Guid("bf513f7d-82f3-4e5d-bcf5-80c4ee38e076"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999994"),
                column: "CreatedById",
                value: new Guid("225ffeef-3ada-4e39-85d0-7114f8d47e35"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999995"),
                column: "CreatedById",
                value: new Guid("6c813133-ba26-4b4c-8279-9d093d156dd9"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999996"),
                column: "CreatedById",
                value: new Guid("28db592f-7e1b-4c55-bd54-2957930a5011"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999997"),
                column: "CreatedById",
                value: new Guid("89f2db69-b9df-4101-8218-05e81851d21e"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999998"),
                column: "CreatedById",
                value: new Guid("df35f32e-dfbd-4d5d-a1ec-ff77727e6189"));

            migrationBuilder.UpdateData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999999"),
                column: "CreatedById",
                value: new Guid("285fd443-6c7f-4566-9c7b-51eaace2c312"));
        }
    }
}
