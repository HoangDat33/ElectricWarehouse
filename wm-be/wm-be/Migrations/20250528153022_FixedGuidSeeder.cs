using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace wm_be.Migrations
{
    /// <inheritdoc />
    public partial class FixedGuidSeeder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("22b9585d-7626-44ab-9552-f3b595fee828"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("57f51864-6a7f-4d72-b5dc-61adf4dd07ef"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("750ffd41-024d-4604-9b24-d246fe937e6c"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("cccc7903-e00e-43e0-9411-843a58d24d08"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("ea0f6623-5ab1-4ff7-9ec4-717161832568"));

            migrationBuilder.DeleteData(
                table: "ExpiredItemHistories",
                keyColumn: "Id",
                keyValue: new Guid("0f5de019-4cde-4134-8a96-2a891f11af6e"));

            migrationBuilder.DeleteData(
                table: "ExpiredItemHistories",
                keyColumn: "Id",
                keyValue: new Guid("69af672f-6bf1-4c13-a49e-9734f039cf7b"));

            migrationBuilder.DeleteData(
                table: "ExpiredItemHistories",
                keyColumn: "Id",
                keyValue: new Guid("83abac67-95a7-48a5-956e-5b5adec236e0"));

            migrationBuilder.DeleteData(
                table: "ExpiredItemHistories",
                keyColumn: "Id",
                keyValue: new Guid("d0a511f7-008d-4e4d-9c8e-871626744e88"));

            migrationBuilder.DeleteData(
                table: "ExpiredItemHistories",
                keyColumn: "Id",
                keyValue: new Guid("f473e143-1e94-4d0c-9125-9f2aa0c599d4"));

            migrationBuilder.DeleteData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("3c463baf-c332-4577-9869-11a79e4b6699"));

            migrationBuilder.DeleteData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("64dd2fb6-2eb7-4599-997d-7d7356cdc0ee"));

            migrationBuilder.DeleteData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("6f111c24-9511-45df-8723-780727424a2c"));

            migrationBuilder.DeleteData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("a5664abb-3202-4ebf-b8db-cf16773d9bf8"));

            migrationBuilder.DeleteData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("d7cac226-7c50-4748-816f-9009d2dceaba"));

            migrationBuilder.DeleteData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("2f0f34f6-2804-4d37-86b1-cdfd953467fc"));

            migrationBuilder.DeleteData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("506a14b7-c2fb-421d-8d77-816318dc99a2"));

            migrationBuilder.DeleteData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("904d5a43-19dd-472e-b4d9-b2e22b279dc2"));

            migrationBuilder.DeleteData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("cab0ce74-0b2c-40c4-b04f-965a0a3d92aa"));

            migrationBuilder.DeleteData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("e878bbfe-e9ca-4642-b472-2268b6cefc6e"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("01cdf9b7-80f1-4a13-a152-cbd6f4fa7fec"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("0d3ece83-fae9-4d22-a8ad-b07a0d0393c4"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("2227dad4-75b0-4796-af4a-d5e24d613bde"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("59b4e3c0-16d9-46e0-8246-6acecbe6114f"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("b6e7bdfd-7334-41aa-af5c-9a036cc43707"));

            migrationBuilder.DeleteData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("3e6acf81-ac69-49d7-9f33-bee610063272"));

            migrationBuilder.DeleteData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("45be3644-450b-44c9-8332-39513a195dc0"));

            migrationBuilder.DeleteData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("abfa0355-4ea6-48f7-951c-8968dfbb5849"));

            migrationBuilder.DeleteData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("af2ddc90-179b-487e-ae34-831ee579c30a"));

            migrationBuilder.DeleteData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("ecffeb90-001e-4d80-80a6-dc15ea049171"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("3552d0f5-6540-40d8-87d5-791195494beb"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("3c3ce48c-565d-427e-b41c-e39671fc151f"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("a58fbb93-392b-498f-8111-964e83874f41"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("f03fa4fd-d457-4422-b212-8203e0a5a8a2"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("f13e83d6-3479-4189-ac3a-454c73e77e57"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("429a577b-2530-4f77-bfe7-084d310cccd9"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("8a634df0-8bf0-45fe-9e3d-ae440d289bb1"));

            migrationBuilder.DeleteData(
                table: "ZoneItems",
                keyColumn: "Id",
                keyValue: new Guid("00ef1120-2bfc-44de-b2fb-06144bd1383a"));

            migrationBuilder.DeleteData(
                table: "ZoneItems",
                keyColumn: "Id",
                keyValue: new Guid("47027191-3201-48d4-9a6e-5746db3f755d"));

            migrationBuilder.DeleteData(
                table: "ZoneItems",
                keyColumn: "Id",
                keyValue: new Guid("564b2198-da29-4f14-98fe-12693b797f71"));

            migrationBuilder.DeleteData(
                table: "ZoneItems",
                keyColumn: "Id",
                keyValue: new Guid("e145a75f-323a-4369-940a-923f2a357593"));

            migrationBuilder.DeleteData(
                table: "ZoneItems",
                keyColumn: "Id",
                keyValue: new Guid("f17a3d7d-2636-4eb4-9689-9d8160555352"));

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("12245e66-0edf-4038-8ab9-3526f2e1b773"));

            migrationBuilder.DeleteData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("0584d29e-1b28-466e-8d0c-96b767879cce"));

            migrationBuilder.DeleteData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("0670bf70-06e9-42d8-8137-784f1ed933b9"));

            migrationBuilder.DeleteData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("0e78e094-9ef4-49ae-a0ef-680be3d90ad5"));

            migrationBuilder.DeleteData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("1a022c1e-3ae8-4f56-b0e3-97ba4924c3d8"));

            migrationBuilder.DeleteData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("f61fa4a8-faef-4cb4-9049-a5e74d49b6db"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("4738c77b-7823-4061-b157-3c1c5a08899d"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("8e9439dc-7d59-448c-be7a-bc0032361219"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("aac582cd-0789-4699-b1e5-d90f516a315d"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("c4dde8f0-6a68-4ac6-8361-1d2884b02e12"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("fd3f65fa-1de4-4158-be1f-ee65e5f86ec2"));

            migrationBuilder.DeleteData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("501cbd62-2740-4d11-a21c-0a01beaea835"));

            migrationBuilder.DeleteData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("5931d921-54e9-477b-b810-265c035d3399"));

            migrationBuilder.DeleteData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("c2614293-3f83-4a71-b111-a7d29461fd20"));

            migrationBuilder.DeleteData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("c2db966d-84b4-4f40-b1f2-7776ab61a050"));

            migrationBuilder.DeleteData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("c76087c8-1f72-48f5-b7f7-f9386d86f537"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("0588fb3d-2769-4036-8021-68e3419fcd55"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("2785c0b9-f9d3-416f-8053-69aa8ae306b4"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("7a1fe4a2-8be3-41ea-a51c-5f181e5a1697"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("df597af5-f3a3-4a44-9474-87ef290e0334"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("fd860d6e-d977-4721-8396-e49808eef14e"));

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("1af5c6bf-fed0-42a9-ac6a-898741b5e8b0"));

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("861b7ff2-3af6-4836-8621-45d3325aa384"));

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("8a6b8b5b-10d6-4543-90be-0b7262847016"));

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("933e7109-2294-4d88-a35b-5594be786f36"));

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("d8f91005-1da4-4a0f-99cf-390a41144d02"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("44b1d810-6eb5-477b-916d-5f639bf7f257"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("b136a11e-bb01-49df-a926-eb5cf17098aa"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("e0236484-22c0-471d-aeab-0532a9add518"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("f8fda835-322e-43f1-9c27-8688a8c5fb5b"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("fc41bb28-ac5a-4211-a67a-62081554bb0b"));

            migrationBuilder.DeleteData(
                table: "Warehouses",
                keyColumn: "Id",
                keyValue: new Guid("2e6449ad-2f0f-4ee1-8967-202d79068ab3"));

            migrationBuilder.DeleteData(
                table: "Warehouses",
                keyColumn: "Id",
                keyValue: new Guid("6f41667f-604a-40fa-966f-23176b32514d"));

            migrationBuilder.DeleteData(
                table: "Warehouses",
                keyColumn: "Id",
                keyValue: new Guid("7ab9ad3c-a1a8-41ce-abcb-1b14a501c389"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("32c8a117-c941-425f-8548-193eef13fd20"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("426bc3aa-de09-4d83-9534-dd7fd7acd206"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("68f991d7-a987-4dc8-949b-231bfb95df5c"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("d9158b40-9f61-4480-b6a9-be37eff9de56"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("d9601ebc-53f8-4396-a25d-3e8b78431a65"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("dd4c3c9e-8fcf-49ca-bf2c-bfe3e9f0a6c1"));

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "DeletedAt", "IsApproved", "Name", "Reason", "Status", "UpdatedAt", "UpdatedById" },
                values: new object[,]
                {
                    { new Guid("30000000-0000-0000-0000-000000000001"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(1414), new Guid("00000000-0000-0000-0000-000000000001"), null, true, "Thịt", "Seed", 0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(1417), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("30000000-0000-0000-0000-000000000002"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(2703), new Guid("00000000-0000-0000-0000-000000000001"), null, true, "Rau củ", "Seed", 0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(2705), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(2776), new Guid("00000000-0000-0000-0000-000000000001"), null, true, "Đồ khô", "Seed", 0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(2776), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("30000000-0000-0000-0000-000000000004"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(2780), new Guid("00000000-0000-0000-0000-000000000001"), null, true, "Đồ đông lạnh", "Seed", 0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(2780), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("30000000-0000-0000-0000-000000000005"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(2783), new Guid("00000000-0000-0000-0000-000000000001"), null, true, "Gia vị", "Seed", 0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(2783), new Guid("00000000-0000-0000-0000-000000000001") }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address", "CreatedAt", "DeletedAt", "IsApproved", "Name", "Phone", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("80000000-0000-0000-0000-000000000001"), "Địa chỉ KH 1", new DateTime(2025, 5, 28, 22, 30, 22, 283, DateTimeKind.Local).AddTicks(9755), null, true, "Khách hàng 1", "0998888801", 0, new DateTime(2025, 5, 28, 22, 30, 22, 283, DateTimeKind.Local).AddTicks(9758) },
                    { new Guid("80000000-0000-0000-0000-000000000002"), "Địa chỉ KH 2", new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(683), null, true, "Khách hàng 2", "0998888802", 0, new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(684) },
                    { new Guid("80000000-0000-0000-0000-000000000003"), "Địa chỉ KH 3", new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(699), null, true, "Khách hàng 3", "0998888803", 0, new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(699) },
                    { new Guid("80000000-0000-0000-0000-000000000004"), "Địa chỉ KH 4", new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(704), null, true, "Khách hàng 4", "0998888804", 0, new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(704) },
                    { new Guid("80000000-0000-0000-0000-000000000005"), "Địa chỉ KH 5", new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(708), null, true, "Khách hàng 5", "0998888805", 0, new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(708) }
                });

            migrationBuilder.InsertData(
                table: "ExpiredItemHistories",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Note", "UpdatedAt", "ZoneItemId" },
                values: new object[,]
                {
                    { new Guid("95000000-0000-0000-0000-000000000000"), new DateTime(2025, 5, 28, 22, 30, 22, 286, DateTimeKind.Local).AddTicks(915), null, "Hết hạn đợt 1", new DateTime(2025, 5, 28, 22, 30, 22, 286, DateTimeKind.Local).AddTicks(917), new Guid("60000000-0000-0000-0000-000000000000") },
                    { new Guid("95000000-0000-0000-0000-000000000001"), new DateTime(2025, 5, 28, 22, 30, 22, 286, DateTimeKind.Local).AddTicks(1696), null, "Hết hạn đợt 2", new DateTime(2025, 5, 28, 22, 30, 22, 286, DateTimeKind.Local).AddTicks(1698), new Guid("60000000-0000-0000-0000-000000000001") },
                    { new Guid("95000000-0000-0000-0000-000000000002"), new DateTime(2025, 5, 28, 22, 30, 22, 286, DateTimeKind.Local).AddTicks(1712), null, "Hết hạn đợt 3", new DateTime(2025, 5, 28, 22, 30, 22, 286, DateTimeKind.Local).AddTicks(1713), new Guid("60000000-0000-0000-0000-000000000002") },
                    { new Guid("95000000-0000-0000-0000-000000000003"), new DateTime(2025, 5, 28, 22, 30, 22, 286, DateTimeKind.Local).AddTicks(1716), null, "Hết hạn đợt 4", new DateTime(2025, 5, 28, 22, 30, 22, 286, DateTimeKind.Local).AddTicks(1717), new Guid("60000000-0000-0000-0000-000000000003") },
                    { new Guid("95000000-0000-0000-0000-000000000004"), new DateTime(2025, 5, 28, 22, 30, 22, 286, DateTimeKind.Local).AddTicks(1720), null, "Hết hạn đợt 5", new DateTime(2025, 5, 28, 22, 30, 22, 286, DateTimeKind.Local).AddTicks(1720), new Guid("60000000-0000-0000-0000-000000000004") }
                });

            migrationBuilder.InsertData(
                table: "InboundOrders",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "DeletedAt", "Signed", "SupplierId", "UpdatedAt", "ZoneId" },
                values: new object[,]
                {
                    { new Guid("90000000-0000-0000-0000-000000000002"), new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000001"), null, "Người nhận 1", new Guid("70000000-0000-0000-0000-000000000003"), new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(3483), new Guid("20000000-0000-0000-0000-000000000002") },
                    { new Guid("90000000-0000-0000-0000-000000000003"), new DateTime(2024, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000001"), null, "Người nhận 2", new Guid("70000000-0000-0000-0000-000000000004"), new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(4655), new Guid("20000000-0000-0000-0000-000000000003") },
                    { new Guid("90000000-0000-0000-0000-000000000004"), new DateTime(2024, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000001"), null, "Người nhận 3", new Guid("70000000-0000-0000-0000-000000000005"), new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(4678), new Guid("20000000-0000-0000-0000-000000000004") },
                    { new Guid("90000000-0000-0000-0000-000000000005"), new DateTime(2024, 2, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000001"), null, "Người nhận 4", new Guid("70000000-0000-0000-0000-000000000006"), new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(4683), new Guid("20000000-0000-0000-0000-000000000005") },
                    { new Guid("90000000-0000-0000-0000-000000000006"), new DateTime(2024, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000001"), null, "Người nhận 5", new Guid("70000000-0000-0000-0000-000000000002"), new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(4687), new Guid("20000000-0000-0000-0000-000000000006") }
                });

            migrationBuilder.InsertData(
                table: "InternalTransfers",
                columns: new[] { "Id", "CreatedAt", "Quantity", "Reason", "ReceiverWarehouseId", "ReceiverZoneId", "SourceWarehouseId", "Status", "ZoneItemId" },
                values: new object[,]
                {
                    { new Guid("94000000-0000-0000-0000-000000000002"), new DateTime(2024, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, "Luân chuyển định kỳ", new Guid("10000000-0000-0000-0000-000000000003"), new Guid("20000000-0000-0000-0000-000000000002"), new Guid("10000000-0000-0000-0000-000000000002"), 1, new Guid("60000000-0000-0000-0000-000000000001") },
                    { new Guid("94000000-0000-0000-0000-000000000003"), new DateTime(2024, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, "Luân chuyển định kỳ", new Guid("10000000-0000-0000-0000-000000000003"), new Guid("20000000-0000-0000-0000-000000000002"), new Guid("10000000-0000-0000-0000-000000000002"), 1, new Guid("60000000-0000-0000-0000-000000000002") },
                    { new Guid("94000000-0000-0000-0000-000000000004"), new DateTime(2024, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, "Luân chuyển định kỳ", new Guid("10000000-0000-0000-0000-000000000003"), new Guid("20000000-0000-0000-0000-000000000002"), new Guid("10000000-0000-0000-0000-000000000002"), 1, new Guid("60000000-0000-0000-0000-000000000003") },
                    { new Guid("94000000-0000-0000-0000-000000000005"), new DateTime(2024, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, "Luân chuyển định kỳ", new Guid("10000000-0000-0000-0000-000000000003"), new Guid("20000000-0000-0000-0000-000000000002"), new Guid("10000000-0000-0000-0000-000000000002"), 1, new Guid("60000000-0000-0000-0000-000000000004") },
                    { new Guid("94000000-0000-0000-0000-000000000006"), new DateTime(2024, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, "Luân chuyển định kỳ", new Guid("10000000-0000-0000-0000-000000000003"), new Guid("20000000-0000-0000-0000-000000000002"), new Guid("10000000-0000-0000-0000-000000000002"), 1, new Guid("60000000-0000-0000-0000-000000000000") }
                });

            migrationBuilder.InsertData(
                table: "OutboundOrders",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "CustomerId", "DeletedAt", "Quantity", "Signed", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("92000000-0000-0000-0000-000000000002"), new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000002"), new Guid("80000000-0000-0000-0000-000000000002"), null, 40, "Người xuất 1", new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(538) },
                    { new Guid("92000000-0000-0000-0000-000000000003"), new DateTime(2024, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000002"), new Guid("80000000-0000-0000-0000-000000000003"), null, 50, "Người xuất 2", new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(1668) },
                    { new Guid("92000000-0000-0000-0000-000000000004"), new DateTime(2024, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000002"), new Guid("80000000-0000-0000-0000-000000000004"), null, 60, "Người xuất 3", new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(1685) },
                    { new Guid("92000000-0000-0000-0000-000000000005"), new DateTime(2024, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000002"), new Guid("80000000-0000-0000-0000-000000000005"), null, 70, "Người xuất 4", new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(1689) },
                    { new Guid("92000000-0000-0000-0000-000000000006"), new DateTime(2024, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("00000000-0000-0000-0000-000000000002"), new Guid("80000000-0000-0000-0000-000000000001"), null, 80, "Người xuất 5", new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(1740) }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "Address", "CreatedAt", "DeletedAt", "Email", "IsApproved", "Name", "Phone", "Status", "TaxCode", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("70000000-0000-0000-0000-000000000002"), "Địa chỉ NCC 1", new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(9801), null, "supplier1@mail.com", true, "Nhà cung cấp 1", "0912345601", 0, "TAX0001", new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(9804) },
                    { new Guid("70000000-0000-0000-0000-000000000003"), "Địa chỉ NCC 2", new DateTime(2025, 5, 28, 22, 30, 22, 283, DateTimeKind.Local).AddTicks(7364), null, "supplier2@mail.com", true, "Nhà cung cấp 2", "0912345602", 0, "TAX0002", new DateTime(2025, 5, 28, 22, 30, 22, 283, DateTimeKind.Local).AddTicks(7368) },
                    { new Guid("70000000-0000-0000-0000-000000000004"), "Địa chỉ NCC 3", new DateTime(2025, 5, 28, 22, 30, 22, 283, DateTimeKind.Local).AddTicks(7390), null, "supplier3@mail.com", true, "Nhà cung cấp 3", "0912345603", 0, "TAX0003", new DateTime(2025, 5, 28, 22, 30, 22, 283, DateTimeKind.Local).AddTicks(7390) },
                    { new Guid("70000000-0000-0000-0000-000000000005"), "Địa chỉ NCC 4", new DateTime(2025, 5, 28, 22, 30, 22, 283, DateTimeKind.Local).AddTicks(7396), null, "supplier4@mail.com", true, "Nhà cung cấp 4", "0912345604", 0, "TAX0004", new DateTime(2025, 5, 28, 22, 30, 22, 283, DateTimeKind.Local).AddTicks(7397) },
                    { new Guid("70000000-0000-0000-0000-000000000006"), "Địa chỉ NCC 5", new DateTime(2025, 5, 28, 22, 30, 22, 283, DateTimeKind.Local).AddTicks(7407), null, "supplier5@mail.com", true, "Nhà cung cấp 5", "0912345605", 0, "TAX0005", new DateTime(2025, 5, 28, 22, 30, 22, 283, DateTimeKind.Local).AddTicks(7408) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AssignedWarehouseId", "Avatar", "CreatedAt", "DeletedAt", "Email", "FirstName", "LastName", "Password", "Phone", "Role", "Status", "UpdatedAt", "Username" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), null, "", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user1@warehouse.com", "User", "1", "hashed123", "0900000001", 0, 0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "user1" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), null, "", new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user2@warehouse.com", "User", "2", "hashed123", "0900000002", 0, 0, new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "user2" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), null, "", new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user3@warehouse.com", "User", "3", "hashed123", "0900000003", 0, 0, new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "user3" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), null, "", new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user4@warehouse.com", "User", "4", "hashed123", "0900000004", 0, 0, new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "user4" },
                    { new Guid("00000000-0000-0000-0000-000000000005"), null, "", new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "user5@warehouse.com", "User", "5", "hashed123", "0900000005", 0, 0, new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "user5" }
                });

            migrationBuilder.InsertData(
                table: "InboundOrderItems",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "ExpiredDate", "InboundOrderId", "ProductId", "Quantity", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("91000000-0000-0000-0000-000000000000"), new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(7033), null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("90000000-0000-0000-0000-000000000002"), new Guid("40000000-0000-0000-0000-000000000001"), 50, new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(7036) },
                    { new Guid("91000000-0000-0000-0000-000000000001"), new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(8138), null, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("90000000-0000-0000-0000-000000000003"), new Guid("40000000-0000-0000-0000-000000000002"), 55, new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(8139) },
                    { new Guid("91000000-0000-0000-0000-000000000002"), new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(8150), null, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("90000000-0000-0000-0000-000000000004"), new Guid("40000000-0000-0000-0000-000000000003"), 60, new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(8150) },
                    { new Guid("91000000-0000-0000-0000-000000000003"), new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(8154), null, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("90000000-0000-0000-0000-000000000005"), new Guid("40000000-0000-0000-0000-000000000004"), 65, new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(8154) },
                    { new Guid("91000000-0000-0000-0000-000000000004"), new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(8158), null, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("90000000-0000-0000-0000-000000000006"), new Guid("40000000-0000-0000-0000-000000000005"), 70, new DateTime(2025, 5, 28, 22, 30, 22, 284, DateTimeKind.Local).AddTicks(8158) }
                });

            migrationBuilder.InsertData(
                table: "OutboundOrderItems",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "OutboundOrderId", "Quantity", "UpdatedAt", "ZoneItemId" },
                values: new object[,]
                {
                    { new Guid("93000000-0000-0000-0000-000000000000"), new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(4018), null, new Guid("92000000-0000-0000-0000-000000000002"), 20, new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(4020), new Guid("60000000-0000-0000-0000-000000000000") },
                    { new Guid("93000000-0000-0000-0000-000000000001"), new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(5144), null, new Guid("92000000-0000-0000-0000-000000000003"), 21, new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(5146), new Guid("60000000-0000-0000-0000-000000000001") },
                    { new Guid("93000000-0000-0000-0000-000000000002"), new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(5157), null, new Guid("92000000-0000-0000-0000-000000000004"), 22, new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(5157), new Guid("60000000-0000-0000-0000-000000000002") },
                    { new Guid("93000000-0000-0000-0000-000000000003"), new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(5166), null, new Guid("92000000-0000-0000-0000-000000000005"), 23, new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(5166), new Guid("60000000-0000-0000-0000-000000000003") },
                    { new Guid("93000000-0000-0000-0000-000000000004"), new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(5170), null, new Guid("92000000-0000-0000-0000-000000000006"), 24, new DateTime(2025, 5, 28, 22, 30, 22, 285, DateTimeKind.Local).AddTicks(5170), new Guid("60000000-0000-0000-0000-000000000004") }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "CreatedById", "DeletedAt", "Image", "Name", "TempMax", "TempMin", "UpdatedAt", "UpdatedById" },
                values: new object[,]
                {
                    { new Guid("40000000-0000-0000-0000-000000000001"), new Guid("30000000-0000-0000-0000-000000000002"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(5402), new Guid("00000000-0000-0000-0000-000000000001"), null, "default.jpg", "Sản phẩm 1", 2.0, -2.0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(5405), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("40000000-0000-0000-0000-000000000002"), new Guid("30000000-0000-0000-0000-000000000003"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6850), new Guid("00000000-0000-0000-0000-000000000001"), null, "default.jpg", "Sản phẩm 2", 2.0, -2.0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6852), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("40000000-0000-0000-0000-000000000003"), new Guid("30000000-0000-0000-0000-000000000004"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6868), new Guid("00000000-0000-0000-0000-000000000001"), null, "default.jpg", "Sản phẩm 3", 2.0, -2.0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6869), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new Guid("30000000-0000-0000-0000-000000000005"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6873), new Guid("00000000-0000-0000-0000-000000000001"), null, "default.jpg", "Sản phẩm 4", 2.0, -2.0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6873), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("40000000-0000-0000-0000-000000000005"), new Guid("30000000-0000-0000-0000-000000000001"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6877), new Guid("00000000-0000-0000-0000-000000000001"), null, "default.jpg", "Sản phẩm 5", 2.0, -2.0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6878), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("40000000-0000-0000-0000-000000000006"), new Guid("30000000-0000-0000-0000-000000000002"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6885), new Guid("00000000-0000-0000-0000-000000000001"), null, "default.jpg", "Sản phẩm 6", 2.0, -2.0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6886), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("40000000-0000-0000-0000-000000000007"), new Guid("30000000-0000-0000-0000-000000000003"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6889), new Guid("00000000-0000-0000-0000-000000000001"), null, "default.jpg", "Sản phẩm 7", 2.0, -2.0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6889), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("40000000-0000-0000-0000-000000000008"), new Guid("30000000-0000-0000-0000-000000000004"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6892), new Guid("00000000-0000-0000-0000-000000000001"), null, "default.jpg", "Sản phẩm 8", 2.0, -2.0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6892), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("40000000-0000-0000-0000-000000000009"), new Guid("30000000-0000-0000-0000-000000000005"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6895), new Guid("00000000-0000-0000-0000-000000000001"), null, "default.jpg", "Sản phẩm 9", 2.0, -2.0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6896), new Guid("00000000-0000-0000-0000-000000000001") },
                    { new Guid("40000000-0000-0000-0000-000000000010"), new Guid("30000000-0000-0000-0000-000000000001"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6898), new Guid("00000000-0000-0000-0000-000000000001"), null, "default.jpg", "Sản phẩm 10", 2.0, -2.0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(6898), new Guid("00000000-0000-0000-0000-000000000001") }
                });

            migrationBuilder.InsertData(
                table: "Warehouses",
                columns: new[] { "Id", "Address", "CreatedAt", "CurrentCapacity", "DeletedAt", "ManageById", "Name", "Status", "TotalCapacity", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000002"), "Địa chỉ kho 1", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5000.0, null, new Guid("00000000-0000-0000-0000-000000000002"), "Kho Vùng 1", 0, 10000.0, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("10000000-0000-0000-0000-000000000003"), "Địa chỉ kho 2", new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 5000.0, null, new Guid("00000000-0000-0000-0000-000000000003"), "Kho Vùng 2", 0, 10000.0, new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("10000000-0000-0000-0000-000000000004"), "Địa chỉ kho 3", new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 5000.0, null, new Guid("00000000-0000-0000-0000-000000000004"), "Kho Vùng 3", 0, 10000.0, new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "ExpiredDate", "ProductId", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("50000000-0000-0000-0000-000000000001"), new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(9835), null, new DateTime(2024, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("40000000-0000-0000-0000-000000000001"), 0, new DateTime(2025, 5, 28, 22, 30, 22, 281, DateTimeKind.Local).AddTicks(9838) },
                    { new Guid("50000000-0000-0000-0000-000000000002"), new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1451), null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("40000000-0000-0000-0000-000000000002"), 0, new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1454) },
                    { new Guid("50000000-0000-0000-0000-000000000003"), new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1499), null, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("40000000-0000-0000-0000-000000000003"), 0, new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1500) },
                    { new Guid("50000000-0000-0000-0000-000000000004"), new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1508), null, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("40000000-0000-0000-0000-000000000004"), 0, new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1509) },
                    { new Guid("50000000-0000-0000-0000-000000000005"), new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1511), null, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("40000000-0000-0000-0000-000000000005"), 0, new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1512) },
                    { new Guid("50000000-0000-0000-0000-000000000006"), new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1518), null, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("40000000-0000-0000-0000-000000000006"), 0, new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1518) },
                    { new Guid("50000000-0000-0000-0000-000000000007"), new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1520), null, new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("40000000-0000-0000-0000-000000000007"), 0, new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1521) },
                    { new Guid("50000000-0000-0000-0000-000000000008"), new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1523), null, new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("40000000-0000-0000-0000-000000000008"), 0, new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1524) },
                    { new Guid("50000000-0000-0000-0000-000000000009"), new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1525), null, new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("40000000-0000-0000-0000-000000000009"), 0, new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1526) },
                    { new Guid("50000000-0000-0000-0000-000000000010"), new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1529), null, new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("40000000-0000-0000-0000-000000000010"), 0, new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(1529) }
                });

            migrationBuilder.InsertData(
                table: "Zones",
                columns: new[] { "Id", "CreatedAt", "CurrentCapacity", "DeletedAt", "Name", "Status", "TempMax", "TempMin", "TotalCapacity", "UpdatedAt", "WarehouseId" },
                values: new object[,]
                {
                    { new Guid("20000000-0000-0000-0000-000000000001"), new DateTime(2025, 5, 28, 22, 30, 22, 280, DateTimeKind.Local).AddTicks(6860), 2000.0, null, "Zone 1 - Kho Vùng 1", 0, -5.0, -18.0, 4000.0, new DateTime(2025, 5, 28, 22, 30, 22, 280, DateTimeKind.Local).AddTicks(6863), new Guid("10000000-0000-0000-0000-000000000002") },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2025, 5, 28, 22, 30, 22, 280, DateTimeKind.Local).AddTicks(8785), 2000.0, null, "Zone 2 - Kho Vùng 1", 0, -5.0, -18.0, 4000.0, new DateTime(2025, 5, 28, 22, 30, 22, 280, DateTimeKind.Local).AddTicks(8787), new Guid("10000000-0000-0000-0000-000000000002") },
                    { new Guid("20000000-0000-0000-0000-000000000003"), new DateTime(2025, 5, 28, 22, 30, 22, 280, DateTimeKind.Local).AddTicks(8995), 2000.0, null, "Zone 1 - Kho Vùng 2", 0, -5.0, -18.0, 4000.0, new DateTime(2025, 5, 28, 22, 30, 22, 280, DateTimeKind.Local).AddTicks(8996), new Guid("10000000-0000-0000-0000-000000000003") },
                    { new Guid("20000000-0000-0000-0000-000000000004"), new DateTime(2025, 5, 28, 22, 30, 22, 280, DateTimeKind.Local).AddTicks(9006), 2000.0, null, "Zone 2 - Kho Vùng 2", 0, -5.0, -18.0, 4000.0, new DateTime(2025, 5, 28, 22, 30, 22, 280, DateTimeKind.Local).AddTicks(9006), new Guid("10000000-0000-0000-0000-000000000003") },
                    { new Guid("20000000-0000-0000-0000-000000000005"), new DateTime(2025, 5, 28, 22, 30, 22, 280, DateTimeKind.Local).AddTicks(9083), 2000.0, null, "Zone 1 - Kho Vùng 3", 0, -5.0, -18.0, 4000.0, new DateTime(2025, 5, 28, 22, 30, 22, 280, DateTimeKind.Local).AddTicks(9084), new Guid("10000000-0000-0000-0000-000000000004") },
                    { new Guid("20000000-0000-0000-0000-000000000006"), new DateTime(2025, 5, 28, 22, 30, 22, 280, DateTimeKind.Local).AddTicks(9092), 2000.0, null, "Zone 2 - Kho Vùng 3", 0, -5.0, -18.0, 4000.0, new DateTime(2025, 5, 28, 22, 30, 22, 280, DateTimeKind.Local).AddTicks(9093), new Guid("10000000-0000-0000-0000-000000000004") }
                });

            migrationBuilder.InsertData(
                table: "ZoneItems",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "ItemId", "Quantity", "UpdatedAt", "ZoneId" },
                values: new object[,]
                {
                    { new Guid("60000000-0000-0000-0000-000000000000"), new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(5785), null, new Guid("50000000-0000-0000-0000-000000000001"), 100, new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(5788), new Guid("20000000-0000-0000-0000-000000000001") },
                    { new Guid("60000000-0000-0000-0000-000000000001"), new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(7080), null, new Guid("50000000-0000-0000-0000-000000000002"), 110, new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(7082), new Guid("20000000-0000-0000-0000-000000000002") },
                    { new Guid("60000000-0000-0000-0000-000000000002"), new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(7094), null, new Guid("50000000-0000-0000-0000-000000000003"), 120, new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(7095), new Guid("20000000-0000-0000-0000-000000000003") },
                    { new Guid("60000000-0000-0000-0000-000000000003"), new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(7098), null, new Guid("50000000-0000-0000-0000-000000000004"), 130, new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(7099), new Guid("20000000-0000-0000-0000-000000000004") },
                    { new Guid("60000000-0000-0000-0000-000000000004"), new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(7103), null, new Guid("50000000-0000-0000-0000-000000000005"), 140, new DateTime(2025, 5, 28, 22, 30, 22, 282, DateTimeKind.Local).AddTicks(7103), new Guid("20000000-0000-0000-0000-000000000005") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("80000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "ExpiredItemHistories",
                keyColumn: "Id",
                keyValue: new Guid("95000000-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "ExpiredItemHistories",
                keyColumn: "Id",
                keyValue: new Guid("95000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "ExpiredItemHistories",
                keyColumn: "Id",
                keyValue: new Guid("95000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "ExpiredItemHistories",
                keyColumn: "Id",
                keyValue: new Guid("95000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "ExpiredItemHistories",
                keyColumn: "Id",
                keyValue: new Guid("95000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "InboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("91000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("94000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("94000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("94000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("94000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "InternalTransfers",
                keyColumn: "Id",
                keyValue: new Guid("94000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("93000000-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("93000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("93000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("93000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "OutboundOrderItems",
                keyColumn: "Id",
                keyValue: new Guid("93000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: new Guid("70000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "ZoneItems",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "ZoneItems",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "ZoneItems",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "ZoneItems",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "ZoneItems",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "InboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("92000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("92000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("92000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("92000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "OutboundOrders",
                keyColumn: "Id",
                keyValue: new Guid("92000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Zones",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Warehouses",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Warehouses",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Warehouses",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000004"));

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
        }
    }
}
