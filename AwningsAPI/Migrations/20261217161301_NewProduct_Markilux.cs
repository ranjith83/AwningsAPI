using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AwningsAPI.Migrations
{
    /// <inheritdoc />
    public partial class NewProduct_Markilux : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Brackets",
                columns: new[] { "BracketId", "ArmTypeId", "BracketName", "CreatedBy", "DateCreated", "DateUpdated", "PartNumber", "Price", "ProductId", "UpdatedBy" },
                values: new object[,]
                {
                    { 400, 2, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 142m, 16, null },
                    { 401, 5, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 191m, 16, null },
                    { 402, 8, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 261m, 16, null },
                    { 403, 2, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 390m, 16, null },
                    { 404, 5, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 442m, 16, null },
                    { 405, 8, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 637m, 16, null },
                    { 406, 2, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 462m, 16, null },
                    { 407, 5, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 514m, 16, null },
                    { 408, 8, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 745m, 16, null },
                    { 409, 2, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 190m, 16, null },
                    { 410, 5, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 253m, 16, null },
                    { 411, 8, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 348m, 16, null },
                    { 412, 2, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 282m, 16, null },
                    { 413, 5, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 423m, 16, null },
                    { 414, 8, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 564m, 16, null },
                    { 415, 2, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 177m, 16, null },
                    { 416, 5, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 177m, 16, null },
                    { 417, 8, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 261m, 16, null },
                    { 418, 2, "Surcharge for LED Lines in the folding arms - radio-controlled io, dimmable, 12 V", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1532m, 16, null },
                    { 419, 5, "Surcharge for LED Lines in the folding arms - radio-controlled io, dimmable, 12 V", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1532m, 16, null },
                    { 420, 8, "Surcharge for LED Lines in the folding arms - radio-controlled io, dimmable, 12 V", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1801m, 16, null },
                    { 421, 2, "Surcharge for arms with bionic tendon", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 117m, 16, null },
                    { 422, 5, "Surcharge for arms with bionic tendon", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 117m, 16, null },
                    { 423, 8, "Surcharge for arms with bionic tendon", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 172m, 16, null },
                    { 424, null, "Face fixture bracket 100 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70867", 70.80m, 16, null },
                    { 425, null, "Face fixture bracket 45 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71813", 48.60m, 16, null },
                    { 426, null, "Stand-off bracket 80-300 mm for face fixture bracket 100 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77968", 220.50m, 16, null },
                    { 427, null, "Stand-off bracket 80-300 mm for face fixture brackets 45 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77967", 220.50m, 16, null },
                    { 428, null, "Top fixture bracket 90 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70868", 94.90m, 16, null },
                    { 429, null, "Top fixture bracket 45 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71818", 62.40m, 16, null },
                    { 430, null, "Eaves fixture bracket 150mm, complete / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70871", 140.80m, 16, null },
                    { 431, null, "Eaves fixture bracket 270 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71659", 77.00m, 16, null },
                    { 432, null, "Adjustable eaves fixture bracket / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71198", 135.90m, 16, null },
                    { 433, null, "Angle and plate for eaves fixture (machine finish) / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716620", 125.20m, 16, null },
                    { 434, null, "Vertical fixture rail incl. fixing material 624291", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62421", 174.90m, 16, null },
                    { 435, null, "Additional eaves fixture plate 60x260x12 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75383", 42.60m, 16, null },
                    { 436, null, "Spreader plate A 430x160x12 mm / 8", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75326", 124.10m, 16, null },
                    { 437, null, "Spreader plate B 300x400x12 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75325", 160.20m, 16, null },
                    { 438, null, "Spacer block face fixture 100x150x20 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758831", 8.30m, 16, null },
                    { 439, null, "Spacer block face fixture 45x150x20 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "718251", 3.80m, 16, null },
                    { 440, null, "Spacer block face fixture 100x150x12 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758841", 7.20m, 16, null },
                    { 441, null, "Spacer block face fixture 45x150x12 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71826", 3.40m, 16, null },
                    { 442, null, "Spacer block for top fixture 90x140x20 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716311", 4.20m, 16, null },
                    { 443, null, "Spacer block for top fixture 45x140x20 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716261", 3.30m, 16, null },
                    { 444, null, "Cover plate 230x210x2 mm for face fixture bracket 100 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71843", 16.50m, 16, null },
                    { 445, null, "Cover plate 210x230x2 mm for face fixture bracket 45 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71844", 15.30m, 16, null },
                    { 446, 10, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 284m, 17, null },
                    { 447, 15, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 381m, 17, null },
                    { 448, 18, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 522m, 17, null },
                    { 449, 10, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 780m, 17, null },
                    { 450, 15, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 884m, 17, null },
                    { 451, 18, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1274m, 17, null },
                    { 452, 10, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 924m, 17, null },
                    { 453, 15, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1028m, 17, null },
                    { 454, 18, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1490m, 17, null },
                    { 455, 10, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 380m, 17, null },
                    { 456, 15, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 505m, 17, null },
                    { 457, 18, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 695m, 17, null },
                    { 458, 10, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 564m, 17, null },
                    { 459, 15, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 845m, 17, null },
                    { 460, 18, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1127m, 17, null },
                    { 461, 10, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 350m, 17, null },
                    { 462, 15, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 350m, 17, null },
                    { 463, 18, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 520m, 17, null },
                    { 464, 10, "Surcharge for LED Lines in the folding arms - radio-controlled io, dimmable, 12 V", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 2080m, 17, null },
                    { 465, 15, "Surcharge for LED Lines in the folding arms - radio-controlled io, dimmable, 12 V", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 2080m, 17, null },
                    { 466, 18, "Surcharge for LED Lines in the folding arms - radio-controlled io, dimmable, 12 V", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 2629m, 17, null },
                    { 467, 10, "Surcharge for arms with bionic tendon", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 227m, 17, null },
                    { 468, 15, "Surcharge for arms with bionic tendon", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 227m, 17, null },
                    { 469, 18, "Surcharge for arms with bionic tendon", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 338m, 17, null },
                    { 470, null, "Surcharge for junction roller", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 303m, 17, null },
                    { 471, null, "Face fixture bracket 100 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70867", 70.80m, 17, null },
                    { 472, null, "Face fixture bracket 45 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71813", 48.60m, 17, null },
                    { 473, null, "Stand-off bracket 80-300 mm for face fixture bracket 100 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77968", 220.50m, 17, null },
                    { 474, null, "Stand-off bracket 80-300 mm for face fixture brackets 45 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77967", 220.50m, 17, null },
                    { 475, null, "Top fixture bracket 90 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70868", 94.90m, 17, null },
                    { 476, null, "Top fixture bracket 45 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71818", 62.40m, 17, null },
                    { 477, null, "Eaves fixture bracket 150mm, complete / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70871", 140.80m, 17, null },
                    { 478, null, "Eaves fixture bracket 270 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71659", 77.00m, 17, null },
                    { 479, null, "Adjustable eaves fixture bracket / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71198", 135.90m, 17, null },
                    { 480, null, "Angle and plate for eaves fixture (machine finish) / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716620", 125.20m, 17, null },
                    { 481, null, "Vertical fixture rail incl. fixing material 624291", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62421", 174.90m, 17, null },
                    { 482, null, "Additional eaves fixture plate 60x260x12 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75383", 42.60m, 17, null },
                    { 483, null, "Spreader plate A 430x160x12 mm / 8", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75326", 124.10m, 17, null },
                    { 484, null, "Spreader plate B 300x400x12 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75325", 160.20m, 17, null },
                    { 485, null, "Spacer block face fixture 100x150x20 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758831", 8.30m, 17, null },
                    { 486, null, "Spacer block face fixture 45x150x20 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "718251", 3.80m, 17, null },
                    { 487, null, "Spacer block face fixture 100x150x12 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758841", 7.20m, 17, null },
                    { 488, null, "Spacer block face fixture 45x150x12 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71826", 3.40m, 17, null },
                    { 489, null, "Spacer block for top fixture 90x140x20 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716311", 4.20m, 17, null },
                    { 490, null, "Spacer block for top fixture 45x140x20 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716261", 3.30m, 17, null },
                    { 491, null, "Cover plate 230x210x2 mm for face fixture bracket 100 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71843", 16.50m, 17, null },
                    { 492, null, "Cover plate 210x230x2 mm for face fixture bracket 45 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71844", 15.30m, 17, null },
                    { 493, 2, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 119m, 18, null },
                    { 494, 4, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 200m, 18, null },
                    { 495, 7, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 260m, 18, null },
                    { 496, 2, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 368m, 18, null },
                    { 497, 4, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 456m, 18, null },
                    { 498, 7, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 640m, 18, null },
                    { 499, 2, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 440m, 18, null },
                    { 500, 4, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 528m, 18, null },
                    { 501, 7, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 748m, 18, null },
                    { 502, 2, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 147m, 18, null },
                    { 503, 4, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 250m, 18, null },
                    { 504, 7, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 323m, 18, null },
                    { 505, 2, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 250m, 18, null },
                    { 506, 4, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 500m, 18, null },
                    { 507, 7, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 625m, 18, null },
                    { 508, 2, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 177m, 18, null },
                    { 509, 4, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 177m, 18, null },
                    { 510, 7, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 261m, 18, null },
                    { 511, 2, "Surcharge for LED Lines in the folding arms - radio-controlled io, dimmable, 12 V", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1532m, 18, null },
                    { 512, 4, "Surcharge for LED Lines in the folding arms - radio-controlled io, dimmable, 12 V", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1532m, 18, null },
                    { 513, 2, "Pitch adjustment mechanism up to 300 cm projection", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 829m, 18, null },
                    { 514, 4, "Pitch adjustment mechanism up to 300 cm projection", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 829m, 18, null },
                    { 515, null, "Face fixture bracket 100 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71664", 59.50m, 18, null },
                    { 516, null, "Face fixture bracket 60 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71665", 40.40m, 18, null },
                    { 517, null, "Stand-off bracket 80-300 mm for one 60 mm face fixture bracket", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77967", 220.50m, 18, null },
                    { 518, null, "Stand-off bracket 80-300 mm for two 60 mm face fixture brackets", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77968", 220.50m, 18, null },
                    { 519, null, "Top fixture bracket 90 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71666", 73.40m, 18, null },
                    { 520, null, "Top fixture bracket 60 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71667", 51.40m, 18, null },
                    { 521, null, "Eaves fixture bracket 150mm, complete / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71899", 124.90m, 18, null },
                    { 522, null, "Angle and plate for eaves fixture (machine finish) / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716620", 125.20m, 18, null },
                    { 523, null, "Vertical fixture rail incl. fixing material 624291", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62421", 174.90m, 18, null },
                    { 524, null, "Additional eaves fixture plate 60x260x12 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75383", 42.60m, 18, null },
                    { 525, null, "Spreader plate A 430x160x12 mm / 8", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75326", 124.10m, 18, null },
                    { 526, null, "Spreader plate B 300x400x12 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75325", 160.20m, 18, null },
                    { 527, null, "Spacer block face fixture 100x150x20 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758831", 8.30m, 18, null },
                    { 528, null, "Spacer block face or top fixture 60x140x20 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716321", 3.90m, 18, null },
                    { 529, null, "Spacer block face fixture 100x150x12 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758841", 7.20m, 18, null },
                    { 530, null, "Spacer block face or top fixture 60x140x12 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71642", 3.90m, 18, null },
                    { 531, null, "Spacer block for top fixture 90x140x20 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716311", 4.20m, 18, null },
                    { 532, null, "Cover plate 230x210x2 mm for face fixture bracket 100 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71843", 16.50m, 18, null },
                    { 533, null, "Cover plate 210x230x2 mm for face fixture bracket 60 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71844", 15.30m, 18, null },
                    { 534, 10, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 238m, 19, null },
                    { 535, 14, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 400m, 19, null },
                    { 536, 17, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 519m, 19, null },
                    { 537, 10, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 735m, 19, null },
                    { 538, 14, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 912m, 19, null },
                    { 539, 17, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1279m, 19, null },
                    { 540, 10, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 879m, 19, null },
                    { 541, 14, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1056m, 19, null },
                    { 542, 17, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1496m, 19, null },
                    { 543, 10, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 294m, 19, null },
                    { 544, 14, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 500m, 19, null },
                    { 545, 17, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 646m, 19, null },
                    { 546, 10, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 500m, 19, null },
                    { 547, 14, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1000m, 19, null },
                    { 548, 17, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1249m, 19, null },
                    { 549, 10, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 350m, 19, null },
                    { 550, 14, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 350m, 19, null },
                    { 551, 17, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 520m, 19, null },
                    { 552, 10, "Surcharge for LED Lines in the folding arms - radio-controlled io, dimmable, 12 V", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 2080m, 19, null },
                    { 553, 14, "Surcharge for LED Lines in the folding arms - radio-controlled io, dimmable, 12 V", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 2080m, 19, null },
                    { 554, null, "Surcharge for junction roller", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 282m, 19, null },
                    { 555, null, "Face fixture bracket 100 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71664", 59.50m, 19, null },
                    { 556, null, "Face fixture bracket 60 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71665", 40.40m, 19, null },
                    { 557, null, "Stand-off bracket 80-300 mm for one 60 mm face fixture bracket", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77967", 220.50m, 19, null },
                    { 558, null, "Stand-off bracket 80-300 mm for two 60 mm face fixture brackets", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77968", 220.50m, 19, null },
                    { 559, null, "Top fixture bracket 90 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71666", 73.40m, 19, null },
                    { 560, null, "Top fixture bracket 60 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71667", 51.40m, 19, null },
                    { 561, null, "Eaves fixture bracket 150mm, complete / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71899", 124.90m, 19, null },
                    { 562, null, "Angle and plate for eaves fixture (machine finish) / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716620", 125.20m, 19, null },
                    { 563, null, "Vertical fixture rail incl. fixing material 624291", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62421", 174.90m, 19, null },
                    { 564, null, "Additional eaves fixture plate 60x260x12 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75383", 42.60m, 19, null },
                    { 565, null, "Spreader plate A 430x160x12 mm / 8", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75326", 124.10m, 19, null },
                    { 566, null, "Spreader plate B 300x400x12 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75325", 160.20m, 19, null },
                    { 567, null, "Spacer block face fixture 100x150x20 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758831", 8.30m, 19, null },
                    { 568, null, "Spacer block face or top fixture 60x140x20 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716321", 3.90m, 19, null },
                    { 569, null, "Spacer block face fixture 100x150x12 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758841", 7.20m, 19, null },
                    { 570, null, "Spacer block face or top fixture 60x140x12 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71642", 3.90m, 19, null },
                    { 571, null, "Spacer block for top fixture 90x140x20 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716311", 4.20m, 19, null },
                    { 572, null, "Cover plate 230x210x2 mm for face fixture bracket 100 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71843", 16.50m, 19, null },
                    { 573, null, "Cover plate 210x230x2 mm for face fixture bracket 60 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71844", 15.30m, 19, null },
                    { 574, 2, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 142m, 20, null },
                    { 575, 3, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 191m, 20, null },
                    { 576, 8, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 261m, 20, null },
                    { 577, 2, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 390m, 20, null },
                    { 578, 3, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 442m, 20, null },
                    { 579, 8, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 637m, 20, null },
                    { 580, 2, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 462m, 20, null },
                    { 581, 3, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 514m, 20, null },
                    { 582, 8, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 745m, 20, null },
                    { 583, 2, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 190m, 20, null },
                    { 584, 3, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 253m, 20, null },
                    { 585, 8, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 348m, 20, null },
                    { 586, 2, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 282m, 20, null },
                    { 587, 3, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 423m, 20, null },
                    { 588, 8, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 564m, 20, null },
                    { 589, 2, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 177m, 20, null },
                    { 590, 3, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 177m, 20, null },
                    { 591, 8, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 261m, 20, null },
                    { 592, 2, "Surcharge for LED Lines in the folding arms - radio-controlled io, dimmable, 12 V", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1532m, 20, null },
                    { 593, 3, "Surcharge for LED Lines in the folding arms - radio-controlled io, dimmable, 12 V", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1532m, 20, null },
                    { 594, 8, "Surcharge for LED Lines in the folding arms - radio-controlled io, dimmable, 12 V", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1801m, 20, null },
                    { 595, null, "Face fixture bracket 100 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70867", 70.80m, 20, null },
                    { 596, null, "Face fixture bracket 45 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71813", 48.60m, 20, null },
                    { 597, null, "Stand-off bracket 80-300 mm for face fixture bracket 100 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77968", 220.50m, 20, null },
                    { 598, null, "Stand-off bracket 80-300 mm for face fixture brackets 45 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77967", 220.50m, 20, null },
                    { 599, null, "Top fixture bracket 90 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70868", 94.90m, 20, null },
                    { 600, null, "Top fixture bracket 45 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71818", 62.40m, 20, null },
                    { 601, null, "Eaves fixture bracket 150mm, complete / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70871", 140.80m, 20, null },
                    { 602, null, "Eaves fixture bracket 270 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71659", 77.00m, 20, null },
                    { 603, null, "Adjustable eaves fixture bracket / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71198", 135.90m, 20, null },
                    { 604, null, "Angle and plate for eaves fixture (machine finish) / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716620", 125.20m, 20, null },
                    { 605, null, "Vertical fixture rail incl. fixing material 624291", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62421", 174.90m, 20, null },
                    { 606, null, "Additional eaves fixture plate 60x260x12 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75383", 42.60m, 20, null },
                    { 607, null, "Spreader plate A 430x160x12 mm / 8", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75326", 124.10m, 20, null },
                    { 608, null, "Spreader plate B 300x400x12 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75325", 160.20m, 20, null },
                    { 609, null, "Spacer block face fixture 100x150x20 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758831", 8.30m, 20, null },
                    { 610, null, "Spacer block face fixture 45x150x20 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "718251", 3.80m, 20, null },
                    { 611, null, "Spacer block face fixture 100x150x12 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758841", 7.20m, 20, null },
                    { 612, null, "Spacer block face fixture 45x150x12 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71826", 3.40m, 20, null },
                    { 613, null, "Spacer block for top fixture 90x140x20 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716311", 4.20m, 20, null },
                    { 614, null, "Spacer block for top fixture 45x140x20 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716261", 3.30m, 20, null },
                    { 615, null, "Cover plate 230x210x2 mm for face fixture bracket 100 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71843", 16.50m, 20, null },
                    { 616, null, "Cover plate 210x230x2 mm for face fixture bracket 45 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71844", 15.30m, 20, null },
                    { 617, 2, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 86m, 21, null },
                    { 618, 2, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 334m, 21, null },
                    { 619, 2, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 406m, 21, null },
                    { 620, 2, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 86m, 21, null },
                    { 621, 2, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 177m, 21, null },
                    { 622, null, "Face/top fixture bracket 150 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71624", 42.70m, 21, null },
                    { 623, null, "Face/top fixture bracket 300 mm left / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70617", 73.50m, 21, null },
                    { 624, null, "Face/top fixture bracket 300 mm right / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70600", 73.50m, 21, null },
                    { 625, null, "Stand-off bracket 80-300 mm for face fixture bracket 300 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77968", 220.50m, 21, null },
                    { 626, null, "Vertical fixture rail incl. fixing material 624291", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62421", 174.90m, 21, null },
                    { 627, null, "Spreader plate A 430x160x12 mm / 8", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75326", 124.10m, 21, null },
                    { 628, null, "Spreader plate B 300x400x12 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75325", 160.20m, 21, null },
                    { 629, null, "Spacer block face or top fixture 136x150x20 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716331", 5.50m, 21, null },
                    { 630, null, "Spacer block face or top fixture 136x150x12 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71644", 3.60m, 21, null },
                    { 631, null, "Cover plate 230x210x2 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71843", 16.50m, 21, null },
                    { 632, 2, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 142m, 22, null },
                    { 633, 2, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 390m, 22, null },
                    { 634, 2, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 462m, 22, null },
                    { 635, 2, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 190m, 22, null },
                    { 636, 2, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 282m, 22, null },
                    { 637, 2, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 177m, 22, null },
                    { 638, null, "Face fixture bracket 100 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70867", 70.80m, 22, null },
                    { 639, null, "Stand-off bracket 80-300 mm for face fixture bracket 100 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77968", 220.50m, 22, null },
                    { 640, null, "Top fixture bracket 90 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70868", 94.90m, 22, null },
                    { 641, null, "Eaves fixture bracket 150mm, complete / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70871", 140.80m, 22, null },
                    { 642, null, "Eaves fixture bracket 270 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71659", 77.00m, 22, null },
                    { 643, null, "Adjustable eaves fixture bracket / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71198", 135.90m, 22, null },
                    { 644, null, "Angle and plate for eaves fixture (machine finish) / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716620", 125.20m, 22, null },
                    { 645, null, "Additional eaves fixture plate 60x260x12 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75383", 42.60m, 22, null },
                    { 646, null, "Spreader plate A 430x160x12 mm / 8", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75326", 124.10m, 22, null },
                    { 647, null, "Spreader plate B 300x400x12 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75325", 160.20m, 22, null },
                    { 648, null, "Spacer block face fixture 100x150x20 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758831", 8.30m, 22, null },
                    { 649, null, "Spacer block face fixture 100x150x12 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758841", 7.20m, 22, null },
                    { 650, null, "Spacer block for top fixture 90x140x20 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716311", 4.20m, 22, null },
                    { 651, null, "Cover plate 230x210x2 mm for face fixture bracket 100 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71843", 16.50m, 22, null },
                    { 652, 2, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 142m, 23, null },
                    { 653, 2, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 390m, 23, null },
                    { 654, 2, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 462m, 23, null },
                    { 655, 2, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 190m, 23, null },
                    { 656, 2, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 282m, 23, null },
                    { 657, 2, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 177m, 23, null },
                    { 658, null, "Face fixture bracket 100 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70867", 70.80m, 23, null },
                    { 659, null, "Stand-off bracket 80-300 mm for face fixture bracket 100 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77968", 220.50m, 23, null },
                    { 660, null, "Top fixture bracket 90 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70868", 94.90m, 23, null },
                    { 661, null, "Eaves fixture bracket 150mm, complete / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70871", 140.80m, 23, null },
                    { 662, null, "Eaves fixture bracket 270 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71659", 77.00m, 23, null },
                    { 663, null, "Adjustable eaves fixture bracket / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71198", 135.90m, 23, null },
                    { 664, null, "Angle and plate for eaves fixture (machine finish) / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716620", 125.20m, 23, null },
                    { 665, null, "Additional eaves fixture plate 60x260x12 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75383", 42.60m, 23, null },
                    { 666, null, "Spreader plate A 430x160x12 mm / 8", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75326", 124.10m, 23, null },
                    { 667, null, "Spreader plate B 300x400x12 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75325", 160.20m, 23, null },
                    { 668, null, "Spacer block face fixture 100x150x20 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758831", 8.30m, 23, null },
                    { 669, null, "Spacer block face fixture 100x150x12 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758841", 7.20m, 23, null },
                    { 670, null, "Spacer block for top fixture 90x140x20 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716311", 4.20m, 23, null },
                    { 671, null, "Cover plate 230x210x2 mm for face fixture bracket 100 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71843", 16.50m, 23, null },
                    { 672, 2, "Surcharge for face fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 142m, 24, null },
                    { 673, 2, "Surcharge for face fixture incl. spreader plate A", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 390m, 24, null },
                    { 674, 2, "Surcharge for face fixture incl. spreader plate B", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 462m, 24, null },
                    { 675, 2, "Surcharge for top fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 190m, 24, null },
                    { 676, 2, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 282m, 24, null },
                    { 677, 2, "Surcharge for bespoke arms", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 177m, 24, null },
                    { 678, 2, "Surcharge for arms with bionic tendon", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 117m, 24, null },
                    { 679, null, "Face fixture bracket 100 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70867", 70.80m, 24, null },
                    { 680, null, "Stand-off bracket 80-300 mm for face fixture bracket 100 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77968", 220.50m, 24, null },
                    { 681, null, "Top fixture bracket 90 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70868", 94.90m, 24, null },
                    { 682, null, "Eaves fixture bracket 150mm, complete / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70871", 140.80m, 24, null },
                    { 683, null, "Eaves fixture bracket 270 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71659", 77.00m, 24, null },
                    { 684, null, "Adjustable eaves fixture bracket / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71198", 135.90m, 24, null },
                    { 685, null, "Angle and plate for eaves fixture (machine finish) / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716620", 125.20m, 24, null },
                    { 686, null, "Additional eaves fixture plate 60x260x12 mm / 2", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75383", 42.60m, 24, null },
                    { 687, null, "Spreader plate A 430x160x12 mm / 8", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75326", 124.10m, 24, null },
                    { 688, null, "Spreader plate B 300x400x12 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75325", 160.20m, 24, null },
                    { 689, null, "Spacer block face fixture 100x150x20 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758831", 8.30m, 24, null },
                    { 690, null, "Spacer block face fixture 100x150x12 mm / 3", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "758841", 7.20m, 24, null },
                    { 691, null, "Spacer block for top fixture 90x140x20 mm / 4", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "716311", 4.20m, 24, null },
                    { 692, null, "Cover plate 230x210x2 mm for face fixture bracket 100 mm", "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71843", 16.50m, 24, null }
                });

            migrationBuilder.InsertData(
                table: "Motors",
                columns: new[] { "MotorId", "ArmTypeId", "CreatedBy", "DateCreated", "DateUpdated", "Description", "Price", "ProductId", "UpdatedBy" },
                values: new object[,]
                {
                    { 118, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for servo-assisted gear", 72m, 16, null },
                    { 119, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for servo-assisted gear", 72m, 16, null },
                    { 120, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 470m, 16, null },
                    { 121, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 470m, 16, null },
                    { 122, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 557m, 16, null },
                    { 123, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 700m, 16, null },
                    { 124, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 700m, 16, null },
                    { 125, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 785m, 16, null },
                    { 126, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 586m, 16, null },
                    { 127, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 586m, 16, null },
                    { 128, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 671m, 16, null },
                    { 129, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io with manual override + 1 ch. transmitter", 1082m, 16, null },
                    { 130, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io with manual override + 1 ch. transmitter", 1082m, 16, null },
                    { 131, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io with manual override w/o transmitter", 968m, 16, null },
                    { 132, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io with manual override w/o transmitter", 968m, 16, null },
                    { 133, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 557m, 17, null },
                    { 134, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 557m, 17, null },
                    { 135, 18, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 662m, 17, null },
                    { 136, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 785m, 17, null },
                    { 137, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 785m, 17, null },
                    { 138, 18, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 889m, 17, null },
                    { 139, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 671m, 17, null },
                    { 140, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 671m, 17, null },
                    { 141, 18, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 775m, 17, null },
                    { 142, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for servo-assisted gear", 72m, 18, null },
                    { 143, 4, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for servo-assisted gear", 72m, 18, null },
                    { 144, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 416m, 18, null },
                    { 145, 4, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 416m, 18, null },
                    { 146, 7, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 494m, 18, null },
                    { 147, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 641m, 18, null },
                    { 148, 4, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 641m, 18, null },
                    { 149, 7, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 725m, 18, null },
                    { 150, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 527m, 18, null },
                    { 151, 4, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 527m, 18, null },
                    { 152, 7, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 611m, 18, null },
                    { 153, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 494m, 19, null },
                    { 154, 14, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 494m, 19, null },
                    { 155, 17, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 623m, 19, null },
                    { 156, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 725m, 19, null },
                    { 157, 14, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 725m, 19, null },
                    { 158, 17, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 852m, 19, null },
                    { 159, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 611m, 19, null },
                    { 160, 14, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 611m, 19, null },
                    { 161, 17, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 738m, 19, null },
                    { 162, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for servo-assisted gear", 72m, 20, null },
                    { 163, 3, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for servo-assisted gear", 72m, 20, null },
                    { 164, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 416m, 20, null },
                    { 165, 3, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 416m, 20, null },
                    { 166, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 494m, 20, null },
                    { 167, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 641m, 20, null },
                    { 168, 3, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 641m, 20, null },
                    { 169, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 725m, 20, null },
                    { 170, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 527m, 20, null },
                    { 171, 3, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 527m, 20, null },
                    { 172, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 611m, 20, null },
                    { 173, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for servo-assisted gear", 72m, 21, null },
                    { 174, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 416m, 21, null },
                    { 175, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge Somfy RTS Motor io incl. 1 channel hand-held transmitter", 793m, 21, null },
                    { 176, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for Somfy RTS Motor io (without transmitter)", 679m, 21, null },
                    { 177, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for servo-assisted gear", 72m, 22, null },
                    { 178, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 416m, 22, null },
                    { 179, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 641m, 22, null },
                    { 180, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 527m, 22, null },
                    { 181, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for servo-assisted gear", 72m, 23, null },
                    { 182, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 470m, 23, null },
                    { 183, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 700m, 23, null },
                    { 184, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 586m, 23, null },
                    { 185, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for servo-assisted gear", 72m, 24, null },
                    { 186, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 470m, 24, null },
                    { 187, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 700m, 24, null },
                    { 188, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 586m, 24, null },
                    { 189, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io with manual override + 1 ch. transmitter", 1082m, 24, null },
                    { 190, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io with manual override w/o transmitter", 968m, 24, null }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "CreatedBy", "DateCreated", "DateUpdated", "Description", "ProductTypeId", "SupplierId", "UpdatedBy" },
                values: new object[,]
                {
                    { 16, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 1600 Single", 1, 1, null },
                    { 17, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 1600 Coupler", 1, 1, null },
                    { 18, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 1300 Single", 1, 1, null },
                    { 19, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 1300 Coupler", 1, 1, null },
                    { 20, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 1700", 1, 1, null },
                    { 21, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 930", 1, 1, null },
                    { 22, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 1700 stretch", 1, 1, null },
                    { 23, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 1710 stretch", 1, 1, null },
                    { 24, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 1600 stretch", 1, 1, null }
                });

            migrationBuilder.InsertData(
                table: "nonStandardRALColours",
                columns: new[] { "RALColourId", "CreatedBy", "DateCreated", "DateUpdated", "MultiplyBy", "Price", "ProductId", "UpdatedBy", "WidthCm" },
                values: new object[,]
                {
                    { 135, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 319m, 16, null, 260 },
                    { 136, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 328m, 16, null, 310 },
                    { 137, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 341m, 16, null, 360 },
                    { 138, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 360m, 16, null, 410 },
                    { 139, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 368m, 16, null, 460 },
                    { 140, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 408m, 16, null, 510 },
                    { 141, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 416m, 16, null, 560 },
                    { 142, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 419m, 16, null, 610 },
                    { 143, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 426m, 16, null, 660 },
                    { 144, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 445m, 16, null, 710 },
                    { 145, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 632m, 17, null, 510 },
                    { 146, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 647m, 17, null, 610 },
                    { 147, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 666m, 17, null, 710 },
                    { 148, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 709m, 17, null, 810 },
                    { 149, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 722m, 17, null, 910 },
                    { 150, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 803m, 17, null, 1010 },
                    { 151, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 822m, 17, null, 1110 },
                    { 152, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 831m, 17, null, 1210 },
                    { 153, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 839m, 17, null, 1310 },
                    { 154, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 876m, 17, null, 1400 },
                    { 155, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 223m, 18, null, 250 },
                    { 156, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 225m, 18, null, 300 },
                    { 157, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 229m, 18, null, 350 },
                    { 158, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 236m, 18, null, 400 },
                    { 159, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 241m, 18, null, 450 },
                    { 160, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 244m, 18, null, 500 },
                    { 161, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 250m, 18, null, 550 },
                    { 162, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 254m, 18, null, 600 },
                    { 163, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 283m, 18, null, 650 },
                    { 164, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 394m, 18, null, 700 },
                    { 165, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 435m, 19, null, 500 },
                    { 166, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 439m, 19, null, 600 },
                    { 167, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 449m, 19, null, 700 },
                    { 168, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 464m, 19, null, 800 },
                    { 169, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 471m, 19, null, 900 },
                    { 170, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 478m, 19, null, 1000 },
                    { 171, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 490m, 19, null, 1100 },
                    { 172, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 497m, 19, null, 1200 },
                    { 173, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 556m, 19, null, 1300 },
                    { 174, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 779m, 19, null, 1390 },
                    { 175, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 223m, 20, null, 250 },
                    { 176, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 225m, 20, null, 300 },
                    { 177, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 229m, 20, null, 350 },
                    { 178, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 236m, 20, null, 400 },
                    { 179, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 241m, 20, null, 450 },
                    { 180, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 244m, 20, null, 500 },
                    { 181, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 250m, 20, null, 550 },
                    { 182, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 254m, 20, null, 600 },
                    { 183, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 283m, 20, null, 650 },
                    { 184, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 394m, 20, null, 700 },
                    { 185, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 207m, 21, null, 250 },
                    { 186, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 210m, 21, null, 300 },
                    { 187, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 211m, 21, null, 350 },
                    { 188, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 214m, 21, null, 400 },
                    { 189, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 221m, 21, null, 450 },
                    { 190, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 229m, 21, null, 500 },
                    { 191, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 213m, 22, null, 150 },
                    { 192, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 214m, 22, null, 175 },
                    { 193, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 217m, 22, null, 200 },
                    { 194, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 218m, 22, null, 225 },
                    { 195, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 223m, 22, null, 250 },
                    { 196, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 225m, 22, null, 300 },
                    { 197, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 229m, 22, null, 350 },
                    { 198, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 236m, 22, null, 400 },
                    { 199, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 256m, 23, null, 150 },
                    { 200, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 268m, 23, null, 175 },
                    { 201, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 283m, 23, null, 200 },
                    { 202, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 296m, 23, null, 225 },
                    { 203, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 307m, 23, null, 250 },
                    { 204, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 319m, 23, null, 300 },
                    { 205, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 342m, 23, null, 350 },
                    { 206, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 303m, 24, null, 160 },
                    { 207, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 309m, 24, null, 185 },
                    { 208, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 313m, 24, null, 210 },
                    { 209, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 315m, 24, null, 235 },
                    { 210, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 319m, 24, null, 260 },
                    { 211, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 328m, 24, null, 310 },
                    { 212, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 341m, 24, null, 360 },
                    { 213, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 360m, 24, null, 410 }
                });

            migrationBuilder.InsertData(
                table: "valanceStyles",
                columns: new[] { "ValanceStyleId", "CreatedBy", "DateCreated", "DateUpdated", "Price", "ProductId", "UpdatedBy", "WidthCm" },
                values: new object[,]
                {
                    { 67, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 78m, 16, null, 260 },
                    { 68, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 85m, 16, null, 310 },
                    { 69, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 97m, 16, null, 360 },
                    { 70, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 107m, 16, null, 410 },
                    { 71, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 121m, 16, null, 460 },
                    { 72, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 131m, 16, null, 510 },
                    { 73, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 146m, 16, null, 560 },
                    { 74, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 154m, 16, null, 610 },
                    { 75, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 162m, 16, null, 660 },
                    { 76, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 172m, 16, null, 710 },
                    { 77, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 139m, 17, null, 510 },
                    { 78, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 159m, 17, null, 610 },
                    { 79, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 183m, 17, null, 710 },
                    { 80, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 207m, 17, null, 810 },
                    { 81, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 229m, 17, null, 910 },
                    { 82, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 252m, 17, null, 1010 },
                    { 83, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 277m, 17, null, 1110 },
                    { 84, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 297m, 17, null, 1210 },
                    { 85, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 315m, 17, null, 1310 },
                    { 86, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 337m, 17, null, 1400 }
                });

            migrationBuilder.InsertData(
                table: "wallSealingProfiles",
                columns: new[] { "WallSealingProfileId", "CreatedBy", "DateCreated", "DateUpdated", "Price", "ProductId", "UpdatedBy", "WidthCm" },
                values: new object[,]
                {
                    { 85, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 90m, 16, null, 260 },
                    { 86, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 102m, 16, null, 310 },
                    { 87, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 117m, 16, null, 360 },
                    { 88, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 131m, 16, null, 410 },
                    { 89, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 142m, 16, null, 460 },
                    { 90, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 159m, 16, null, 510 },
                    { 91, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 178m, 16, null, 560 },
                    { 92, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 188m, 16, null, 610 },
                    { 93, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 208m, 16, null, 660 },
                    { 94, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 223m, 16, null, 710 },
                    { 95, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 168m, 17, null, 510 },
                    { 96, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 198m, 17, null, 610 },
                    { 97, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 226m, 17, null, 710 },
                    { 98, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 255m, 17, null, 810 },
                    { 99, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 276m, 17, null, 910 },
                    { 100, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 313m, 17, null, 1010 },
                    { 101, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 345m, 17, null, 1110 },
                    { 102, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 371m, 17, null, 1210 },
                    { 103, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 404m, 17, null, 1310 },
                    { 104, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 435m, 17, null, 1400 },
                    { 105, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 61m, 23, null, 150 },
                    { 106, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 66m, 23, null, 175 },
                    { 107, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 72m, 23, null, 200 },
                    { 108, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 83m, 23, null, 225 },
                    { 109, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 87m, 23, null, 250 },
                    { 110, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 101m, 23, null, 300 },
                    { 111, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 110m, 23, null, 350 },
                    { 112, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 63m, 24, null, 160 },
                    { 113, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 70m, 24, null, 185 },
                    { 114, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 76m, 24, null, 210 },
                    { 115, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 83m, 24, null, 235 },
                    { 116, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 90m, 24, null, 260 },
                    { 117, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 102m, 24, null, 310 },
                    { 118, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 117m, 24, null, 360 },
                    { 119, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 131m, 24, null, 410 }
                });

            migrationBuilder.InsertData(
                table: "Projections",
                columns: new[] { "ProjectionId", "ArmTypeId", "CreatedBy", "DateCreated", "DateUpdated", "Price", "ProductId", "Projection_cm", "UpdatedBy", "Width_cm" },
                values: new object[,]
                {
                    { 572, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2045m, 16, 150, null, 260 },
                    { 573, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2186m, 16, 150, null, 310 },
                    { 574, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2349m, 16, 150, null, 360 },
                    { 575, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2504m, 16, 150, null, 410 },
                    { 576, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2664m, 16, 150, null, 460 },
                    { 577, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2812m, 16, 150, null, 510 },
                    { 578, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2977m, 16, 150, null, 560 },
                    { 579, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3158m, 16, 150, null, 610 },
                    { 580, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3377m, 16, 150, null, 660 },
                    { 581, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3881m, 16, 150, null, 710 },
                    { 582, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2172m, 16, 200, null, 260 },
                    { 583, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2334m, 16, 200, null, 310 },
                    { 584, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2504m, 16, 200, null, 360 },
                    { 585, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2677m, 16, 200, null, 410 },
                    { 586, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2825m, 16, 200, null, 460 },
                    { 587, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3006m, 16, 200, null, 510 },
                    { 588, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3186m, 16, 200, null, 560 },
                    { 589, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3368m, 16, 200, null, 610 },
                    { 590, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3599m, 16, 200, null, 660 },
                    { 591, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4106m, 16, 200, null, 710 },
                    { 592, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2475m, 16, 250, null, 310 },
                    { 593, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2633m, 16, 250, null, 360 },
                    { 594, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2818m, 16, 250, null, 410 },
                    { 595, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3006m, 16, 250, null, 460 },
                    { 596, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3197m, 16, 250, null, 510 },
                    { 597, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3384m, 16, 250, null, 560 },
                    { 598, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3620m, 16, 250, null, 610 },
                    { 599, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3803m, 16, 250, null, 660 },
                    { 600, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4322m, 16, 250, null, 710 },
                    { 601, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2817m, 16, 300, null, 360 },
                    { 602, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2986m, 16, 300, null, 410 },
                    { 603, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3175m, 16, 300, null, 460 },
                    { 604, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3375m, 16, 300, null, 510 },
                    { 605, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3618m, 16, 300, null, 560 },
                    { 606, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3825m, 16, 300, null, 610 },
                    { 607, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4030m, 16, 300, null, 660 },
                    { 608, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4556m, 16, 300, null, 710 },
                    { 609, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3189m, 16, 350, null, 410 },
                    { 610, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3399m, 16, 350, null, 460 },
                    { 611, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3605m, 16, 350, null, 510 },
                    { 612, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3863m, 16, 350, null, 560 },
                    { 613, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4085m, 16, 350, null, 610 },
                    { 614, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4294m, 16, 350, null, 660 },
                    { 615, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4830m, 16, 350, null, 710 },
                    { 616, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3882m, 16, 400, null, 460 },
                    { 617, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4091m, 16, 400, null, 510 },
                    { 618, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4275m, 16, 400, null, 560 },
                    { 619, 5, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4468m, 16, 400, null, 610 },
                    { 620, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5135m, 16, 400, null, 710 },
                    { 621, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4076m, 17, 150, null, 510 },
                    { 622, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4364m, 17, 150, null, 610 },
                    { 623, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4690m, 17, 150, null, 710 },
                    { 624, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5001m, 17, 150, null, 810 },
                    { 625, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5314m, 17, 150, null, 910 },
                    { 626, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5613m, 17, 150, null, 1010 },
                    { 627, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5945m, 17, 150, null, 1110 },
                    { 628, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6302m, 17, 150, null, 1210 },
                    { 629, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6744m, 17, 150, null, 1310 },
                    { 630, 18, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7750m, 17, 150, null, 1400 },
                    { 631, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4337m, 17, 200, null, 510 },
                    { 632, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4654m, 17, 200, null, 610 },
                    { 633, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5001m, 17, 200, null, 710 },
                    { 634, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5344m, 17, 200, null, 810 },
                    { 635, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5634m, 17, 200, null, 910 },
                    { 636, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6001m, 17, 200, null, 1010 },
                    { 637, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6359m, 17, 200, null, 1110 },
                    { 638, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6721m, 17, 200, null, 1210 },
                    { 639, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7182m, 17, 200, null, 1310 },
                    { 640, 18, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8203m, 17, 200, null, 1400 },
                    { 641, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4933m, 17, 250, null, 610 },
                    { 642, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5255m, 17, 250, null, 710 },
                    { 643, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5625m, 17, 250, null, 810 },
                    { 644, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6001m, 17, 250, null, 910 },
                    { 645, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6383m, 17, 250, null, 1010 },
                    { 646, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6761m, 17, 250, null, 1110 },
                    { 647, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7239m, 17, 250, null, 1210 },
                    { 648, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7599m, 17, 250, null, 1310 },
                    { 649, 18, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8635m, 17, 250, null, 1400 },
                    { 650, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5623m, 17, 300, null, 710 },
                    { 651, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5960m, 17, 300, null, 810 },
                    { 652, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6339m, 17, 300, null, 910 },
                    { 653, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6738m, 17, 300, null, 1010 },
                    { 654, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7229m, 17, 300, null, 1110 },
                    { 655, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7639m, 17, 300, null, 1210 },
                    { 656, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8051m, 17, 300, null, 1310 },
                    { 657, 18, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9102m, 17, 300, null, 1400 },
                    { 658, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6366m, 17, 350, null, 810 },
                    { 659, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6790m, 17, 350, null, 910 },
                    { 660, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7193m, 17, 350, null, 1010 },
                    { 661, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7715m, 17, 350, null, 1110 },
                    { 662, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8151m, 17, 350, null, 1210 },
                    { 663, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8577m, 17, 350, null, 1310 },
                    { 664, 18, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9651m, 17, 350, null, 1400 },
                    { 665, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7752m, 17, 400, null, 910 },
                    { 666, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8171m, 17, 400, null, 1010 },
                    { 667, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8535m, 17, 400, null, 1110 },
                    { 668, 15, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8928m, 17, 400, null, 1210 },
                    { 669, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1383m, 18, 150, null, 250 },
                    { 670, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1422m, 18, 150, null, 300 },
                    { 671, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1557m, 18, 150, null, 350 },
                    { 672, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1691m, 18, 150, null, 400 },
                    { 673, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1755m, 18, 150, null, 450 },
                    { 674, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1835m, 18, 150, null, 500 },
                    { 675, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1901m, 18, 150, null, 550 },
                    { 676, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1991m, 18, 150, null, 600 },
                    { 677, 4, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2082m, 18, 150, null, 650 },
                    { 678, 7, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2457m, 18, 150, null, 700 },
                    { 679, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1444m, 18, 200, null, 250 },
                    { 680, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1516m, 18, 200, null, 300 },
                    { 681, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1634m, 18, 200, null, 350 },
                    { 682, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1764m, 18, 200, null, 400 },
                    { 683, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1835m, 18, 200, null, 450 },
                    { 684, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1948m, 18, 200, null, 500 },
                    { 685, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2021m, 18, 200, null, 550 },
                    { 686, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2113m, 18, 200, null, 600 },
                    { 687, 4, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2219m, 18, 200, null, 650 },
                    { 688, 7, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2621m, 18, 200, null, 700 },
                    { 689, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1694m, 18, 250, null, 300 },
                    { 690, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1737m, 18, 250, null, 350 },
                    { 691, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1951m, 18, 250, null, 400 },
                    { 692, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2005m, 18, 250, null, 450 },
                    { 693, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2070m, 18, 250, null, 500 },
                    { 694, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2118m, 18, 250, null, 550 },
                    { 695, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2244m, 18, 250, null, 600 },
                    { 696, 4, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2372m, 18, 250, null, 650 },
                    { 697, 7, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2815m, 18, 250, null, 700 },
                    { 698, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1905m, 18, 300, null, 350 },
                    { 699, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2041m, 18, 300, null, 400 },
                    { 700, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2100m, 18, 300, null, 450 },
                    { 701, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2186m, 18, 300, null, 500 },
                    { 702, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2227m, 18, 300, null, 550 },
                    { 703, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2359m, 18, 300, null, 600 },
                    { 704, 4, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2514m, 18, 300, null, 650 },
                    { 705, 7, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2978m, 18, 300, null, 700 },
                    { 706, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2106m, 18, 350, null, 400 },
                    { 707, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2151m, 18, 350, null, 450 },
                    { 708, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2293m, 18, 350, null, 500 },
                    { 709, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2344m, 18, 350, null, 550 },
                    { 710, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2474m, 18, 350, null, 600 },
                    { 711, 7, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2968m, 18, 350, null, 650 },
                    { 712, 7, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3134m, 18, 350, null, 700 },
                    { 713, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2559m, 18, 400, null, 450 },
                    { 714, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2649m, 18, 400, null, 500 },
                    { 715, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2713m, 18, 400, null, 550 },
                    { 716, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2845m, 18, 400, null, 600 },
                    { 717, 7, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3498m, 18, 400, null, 650 },
                    { 718, 7, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3678m, 18, 400, null, 700 },
                    { 719, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2753m, 19, 150, null, 500 },
                    { 720, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2836m, 19, 150, null, 600 },
                    { 721, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3100m, 19, 150, null, 700 },
                    { 722, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3367m, 19, 150, null, 800 },
                    { 723, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3502m, 19, 150, null, 900 },
                    { 724, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3661m, 19, 150, null, 1000 },
                    { 725, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3794m, 19, 150, null, 1100 },
                    { 726, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3970m, 19, 150, null, 1200 },
                    { 727, 14, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4157m, 19, 150, null, 1300 },
                    { 728, 17, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4903m, 19, 150, null, 1390 },
                    { 729, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2876m, 19, 200, null, 500 },
                    { 730, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3026m, 19, 200, null, 600 },
                    { 731, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3257m, 19, 200, null, 700 },
                    { 732, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3523m, 19, 200, null, 800 },
                    { 733, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3661m, 19, 200, null, 900 },
                    { 734, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3885m, 19, 200, null, 1000 },
                    { 735, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4030m, 19, 200, null, 1100 },
                    { 736, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4218m, 19, 200, null, 1200 },
                    { 737, 14, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4422m, 19, 200, null, 1300 },
                    { 738, 17, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5226m, 19, 200, null, 1390 },
                    { 739, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3374m, 19, 250, null, 600 },
                    { 740, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3463m, 19, 250, null, 700 },
                    { 741, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3895m, 19, 250, null, 800 },
                    { 742, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3999m, 19, 250, null, 900 },
                    { 743, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4132m, 19, 250, null, 1000 },
                    { 744, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4226m, 19, 250, null, 1100 },
                    { 745, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4479m, 19, 250, null, 1200 },
                    { 746, 14, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4741m, 19, 250, null, 1300 },
                    { 747, 17, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5621m, 19, 250, null, 1390 },
                    { 748, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3798m, 19, 300, null, 700 },
                    { 749, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4076m, 19, 300, null, 800 },
                    { 750, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4185m, 19, 300, null, 900 },
                    { 751, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4358m, 19, 300, null, 1000 },
                    { 752, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4442m, 19, 300, null, 1100 },
                    { 753, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4712m, 19, 300, null, 1200 },
                    { 754, 14, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5018m, 19, 300, null, 1300 },
                    { 755, 17, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5951m, 19, 300, null, 1390 },
                    { 756, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4200m, 19, 350, null, 800 },
                    { 757, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4296m, 19, 350, null, 900 },
                    { 758, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4577m, 19, 350, null, 1000 },
                    { 759, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4675m, 19, 350, null, 1100 },
                    { 760, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4942m, 19, 350, null, 1200 },
                    { 761, 17, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5927m, 19, 350, null, 1300 },
                    { 762, 17, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6257m, 19, 350, null, 1390 },
                    { 763, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5106m, 19, 400, null, 900 },
                    { 764, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5293m, 19, 400, null, 1000 },
                    { 765, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5416m, 19, 400, null, 1100 },
                    { 766, 10, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5678m, 19, 400, null, 1200 },
                    { 767, 17, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6987m, 19, 400, null, 1300 },
                    { 768, 17, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7343m, 19, 400, null, 1390 },
                    { 769, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1768m, 20, 150, null, 250 },
                    { 770, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1813m, 20, 150, null, 300 },
                    { 771, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1987m, 20, 150, null, 350 },
                    { 772, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2160m, 20, 150, null, 400 },
                    { 773, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2244m, 20, 150, null, 450 },
                    { 774, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2347m, 20, 150, null, 500 },
                    { 775, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2428m, 20, 150, null, 550 },
                    { 776, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2545m, 20, 150, null, 600 },
                    { 777, 3, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2662m, 20, 150, null, 650 },
                    { 778, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3141m, 20, 150, null, 700 },
                    { 779, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1844m, 20, 200, null, 250 },
                    { 780, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1940m, 20, 200, null, 300 },
                    { 781, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2088m, 20, 200, null, 350 },
                    { 782, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2254m, 20, 200, null, 400 },
                    { 783, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2347m, 20, 200, null, 450 },
                    { 784, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2492m, 20, 200, null, 500 },
                    { 785, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2582m, 20, 200, null, 550 },
                    { 786, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2701m, 20, 200, null, 600 },
                    { 787, 3, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2831m, 20, 200, null, 650 },
                    { 788, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3348m, 20, 200, null, 700 },
                    { 789, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2162m, 20, 250, null, 300 },
                    { 790, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2216m, 20, 250, null, 350 },
                    { 791, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2496m, 20, 250, null, 400 },
                    { 792, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2559m, 20, 250, null, 450 },
                    { 793, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2645m, 20, 250, null, 500 },
                    { 794, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2708m, 20, 250, null, 550 },
                    { 795, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2869m, 20, 250, null, 600 },
                    { 796, 3, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3037m, 20, 250, null, 650 },
                    { 797, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3598m, 20, 250, null, 700 },
                    { 798, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2431m, 20, 300, null, 350 },
                    { 799, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2606m, 20, 300, null, 400 },
                    { 800, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2680m, 20, 300, null, 450 },
                    { 801, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2789m, 20, 300, null, 500 },
                    { 802, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2848m, 20, 300, null, 550 },
                    { 803, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3014m, 20, 300, null, 600 },
                    { 804, 3, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3210m, 20, 300, null, 650 },
                    { 805, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3808m, 20, 300, null, 700 },
                    { 806, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2693m, 20, 350, null, 400 },
                    { 807, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2752m, 20, 350, null, 450 },
                    { 808, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2930m, 20, 350, null, 500 },
                    { 809, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2991m, 20, 350, null, 550 },
                    { 810, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3165m, 20, 350, null, 600 },
                    { 811, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3795m, 20, 350, null, 650 },
                    { 812, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4002m, 20, 350, null, 700 },
                    { 813, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3265m, 20, 400, null, 450 },
                    { 814, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3390m, 20, 400, null, 500 },
                    { 815, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3466m, 20, 400, null, 550 },
                    { 816, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3636m, 20, 400, null, 600 },
                    { 817, 8, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4697m, 20, 400, null, 700 },
                    { 818, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2082m, 21, 150, null, 250 },
                    { 819, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2253m, 21, 150, null, 300 },
                    { 820, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2478m, 21, 150, null, 350 },
                    { 821, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2659m, 21, 150, null, 400 },
                    { 822, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2841m, 21, 150, null, 450 },
                    { 823, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3030m, 21, 150, null, 500 },
                    { 824, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2156m, 21, 200, null, 250 },
                    { 825, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2382m, 21, 200, null, 300 },
                    { 826, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2582m, 21, 200, null, 350 },
                    { 827, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2786m, 21, 200, null, 400 },
                    { 828, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2960m, 21, 200, null, 450 },
                    { 829, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3156m, 21, 200, null, 500 },
                    { 830, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2446m, 21, 250, null, 300 },
                    { 831, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2749m, 21, 250, null, 350 },
                    { 832, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2933m, 21, 250, null, 400 },
                    { 833, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3112m, 21, 250, null, 450 },
                    { 834, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3301m, 21, 250, null, 500 },
                    { 835, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2836m, 21, 300, null, 350 },
                    { 836, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3051m, 21, 300, null, 400 },
                    { 837, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3226m, 21, 300, null, 450 },
                    { 838, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3427m, 21, 300, null, 500 },
                    { 839, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1885m, 22, 150, null, 150 },
                    { 840, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1952m, 22, 150, null, 175 },
                    { 841, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2123m, 22, 200, null, 175 },
                    { 842, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2191m, 22, 200, null, 200 },
                    { 843, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2259m, 22, 200, null, 225 },
                    { 844, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2359m, 22, 250, null, 200 },
                    { 845, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2407m, 22, 250, null, 225 },
                    { 846, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2466m, 22, 250, null, 250 },
                    { 847, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2517m, 22, 300, null, 200 },
                    { 848, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2554m, 22, 300, null, 225 },
                    { 849, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2591m, 22, 300, null, 250 },
                    { 850, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2726m, 22, 300, null, 300 },
                    { 851, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2678m, 22, 350, null, 225 },
                    { 852, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2750m, 22, 350, null, 250 },
                    { 853, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2895m, 22, 350, null, 300 },
                    { 854, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3037m, 22, 350, null, 350 },
                    { 855, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2903m, 22, 400, null, 250 },
                    { 856, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3053m, 22, 400, null, 300 },
                    { 857, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3206m, 22, 400, null, 350 },
                    { 858, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3369m, 22, 400, null, 400 },
                    { 859, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2441m, 23, 150, null, 150 },
                    { 860, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2454m, 23, 150, null, 175 },
                    { 861, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2504m, 23, 200, null, 150 },
                    { 862, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2531m, 23, 200, null, 175 },
                    { 863, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2545m, 23, 200, null, 200 },
                    { 864, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2594m, 23, 200, null, 225 },
                    { 865, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2611m, 23, 250, null, 175 },
                    { 866, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2650m, 23, 250, null, 200 },
                    { 867, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2691m, 23, 250, null, 225 },
                    { 868, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2812m, 23, 250, null, 250 },
                    { 869, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2729m, 23, 300, null, 200 },
                    { 870, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2770m, 23, 300, null, 225 },
                    { 871, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2916m, 23, 300, null, 250 },
                    { 872, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3015m, 23, 300, null, 300 },
                    { 873, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3010m, 23, 350, null, 250 },
                    { 874, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3119m, 23, 350, null, 300 },
                    { 875, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3229m, 23, 350, null, 350 },
                    { 876, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2481m, 24, 150, null, 160 },
                    { 877, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2486m, 24, 150, null, 185 },
                    { 878, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2559m, 24, 200, null, 160 },
                    { 879, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2569m, 24, 200, null, 185 },
                    { 880, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2589m, 24, 200, null, 210 },
                    { 881, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2675m, 24, 250, null, 185 },
                    { 882, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2693m, 24, 250, null, 210 },
                    { 883, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2715m, 24, 250, null, 235 },
                    { 884, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2829m, 24, 250, null, 260 },
                    { 885, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2769m, 24, 300, null, 210 },
                    { 886, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2789m, 24, 300, null, 235 },
                    { 887, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2923m, 24, 300, null, 260 },
                    { 888, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3043m, 24, 300, null, 310 },
                    { 889, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2868m, 24, 350, null, 235 },
                    { 890, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3015m, 24, 350, null, 260 },
                    { 891, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3139m, 24, 350, null, 310 },
                    { 892, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3261m, 24, 350, null, 360 },
                    { 893, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3118m, 24, 400, null, 260 },
                    { 894, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3239m, 24, 400, null, 310 },
                    { 895, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3366m, 24, 400, null, 360 },
                    { 896, 2, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3643m, 24, 400, null, 410 }
                });

            migrationBuilder.InsertData(
                table: "ShadePlus",
                columns: new[] { "ShadePlusId", "CreatedBy", "DateCreated", "DateUpdated", "Description", "Price", "ProductId", "UpdatedBy", "WidthCm" },
                values: new object[,]
                {
                    { 115, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 682m, 16, null, 260 },
                    { 116, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 746m, 16, null, 310 },
                    { 117, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 808m, 16, null, 360 },
                    { 118, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 871m, 16, null, 410 },
                    { 119, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 926m, 16, null, 460 },
                    { 120, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 990m, 16, null, 510 },
                    { 121, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1054m, 16, null, 560 },
                    { 122, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1115m, 16, null, 610 },
                    { 123, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1176m, 16, null, 660 },
                    { 124, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1237m, 16, null, 710 },
                    { 125, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 1466m, 16, null, 260 },
                    { 126, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 1510m, 16, null, 310 },
                    { 127, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 1537m, 16, null, 360 },
                    { 128, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 1567m, 16, null, 410 },
                    { 129, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 1598m, 16, null, 460 },
                    { 130, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 1623m, 16, null, 510 },
                    { 131, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 1661m, 16, null, 560 },
                    { 132, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 1684m, 16, null, 610 },
                    { 133, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 1720m, 16, null, 660 },
                    { 134, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 1809m, 16, null, 710 },
                    { 135, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 1594m, 16, null, 260 },
                    { 136, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 1638m, 16, null, 310 },
                    { 137, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 1665m, 16, null, 360 },
                    { 138, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 1698m, 16, null, 410 },
                    { 139, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 1728m, 16, null, 460 },
                    { 140, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 1752m, 16, null, 510 },
                    { 141, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 1787m, 16, null, 560 },
                    { 142, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 1815m, 16, null, 610 },
                    { 143, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 1851m, 16, null, 660 },
                    { 144, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 1938m, 16, null, 710 },
                    { 145, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 209m, 16, null, 260 },
                    { 146, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 230m, 16, null, 310 },
                    { 147, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 260m, 16, null, 360 },
                    { 148, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 285m, 16, null, 410 },
                    { 149, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 313m, 16, null, 460 },
                    { 150, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 338m, 16, null, 510 },
                    { 151, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 371m, 16, null, 560 },
                    { 152, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 392m, 16, null, 610 },
                    { 153, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 416m, 16, null, 660 },
                    { 154, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 438m, 16, null, 710 },
                    { 155, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1357m, 17, null, 510 },
                    { 156, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1480m, 17, null, 610 },
                    { 157, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1602m, 17, null, 710 },
                    { 158, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1731m, 17, null, 810 },
                    { 159, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1843m, 17, null, 910 },
                    { 160, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1969m, 17, null, 1010 },
                    { 161, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 2095m, 17, null, 1110 },
                    { 162, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 2216m, 17, null, 1210 },
                    { 163, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 2345m, 17, null, 1310 },
                    { 164, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 2461m, 17, null, 1400 },
                    { 165, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 2687m, 17, null, 510 },
                    { 166, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 2772m, 17, null, 610 },
                    { 167, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 2829m, 17, null, 710 },
                    { 168, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 2891m, 17, null, 810 },
                    { 169, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 2956m, 17, null, 910 },
                    { 170, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 3000m, 17, null, 1010 },
                    { 171, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 3075m, 17, null, 1110 },
                    { 172, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 3130m, 17, null, 1210 },
                    { 173, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 3194m, 17, null, 1310 },
                    { 174, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with hard-wired motor", 3271m, 17, null, 1400 },
                    { 175, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 2946m, 17, null, 510 },
                    { 176, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 3030m, 17, null, 610 },
                    { 177, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 3085m, 17, null, 710 },
                    { 178, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 3150m, 17, null, 810 },
                    { 179, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 3214m, 17, null, 910 },
                    { 180, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 3259m, 17, null, 1010 },
                    { 181, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 3332m, 17, null, 1110 },
                    { 182, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 3388m, 17, null, 1210 },
                    { 183, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 3452m, 17, null, 1310 },
                    { 184, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 100 cm with radio-controlled motor io/RTS (w/o transm.)", 3526m, 17, null, 1400 },
                    { 185, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 400m, 17, null, 510 },
                    { 186, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 453m, 17, null, 610 },
                    { 187, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 505m, 17, null, 710 },
                    { 188, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 561m, 17, null, 810 },
                    { 189, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 614m, 17, null, 910 },
                    { 190, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 667m, 17, null, 1010 },
                    { 191, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 723m, 17, null, 1110 },
                    { 192, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 778m, 17, null, 1210 },
                    { 193, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 821m, 17, null, 1310 },
                    { 194, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 869m, 17, null, 1400 },
                    { 195, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 584m, 18, null, 250 },
                    { 196, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 664m, 18, null, 300 },
                    { 197, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 743m, 18, null, 350 },
                    { 198, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 816m, 18, null, 400 },
                    { 199, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 895m, 18, null, 450 },
                    { 200, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 975m, 18, null, 500 },
                    { 201, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1046m, 18, null, 550 },
                    { 202, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1123m, 18, null, 600 },
                    { 203, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1201m, 18, null, 650 },
                    { 204, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1274m, 18, null, 700 },
                    { 205, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted)", 208m, 18, null, 250 },
                    { 206, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted)", 230m, 18, null, 300 },
                    { 207, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted)", 260m, 18, null, 350 },
                    { 208, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted)", 283m, 18, null, 400 },
                    { 209, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted)", 311m, 18, null, 450 },
                    { 210, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted)", 337m, 18, null, 500 },
                    { 211, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted)", 369m, 18, null, 550 },
                    { 212, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted)", 392m, 18, null, 600 },
                    { 213, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted)", 416m, 18, null, 650 },
                    { 214, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted)", 443m, 18, null, 700 },
                    { 215, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1160m, 19, null, 500 },
                    { 216, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1320m, 19, null, 600 },
                    { 217, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1470m, 19, null, 700 },
                    { 218, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1624m, 19, null, 800 },
                    { 219, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1780m, 19, null, 900 },
                    { 220, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1932m, 19, null, 1000 },
                    { 221, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 2082m, 19, null, 1100 },
                    { 222, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 2240m, 19, null, 1200 },
                    { 223, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 2390m, 19, null, 1300 },
                    { 224, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 2544m, 19, null, 1390 },
                    { 225, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 556m, 24, null, 160 },
                    { 226, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 584m, 24, null, 185 },
                    { 227, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 620m, 24, null, 210 },
                    { 228, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 652m, 24, null, 235 },
                    { 229, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 682m, 24, null, 260 },
                    { 230, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 746m, 24, null, 310 },
                    { 231, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 808m, 24, null, 360 },
                    { 232, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 154m, 24, null, 160 },
                    { 233, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 167m, 24, null, 185 },
                    { 234, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 182m, 24, null, 210 },
                    { 235, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 195m, 24, null, 235 },
                    { 236, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 209m, 24, null, 260 },
                    { 237, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 230m, 24, null, 310 },
                    { 238, "System", new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for retro-fit shadeplus (not fitted) with gearbox", 260m, 24, null, 360 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 400);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 401);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 402);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 403);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 404);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 405);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 406);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 407);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 408);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 409);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 410);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 411);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 412);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 413);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 414);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 415);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 416);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 417);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 418);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 419);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 420);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 421);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 422);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 423);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 424);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 425);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 426);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 427);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 428);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 429);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 430);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 431);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 432);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 433);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 434);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 435);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 436);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 437);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 438);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 439);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 440);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 441);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 442);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 443);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 444);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 445);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 446);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 447);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 448);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 449);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 450);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 451);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 452);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 453);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 454);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 455);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 456);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 457);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 458);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 459);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 460);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 461);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 462);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 463);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 464);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 465);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 466);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 467);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 468);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 469);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 470);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 471);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 472);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 473);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 474);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 475);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 476);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 477);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 478);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 479);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 480);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 481);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 482);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 483);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 484);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 485);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 486);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 487);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 488);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 489);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 490);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 491);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 492);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 493);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 494);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 495);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 496);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 497);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 498);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 499);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 500);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 501);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 502);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 503);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 504);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 505);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 506);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 507);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 508);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 509);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 510);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 511);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 512);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 513);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 514);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 515);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 516);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 517);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 518);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 519);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 520);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 521);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 522);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 523);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 524);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 525);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 526);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 527);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 528);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 529);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 530);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 531);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 532);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 533);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 534);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 535);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 536);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 537);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 538);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 539);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 540);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 541);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 542);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 543);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 544);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 545);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 546);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 547);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 548);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 549);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 550);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 551);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 552);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 553);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 554);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 555);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 556);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 557);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 558);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 559);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 560);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 561);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 562);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 563);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 564);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 565);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 566);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 567);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 568);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 569);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 570);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 571);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 572);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 573);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 574);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 575);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 576);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 577);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 578);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 579);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 580);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 581);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 582);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 583);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 584);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 585);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 586);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 587);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 588);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 589);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 590);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 591);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 592);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 593);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 594);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 595);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 596);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 597);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 598);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 599);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 600);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 601);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 602);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 603);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 604);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 605);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 606);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 607);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 608);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 609);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 610);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 611);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 612);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 613);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 614);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 615);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 616);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 617);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 618);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 619);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 620);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 621);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 622);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 623);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 624);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 625);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 626);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 627);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 628);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 629);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 630);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 631);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 632);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 633);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 634);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 635);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 636);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 637);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 638);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 639);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 640);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 641);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 642);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 643);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 644);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 645);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 646);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 647);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 648);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 649);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 650);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 651);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 652);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 653);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 654);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 655);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 656);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 657);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 658);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 659);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 660);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 661);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 662);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 663);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 664);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 665);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 666);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 667);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 668);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 669);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 670);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 671);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 672);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 673);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 674);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 675);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 676);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 677);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 678);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 679);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 680);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 681);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 682);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 683);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 684);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 685);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 686);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 687);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 688);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 689);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 690);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 691);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 692);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 572);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 573);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 574);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 575);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 576);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 577);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 578);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 579);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 580);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 581);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 582);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 583);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 584);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 585);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 586);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 587);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 588);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 589);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 590);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 591);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 592);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 593);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 594);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 595);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 596);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 597);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 598);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 599);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 600);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 601);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 602);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 603);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 604);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 605);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 606);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 607);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 608);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 609);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 610);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 611);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 612);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 613);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 614);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 615);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 616);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 617);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 618);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 619);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 620);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 621);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 622);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 623);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 624);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 625);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 626);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 627);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 628);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 629);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 630);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 631);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 632);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 633);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 634);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 635);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 636);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 637);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 638);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 639);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 640);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 641);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 642);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 643);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 644);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 645);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 646);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 647);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 648);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 649);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 650);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 651);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 652);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 653);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 654);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 655);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 656);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 657);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 658);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 659);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 660);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 661);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 662);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 663);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 664);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 665);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 666);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 667);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 668);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 669);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 670);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 671);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 672);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 673);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 674);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 675);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 676);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 677);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 678);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 679);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 680);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 681);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 682);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 683);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 684);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 685);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 686);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 687);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 688);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 689);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 690);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 691);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 692);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 693);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 694);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 695);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 696);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 697);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 698);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 699);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 700);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 701);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 702);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 703);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 704);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 705);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 706);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 707);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 708);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 709);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 710);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 711);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 712);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 713);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 714);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 715);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 716);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 717);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 718);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 719);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 720);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 721);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 722);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 723);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 724);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 725);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 726);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 727);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 728);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 729);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 730);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 731);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 732);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 733);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 734);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 735);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 736);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 737);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 738);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 739);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 740);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 741);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 742);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 743);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 744);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 745);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 746);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 747);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 748);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 749);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 750);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 751);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 752);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 753);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 754);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 755);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 756);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 757);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 758);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 759);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 760);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 761);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 762);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 763);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 764);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 765);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 766);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 767);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 768);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 769);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 770);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 771);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 772);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 773);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 774);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 775);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 776);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 777);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 778);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 779);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 780);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 781);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 782);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 783);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 784);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 785);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 786);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 787);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 788);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 789);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 790);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 791);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 792);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 793);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 794);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 795);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 796);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 797);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 798);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 799);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 800);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 801);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 802);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 803);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 804);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 805);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 806);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 807);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 808);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 809);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 810);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 811);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 812);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 813);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 814);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 815);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 816);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 817);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 818);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 819);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 820);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 821);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 822);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 823);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 824);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 825);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 826);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 827);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 828);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 829);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 830);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 831);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 832);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 833);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 834);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 835);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 836);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 837);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 838);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 839);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 840);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 841);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 842);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 843);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 844);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 845);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 846);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 847);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 848);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 849);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 850);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 851);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 852);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 853);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 854);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 855);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 856);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 857);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 858);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 859);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 860);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 861);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 862);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 863);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 864);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 865);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 866);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 867);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 868);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 869);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 870);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 871);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 872);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 873);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 874);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 875);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 876);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 877);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 878);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 879);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 880);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 881);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 882);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 883);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 884);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 885);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 886);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 887);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 888);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 889);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 890);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 891);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 892);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 893);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 894);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 895);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 896);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24);
        }
    }
}
