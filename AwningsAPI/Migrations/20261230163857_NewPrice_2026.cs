using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AwningsAPI.Migrations
{
    /// <inheritdoc />
    public partial class NewPrice_2026 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 99);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 49,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 50,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 51,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 52,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 53,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 54,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 55,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 56,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 57,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 58,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 59,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 60,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 61,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 62,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 63,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 64,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 65,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 66,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 67,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 121,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 122,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 123,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 124,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 125,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 126,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 276,
                column: "PartNumber",
                value: "71996");

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 277,
                column: "PartNumber",
                value: "71994");

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 278,
                column: "PartNumber",
                value: "71995");

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 280,
                column: "PartNumber",
                value: "71651");

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 339,
                column: "PartNumber",
                value: "77968");

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 400,
                column: "Price",
                value: 146m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 401,
                column: "Price",
                value: 196m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 402,
                column: "Price",
                value: 269m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 403,
                column: "Price",
                value: 402m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 404,
                column: "Price",
                value: 455m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 405,
                column: "Price",
                value: 656m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 406,
                column: "Price",
                value: 476m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 407,
                column: "Price",
                value: 530m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 408,
                column: "Price",
                value: 767m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 409,
                column: "Price",
                value: 196m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 410,
                column: "Price",
                value: 260m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 411,
                column: "Price",
                value: 358m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 412,
                column: "Price",
                value: 290m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 413,
                column: "Price",
                value: 435m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 414,
                column: "Price",
                value: 580m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 415,
                column: "Price",
                value: 183m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 416,
                column: "Price",
                value: 183m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 417,
                column: "Price",
                value: 269m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 421,
                column: "Price",
                value: 121m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 422,
                column: "Price",
                value: 121m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 423,
                column: "Price",
                value: 177m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 424,
                column: "Price",
                value: 72.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 425,
                column: "Price",
                value: 50.10m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 426,
                column: "Price",
                value: 226.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 427,
                column: "Price",
                value: 226.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 428,
                column: "Price",
                value: 97.70m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 429,
                column: "Price",
                value: 64.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 430,
                column: "Price",
                value: 144.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 431,
                column: "Price",
                value: 79.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 432,
                column: "Price",
                value: 139.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 433,
                column: "Price",
                value: 128.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 434,
                column: "Price",
                value: 180.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 435,
                column: "Price",
                value: 43.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 436,
                column: "Price",
                value: 127.70m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 437,
                column: "Price",
                value: 164.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 438,
                column: "Price",
                value: 8.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 439,
                column: "Price",
                value: 4.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 440,
                column: "Price",
                value: 7.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 441,
                column: "Price",
                value: 3.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 442,
                column: "Price",
                value: 4.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 443,
                column: "Price",
                value: 3.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 444,
                column: "Price",
                value: 17.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 445,
                column: "Price",
                value: 15.80m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 446,
                column: "Price",
                value: 292m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 447,
                column: "Price",
                value: 392m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 448,
                column: "Price",
                value: 538m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 449,
                column: "Price",
                value: 803m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 450,
                column: "Price",
                value: 910m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 451,
                column: "Price",
                value: 1311m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 452,
                column: "Price",
                value: 952m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 453,
                column: "Price",
                value: 1059m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 454,
                column: "Price",
                value: 1534m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 455,
                column: "Price",
                value: 391m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 456,
                column: "Price",
                value: 520m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 457,
                column: "Price",
                value: 715m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 458,
                column: "Price",
                value: 580m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 459,
                column: "Price",
                value: 870m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 460,
                column: "Price",
                value: 1160m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 461,
                column: "Price",
                value: 361m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 462,
                column: "Price",
                value: 361m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 463,
                column: "Price",
                value: 536m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 467,
                column: "Price",
                value: 234m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 468,
                column: "Price",
                value: 234m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 469,
                column: "Price",
                value: 348m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 470,
                column: "Price",
                value: 312m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 471,
                column: "Price",
                value: 72.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 472,
                column: "Price",
                value: 50.10m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 473,
                column: "Price",
                value: 226.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 474,
                column: "Price",
                value: 226.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 475,
                column: "Price",
                value: 97.70m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 476,
                column: "Price",
                value: 64.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 477,
                column: "Price",
                value: 144.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 478,
                column: "Price",
                value: 79.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 479,
                column: "Price",
                value: 139.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 480,
                column: "Price",
                value: 128.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 481,
                column: "Price",
                value: 180.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 482,
                column: "Price",
                value: 43.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 483,
                column: "Price",
                value: 127.70m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 484,
                column: "Price",
                value: 164.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 485,
                column: "Price",
                value: 8.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 486,
                column: "Price",
                value: 4.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 487,
                column: "Price",
                value: 7.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 488,
                column: "Price",
                value: 3.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 489,
                column: "Price",
                value: 4.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 490,
                column: "Price",
                value: 3.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 491,
                column: "Price",
                value: 17.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 492,
                column: "Price",
                value: 15.80m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 493,
                column: "Price",
                value: 123m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 494,
                column: "Price",
                value: 206m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 495,
                column: "Price",
                value: 268m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 496,
                column: "Price",
                value: 378m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 497,
                column: "Price",
                value: 470m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 498,
                column: "Price",
                value: 659m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 499,
                column: "Price",
                value: 453m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 500,
                column: "Price",
                value: 544m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 501,
                column: "Price",
                value: 770m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 502,
                column: "Price",
                value: 152m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 503,
                column: "Price",
                value: 257m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 504,
                column: "Price",
                value: 333m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 505,
                column: "Price",
                value: 258m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 506,
                column: "Price",
                value: 515m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 507,
                column: "Price",
                value: 643m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 508,
                column: "Price",
                value: 183m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 509,
                column: "Price",
                value: 183m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 510,
                column: "Price",
                value: 269m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 513,
                column: "Price",
                value: 854m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 514,
                column: "Price",
                value: 854m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 515,
                column: "Price",
                value: 61.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 516,
                column: "Price",
                value: 41.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 517,
                column: "Price",
                value: 226.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 518,
                column: "Price",
                value: 226.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 519,
                column: "Price",
                value: 75.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 520,
                column: "Price",
                value: 52.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 521,
                column: "Price",
                value: 128.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 522,
                column: "Price",
                value: 128.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 523,
                column: "Price",
                value: 180.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 524,
                column: "Price",
                value: 43.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 525,
                column: "Price",
                value: 127.70m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 526,
                column: "Price",
                value: 164.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 527,
                column: "Price",
                value: 8.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 528,
                column: "Price",
                value: 4.10m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 529,
                column: "Price",
                value: 7.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 530,
                column: "Price",
                value: 4.10m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 531,
                column: "Price",
                value: 4.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 532,
                column: "Price",
                value: 17.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 533,
                column: "Price",
                value: 15.80m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 534,
                column: "Price",
                value: 246m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 535,
                column: "Price",
                value: 412m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 536,
                column: "Price",
                value: 535m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 537,
                column: "Price",
                value: 756m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 538,
                column: "Price",
                value: 939m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 539,
                column: "Price",
                value: 1317m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 540,
                column: "Price",
                value: 905m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 541,
                column: "Price",
                value: 1088m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 542,
                column: "Price",
                value: 1540m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 543,
                column: "Price",
                value: 303m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 544,
                column: "Price",
                value: 514m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 545,
                column: "Price",
                value: 666m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 546,
                column: "Price",
                value: 515m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 547,
                column: "Price",
                value: 1029m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 548,
                column: "Price",
                value: 1286m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 549,
                column: "Price",
                value: 361m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 550,
                column: "Price",
                value: 361m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 551,
                column: "Price",
                value: 536m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 554,
                column: "Price",
                value: 291m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 555,
                column: "Price",
                value: 61.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 556,
                column: "Price",
                value: 41.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 557,
                column: "Price",
                value: 226.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 558,
                column: "Price",
                value: 226.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 559,
                column: "Price",
                value: 75.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 560,
                column: "Price",
                value: 52.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 561,
                column: "Price",
                value: 128.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 562,
                column: "Price",
                value: 128.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 563,
                column: "Price",
                value: 180.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 564,
                column: "Price",
                value: 43.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 565,
                column: "Price",
                value: 127.70m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 566,
                column: "Price",
                value: 164.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 567,
                column: "Price",
                value: 8.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 568,
                column: "Price",
                value: 4.10m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 569,
                column: "Price",
                value: 7.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 570,
                column: "Price",
                value: 4.10m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 571,
                column: "Price",
                value: 4.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 572,
                column: "Price",
                value: 17.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 573,
                column: "Price",
                value: 15.80m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 652,
                column: "Price",
                value: 146m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 653,
                column: "Price",
                value: 402m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 654,
                column: "Price",
                value: 476m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 655,
                column: "Price",
                value: 196m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 656,
                column: "Price",
                value: 290m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 657,
                column: "Price",
                value: 183m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 658,
                column: "Price",
                value: 72.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 659,
                column: "Price",
                value: 226.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 660,
                column: "Price",
                value: 97.70m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 661,
                column: "Price",
                value: 144.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 662,
                column: "Price",
                value: 79.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 663,
                column: "Price",
                value: 139.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 664,
                column: "Price",
                value: 128.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 665,
                column: "Price",
                value: 43.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 666,
                column: "Price",
                value: 127.70m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 667,
                column: "Price",
                value: 164.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 668,
                column: "Price",
                value: 8.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 669,
                column: "Price",
                value: 7.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 670,
                column: "Price",
                value: 4.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 671,
                column: "Price",
                value: 17.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 672,
                column: "Price",
                value: 146m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 673,
                column: "Price",
                value: 402m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 674,
                column: "Price",
                value: 476m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 675,
                column: "Price",
                value: 196m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 676,
                column: "Price",
                value: 290m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 677,
                column: "Price",
                value: 183m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 678,
                column: "Price",
                value: 121m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 679,
                column: "Price",
                value: 72.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 680,
                column: "Price",
                value: 226.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 681,
                column: "Price",
                value: 97.70m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 682,
                column: "Price",
                value: 144.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 683,
                column: "Price",
                value: 79.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 684,
                column: "Price",
                value: 139.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 685,
                column: "Price",
                value: 128.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 686,
                column: "Price",
                value: 43.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 687,
                column: "Price",
                value: 127.70m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 688,
                column: "Price",
                value: 164.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 689,
                column: "Price",
                value: 8.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 690,
                column: "Price",
                value: 7.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 691,
                column: "Price",
                value: 4.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 692,
                column: "Price",
                value: 17.00m);

            migrationBuilder.InsertData(
                table: "Brackets",
                columns: new[] { "BracketId", "ArmTypeId", "BracketName", "CreatedBy", "DateCreated", "DateUpdated", "PartNumber", "Price", "ProductId", "UpdatedBy" },
                values: new object[,]
                {
                    { 1243, null, "Stand-off bkt. 80-300 mm for face fixture for 2 face fixture brackets 60 mm / 4", "System", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77968", 226.90m, 12, null },
                    { 1246, null, "Eaves fixture bracket 270 mm / 4", "System", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71659", 79.30m, 18, null },
                    { 1247, null, "Eaves fixture bracket 270 mm / 4", "System", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71659", 79.30m, 19, null }
                });

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 44,
                column: "Price",
                value: 75m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 47,
                column: "Price",
                value: 484m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 49,
                column: "Price",
                value: 809m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 50,
                column: "Price",
                value: 721m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 52,
                column: "Price",
                value: 691m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 53,
                column: "Price",
                value: 603m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 56,
                column: "Price",
                value: 1115m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 59,
                column: "Price",
                value: 997m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 118,
                column: "Price",
                value: 75m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 119,
                column: "Price",
                value: 75m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 120,
                column: "Price",
                value: 484m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 121,
                column: "Price",
                value: 484m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 122,
                column: "Price",
                value: 574m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 123,
                column: "Price",
                value: 721m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 124,
                column: "Price",
                value: 721m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 125,
                column: "Price",
                value: 809m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 126,
                column: "Price",
                value: 603m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 127,
                column: "Price",
                value: 603m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 128,
                column: "Price",
                value: 691m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 129,
                column: "Price",
                value: 1115m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 130,
                column: "Price",
                value: 1115m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 131,
                column: "Price",
                value: 997m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 132,
                column: "Price",
                value: 997m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 133,
                column: "Price",
                value: 574m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 134,
                column: "Price",
                value: 574m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 135,
                column: "Price",
                value: 682m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 136,
                column: "Price",
                value: 809m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 137,
                column: "Price",
                value: 809m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 138,
                column: "Price",
                value: 916m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 139,
                column: "Price",
                value: 691m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 140,
                column: "Price",
                value: 691m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 141,
                column: "Price",
                value: 798m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 142,
                column: "Price",
                value: 75m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 143,
                column: "Price",
                value: 75m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 144,
                column: "Price",
                value: 429m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 145,
                column: "Price",
                value: 429m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 146,
                column: "Price",
                value: 509m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 147,
                column: "Price",
                value: 661m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 148,
                column: "Price",
                value: 661m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 149,
                column: "Price",
                value: 747m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 150,
                column: "Price",
                value: 543m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 151,
                column: "Price",
                value: 543m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 152,
                column: "Price",
                value: 629m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 153,
                column: "Price",
                value: 509m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 154,
                column: "Price",
                value: 509m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 155,
                column: "Price",
                value: 642m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 156,
                column: "Price",
                value: 747m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 157,
                column: "Price",
                value: 747m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 158,
                column: "Price",
                value: 878m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 159,
                column: "Price",
                value: 629m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 160,
                column: "Price",
                value: 629m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 161,
                column: "Price",
                value: 760m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 181,
                column: "Price",
                value: 75m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 182,
                column: "Price",
                value: 484m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 183,
                column: "Price",
                value: 721m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 184,
                column: "Price",
                value: 603m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 185,
                column: "Price",
                value: 75m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 186,
                column: "Price",
                value: 484m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 187,
                column: "Price",
                value: 721m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 188,
                column: "Price",
                value: 603m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 189,
                column: "Price",
                value: 1115m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 190,
                column: "Price",
                value: 997m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 161,
                column: "Price",
                value: 3174m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 162,
                column: "Price",
                value: 3372m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 163,
                column: "Price",
                value: 3579m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 164,
                column: "Price",
                value: 3786m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 353,
                column: "ArmTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 515,
                column: "ArmTypeId",
                value: 19);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 516,
                column: "ArmTypeId",
                value: 19);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 540,
                column: "Price",
                value: 2605m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 572,
                column: "Price",
                value: 2105m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 573,
                column: "Price",
                value: 2250m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 574,
                column: "Price",
                value: 2418m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 575,
                column: "Price",
                value: 2577m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 576,
                column: "Price",
                value: 2742m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 577,
                column: "Price",
                value: 2894m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 578,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 5, 3064m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 579,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 5, 3250m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 580,
                column: "Price",
                value: 3475m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 581,
                column: "Price",
                value: 3994m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 582,
                column: "Price",
                value: 2235m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 583,
                column: "Price",
                value: 2402m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 584,
                column: "Price",
                value: 2577m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 585,
                column: "Price",
                value: 2755m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 586,
                column: "Price",
                value: 2907m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 587,
                column: "Price",
                value: 3094m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 588,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 5, 3279m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 589,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 5, 3466m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 590,
                column: "Price",
                value: 3704m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 591,
                column: "Price",
                value: 4226m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 592,
                column: "Price",
                value: 2547m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 593,
                column: "Price",
                value: 2710m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 594,
                column: "Price",
                value: 2900m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 595,
                column: "Price",
                value: 3094m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 596,
                column: "Price",
                value: 3290m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 597,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 5, 3483m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 598,
                column: "Price",
                value: 3725m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 599,
                column: "Price",
                value: 3914m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 600,
                column: "Price",
                value: 4448m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 601,
                column: "Price",
                value: 2899m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 602,
                column: "Price",
                value: 3073m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 603,
                column: "Price",
                value: 3268m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 604,
                column: "Price",
                value: 3473m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 605,
                column: "Price",
                value: 3723m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 606,
                column: "Price",
                value: 3936m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 607,
                column: "Price",
                value: 4147m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 608,
                column: "Price",
                value: 4689m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 609,
                column: "Price",
                value: 3282m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 610,
                column: "Price",
                value: 3498m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 611,
                column: "Price",
                value: 3710m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 612,
                column: "Price",
                value: 3976m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 613,
                column: "Price",
                value: 4204m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 614,
                column: "Price",
                value: 4419m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 615,
                column: "Price",
                value: 4971m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 616,
                column: "Price",
                value: 3995m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 617,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 5, 4210m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 618,
                column: "Price",
                value: 4399m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 619,
                column: "Price",
                value: 4598m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 620,
                column: "Price",
                value: 5284m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 621,
                column: "Price",
                value: 4195m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 622,
                column: "Price",
                value: 4491m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 623,
                column: "Price",
                value: 4827m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 624,
                column: "Price",
                value: 5147m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 625,
                column: "Price",
                value: 5469m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 626,
                column: "Price",
                value: 5776m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 627,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 15, 6118m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 628,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 15, 6485m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 629,
                column: "Price",
                value: 6940m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 630,
                column: "Price",
                value: 7975m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 631,
                column: "Price",
                value: 4463m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 632,
                column: "Price",
                value: 4789m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 633,
                column: "Price",
                value: 5147m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 634,
                column: "Price",
                value: 5499m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 635,
                column: "Price",
                value: 5798m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 636,
                column: "Price",
                value: 6176m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 637,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 15, 6544m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 638,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 15, 6916m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 639,
                column: "Price",
                value: 7391m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 640,
                column: "Price",
                value: 8441m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 641,
                column: "Price",
                value: 5077m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 642,
                column: "Price",
                value: 5408m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 643,
                column: "Price",
                value: 5789m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 644,
                column: "Price",
                value: 6176m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 645,
                column: "Price",
                value: 6569m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 646,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 15, 6958m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 647,
                column: "Price",
                value: 7449m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 648,
                column: "Price",
                value: 7820m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 649,
                column: "Price",
                value: 8886m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 650,
                column: "Price",
                value: 5787m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 651,
                column: "Price",
                value: 6133m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 652,
                column: "Price",
                value: 6523m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 653,
                column: "Price",
                value: 6934m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 654,
                column: "Price",
                value: 7439m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 655,
                column: "Price",
                value: 7861m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 656,
                column: "Price",
                value: 8285m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 657,
                column: "Price",
                value: 9366m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 658,
                column: "Price",
                value: 6551m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 659,
                column: "Price",
                value: 6987m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 660,
                column: "Price",
                value: 7402m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 661,
                column: "Price",
                value: 7939m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 662,
                column: "Price",
                value: 8388m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 663,
                column: "Price",
                value: 8826m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 664,
                column: "Price",
                value: 9931m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 665,
                column: "Price",
                value: 7977m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 666,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 15, 8408m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 667,
                column: "Price",
                value: 8783m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 668,
                column: "Price",
                value: 9187m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 669,
                column: "Price",
                value: 1424m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 670,
                column: "Price",
                value: 1464m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 671,
                column: "Price",
                value: 1603m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 672,
                column: "Price",
                value: 1741m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 673,
                column: "Price",
                value: 1806m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 674,
                column: "Price",
                value: 1889m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 675,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 1957m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 676,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2049m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 677,
                column: "Price",
                value: 2143m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 678,
                column: "Price",
                value: 2529m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 679,
                column: "Price",
                value: 1486m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 680,
                column: "Price",
                value: 1560m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 681,
                column: "Price",
                value: 1682m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 682,
                column: "Price",
                value: 1816m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 683,
                column: "Price",
                value: 1889m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 684,
                column: "Price",
                value: 2005m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 685,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2080m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 686,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2175m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 687,
                column: "Price",
                value: 2284m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 688,
                column: "Price",
                value: 2698m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 689,
                column: "Price",
                value: 1744m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 690,
                column: "Price",
                value: 1788m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 691,
                column: "Price",
                value: 2008m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 692,
                column: "Price",
                value: 2064m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 693,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2131m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 694,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2180m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 695,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2310m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 696,
                column: "Price",
                value: 2441m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 697,
                column: "Price",
                value: 2897m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 698,
                column: "Price",
                value: 1961m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 699,
                column: "Price",
                value: 2101m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 700,
                column: "Price",
                value: 2161m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 701,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2250m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 702,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2292m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 703,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2428m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 704,
                column: "Price",
                value: 2587m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 705,
                column: "Price",
                value: 3065m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 706,
                column: "Price",
                value: 2168m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 707,
                column: "Price",
                value: 2214m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 708,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2360m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 709,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2412m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 710,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2546m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 711,
                column: "Price",
                value: 3055m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 712,
                column: "Price",
                value: 3225m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 713,
                column: "Price",
                value: 2634m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 714,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2726m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 715,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2792m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 716,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 4, 2928m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 717,
                column: "Price",
                value: 3600m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 718,
                column: "Price",
                value: 3785m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 719,
                column: "Price",
                value: 2833m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 720,
                column: "Price",
                value: 2919m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 721,
                column: "Price",
                value: 3190m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 722,
                column: "Price",
                value: 3465m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 723,
                column: "Price",
                value: 3604m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 724,
                column: "Price",
                value: 3768m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 725,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 3905m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 726,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 4086m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 727,
                column: "Price",
                value: 4278m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 728,
                column: "Price",
                value: 5046m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 729,
                column: "Price",
                value: 2960m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 730,
                column: "Price",
                value: 3114m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 731,
                column: "Price",
                value: 3352m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 732,
                column: "Price",
                value: 3626m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 733,
                column: "Price",
                value: 3768m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 734,
                column: "Price",
                value: 3998m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 735,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 4147m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 736,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 4341m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 737,
                column: "Price",
                value: 4551m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 738,
                column: "Price",
                value: 5378m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 739,
                column: "Price",
                value: 3472m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 740,
                column: "Price",
                value: 3564m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 741,
                column: "Price",
                value: 4008m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 742,
                column: "Price",
                value: 4115m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 743,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 4252m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 744,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 4349m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 745,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 4609m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 746,
                column: "Price",
                value: 4879m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 747,
                column: "Price",
                value: 5785m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 748,
                column: "Price",
                value: 3909m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 749,
                column: "Price",
                value: 4195m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 750,
                column: "Price",
                value: 4307m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 751,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 4485m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 752,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 4571m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 753,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 4849m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 754,
                column: "Price",
                value: 5164m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 755,
                column: "Price",
                value: 6124m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 756,
                column: "Price",
                value: 4322m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 757,
                column: "Price",
                value: 4421m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 758,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 4710m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 759,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 4811m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 760,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 5086m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 761,
                column: "Price",
                value: 6099m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 762,
                column: "Price",
                value: 6439m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 763,
                column: "Price",
                value: 5255m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 764,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 5447m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 765,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 5574m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 766,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 14, 5843m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 767,
                column: "Price",
                value: 7190m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 768,
                column: "Price",
                value: 7556m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 795,
                column: "ArmTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 802,
                column: "ArmTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 803,
                column: "ArmTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 809,
                column: "ArmTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 810,
                column: "ArmTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 814,
                column: "ArmTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 815,
                column: "ArmTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 816,
                column: "ArmTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 859,
                column: "Price",
                value: 2512m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 860,
                column: "Price",
                value: 2526m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 861,
                column: "Price",
                value: 2577m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 862,
                column: "Price",
                value: 2605m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 863,
                column: "Price",
                value: 2619m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 864,
                column: "Price",
                value: 2670m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 865,
                column: "Price",
                value: 2687m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 866,
                column: "Price",
                value: 2727m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 867,
                column: "Price",
                value: 2770m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 868,
                column: "Price",
                value: 2894m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 869,
                column: "Price",
                value: 2809m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 870,
                column: "Price",
                value: 2851m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 871,
                column: "Price",
                value: 3001m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 872,
                column: "Price",
                value: 3103m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 873,
                column: "Price",
                value: 3098m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 874,
                column: "Price",
                value: 3210m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 875,
                column: "Price",
                value: 3323m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 876,
                column: "Price",
                value: 2553m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 877,
                column: "Price",
                value: 2559m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 878,
                column: "Price",
                value: 2634m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 879,
                column: "Price",
                value: 2644m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 880,
                column: "Price",
                value: 2665m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 881,
                column: "Price",
                value: 2753m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 882,
                column: "Price",
                value: 2772m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 883,
                column: "Price",
                value: 2794m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 884,
                column: "Price",
                value: 2912m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 885,
                column: "Price",
                value: 2850m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 886,
                column: "Price",
                value: 2870m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 887,
                column: "Price",
                value: 3008m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 888,
                column: "Price",
                value: 3132m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 889,
                column: "Price",
                value: 2952m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 890,
                column: "Price",
                value: 3103m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 891,
                column: "Price",
                value: 3231m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 892,
                column: "Price",
                value: 3356m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 893,
                column: "Price",
                value: 3209m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 894,
                column: "Price",
                value: 3333m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 895,
                column: "Price",
                value: 3464m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 896,
                column: "Price",
                value: 3749m);

            migrationBuilder.InsertData(
                table: "Projections",
                columns: new[] { "ProjectionId", "ArmTypeId", "CreatedBy", "DateCreated", "DateUpdated", "Price", "ProductId", "Projection_cm", "UpdatedBy", "Width_cm" },
                values: new object[,]
                {
                    { 2308, 2, "System", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2979m, 5, 150, null, 300 },
                    { 2309, 2, "System", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4958m, 9, 250, null, 550 },
                    { 2310, 2, "System", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5276m, 9, 250, null, 600 }
                });

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 115,
                column: "Price",
                value: 702m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 116,
                column: "Price",
                value: 768m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 117,
                column: "Price",
                value: 832m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 118,
                column: "Price",
                value: 897m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 119,
                column: "Price",
                value: 953m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 120,
                column: "Price",
                value: 1019m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 121,
                column: "Price",
                value: 1085m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 122,
                column: "Price",
                value: 1148m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 123,
                column: "Price",
                value: 1211m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 124,
                column: "Price",
                value: 1273m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 125,
                column: "Price",
                value: 1509m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 126,
                column: "Price",
                value: 1554m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 127,
                column: "Price",
                value: 1582m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 128,
                column: "Price",
                value: 1613m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 129,
                column: "Price",
                value: 1645m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 130,
                column: "Price",
                value: 1671m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 131,
                column: "Price",
                value: 1710m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 132,
                column: "Price",
                value: 1733m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 133,
                column: "Price",
                value: 1770m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 134,
                column: "Price",
                value: 1862m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 135,
                column: "Price",
                value: 1641m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 136,
                column: "Price",
                value: 1686m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 137,
                column: "Price",
                value: 1714m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 138,
                column: "Price",
                value: 1748m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 139,
                column: "Price",
                value: 1779m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 140,
                column: "Price",
                value: 1803m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 141,
                column: "Price",
                value: 1839m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 142,
                column: "Price",
                value: 1868m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 143,
                column: "Price",
                value: 1905m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 144,
                column: "Price",
                value: 1995m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 145,
                column: "Price",
                value: 216m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 146,
                column: "Price",
                value: 237m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 147,
                column: "Price",
                value: 268m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 148,
                column: "Price",
                value: 294m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 149,
                column: "Price",
                value: 323m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 150,
                column: "Price",
                value: 348m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 151,
                column: "Price",
                value: 382m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 152,
                column: "Price",
                value: 404m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 153,
                column: "Price",
                value: 429m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 154,
                column: "Price",
                value: 451m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 155,
                column: "Price",
                value: 1397m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 156,
                column: "Price",
                value: 1523m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 157,
                column: "Price",
                value: 1649m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 158,
                column: "Price",
                value: 1782m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 159,
                column: "Price",
                value: 1897m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 160,
                column: "Price",
                value: 2027m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 161,
                column: "Price",
                value: 2156m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 162,
                column: "Price",
                value: 2281m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 163,
                column: "Price",
                value: 2414m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 164,
                column: "Price",
                value: 2533m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 165,
                column: "Price",
                value: 2765m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 166,
                column: "Price",
                value: 2853m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 167,
                column: "Price",
                value: 2912m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 168,
                column: "Price",
                value: 2975m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 169,
                column: "Price",
                value: 3042m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 170,
                column: "Price",
                value: 3087m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 171,
                column: "Price",
                value: 3165m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 172,
                column: "Price",
                value: 3221m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 173,
                column: "Price",
                value: 3287m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 174,
                column: "Price",
                value: 3366m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 175,
                column: "Price",
                value: 3032m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 176,
                column: "Price",
                value: 3118m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 177,
                column: "Price",
                value: 3175m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 178,
                column: "Price",
                value: 3242m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 179,
                column: "Price",
                value: 3308m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 180,
                column: "Price",
                value: 3354m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 181,
                column: "Price",
                value: 3429m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 182,
                column: "Price",
                value: 3487m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 183,
                column: "Price",
                value: 3553m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 184,
                column: "Price",
                value: 3629m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 185,
                column: "Price",
                value: 412m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 186,
                column: "Price",
                value: 467m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 187,
                column: "Price",
                value: 520m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 188,
                column: "Price",
                value: 578m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 189,
                column: "Price",
                value: 632m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 190,
                column: "Price",
                value: 687m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 191,
                column: "Price",
                value: 744m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 192,
                column: "Price",
                value: 801m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 193,
                column: "Price",
                value: 845m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 194,
                column: "Price",
                value: 895m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 195,
                column: "Price",
                value: 601m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 196,
                column: "Price",
                value: 684m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 197,
                column: "Price",
                value: 765m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 198,
                column: "Price",
                value: 840m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 199,
                column: "Price",
                value: 921m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 200,
                column: "Price",
                value: 1004m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 201,
                column: "Price",
                value: 1077m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 202,
                column: "Price",
                value: 1156m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 203,
                column: "Price",
                value: 1236m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 204,
                column: "Price",
                value: 1311m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 205,
                column: "Price",
                value: 215m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 206,
                column: "Price",
                value: 237m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 207,
                column: "Price",
                value: 268m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 208,
                column: "Price",
                value: 292m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 209,
                column: "Price",
                value: 321m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 210,
                column: "Price",
                value: 347m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 211,
                column: "Price",
                value: 380m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 212,
                column: "Price",
                value: 404m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 213,
                column: "Price",
                value: 429m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 214,
                column: "Price",
                value: 456m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 215,
                column: "Price",
                value: 1194m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 216,
                column: "Price",
                value: 1359m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 217,
                column: "Price",
                value: 1513m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 218,
                column: "Price",
                value: 1672m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 219,
                column: "Price",
                value: 1832m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 220,
                column: "Price",
                value: 1989m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 221,
                column: "Price",
                value: 2143m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 222,
                column: "Price",
                value: 2305m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 223,
                column: "Price",
                value: 2460m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 224,
                column: "Price",
                value: 2618m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 225,
                column: "Price",
                value: 573m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 226,
                column: "Price",
                value: 601m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 227,
                column: "Price",
                value: 638m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 228,
                column: "Price",
                value: 671m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 229,
                column: "Price",
                value: 702m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 230,
                column: "Price",
                value: 768m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 231,
                column: "Price",
                value: 832m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 232,
                column: "Price",
                value: 159m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 233,
                column: "Price",
                value: 172m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 234,
                column: "Price",
                value: 188m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 235,
                column: "Price",
                value: 201m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 236,
                column: "Price",
                value: 216m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 237,
                column: "Price",
                value: 237m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 238,
                column: "Price",
                value: 268m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 135,
                column: "Price",
                value: 329m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 136,
                column: "Price",
                value: 338m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 137,
                column: "Price",
                value: 351m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 138,
                column: "Price",
                value: 371m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 139,
                column: "Price",
                value: 379m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 140,
                column: "Price",
                value: 420m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 141,
                column: "Price",
                value: 429m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 142,
                column: "Price",
                value: 432m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 143,
                column: "Price",
                value: 439m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 144,
                column: "Price",
                value: 458m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 145,
                column: "Price",
                value: 651m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 146,
                column: "Price",
                value: 666m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 147,
                column: "Price",
                value: 686m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 148,
                column: "Price",
                value: 730m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 149,
                column: "Price",
                value: 743m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 150,
                column: "Price",
                value: 827m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 151,
                column: "Price",
                value: 846m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 152,
                column: "Price",
                value: 856m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 153,
                column: "Price",
                value: 864m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 154,
                column: "Price",
                value: 902m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 155,
                column: "Price",
                value: 230m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 156,
                column: "Price",
                value: 232m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 157,
                column: "Price",
                value: 236m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 158,
                column: "Price",
                value: 243m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 159,
                column: "Price",
                value: 248m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 160,
                column: "Price",
                value: 252m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 161,
                column: "Price",
                value: 258m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 162,
                column: "Price",
                value: 262m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 163,
                column: "Price",
                value: 292m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 164,
                column: "Price",
                value: 406m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 165,
                column: "Price",
                value: 448m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 166,
                column: "Price",
                value: 452m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 167,
                column: "Price",
                value: 463m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 168,
                column: "Price",
                value: 478m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 169,
                column: "Price",
                value: 485m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 170,
                column: "Price",
                value: 492m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 171,
                column: "Price",
                value: 505m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 172,
                column: "Price",
                value: 512m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 173,
                column: "Price",
                value: 573m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 174,
                column: "Price",
                value: 802m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 199,
                column: "Price",
                value: 264m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 200,
                column: "Price",
                value: 276m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 201,
                column: "Price",
                value: 292m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 202,
                column: "Price",
                value: 305m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 203,
                column: "Price",
                value: 316m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 204,
                column: "Price",
                value: 329m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 205,
                column: "Price",
                value: 352m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 206,
                column: "Price",
                value: 312m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 207,
                column: "Price",
                value: 318m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 208,
                column: "Price",
                value: 323m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 209,
                column: "Price",
                value: 325m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 210,
                column: "Price",
                value: 329m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 211,
                column: "Price",
                value: 338m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 212,
                column: "Price",
                value: 351m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 213,
                column: "Price",
                value: 371m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 67,
                column: "Price",
                value: 81m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 68,
                column: "Price",
                value: 88m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 69,
                column: "Price",
                value: 100m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 70,
                column: "Price",
                value: 111m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 71,
                column: "Price",
                value: 125m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 72,
                column: "Price",
                value: 135m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 73,
                column: "Price",
                value: 151m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 74,
                column: "Price",
                value: 159m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 75,
                column: "Price",
                value: 167m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 76,
                column: "Price",
                value: 177m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 77,
                column: "Price",
                value: 144m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 78,
                column: "Price",
                value: 164m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 79,
                column: "Price",
                value: 189m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 80,
                column: "Price",
                value: 214m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 81,
                column: "Price",
                value: 236m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 82,
                column: "Price",
                value: 260m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 83,
                column: "Price",
                value: 286m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 84,
                column: "Price",
                value: 306m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 85,
                column: "Price",
                value: 325m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 86,
                column: "Price",
                value: 347m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 85,
                column: "Price",
                value: 93m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 86,
                column: "Price",
                value: 105m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 87,
                column: "Price",
                value: 121m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 88,
                column: "Price",
                value: 135m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 89,
                column: "Price",
                value: 147m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 90,
                column: "Price",
                value: 164m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 91,
                column: "Price",
                value: 184m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 92,
                column: "Price",
                value: 194m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 93,
                column: "Price",
                value: 215m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 94,
                column: "Price",
                value: 230m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 95,
                column: "Price",
                value: 173m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 96,
                column: "Price",
                value: 204m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 97,
                column: "Price",
                value: 233m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 98,
                column: "Price",
                value: 263m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 99,
                column: "Price",
                value: 285m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 100,
                column: "Price",
                value: 323m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 101,
                column: "Price",
                value: 356m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 102,
                column: "Price",
                value: 382m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 103,
                column: "Price",
                value: 416m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 104,
                column: "Price",
                value: 448m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 105,
                column: "Price",
                value: 63m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 106,
                column: "Price",
                value: 68m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 107,
                column: "Price",
                value: 75m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 108,
                column: "Price",
                value: 86m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 109,
                column: "Price",
                value: 90m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 110,
                column: "Price",
                value: 104m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 111,
                column: "Price",
                value: 114m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 112,
                column: "Price",
                value: 65m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 113,
                column: "Price",
                value: 73m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 114,
                column: "Price",
                value: 79m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 115,
                column: "Price",
                value: 86m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 116,
                column: "Price",
                value: 93m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 117,
                column: "Price",
                value: 105m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 118,
                column: "Price",
                value: 121m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 119,
                column: "Price",
                value: 135m);

            // RAW SQL - KEEP WHEN RECREATING THIS MIGRATION. These rows are not in the seed data, so
            // "migrations add" cannot generate the statements below (nor the matching ones in Down).

            // 990: the individual parts carry no arm type, like on the other products.
            migrationBuilder.Sql("UPDATE Brackets SET ArmTypeId = NULL WHERE ProductId = 8 AND BracketId BETWEEN 153 AND 167");

            // 990 and 970: remove the second copy of the fixture surcharges ("Surcharge for ..." rows 386-397 stay).
            migrationBuilder.Sql("DELETE FROM Brackets WHERE ProductId IN (8, 9) AND BracketId BETWEEN 373 AND 384");

            // Frame colours (price list 2026, page 59): RAL 9007, DB 703, RAL 7016 and RAL 9005 carry the
            // non-standard RAL surcharge on MX-2, 6000, 990, 5010, 3300 and 1710.
            migrationBuilder.Sql("UPDATE FrameColours SET IsNonStandardRAL = 1 WHERE ProductId IN (4, 5, 6, 8, 10, 11, 12, 13, 14) AND FrameColourOptionId IN (8, 9, 10, 11)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE FrameColours SET IsNonStandardRAL = 0 WHERE ProductId IN (4, 5, 6, 8, 10, 11, 12, 13, 14) AND FrameColourOptionId IN (8, 9, 10, 11)");

            migrationBuilder.Sql(@"
SET IDENTITY_INSERT Brackets ON;
INSERT INTO Brackets (BracketId, ProductId, BracketName, PartNumber, Price, ArmTypeId, DateCreated, CreatedBy)
VALUES
(373, 8, 'Face fixture', NULL, 88.00, 2, '2026-04-18 12:00:00', 'System'),
(374, 8, 'Face fixture incl. spreader A', NULL, 344.00, 2, '2026-04-18 12:00:00', 'System'),
(375, 8, 'Face fixture incl. spreader B', NULL, 418.00, 2, '2026-04-18 12:00:00', 'System'),
(376, 8, 'Top fixture', NULL, 88.00, 2, '2026-04-18 12:00:00', 'System'),
(377, 8, 'Eaves fixture', NULL, 205.00, 2, '2026-04-18 12:00:00', 'System'),
(378, 8, 'Arms with bionic tendon', NULL, 121.00, 2, '2026-04-18 12:00:00', 'System'),
(379, 9, 'Face fixture', NULL, 220.00, NULL, '2026-04-18 12:00:00', 'System'),
(380, 9, 'Face fixture incl. spreader A', NULL, 592.00, NULL, '2026-04-18 12:00:00', 'System'),
(381, 9, 'Face fixture incl. spreader B', NULL, 550.00, NULL, '2026-04-18 12:00:00', 'System'),
(382, 9, 'Face fixture incl. spreader C', NULL, 592.00, NULL, '2026-04-18 12:00:00', 'System'),
(383, 9, 'Top fixture', NULL, 278.00, NULL, '2026-04-18 12:00:00', 'System'),
(384, 9, 'Eaves fixture', NULL, 371.00, NULL, '2026-04-18 12:00:00', 'System');
SET IDENTITY_INSERT Brackets OFF;");

            migrationBuilder.Sql("UPDATE Brackets SET ArmTypeId = 2 WHERE ProductId = 8 AND BracketId BETWEEN 153 AND 167");

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1243);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1246);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1247);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2308);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2309);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2310);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 49,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 50,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 51,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 52,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 53,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 54,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 55,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 56,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 57,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 58,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 59,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 60,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 61,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 62,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 63,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 64,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 65,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 66,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 67,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 121,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 122,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 123,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 124,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 125,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 126,
                column: "ArmTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 276,
                column: "PartNumber",
                value: "71966");

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 277,
                column: "PartNumber",
                value: "71964");

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 278,
                column: "PartNumber",
                value: "71955");

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 280,
                column: "PartNumber",
                value: "77967");

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 339,
                column: "PartNumber",
                value: "77969");

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 400,
                column: "Price",
                value: 142m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 401,
                column: "Price",
                value: 191m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 402,
                column: "Price",
                value: 261m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 403,
                column: "Price",
                value: 390m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 404,
                column: "Price",
                value: 442m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 405,
                column: "Price",
                value: 637m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 406,
                column: "Price",
                value: 462m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 407,
                column: "Price",
                value: 514m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 408,
                column: "Price",
                value: 745m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 409,
                column: "Price",
                value: 190m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 410,
                column: "Price",
                value: 253m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 411,
                column: "Price",
                value: 348m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 412,
                column: "Price",
                value: 282m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 413,
                column: "Price",
                value: 423m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 414,
                column: "Price",
                value: 564m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 415,
                column: "Price",
                value: 177m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 416,
                column: "Price",
                value: 177m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 417,
                column: "Price",
                value: 261m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 421,
                column: "Price",
                value: 117m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 422,
                column: "Price",
                value: 117m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 423,
                column: "Price",
                value: 172m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 424,
                column: "Price",
                value: 70.80m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 425,
                column: "Price",
                value: 48.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 426,
                column: "Price",
                value: 220.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 427,
                column: "Price",
                value: 220.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 428,
                column: "Price",
                value: 94.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 429,
                column: "Price",
                value: 62.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 430,
                column: "Price",
                value: 140.80m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 431,
                column: "Price",
                value: 77.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 432,
                column: "Price",
                value: 135.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 433,
                column: "Price",
                value: 125.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 434,
                column: "Price",
                value: 174.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 435,
                column: "Price",
                value: 42.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 436,
                column: "Price",
                value: 124.10m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 437,
                column: "Price",
                value: 160.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 438,
                column: "Price",
                value: 8.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 439,
                column: "Price",
                value: 3.80m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 440,
                column: "Price",
                value: 7.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 441,
                column: "Price",
                value: 3.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 442,
                column: "Price",
                value: 4.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 443,
                column: "Price",
                value: 3.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 444,
                column: "Price",
                value: 16.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 445,
                column: "Price",
                value: 15.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 446,
                column: "Price",
                value: 284m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 447,
                column: "Price",
                value: 381m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 448,
                column: "Price",
                value: 522m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 449,
                column: "Price",
                value: 780m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 450,
                column: "Price",
                value: 884m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 451,
                column: "Price",
                value: 1274m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 452,
                column: "Price",
                value: 924m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 453,
                column: "Price",
                value: 1028m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 454,
                column: "Price",
                value: 1490m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 455,
                column: "Price",
                value: 380m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 456,
                column: "Price",
                value: 505m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 457,
                column: "Price",
                value: 695m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 458,
                column: "Price",
                value: 564m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 459,
                column: "Price",
                value: 845m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 460,
                column: "Price",
                value: 1127m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 461,
                column: "Price",
                value: 350m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 462,
                column: "Price",
                value: 350m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 463,
                column: "Price",
                value: 520m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 467,
                column: "Price",
                value: 227m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 468,
                column: "Price",
                value: 227m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 469,
                column: "Price",
                value: 338m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 470,
                column: "Price",
                value: 303m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 471,
                column: "Price",
                value: 70.80m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 472,
                column: "Price",
                value: 48.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 473,
                column: "Price",
                value: 220.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 474,
                column: "Price",
                value: 220.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 475,
                column: "Price",
                value: 94.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 476,
                column: "Price",
                value: 62.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 477,
                column: "Price",
                value: 140.80m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 478,
                column: "Price",
                value: 77.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 479,
                column: "Price",
                value: 135.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 480,
                column: "Price",
                value: 125.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 481,
                column: "Price",
                value: 174.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 482,
                column: "Price",
                value: 42.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 483,
                column: "Price",
                value: 124.10m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 484,
                column: "Price",
                value: 160.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 485,
                column: "Price",
                value: 8.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 486,
                column: "Price",
                value: 3.80m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 487,
                column: "Price",
                value: 7.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 488,
                column: "Price",
                value: 3.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 489,
                column: "Price",
                value: 4.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 490,
                column: "Price",
                value: 3.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 491,
                column: "Price",
                value: 16.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 492,
                column: "Price",
                value: 15.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 493,
                column: "Price",
                value: 119m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 494,
                column: "Price",
                value: 200m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 495,
                column: "Price",
                value: 260m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 496,
                column: "Price",
                value: 368m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 497,
                column: "Price",
                value: 456m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 498,
                column: "Price",
                value: 640m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 499,
                column: "Price",
                value: 440m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 500,
                column: "Price",
                value: 528m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 501,
                column: "Price",
                value: 748m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 502,
                column: "Price",
                value: 147m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 503,
                column: "Price",
                value: 250m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 504,
                column: "Price",
                value: 323m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 505,
                column: "Price",
                value: 250m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 506,
                column: "Price",
                value: 500m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 507,
                column: "Price",
                value: 625m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 508,
                column: "Price",
                value: 177m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 509,
                column: "Price",
                value: 177m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 510,
                column: "Price",
                value: 261m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 513,
                column: "Price",
                value: 829m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 514,
                column: "Price",
                value: 829m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 515,
                column: "Price",
                value: 59.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 516,
                column: "Price",
                value: 40.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 517,
                column: "Price",
                value: 220.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 518,
                column: "Price",
                value: 220.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 519,
                column: "Price",
                value: 73.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 520,
                column: "Price",
                value: 51.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 521,
                column: "Price",
                value: 124.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 522,
                column: "Price",
                value: 125.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 523,
                column: "Price",
                value: 174.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 524,
                column: "Price",
                value: 42.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 525,
                column: "Price",
                value: 124.10m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 526,
                column: "Price",
                value: 160.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 527,
                column: "Price",
                value: 8.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 528,
                column: "Price",
                value: 3.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 529,
                column: "Price",
                value: 7.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 530,
                column: "Price",
                value: 3.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 531,
                column: "Price",
                value: 4.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 532,
                column: "Price",
                value: 16.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 533,
                column: "Price",
                value: 15.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 534,
                column: "Price",
                value: 238m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 535,
                column: "Price",
                value: 400m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 536,
                column: "Price",
                value: 519m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 537,
                column: "Price",
                value: 735m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 538,
                column: "Price",
                value: 912m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 539,
                column: "Price",
                value: 1279m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 540,
                column: "Price",
                value: 879m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 541,
                column: "Price",
                value: 1056m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 542,
                column: "Price",
                value: 1496m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 543,
                column: "Price",
                value: 294m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 544,
                column: "Price",
                value: 500m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 545,
                column: "Price",
                value: 646m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 546,
                column: "Price",
                value: 500m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 547,
                column: "Price",
                value: 1000m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 548,
                column: "Price",
                value: 1249m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 549,
                column: "Price",
                value: 350m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 550,
                column: "Price",
                value: 350m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 551,
                column: "Price",
                value: 520m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 554,
                column: "Price",
                value: 282m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 555,
                column: "Price",
                value: 59.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 556,
                column: "Price",
                value: 40.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 557,
                column: "Price",
                value: 220.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 558,
                column: "Price",
                value: 220.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 559,
                column: "Price",
                value: 73.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 560,
                column: "Price",
                value: 51.40m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 561,
                column: "Price",
                value: 124.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 562,
                column: "Price",
                value: 125.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 563,
                column: "Price",
                value: 174.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 564,
                column: "Price",
                value: 42.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 565,
                column: "Price",
                value: 124.10m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 566,
                column: "Price",
                value: 160.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 567,
                column: "Price",
                value: 8.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 568,
                column: "Price",
                value: 3.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 569,
                column: "Price",
                value: 7.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 570,
                column: "Price",
                value: 3.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 571,
                column: "Price",
                value: 4.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 572,
                column: "Price",
                value: 16.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 573,
                column: "Price",
                value: 15.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 652,
                column: "Price",
                value: 142m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 653,
                column: "Price",
                value: 390m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 654,
                column: "Price",
                value: 462m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 655,
                column: "Price",
                value: 190m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 656,
                column: "Price",
                value: 282m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 657,
                column: "Price",
                value: 177m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 658,
                column: "Price",
                value: 70.80m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 659,
                column: "Price",
                value: 220.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 660,
                column: "Price",
                value: 94.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 661,
                column: "Price",
                value: 140.80m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 662,
                column: "Price",
                value: 77.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 663,
                column: "Price",
                value: 135.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 664,
                column: "Price",
                value: 125.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 665,
                column: "Price",
                value: 42.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 666,
                column: "Price",
                value: 124.10m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 667,
                column: "Price",
                value: 160.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 668,
                column: "Price",
                value: 8.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 669,
                column: "Price",
                value: 7.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 670,
                column: "Price",
                value: 4.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 671,
                column: "Price",
                value: 16.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 672,
                column: "Price",
                value: 142m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 673,
                column: "Price",
                value: 390m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 674,
                column: "Price",
                value: 462m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 675,
                column: "Price",
                value: 190m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 676,
                column: "Price",
                value: 282m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 677,
                column: "Price",
                value: 177m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 678,
                column: "Price",
                value: 117m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 679,
                column: "Price",
                value: 70.80m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 680,
                column: "Price",
                value: 220.50m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 681,
                column: "Price",
                value: 94.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 682,
                column: "Price",
                value: 140.80m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 683,
                column: "Price",
                value: 77.00m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 684,
                column: "Price",
                value: 135.90m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 685,
                column: "Price",
                value: 125.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 686,
                column: "Price",
                value: 42.60m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 687,
                column: "Price",
                value: 124.10m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 688,
                column: "Price",
                value: 160.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 689,
                column: "Price",
                value: 8.30m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 690,
                column: "Price",
                value: 7.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 691,
                column: "Price",
                value: 4.20m);

            migrationBuilder.UpdateData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 692,
                column: "Price",
                value: 16.50m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 44,
                column: "Price",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 47,
                column: "Price",
                value: 574m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 49,
                column: "Price",
                value: 721m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 50,
                column: "Price",
                value: 809m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 52,
                column: "Price",
                value: 603m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 53,
                column: "Price",
                value: 691m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 56,
                column: "Price",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 59,
                column: "Price",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 118,
                column: "Price",
                value: 72m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 119,
                column: "Price",
                value: 72m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 120,
                column: "Price",
                value: 470m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 121,
                column: "Price",
                value: 470m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 122,
                column: "Price",
                value: 557m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 123,
                column: "Price",
                value: 700m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 124,
                column: "Price",
                value: 700m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 125,
                column: "Price",
                value: 785m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 126,
                column: "Price",
                value: 586m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 127,
                column: "Price",
                value: 586m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 128,
                column: "Price",
                value: 671m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 129,
                column: "Price",
                value: 1082m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 130,
                column: "Price",
                value: 1082m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 131,
                column: "Price",
                value: 968m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 132,
                column: "Price",
                value: 968m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 133,
                column: "Price",
                value: 557m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 134,
                column: "Price",
                value: 557m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 135,
                column: "Price",
                value: 662m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 136,
                column: "Price",
                value: 785m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 137,
                column: "Price",
                value: 785m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 138,
                column: "Price",
                value: 889m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 139,
                column: "Price",
                value: 671m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 140,
                column: "Price",
                value: 671m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 141,
                column: "Price",
                value: 775m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 142,
                column: "Price",
                value: 72m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 143,
                column: "Price",
                value: 72m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 144,
                column: "Price",
                value: 416m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 145,
                column: "Price",
                value: 416m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 146,
                column: "Price",
                value: 494m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 147,
                column: "Price",
                value: 641m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 148,
                column: "Price",
                value: 641m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 149,
                column: "Price",
                value: 725m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 150,
                column: "Price",
                value: 527m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 151,
                column: "Price",
                value: 527m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 152,
                column: "Price",
                value: 611m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 153,
                column: "Price",
                value: 494m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 154,
                column: "Price",
                value: 494m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 155,
                column: "Price",
                value: 623m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 156,
                column: "Price",
                value: 725m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 157,
                column: "Price",
                value: 725m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 158,
                column: "Price",
                value: 852m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 159,
                column: "Price",
                value: 611m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 160,
                column: "Price",
                value: 611m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 161,
                column: "Price",
                value: 738m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 181,
                column: "Price",
                value: 72m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 182,
                column: "Price",
                value: 470m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 183,
                column: "Price",
                value: 700m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 184,
                column: "Price",
                value: 586m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 185,
                column: "Price",
                value: 72m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 186,
                column: "Price",
                value: 470m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 187,
                column: "Price",
                value: 700m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 188,
                column: "Price",
                value: 586m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 189,
                column: "Price",
                value: 1082m);

            migrationBuilder.UpdateData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 190,
                column: "Price",
                value: 968m);

            migrationBuilder.InsertData(
                table: "Motors",
                columns: new[] { "MotorId", "ArmTypeId", "CreatedBy", "DateCreated", "DateUpdated", "Description", "Price", "ProductId", "UpdatedBy" },
                values: new object[,]
                {
                    { 3, 8, "System", new DateTime(2023, 1, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for servo-assisted gear", 0m, 5, null },
                    { 15, 8, "System", new DateTime(2023, 1, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io with manual override + 1 ch. transmitter", 0m, 5, null },
                    { 18, 8, "System", new DateTime(2023, 1, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io with manual override w/o transmitter", 0m, 5, null },
                    { 43, 8, "System", new DateTime(2026, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for servo-assisted gear", 75m, 10, null },
                    { 55, 8, "System", new DateTime(2026, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io with manual override + 1 ch. transmitter", 1115m, 10, null },
                    { 58, 8, "System", new DateTime(2026, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io with manual override w/o transmitter", 997m, 10, null },
                    { 72, 9, "System", new DateTime(2023, 1, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for servo-assisted gear", 0m, 12, null },
                    { 99, 8, "System", new DateTime(2023, 1, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for servo-assisted gear", 0m, 14, null }
                });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 161,
                column: "Price",
                value: 2979m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 162,
                column: "Price",
                value: 3174m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 163,
                column: "Price",
                value: 3372m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 164,
                column: "Price",
                value: 3579m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 353,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 515,
                column: "ArmTypeId",
                value: 18);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 516,
                column: "ArmTypeId",
                value: 18);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 540,
                column: "Price",
                value: 2905m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 572,
                column: "Price",
                value: 2045m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 573,
                column: "Price",
                value: 2186m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 574,
                column: "Price",
                value: 2349m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 575,
                column: "Price",
                value: 2504m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 576,
                column: "Price",
                value: 2664m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 577,
                column: "Price",
                value: 2812m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 578,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2977m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 579,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 3158m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 580,
                column: "Price",
                value: 3377m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 581,
                column: "Price",
                value: 3881m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 582,
                column: "Price",
                value: 2172m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 583,
                column: "Price",
                value: 2334m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 584,
                column: "Price",
                value: 2504m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 585,
                column: "Price",
                value: 2677m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 586,
                column: "Price",
                value: 2825m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 587,
                column: "Price",
                value: 3006m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 588,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 3186m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 589,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 3368m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 590,
                column: "Price",
                value: 3599m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 591,
                column: "Price",
                value: 4106m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 592,
                column: "Price",
                value: 2475m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 593,
                column: "Price",
                value: 2633m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 594,
                column: "Price",
                value: 2818m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 595,
                column: "Price",
                value: 3006m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 596,
                column: "Price",
                value: 3197m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 597,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 3384m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 598,
                column: "Price",
                value: 3620m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 599,
                column: "Price",
                value: 3803m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 600,
                column: "Price",
                value: 4322m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 601,
                column: "Price",
                value: 2817m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 602,
                column: "Price",
                value: 2986m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 603,
                column: "Price",
                value: 3175m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 604,
                column: "Price",
                value: 3375m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 605,
                column: "Price",
                value: 3618m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 606,
                column: "Price",
                value: 3825m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 607,
                column: "Price",
                value: 4030m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 608,
                column: "Price",
                value: 4556m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 609,
                column: "Price",
                value: 3189m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 610,
                column: "Price",
                value: 3399m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 611,
                column: "Price",
                value: 3605m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 612,
                column: "Price",
                value: 3863m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 613,
                column: "Price",
                value: 4085m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 614,
                column: "Price",
                value: 4294m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 615,
                column: "Price",
                value: 4830m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 616,
                column: "Price",
                value: 3882m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 617,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 4091m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 618,
                column: "Price",
                value: 4275m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 619,
                column: "Price",
                value: 4468m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 620,
                column: "Price",
                value: 5135m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 621,
                column: "Price",
                value: 4076m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 622,
                column: "Price",
                value: 4364m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 623,
                column: "Price",
                value: 4690m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 624,
                column: "Price",
                value: 5001m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 625,
                column: "Price",
                value: 5314m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 626,
                column: "Price",
                value: 5613m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 627,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 5945m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 628,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 6302m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 629,
                column: "Price",
                value: 6744m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 630,
                column: "Price",
                value: 7750m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 631,
                column: "Price",
                value: 4337m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 632,
                column: "Price",
                value: 4654m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 633,
                column: "Price",
                value: 5001m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 634,
                column: "Price",
                value: 5344m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 635,
                column: "Price",
                value: 5634m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 636,
                column: "Price",
                value: 6001m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 637,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 6359m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 638,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 6721m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 639,
                column: "Price",
                value: 7182m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 640,
                column: "Price",
                value: 8203m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 641,
                column: "Price",
                value: 4933m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 642,
                column: "Price",
                value: 5255m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 643,
                column: "Price",
                value: 5625m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 644,
                column: "Price",
                value: 6001m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 645,
                column: "Price",
                value: 6383m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 646,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 6761m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 647,
                column: "Price",
                value: 7239m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 648,
                column: "Price",
                value: 7599m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 649,
                column: "Price",
                value: 8635m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 650,
                column: "Price",
                value: 5623m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 651,
                column: "Price",
                value: 5960m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 652,
                column: "Price",
                value: 6339m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 653,
                column: "Price",
                value: 6738m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 654,
                column: "Price",
                value: 7229m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 655,
                column: "Price",
                value: 7639m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 656,
                column: "Price",
                value: 8051m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 657,
                column: "Price",
                value: 9102m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 658,
                column: "Price",
                value: 6366m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 659,
                column: "Price",
                value: 6790m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 660,
                column: "Price",
                value: 7193m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 661,
                column: "Price",
                value: 7715m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 662,
                column: "Price",
                value: 8151m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 663,
                column: "Price",
                value: 8577m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 664,
                column: "Price",
                value: 9651m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 665,
                column: "Price",
                value: 7752m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 666,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 8171m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 667,
                column: "Price",
                value: 8535m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 668,
                column: "Price",
                value: 8928m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 669,
                column: "Price",
                value: 1383m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 670,
                column: "Price",
                value: 1422m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 671,
                column: "Price",
                value: 1557m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 672,
                column: "Price",
                value: 1691m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 673,
                column: "Price",
                value: 1755m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 674,
                column: "Price",
                value: 1835m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 675,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 1901m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 676,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 1991m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 677,
                column: "Price",
                value: 2082m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 678,
                column: "Price",
                value: 2457m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 679,
                column: "Price",
                value: 1444m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 680,
                column: "Price",
                value: 1516m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 681,
                column: "Price",
                value: 1634m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 682,
                column: "Price",
                value: 1764m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 683,
                column: "Price",
                value: 1835m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 684,
                column: "Price",
                value: 1948m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 685,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2021m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 686,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2113m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 687,
                column: "Price",
                value: 2219m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 688,
                column: "Price",
                value: 2621m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 689,
                column: "Price",
                value: 1694m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 690,
                column: "Price",
                value: 1737m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 691,
                column: "Price",
                value: 1951m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 692,
                column: "Price",
                value: 2005m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 693,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2070m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 694,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2118m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 695,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2244m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 696,
                column: "Price",
                value: 2372m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 697,
                column: "Price",
                value: 2815m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 698,
                column: "Price",
                value: 1905m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 699,
                column: "Price",
                value: 2041m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 700,
                column: "Price",
                value: 2100m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 701,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2186m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 702,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2227m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 703,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2359m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 704,
                column: "Price",
                value: 2514m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 705,
                column: "Price",
                value: 2978m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 706,
                column: "Price",
                value: 2106m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 707,
                column: "Price",
                value: 2151m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 708,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2293m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 709,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2344m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 710,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2474m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 711,
                column: "Price",
                value: 2968m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 712,
                column: "Price",
                value: 3134m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 713,
                column: "Price",
                value: 2559m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 714,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2649m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 715,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2713m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 716,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 2, 2845m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 717,
                column: "Price",
                value: 3498m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 718,
                column: "Price",
                value: 3678m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 719,
                column: "Price",
                value: 2753m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 720,
                column: "Price",
                value: 2836m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 721,
                column: "Price",
                value: 3100m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 722,
                column: "Price",
                value: 3367m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 723,
                column: "Price",
                value: 3502m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 724,
                column: "Price",
                value: 3661m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 725,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 3794m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 726,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 3970m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 727,
                column: "Price",
                value: 4157m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 728,
                column: "Price",
                value: 4903m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 729,
                column: "Price",
                value: 2876m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 730,
                column: "Price",
                value: 3026m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 731,
                column: "Price",
                value: 3257m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 732,
                column: "Price",
                value: 3523m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 733,
                column: "Price",
                value: 3661m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 734,
                column: "Price",
                value: 3885m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 735,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 4030m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 736,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 4218m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 737,
                column: "Price",
                value: 4422m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 738,
                column: "Price",
                value: 5226m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 739,
                column: "Price",
                value: 3374m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 740,
                column: "Price",
                value: 3463m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 741,
                column: "Price",
                value: 3895m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 742,
                column: "Price",
                value: 3999m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 743,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 4132m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 744,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 4226m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 745,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 4479m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 746,
                column: "Price",
                value: 4741m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 747,
                column: "Price",
                value: 5621m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 748,
                column: "Price",
                value: 3798m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 749,
                column: "Price",
                value: 4076m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 750,
                column: "Price",
                value: 4185m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 751,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 4358m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 752,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 4442m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 753,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 4712m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 754,
                column: "Price",
                value: 5018m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 755,
                column: "Price",
                value: 5951m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 756,
                column: "Price",
                value: 4200m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 757,
                column: "Price",
                value: 4296m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 758,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 4577m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 759,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 4675m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 760,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 4942m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 761,
                column: "Price",
                value: 5927m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 762,
                column: "Price",
                value: 6257m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 763,
                column: "Price",
                value: 5106m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 764,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 5293m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 765,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 5416m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 766,
                columns: new[] { "ArmTypeId", "Price" },
                values: new object[] { 10, 5678m });

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 767,
                column: "Price",
                value: 6987m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 768,
                column: "Price",
                value: 7343m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 795,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 802,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 803,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 809,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 810,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 814,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 815,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 816,
                column: "ArmTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 859,
                column: "Price",
                value: 2441m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 860,
                column: "Price",
                value: 2454m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 861,
                column: "Price",
                value: 2504m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 862,
                column: "Price",
                value: 2531m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 863,
                column: "Price",
                value: 2545m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 864,
                column: "Price",
                value: 2594m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 865,
                column: "Price",
                value: 2611m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 866,
                column: "Price",
                value: 2650m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 867,
                column: "Price",
                value: 2691m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 868,
                column: "Price",
                value: 2812m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 869,
                column: "Price",
                value: 2729m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 870,
                column: "Price",
                value: 2770m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 871,
                column: "Price",
                value: 2916m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 872,
                column: "Price",
                value: 3015m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 873,
                column: "Price",
                value: 3010m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 874,
                column: "Price",
                value: 3119m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 875,
                column: "Price",
                value: 3229m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 876,
                column: "Price",
                value: 2481m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 877,
                column: "Price",
                value: 2486m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 878,
                column: "Price",
                value: 2559m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 879,
                column: "Price",
                value: 2569m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 880,
                column: "Price",
                value: 2589m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 881,
                column: "Price",
                value: 2675m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 882,
                column: "Price",
                value: 2693m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 883,
                column: "Price",
                value: 2715m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 884,
                column: "Price",
                value: 2829m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 885,
                column: "Price",
                value: 2769m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 886,
                column: "Price",
                value: 2789m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 887,
                column: "Price",
                value: 2923m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 888,
                column: "Price",
                value: 3043m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 889,
                column: "Price",
                value: 2868m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 890,
                column: "Price",
                value: 3015m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 891,
                column: "Price",
                value: 3139m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 892,
                column: "Price",
                value: 3261m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 893,
                column: "Price",
                value: 3118m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 894,
                column: "Price",
                value: 3239m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 895,
                column: "Price",
                value: 3366m);

            migrationBuilder.UpdateData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 896,
                column: "Price",
                value: 3643m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 115,
                column: "Price",
                value: 682m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 116,
                column: "Price",
                value: 746m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 117,
                column: "Price",
                value: 808m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 118,
                column: "Price",
                value: 871m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 119,
                column: "Price",
                value: 926m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 120,
                column: "Price",
                value: 990m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 121,
                column: "Price",
                value: 1054m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 122,
                column: "Price",
                value: 1115m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 123,
                column: "Price",
                value: 1176m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 124,
                column: "Price",
                value: 1237m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 125,
                column: "Price",
                value: 1466m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 126,
                column: "Price",
                value: 1510m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 127,
                column: "Price",
                value: 1537m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 128,
                column: "Price",
                value: 1567m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 129,
                column: "Price",
                value: 1598m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 130,
                column: "Price",
                value: 1623m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 131,
                column: "Price",
                value: 1661m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 132,
                column: "Price",
                value: 1684m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 133,
                column: "Price",
                value: 1720m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 134,
                column: "Price",
                value: 1809m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 135,
                column: "Price",
                value: 1594m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 136,
                column: "Price",
                value: 1638m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 137,
                column: "Price",
                value: 1665m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 138,
                column: "Price",
                value: 1698m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 139,
                column: "Price",
                value: 1728m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 140,
                column: "Price",
                value: 1752m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 141,
                column: "Price",
                value: 1787m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 142,
                column: "Price",
                value: 1815m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 143,
                column: "Price",
                value: 1851m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 144,
                column: "Price",
                value: 1938m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 145,
                column: "Price",
                value: 209m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 146,
                column: "Price",
                value: 230m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 147,
                column: "Price",
                value: 260m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 148,
                column: "Price",
                value: 285m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 149,
                column: "Price",
                value: 313m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 150,
                column: "Price",
                value: 338m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 151,
                column: "Price",
                value: 371m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 152,
                column: "Price",
                value: 392m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 153,
                column: "Price",
                value: 416m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 154,
                column: "Price",
                value: 438m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 155,
                column: "Price",
                value: 1357m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 156,
                column: "Price",
                value: 1480m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 157,
                column: "Price",
                value: 1602m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 158,
                column: "Price",
                value: 1731m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 159,
                column: "Price",
                value: 1843m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 160,
                column: "Price",
                value: 1969m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 161,
                column: "Price",
                value: 2095m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 162,
                column: "Price",
                value: 2216m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 163,
                column: "Price",
                value: 2345m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 164,
                column: "Price",
                value: 2461m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 165,
                column: "Price",
                value: 2687m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 166,
                column: "Price",
                value: 2772m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 167,
                column: "Price",
                value: 2829m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 168,
                column: "Price",
                value: 2891m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 169,
                column: "Price",
                value: 2956m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 170,
                column: "Price",
                value: 3000m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 171,
                column: "Price",
                value: 3075m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 172,
                column: "Price",
                value: 3130m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 173,
                column: "Price",
                value: 3194m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 174,
                column: "Price",
                value: 3271m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 175,
                column: "Price",
                value: 2946m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 176,
                column: "Price",
                value: 3030m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 177,
                column: "Price",
                value: 3085m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 178,
                column: "Price",
                value: 3150m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 179,
                column: "Price",
                value: 3214m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 180,
                column: "Price",
                value: 3259m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 181,
                column: "Price",
                value: 3332m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 182,
                column: "Price",
                value: 3388m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 183,
                column: "Price",
                value: 3452m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 184,
                column: "Price",
                value: 3526m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 185,
                column: "Price",
                value: 400m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 186,
                column: "Price",
                value: 453m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 187,
                column: "Price",
                value: 505m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 188,
                column: "Price",
                value: 561m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 189,
                column: "Price",
                value: 614m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 190,
                column: "Price",
                value: 667m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 191,
                column: "Price",
                value: 723m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 192,
                column: "Price",
                value: 778m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 193,
                column: "Price",
                value: 821m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 194,
                column: "Price",
                value: 869m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 195,
                column: "Price",
                value: 584m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 196,
                column: "Price",
                value: 664m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 197,
                column: "Price",
                value: 743m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 198,
                column: "Price",
                value: 816m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 199,
                column: "Price",
                value: 895m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 200,
                column: "Price",
                value: 975m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 201,
                column: "Price",
                value: 1046m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 202,
                column: "Price",
                value: 1123m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 203,
                column: "Price",
                value: 1201m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 204,
                column: "Price",
                value: 1274m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 205,
                column: "Price",
                value: 208m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 206,
                column: "Price",
                value: 230m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 207,
                column: "Price",
                value: 260m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 208,
                column: "Price",
                value: 283m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 209,
                column: "Price",
                value: 311m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 210,
                column: "Price",
                value: 337m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 211,
                column: "Price",
                value: 369m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 212,
                column: "Price",
                value: 392m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 213,
                column: "Price",
                value: 416m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 214,
                column: "Price",
                value: 443m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 215,
                column: "Price",
                value: 1160m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 216,
                column: "Price",
                value: 1320m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 217,
                column: "Price",
                value: 1470m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 218,
                column: "Price",
                value: 1624m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 219,
                column: "Price",
                value: 1780m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 220,
                column: "Price",
                value: 1932m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 221,
                column: "Price",
                value: 2082m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 222,
                column: "Price",
                value: 2240m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 223,
                column: "Price",
                value: 2390m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 224,
                column: "Price",
                value: 2544m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 225,
                column: "Price",
                value: 556m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 226,
                column: "Price",
                value: 584m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 227,
                column: "Price",
                value: 620m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 228,
                column: "Price",
                value: 652m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 229,
                column: "Price",
                value: 682m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 230,
                column: "Price",
                value: 746m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 231,
                column: "Price",
                value: 808m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 232,
                column: "Price",
                value: 154m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 233,
                column: "Price",
                value: 167m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 234,
                column: "Price",
                value: 182m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 235,
                column: "Price",
                value: 195m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 236,
                column: "Price",
                value: 209m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 237,
                column: "Price",
                value: 230m);

            migrationBuilder.UpdateData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 238,
                column: "Price",
                value: 260m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 135,
                column: "Price",
                value: 319m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 136,
                column: "Price",
                value: 328m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 137,
                column: "Price",
                value: 341m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 138,
                column: "Price",
                value: 360m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 139,
                column: "Price",
                value: 368m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 140,
                column: "Price",
                value: 408m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 141,
                column: "Price",
                value: 416m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 142,
                column: "Price",
                value: 419m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 143,
                column: "Price",
                value: 426m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 144,
                column: "Price",
                value: 445m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 145,
                column: "Price",
                value: 632m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 146,
                column: "Price",
                value: 647m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 147,
                column: "Price",
                value: 666m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 148,
                column: "Price",
                value: 709m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 149,
                column: "Price",
                value: 722m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 150,
                column: "Price",
                value: 803m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 151,
                column: "Price",
                value: 822m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 152,
                column: "Price",
                value: 831m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 153,
                column: "Price",
                value: 839m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 154,
                column: "Price",
                value: 876m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 155,
                column: "Price",
                value: 223m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 156,
                column: "Price",
                value: 225m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 157,
                column: "Price",
                value: 229m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 158,
                column: "Price",
                value: 236m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 159,
                column: "Price",
                value: 241m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 160,
                column: "Price",
                value: 244m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 161,
                column: "Price",
                value: 250m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 162,
                column: "Price",
                value: 254m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 163,
                column: "Price",
                value: 283m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 164,
                column: "Price",
                value: 394m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 165,
                column: "Price",
                value: 435m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 166,
                column: "Price",
                value: 439m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 167,
                column: "Price",
                value: 449m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 168,
                column: "Price",
                value: 464m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 169,
                column: "Price",
                value: 471m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 170,
                column: "Price",
                value: 478m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 171,
                column: "Price",
                value: 490m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 172,
                column: "Price",
                value: 497m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 173,
                column: "Price",
                value: 556m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 174,
                column: "Price",
                value: 779m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 199,
                column: "Price",
                value: 256m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 200,
                column: "Price",
                value: 268m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 201,
                column: "Price",
                value: 283m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 202,
                column: "Price",
                value: 296m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 203,
                column: "Price",
                value: 307m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 204,
                column: "Price",
                value: 319m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 205,
                column: "Price",
                value: 342m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 206,
                column: "Price",
                value: 303m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 207,
                column: "Price",
                value: 309m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 208,
                column: "Price",
                value: 313m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 209,
                column: "Price",
                value: 315m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 210,
                column: "Price",
                value: 319m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 211,
                column: "Price",
                value: 328m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 212,
                column: "Price",
                value: 341m);

            migrationBuilder.UpdateData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 213,
                column: "Price",
                value: 360m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 67,
                column: "Price",
                value: 78m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 68,
                column: "Price",
                value: 85m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 69,
                column: "Price",
                value: 97m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 70,
                column: "Price",
                value: 107m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 71,
                column: "Price",
                value: 121m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 72,
                column: "Price",
                value: 131m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 73,
                column: "Price",
                value: 146m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 74,
                column: "Price",
                value: 154m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 75,
                column: "Price",
                value: 162m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 76,
                column: "Price",
                value: 172m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 77,
                column: "Price",
                value: 139m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 78,
                column: "Price",
                value: 159m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 79,
                column: "Price",
                value: 183m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 80,
                column: "Price",
                value: 207m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 81,
                column: "Price",
                value: 229m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 82,
                column: "Price",
                value: 252m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 83,
                column: "Price",
                value: 277m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 84,
                column: "Price",
                value: 297m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 85,
                column: "Price",
                value: 315m);

            migrationBuilder.UpdateData(
                table: "valanceStyles",
                keyColumn: "ValanceStyleId",
                keyValue: 86,
                column: "Price",
                value: 337m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 85,
                column: "Price",
                value: 90m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 86,
                column: "Price",
                value: 102m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 87,
                column: "Price",
                value: 117m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 88,
                column: "Price",
                value: 131m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 89,
                column: "Price",
                value: 142m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 90,
                column: "Price",
                value: 159m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 91,
                column: "Price",
                value: 178m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 92,
                column: "Price",
                value: 188m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 93,
                column: "Price",
                value: 208m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 94,
                column: "Price",
                value: 223m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 95,
                column: "Price",
                value: 168m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 96,
                column: "Price",
                value: 198m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 97,
                column: "Price",
                value: 226m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 98,
                column: "Price",
                value: 255m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 99,
                column: "Price",
                value: 276m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 100,
                column: "Price",
                value: 313m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 101,
                column: "Price",
                value: 345m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 102,
                column: "Price",
                value: 371m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 103,
                column: "Price",
                value: 404m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 104,
                column: "Price",
                value: 435m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 105,
                column: "Price",
                value: 61m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 106,
                column: "Price",
                value: 66m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 107,
                column: "Price",
                value: 72m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 108,
                column: "Price",
                value: 83m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 109,
                column: "Price",
                value: 87m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 110,
                column: "Price",
                value: 101m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 111,
                column: "Price",
                value: 110m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 112,
                column: "Price",
                value: 63m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 113,
                column: "Price",
                value: 70m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 114,
                column: "Price",
                value: 76m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 115,
                column: "Price",
                value: 83m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 116,
                column: "Price",
                value: 90m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 117,
                column: "Price",
                value: 102m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 118,
                column: "Price",
                value: 117m);

            migrationBuilder.UpdateData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 119,
                column: "Price",
                value: 131m);
        }
    }
}
