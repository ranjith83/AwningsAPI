using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AwningsAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplierHeater : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ProductId",
                table: "Heaters",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "Heaters",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 1,
                column: "SupplierId",
                value: null);

            migrationBuilder.InsertData(
                table: "Heaters",
                columns: new[] { "HeaterId", "CreatedBy", "DateCreated", "DateUpdated", "Description", "Price", "PriceNonRALColour", "ProductId", "SupplierId", "UpdatedBy" },
                values: new object[,]
                {
                    { 2, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum Smart-Heat Electric 4500W Black - BH3622000", 2161m, 0m, null, 1, null },
                    { 3, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum Smart-Heat Electric 3400W Black - BH0320006", 1723m, 0m, null, 1, null },
                    { 4, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum Smart-Heat Electric 2300W Black - BH0320004", 1234m, 0m, null, 1, null },
                    { 5, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum Smart-Heat Electric 4500W White - BH3622001", 2301m, 0m, null, 1, null },
                    { 6, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum Smart-Heat Electric 3400W White - BH0320010", 1883m, 0m, null, 1, null },
                    { 7, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum Smart-Heat Electric 2300W White - BH0320009", 1347m, 0m, null, 1, null },
                    { 8, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum Smart-Heat Electric Marine 4500W Black - BH3622002", 5151m, 0m, null, 1, null },
                    { 9, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum Smart-Heat Electric Marine 3400W Black - BH0320012", 4387m, 0m, null, 1, null },
                    { 10, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum Smart-Heat Electric Marine 2300W Black - BH0320011", 3345m, 0m, null, 1, null },
                    { 11, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum Smart-Heat Electric Marine 4500W White - BH3622003", 5228m, 0m, null, 1, null },
                    { 12, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum Smart-Heat Electric Marine 3400W White - BH0320014", 4456m, 0m, null, 1, null },
                    { 13, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum Smart-Heat Electric Marine 2300W White - BH0320013", 3416m, 0m, null, 1, null },
                    { 14, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten Electric 6000W Black - BH0420025-1", 1387m, 0m, null, 1, null },
                    { 15, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten Electric 4000W Black - BH0420024-1", 1212m, 0m, null, 1, null },
                    { 16, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten Electric 3000W Black - BH0420023-1", 1132m, 0m, null, 1, null },
                    { 17, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten Electric 2000W Black - BH0420022-1", 884m, 0m, null, 1, null },
                    { 18, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten Electric 6000W White - BH0420029-1", 1460m, 0m, null, 1, null },
                    { 19, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten Electric 4000W White - BH0420028-1", 1275m, 0m, null, 1, null },
                    { 20, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten Electric 3000W White - BH0420027-1", 1234m, 0m, null, 1, null },
                    { 21, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten Electric 2000W White - BH0420026-1", 1076m, 0m, null, 1, null },
                    { 22, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Eclipse Smart-Heat Electric + Twin Pole (controller not included) - BH0920011", 2376m, 0m, null, 1, null },
                    { 23, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Eclipse Smart-Heat Electric Portable incl. Dimmer Control - BH0820011", 3846m, 0m, null, 1, null },
                    { 24, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten Portable Gas LPG - BH051000X", 2021m, 0m, null, 1, null },
                    { 25, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum 500 Gas NG 1.1mm - BH0110010-1", 2451m, 0m, null, 1, null },
                    { 26, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum 500 Gas NG 1.2mm - BH0110007-1", 2451m, 0m, null, 1, null },
                    { 27, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum 500 Gas NG (NL) 1.3mm - BH0110013", 2451m, 0m, null, 1, null },
                    { 28, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum 500 Gas Butane 0.77mm - BH0110008-1", 2451m, 0m, null, 1, null },
                    { 29, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum 500 Gas LPG 0.82mm - BH0110012-1", 2451m, 0m, null, 1, null },
                    { 30, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum 300 Gas NG 1.1mm - BH0110009-1", 1926m, 0m, null, 1, null },
                    { 31, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum 300 Gas NG 1.2mm - BH0110005-1", 1926m, 0m, null, 1, null },
                    { 32, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum 300 Gas NG (NL) 1.3mm - BH0110014", 1926m, 0m, null, 1, null },
                    { 33, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum 300 Gas Butane 0.77mm - BH0110006-1", 1926m, 0m, null, 1, null },
                    { 34, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Platinum 300 Gas LPG 0.82mm - BH0110011-1", 1926m, 0m, null, 1, null },
                    { 35, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten 500 Gas NG 1.2mm - BH0210007-1", 1945m, 0m, null, 1, null },
                    { 36, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten 500 Gas NG 1.1mm - BH0210012-1", 1945m, 0m, null, 1, null },
                    { 37, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten 500 Gas NG (NL) 1.3mm - BH0210015", 1945m, 0m, null, 1, null },
                    { 38, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten 500 Gas Butane 0.77mm - BH0210008-1", 1945m, 0m, null, 1, null },
                    { 39, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten 500 Gas LPG 0.82mm - BH0210014-1", 1945m, 0m, null, 1, null },
                    { 40, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten 300 Gas NG 1.1mm - BH0210011-1", 1575m, 0m, null, 1, null },
                    { 41, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten 300 Gas NG 1.2mm - BH0210005-1", 1575m, 0m, null, 1, null },
                    { 42, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten 300 Gas NG (NL) 1.3mm - BH0210016", 1575m, 0m, null, 1, null },
                    { 43, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten 300 Gas Butane 0.77mm - BH0210006-1", 1575m, 0m, null, 1, null },
                    { 44, "System", new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Bromic Tungsten 300 Gas LPG 0.82mm - BH0210013-1", 1575m, 0m, null, 1, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 44);

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "Heaters");

            migrationBuilder.AlterColumn<int>(
                name: "ProductId",
                table: "Heaters",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
