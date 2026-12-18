using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AwningsAPI.Migrations
{
    /// <inheritdoc />
    public partial class NewProduct_Markilux_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Brackets",
                columns: new[] { "BracketId", "ArmTypeId", "BracketName", "CreatedBy", "DateCreated", "DateUpdated", "PartNumber", "Price", "ProductId", "UpdatedBy" },
                values: new object[,]
                {
                    { 693, null, "Surcharge for intermediate cassette sizes", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 63m, 25, null },
                    { 694, null, "Surcharge for the mobilfix 1 in granite (173 cm height only)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 357m, 25, null },
                    { 695, null, "Surcharge for additional ballast plate for the mobilfix (173 cm height only)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 314m, 25, null },
                    { 696, null, "Surcharge for cover cut diagonally (up to 400 cm extension)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 131m, 25, null },
                    { 697, null, "Additional universal cassette bracket (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78758", 17.70m, 25, null },
                    { 698, null, "Reveal fixture bracket for the cassette (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77845", 22.40m, 25, null },
                    { 699, null, "Fixture plate 120x100x10 mm (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78982", 29.80m, 25, null },
                    { 700, null, "Additional wall fixture for front profile (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77822", 44.80m, 25, null },
                    { 701, null, "Additional fixture post complete with baseplate (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77820", 147.30m, 25, null },
                    { 702, null, "Additional docking post with connecting profile and ground sleeve (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77887", 137.40m, 25, null },
                    { 703, null, "Ground sleeve with protective cap (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "714501", 19.90m, 25, null },
                    { 704, null, "Angled bracket for lateral fixture of the locating bracket for wall or balcony (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77987", 17.90m, 25, null },
                    { 705, null, "Balcony railing bracket for front profile wall locating bracket, 40-45 mm round post (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77984", 69.80m, 25, null },
                    { 706, null, "Balcony railing bracket for front profile wall locating bracket, 45-50 mm round post (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77985", 69.80m, 25, null },
                    { 707, null, "Balcony rail bracket, 40-50 mm square (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62433", 69.80m, 25, null },
                    { 708, null, "Post assembly 70 mm with baseplate 200x200 mm (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71172", 335.50m, 25, null },
                    { 709, null, "Cassette fixture to pergola post (round) incl. universal fixture bracket 78758 (per pair)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71174", 175.30m, 25, null },
                    { 710, null, "Front profile fixture to pergola post (round) (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71136", 71.30m, 25, null },
                    { 711, null, "Front profile fixture to pergola post (square) (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "75279", 71.30m, 25, null },
                    { 712, null, "Post fixture for universal fixture bracket 78758 to markilux syncra post, round (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72208", 94.10m, 25, null },
                    { 713, null, "Post fixture for universal fixture bracket 78758 to markilux syncra post, square (per pc.)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72231", 94.10m, 25, null },
                    { 714, null, "Surcharge for full foil window (widths 100-200 cm)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 392m, 26, null },
                    { 715, null, "Surcharge for full foil window (widths 250-300 cm)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 560m, 26, null },
                    { 716, null, "Surcharge for panorama window (widths 100-200 cm)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 408m, 26, null },
                    { 717, null, "Surcharge for panorama window (widths 250-300 cm)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 621m, 26, null },
                    { 718, null, "Bracket including clamp profile, per piece (4 / 6 / 8 per frame depending on size)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76768", 35m, 26, null },
                    { 719, null, "Bracket including clamp profile, per piece, in non-standard RAL colour", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76768", 41m, 26, null },
                    { 720, null, "End post incl. brackets, cover and end profile (stand-alone solution)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76473", 293m, 26, null },
                    { 721, null, "End post incl. brackets, cover and end profile, non-standard RAL colour", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76473", 456m, 26, null },
                    { 722, null, "Intermediate post incl. brackets and cover profile (stand-alone solution)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76473", 363m, 26, null },
                    { 723, null, "Intermediate post incl. brackets and cover profile, non-standard RAL colour", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76473", 550m, 26, null },
                    { 724, null, "90 degree corner post incl. brackets and corner cover profile", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76475", 448m, 26, null },
                    { 725, null, "90 degree corner post incl. brackets and corner cover profile, non-standard RAL colour", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76475", 665m, 26, null },
                    { 726, null, "Intermediate post for fitting to the markilux markant", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76473", 363m, 26, null },
                    { 727, null, "Intermediate post for fitting to the markilux markant, non-standard RAL colour", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76473", 550m, 26, null },
                    { 728, null, "Double plug / connector, aluminium, powder coated", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76968", 36.20m, 26, null },
                    { 729, null, "Base plate 240 x 600 x 10 mm, steel, powder coated, incl. 4 slides", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76989", 272.00m, 26, null },
                    { 730, null, "Slide for base plate 40 mm, white plastic, self-adhesive", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "750011", 7.60m, 26, null },
                    { 731, null, "Filler plug for rotating profile 30 x 33 mm, plastic, powder coated", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76778", 8.40m, 26, null },
                    { 732, null, "Surcharge for unit height 261-350 cm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1322m, 27, null },
                    { 733, null, "Price reduction if fitted to a wall on one side", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, -1844m, 27, null },
                    { 734, null, "Surcharge for drainage supports for underfloor water drainage", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 59m, 27, null },
                    { 735, null, "Surcharge for intermediate cassette sizes", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 184m, 28, null },
                    { 736, null, "Surcharge for aluminium cover for footplate", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 208m, 28, null },
                    { 737, null, "Surcharge for preparation of cable prelaid through post and cross-beam", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 245m, 28, null },
                    { 738, null, "Surcharge for cross-beam fillet", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 11m, 28, null },
                    { 739, null, "Surcharge for cross-beam dummy cassette for MX-1 compact", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 2486m, 29, null },
                    { 740, null, "Surcharge for aluminium covers for footplates - for 2 posts", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 408m, 29, null },
                    { 741, null, "Price reduction for face fixture of one side of the cross-beam", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, -603m, 29, null },
                    { 742, null, "Post fixture (clamp) of the guide track via single or double track brackets, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72206", 115.00m, 29, null },
                    { 743, null, "Post fixture (clamp) of the guide track via single or double track brackets, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72232", 115.00m, 29, null },
                    { 744, null, "Post fixture (clamp) of the guide track to the corner on both sides, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "79556", 120.70m, 29, null },
                    { 745, null, "Post fixture (clamp) of the guide track to the corner on both sides, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72233", 120.70m, 29, null },
                    { 746, null, "Post fixture (clamp) of the guide track in the centre on both sides, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "79557", 165.50m, 29, null },
                    { 747, null, "Post fixture (clamp) of the guide track in the centre on both sides, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72234", 165.50m, 29, null },
                    { 748, null, "Post fixture (clamp) of the guide track to the corner on one side, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "79558", 110.80m, 29, null },
                    { 749, null, "Post fixture (clamp) of the guide track to the corner on one side, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72235", 110.80m, 29, null },
                    { 750, null, "Post fixture (clamp) of the cassette, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72208", 94.10m, 29, null },
                    { 751, null, "Post fixture (clamp) of the cassette, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72231", 94.10m, 29, null },
                    { 752, null, "Surcharge for cross-beam fillet", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77768", 11.00m, 29, null },
                    { 753, null, "Foot plate cover (opening in the centre), round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72263", 201.00m, 29, null },
                    { 754, null, "Foot plate cover (opening in the centre), square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72261", 201.00m, 29, null },
                    { 755, null, "Foot plate cover (opening to the side), round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72262", 201.00m, 29, null },
                    { 756, null, "Foot plate cover (opening to the side), square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72260", 201.00m, 29, null },
                    { 757, null, "Package containing 10 self-adhesive cable clips, cable diameter 16.5 - 20.1 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "8440429", 24.20m, 29, null },
                    { 758, null, "Surcharge for top fixture", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 41m, 30, null },
                    { 759, null, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 134m, 30, null },
                    { 760, null, "Surcharge for cross bar for pergola posts", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 687m, 30, null },
                    { 761, null, "Telescopic post with crank handle (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 639m, 30, null },
                    { 762, null, "Telescopic post with motor (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 973m, 30, null },
                    { 763, null, "Ballast box for front post - to weigh down the posts (per piece)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 836m, 30, null },
                    { 764, null, "Posts in a bespoke height > 250 cm and up to 300 cm (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 131m, 30, null },
                    { 765, null, "Cassette face fixture bracket, left / 2", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71153", 65.20m, 30, null },
                    { 766, null, "Cassette face fixture bracket, right / 2", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71154", 65.20m, 30, null },
                    { 767, null, "Cassette top fixture bracket, left / 2", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71157", 85.40m, 30, null },
                    { 768, null, "Cassette top fixture bracket, right / 2", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71158", 85.40m, 30, null },
                    { 769, null, "Eaves fixture bracket / 4", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77010", 40.40m, 30, null },
                    { 770, null, "Fixing accessories for eaves fixture bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "767281", 12.30m, 30, null },
                    { 771, null, "Stand-off bracket 80-300 mm for face fixture bracket / 4", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77956", 246.30m, 30, null },
                    { 772, null, "Cover plate 210x230x2 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71844", 15.30m, 30, null },
                    { 773, null, "Base plate for post at the side in the centre", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60102", 95.00m, 30, null },
                    { 774, null, "Base plate for post in the corner", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60103", 95.00m, 30, null },
                    { 775, null, "Post side fixture bracket, distance to wall 70 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60100", 265.00m, 30, null },
                    { 776, null, "Post side fixture bracket, distance to wall 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60101", 268.00m, 30, null },
                    { 777, null, "Surcharge for top fixture", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 47m, 31, null },
                    { 778, null, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 140m, 31, null },
                    { 779, null, "Surcharge for cross bar for pergola posts", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 687m, 31, null },
                    { 780, null, "Telescopic post with crank handle (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 639m, 31, null },
                    { 781, null, "Telescopic post with motor (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 973m, 31, null },
                    { 782, null, "Ballast box for front post - to weigh down the posts (per piece)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 836m, 31, null },
                    { 783, null, "Posts in a bespoke height > 250 cm and up to 300 cm (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 131m, 31, null },
                    { 784, null, "Cassette face fixture bracket, left / 2 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60569", 80.10m, 31, null },
                    { 785, null, "Cassette face fixture bracket, left / 2 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76063", 45.60m, 31, null },
                    { 786, null, "Cassette face fixture bracket, right / 2 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60570", 80.10m, 31, null },
                    { 787, null, "Cassette face fixture bracket, right / 2 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76064", 45.60m, 31, null },
                    { 788, null, "Cassette face fixture bracket, wide left / 3 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60615", 121.60m, 31, null },
                    { 789, null, "Cassette face fixture bracket, wide left / 3 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76231", 77.70m, 31, null },
                    { 790, null, "Cassette face fixture bracket, wide right / 3 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60616", 121.60m, 31, null },
                    { 791, null, "Cassette face fixture bracket, wide right / 3 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76232", 77.70m, 31, null },
                    { 792, null, "Cover plate 210x230x2 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71844", 15.30m, 31, null },
                    { 793, null, "Cover plate for external insulation 210x320x2 mm (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71842", 21.20m, 31, null },
                    { 794, null, "Top fixture bracket / 2 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60577", 93.00m, 31, null },
                    { 795, null, "Top fixture bracket / 2 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77058", 68.90m, 31, null },
                    { 796, null, "Coupled face fixture bracket, middle / 2 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60575", 98.20m, 31, null },
                    { 797, null, "Coupled face fixture bracket, middle / 2 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76181", 98.20m, 31, null },
                    { 798, null, "Coupled top fixture bracket, middle / 4 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60578", 98.20m, 31, null },
                    { 799, null, "Coupled top fixture bracket, middle / 4 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73803", 137.60m, 31, null },
                    { 800, null, "Eaves fixture bracket / 4", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77010", 40.40m, 31, null },
                    { 801, null, "Fixing accessories for eaves fixture bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "767281", 12.30m, 31, null },
                    { 802, null, "Stand-off bracket 80-300 mm for face fixture bracket / 4 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77967", 220.50m, 31, null },
                    { 803, null, "Stand-off bracket 80-300 mm for face fixture bracket / 4 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77956", 246.30m, 31, null },
                    { 804, null, "Stand-off bracket for coupling bracket / 4 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77970", 237.00m, 31, null },
                    { 805, null, "Footplate for central post position to the side (incl. cover plate 62351)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60102", 95.00m, 31, null },
                    { 806, null, "Footplate for post fixture in the corner (incl. cover plate 62352)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60103", 95.00m, 31, null },
                    { 807, null, "Post side fixture bracket, distance to wall 70 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60100", 265.00m, 31, null },
                    { 808, null, "Post side fixture bracket, distance to wall 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60101", 268.00m, 31, null },
                    { 809, null, "Bracket for infrared heater (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60585", 77.00m, 31, null },
                    { 810, null, "Bracket for infrared heater (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76973", 77.00m, 31, null },
                    { 811, null, "Bracket for light and wind sensor", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76050", 62.40m, 31, null },
                    { 812, null, "Bracket for light and wind sensor io", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76723", 62.40m, 31, null },
                    { 813, null, "Storm safety bracket for the cassette (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60583", 94.80m, 31, null },
                    { 814, null, "Storm safety bracket for the cassette (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76197", 94.80m, 31, null },
                    { 815, null, "Surcharge for top fixture", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 48m, 32, null },
                    { 816, null, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 168m, 32, null },
                    { 817, null, "Posts in a bespoke height > 250 cm and up to 322 cm (per 2 posts)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 954m, 32, null },
                    { 818, null, "Additional intermediate post, at the front or side (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 974m, 32, null },
                    { 819, null, "Price reduction for an awning added to a complete single unit", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, -954m, 32, null },
                    { 820, null, "markilux io-5 designcontrol transmitter - 5 channel with light sensor on/off and dimmer", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "8272099", 149m, 32, null },
                    { 821, null, "Radio control handset Somfy Nina io - multi-channel with touch display, battery and charger", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "8272368", 448m, 32, null },
                    { 822, null, "Somfy TaHoma Switch", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "8272377", 351m, 32, null },
                    { 823, null, "Radio control wind sensor, Eolis WireFree io", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "8272193", 243m, 32, null },
                    { 824, null, "Surcharge for top fixture", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 26m, 33, null },
                    { 825, null, "Surcharge for eaves fixture", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 119m, 33, null },
                    { 826, null, "Telescopic post with crank handle (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 639m, 33, null },
                    { 827, null, "Telescopic post with motor (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 973m, 33, null },
                    { 828, null, "Ballast box for front post - to weigh down the posts (per piece)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 836m, 33, null },
                    { 829, null, "Posts in a bespoke height > 250 cm and up to 300 cm (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 131m, 33, null },
                    { 830, null, "Cassette face fixture bracket, left / 2", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60569", 80.10m, 33, null },
                    { 831, null, "Cassette face fixture bracket, right / 2", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60570", 80.10m, 33, null },
                    { 832, null, "Cassette face fixture bracket, wide left / 3", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60615", 121.60m, 33, null },
                    { 833, null, "Cassette face fixture bracket, wide right / 3", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60616", 121.60m, 33, null },
                    { 834, null, "Cover plate 210x230x2 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71844", 15.30m, 33, null },
                    { 835, null, "Cover plate for external insulation 210x350x2 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62375", 21.20m, 33, null },
                    { 836, null, "Top fixture bracket / 2", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60577", 93.00m, 33, null },
                    { 837, null, "Coupled face fixture bracket, middle / 2", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62362", 98.20m, 33, null },
                    { 838, null, "Coupled top fixture bracket, middle / 4", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62364", 98.20m, 33, null },
                    { 839, null, "Eaves fixture bracket / 4", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77010", 40.40m, 33, null },
                    { 840, null, "Fixing accessories for eaves fixture bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "767281", 12.30m, 33, null },
                    { 841, null, "Stand-off bracket 80-300 mm for face fixture bracket / 4", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77967", 220.50m, 33, null },
                    { 842, null, "Stand-off bracket for coupling bracket / 4", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62366", 237.00m, 33, null },
                    { 843, null, "Footplate for central post position to the side (incl. cover plate 62329)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60102", 95.00m, 33, null },
                    { 844, null, "Footplate for post positioned in the corner (incl. footplate cover 62330)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60103", 95.00m, 33, null },
                    { 845, null, "Post side fixture bracket, distance to wall 70 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60100", 265.00m, 33, null },
                    { 846, null, "Post side fixture bracket, distance to wall 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60101", 268.00m, 33, null },
                    { 847, null, "Bracket for infrared heater", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60585", 77.00m, 33, null },
                    { 848, null, "Bracket for light and wind sensor", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62369", 62.40m, 33, null },
                    { 849, null, "Bracket for light and wind sensor io", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62368", 62.40m, 33, null },
                    { 850, null, "Storm safety bracket for the cassette", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60583", 94.80m, 33, null },
                    { 851, null, "Fixture combination 11, extension up to 400 cm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 56m, 34, null },
                    { 852, null, "Fixture combination 11, extension from 401 cm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 112m, 34, null },
                    { 853, null, "Fixture combination 12, extension up to 400 cm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 174m, 34, null },
                    { 854, null, "Fixture combination 32, extension up to 400 cm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 176m, 34, null },
                    { 855, null, "Fixture combination 32, extension from 401 cm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 259m, 34, null },
                    { 856, null, "Face cassette fixture left", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76063", 45.60m, 34, null },
                    { 857, null, "Face cassette fixture right", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76064", 45.60m, 34, null },
                    { 858, null, "Flat track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76207", 27.80m, 34, null },
                    { 859, null, "Track bracket 100 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76046", 41.30m, 34, null },
                    { 860, null, "Track bracket 140 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76048", 60.20m, 34, null },
                    { 861, null, "Track bracket 100-500 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76047", 67.50m, 34, null },
                    { 862, null, "Track bracket 200-500 mm (x)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76045", 92.30m, 34, null },
                    { 863, null, "Bracket for track-only fixture (rigid)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76017", 18.00m, 34, null },
                    { 864, null, "Side fixture bracket (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76049", 62.40m, 34, null },
                    { 865, null, "Vario V bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76052", 160.60m, 34, null },
                    { 866, null, "Universal track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76054", 102.30m, 34, null },
                    { 867, null, "Universal track bracket 140-500 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76053", 113.70m, 34, null },
                    { 868, null, "Adapter plate for track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78165", 28.60m, 34, null },
                    { 869, null, "Track bracket for transom fixture 100 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76055", 85.20m, 34, null },
                    { 870, null, "Track bracket incl. compensation plate 100 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76199", 77.40m, 34, null },
                    { 871, null, "Diagonal tensioning kit (roll tensioning wire with 4 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71790", 68.10m, 34, null },
                    { 872, null, "Face cassette fixture left (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60569", 80.10m, 35, null },
                    { 873, null, "Face cassette fixture left (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76063", 45.60m, 35, null },
                    { 874, null, "Face cassette fixture right (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60570", 80.10m, 35, null },
                    { 875, null, "Face cassette fixture right (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76064", 45.60m, 35, null },
                    { 876, null, "Cassette face fixture bracket, wide left (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60615", 121.60m, 35, null },
                    { 877, null, "Cassette face fixture bracket, wide left (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76231", 77.70m, 35, null },
                    { 878, null, "Cassette face fixture bracket, wide right (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60616", 121.60m, 35, null },
                    { 879, null, "Cassette face fixture bracket, wide right (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76232", 77.70m, 35, null },
                    { 880, null, "Face fixture coupling bracket (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60575", 98.20m, 35, null },
                    { 881, null, "Face fixture coupling bracket (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76181", 98.20m, 35, null },
                    { 882, null, "Top fixture cassette bracket (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77058", 68.90m, 35, null },
                    { 883, null, "Bottom fixture bracket, left (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60557", 66.70m, 35, null },
                    { 884, null, "Bottom fixture bracket, left (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76061", 33.40m, 35, null },
                    { 885, null, "Bottom fixture bracket, right (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60558", 66.70m, 35, null },
                    { 886, null, "Bottom fixture bracket, right (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76062", 33.40m, 35, null },
                    { 887, null, "Bottom fixture bracket for reveal fixture, left (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76077", 37.70m, 35, null },
                    { 888, null, "Bottom fixture bracket for reveal fixture, right (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76078", 37.70m, 35, null },
                    { 889, null, "Bottom fixture coupling bracket (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60572", 88.00m, 35, null },
                    { 890, null, "Bottom fixture coupling bracket (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76180", 88.00m, 35, null },
                    { 891, null, "Raised bottom fixture bracket, left (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60605", 151.10m, 35, null },
                    { 892, null, "Raised bottom fixture bracket, left (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76067", 143.30m, 35, null },
                    { 893, null, "Raised bottom fixture bracket, right (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60606", 151.10m, 35, null },
                    { 894, null, "Raised bottom fixture bracket, right (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76068", 143.30m, 35, null },
                    { 895, null, "Raised bottom fixture coupling bracket (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60607", 195.40m, 35, null },
                    { 896, null, "Raised bottom fixture coupling bracket (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76198", 189.90m, 35, null },
                    { 897, null, "Cassette / housing support 100 mm (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76183", 21.40m, 35, null },
                    { 898, null, "Cassette / housing support 140 mm (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76184", 29.40m, 35, null },
                    { 899, null, "Cassette coupling bracket assembly for track fixture, rigid (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60602", 86.90m, 35, null },
                    { 900, null, "Cassette coupling bracket assembly for track fixture, rigid (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76069", 55.90m, 35, null },
                    { 901, null, "Storm safety bracket for the cassette (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60583", 94.80m, 35, null },
                    { 902, null, "Storm safety bracket for the cassette (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76197", 94.80m, 35, null },
                    { 903, null, "Track bracket 100 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76046", 41.30m, 35, null },
                    { 904, null, "Track bracket 140 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76048", 60.20m, 35, null },
                    { 905, null, "Track bracket 100-500 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76047", 67.50m, 35, null },
                    { 906, null, "Track bracket 200-500 mm (x)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76045", 92.30m, 35, null },
                    { 907, null, "Double track bracket 100 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76191", 111.30m, 35, null },
                    { 908, null, "Double track bracket 140 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76192", 137.60m, 35, null },
                    { 909, null, "Double track bracket 100-500 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76193", 143.30m, 35, null },
                    { 910, null, "Double track bracket 200-500 mm (x)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76194", 160.60m, 35, null },
                    { 911, null, "Bracket for track-only fixture (rigid)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76017", 18.00m, 35, null },
                    { 912, null, "Side fixture bracket (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76049", 62.40m, 35, null },
                    { 913, null, "Vario V bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76052", 160.60m, 35, null },
                    { 914, null, "Universal track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76054", 102.30m, 35, null },
                    { 915, null, "Universal track bracket 140-500 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76053", 113.70m, 35, null },
                    { 916, null, "Spacer plate for track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78570", 16.80m, 35, null },
                    { 917, null, "Adapter plate for track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78165", 28.60m, 35, null },
                    { 918, null, "Track bracket for transom", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76055", 85.20m, 35, null },
                    { 919, null, "Track bracket with adapter plate", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76199", 77.40m, 35, null },
                    { 920, null, "Angle bracket for Solarlux glass canopy", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76099", 32.90m, 35, null },
                    { 921, null, "Bracket for light and wind sensor", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76050", 62.40m, 35, null },
                    { 922, null, "Bracket for light and wind sensor io", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76723", 62.40m, 35, null },
                    { 923, null, "Diagonal tensioning kit (roll tensioning wire with 4 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71790", 68.10m, 35, null },
                    { 924, null, "Surcharge for rear cable exit (markilux 779)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 108m, 36, null },
                    { 925, null, "Spacer plate for track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78570", 16.80m, 36, null },
                    { 926, null, "Fixture type 10 - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 74m, 36, null },
                    { 927, null, "Fixture type 10 - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 111m, 36, null },
                    { 928, null, "Fixture type 15 (reveal fixture) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 146m, 36, null },
                    { 929, null, "Fixture type 15 (reveal fixture) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 219m, 36, null },
                    { 930, null, "Fixture type 20 (85 mm) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 140m, 36, null },
                    { 931, null, "Fixture type 20 (85 mm) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 210m, 36, null },
                    { 932, null, "Fixture type 21 (105 mm) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 166m, 36, null },
                    { 933, null, "Fixture type 21 (105 mm) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 248m, 36, null },
                    { 934, null, "Fixture type 22 (145 mm) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 241m, 36, null },
                    { 935, null, "Fixture type 22 (145 mm) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 362m, 36, null },
                    { 936, null, "Flat track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78548", 18.50m, 36, null },
                    { 937, null, "Track bracket 80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73624", 35.00m, 36, null },
                    { 938, null, "Track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76046", 41.30m, 36, null },
                    { 939, null, "Track bracket 140 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76048", 60.20m, 36, null },
                    { 940, null, "Universal track bracket 80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73629", 97.90m, 36, null },
                    { 941, null, "Universal track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76054", 102.30m, 36, null },
                    { 942, null, "Universal track bracket 140 - 500 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76053", 113.70m, 36, null },
                    { 943, null, "Flat track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73627", 50.60m, 36, null },
                    { 944, null, "Double track bracket 80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73631", 99.60m, 36, null },
                    { 945, null, "Double track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73634", 105.10m, 36, null },
                    { 946, null, "Double track bracket, adjustable at the top 140 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73636", 123.50m, 36, null },
                    { 947, null, "Angled bracket 50x50x8x80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78719", 18.00m, 36, null },
                    { 948, null, "Surcharge for rear cable exit (markilux 779 tracfix)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 108m, 37, null },
                    { 949, null, "Spacer plate for track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78570", 16.80m, 37, null },
                    { 950, null, "Fixture type 10 - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 74m, 37, null },
                    { 951, null, "Fixture type 10 - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 111m, 37, null },
                    { 952, null, "Fixture type 15 (reveal fixture) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 146m, 37, null },
                    { 953, null, "Fixture type 15 (reveal fixture) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 219m, 37, null },
                    { 954, null, "Fixture type 20 (85 mm) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 140m, 37, null },
                    { 955, null, "Fixture type 20 (85 mm) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 210m, 37, null },
                    { 956, null, "Fixture type 21 (105 mm) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 166m, 37, null },
                    { 957, null, "Fixture type 21 (105 mm) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 248m, 37, null },
                    { 958, null, "Fixture type 22 (145 mm) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 241m, 37, null },
                    { 959, null, "Fixture type 22 (145 mm) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 362m, 37, null },
                    { 960, null, "Flat track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78548", 18.50m, 37, null },
                    { 961, null, "Track bracket 80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73624", 35.00m, 37, null },
                    { 962, null, "Track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76046", 41.30m, 37, null },
                    { 963, null, "Track bracket 140 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76048", 60.20m, 37, null },
                    { 964, null, "Universal track bracket 80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73629", 97.90m, 37, null },
                    { 965, null, "Universal track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76054", 102.30m, 37, null },
                    { 966, null, "Universal track bracket 140 - 500 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76053", 113.70m, 37, null },
                    { 967, null, "Flat track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73627", 50.60m, 37, null },
                    { 968, null, "Double track bracket 80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73631", 99.60m, 37, null },
                    { 969, null, "Double track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73634", 105.10m, 37, null },
                    { 970, null, "Double track bracket, adjustable at the top 140 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73636", 123.50m, 37, null },
                    { 971, null, "Angled bracket 50x50x8x80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78719", 18.00m, 37, null },
                    { 972, null, "Fixture type 10 - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 90m, 38, null },
                    { 973, null, "Fixture type 10 - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 135m, 38, null },
                    { 974, null, "Fixture type 15 (reveal fixture) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 168m, 38, null },
                    { 975, null, "Fixture type 15 (reveal fixture) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 251m, 38, null },
                    { 976, null, "Flat track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60972", 22.50m, 38, null },
                    { 977, null, "Flat track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62314", 53.70m, 38, null },
                    { 978, null, "Spacer plate for component 60972 / 62314, 80x40x15 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73742", 27.30m, 38, null },
                    { 979, null, "Angled bracket 80x50x8x80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78720", 19.30m, 38, null },
                    { 980, null, "Surcharge for rear cable exit (markilux 770 tracfix)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 108m, 39, null },
                    { 981, null, "Fixture type 21 (105 mm), extension up to 300 cm (4 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 166m, 39, null },
                    { 982, null, "Fixture type 21 (105 mm), extension from 301 cm (6 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 248m, 39, null },
                    { 983, null, "Fixture type 22 (145 mm), extension up to 300 cm (4 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 241m, 39, null },
                    { 984, null, "Fixture type 22 (145 mm), extension from 301 cm (6 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 362m, 39, null },
                    { 985, null, "Fixture type 30, extension up to 300 cm (4 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 250m, 39, null },
                    { 986, null, "Fixture type 30, extension from 301 cm (6 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 375m, 39, null },
                    { 987, null, "Track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76046", 41.30m, 39, null },
                    { 988, null, "Track bracket 140 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76048", 60.20m, 39, null },
                    { 989, null, "Flat track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76049", 62.40m, 39, null },
                    { 990, null, "Bracket for light and wind sensor io", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76723", 62.40m, 39, null },
                    { 991, null, "Spacer plate for track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78570", 16.80m, 39, null },
                    { 992, null, "Surcharge for rear cable exit", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 108m, 40, null },
                    { 993, null, "Surcharge for rear cable exit", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 108m, 41, null },
                    { 994, null, "Surcharge for top cable exit (markilux 776)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 108m, 42, null },
                    { 995, null, "Fixture type 10 - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 74m, 42, null },
                    { 996, null, "Fixture type 10 - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 111m, 42, null },
                    { 997, null, "Fixture type 15 (reveal fixture) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 146m, 42, null },
                    { 998, null, "Fixture type 15 (reveal fixture) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 219m, 42, null },
                    { 999, null, "Fixture type 20 (85 mm) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 140m, 42, null },
                    { 1000, null, "Fixture type 20 (85 mm) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 210m, 42, null },
                    { 1001, null, "Fixture type 21 (105 mm) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 166m, 42, null },
                    { 1002, null, "Fixture type 21 (105 mm) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 248m, 42, null },
                    { 1003, null, "Fixture type 22 (145 mm) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 241m, 42, null },
                    { 1004, null, "Fixture type 22 (145 mm) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 362m, 42, null },
                    { 1005, null, "Flat track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78548", 18.50m, 42, null },
                    { 1006, null, "Track bracket 80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73624", 35.00m, 42, null },
                    { 1007, null, "Track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76046", 41.30m, 42, null },
                    { 1008, null, "Track bracket 140 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76048", 60.20m, 42, null },
                    { 1009, null, "Universal track bracket 80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73629", 97.90m, 42, null },
                    { 1010, null, "Universal track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76054", 102.30m, 42, null },
                    { 1011, null, "Universal track bracket 140 - 500 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76053", 113.70m, 42, null },
                    { 1012, null, "Flat track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73627", 50.60m, 42, null },
                    { 1013, null, "Double track bracket 80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73631", 99.60m, 42, null },
                    { 1014, null, "Double track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73634", 105.10m, 42, null },
                    { 1015, null, "Double track bracket, adjustable at the top 140 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73636", 123.50m, 42, null },
                    { 1016, null, "Angled bracket 50x50x8x80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78719", 18.00m, 42, null },
                    { 1017, null, "Fixture to the post of the markilux pergola", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72203", 81.50m, 42, null },
                    { 1018, null, "Fixture to the post of the markilux syncra, double", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72206", 115.00m, 42, null },
                    { 1019, null, "Fixture to the post of the markilux syncra, corner", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "79556", 120.70m, 42, null },
                    { 1020, null, "Fixture to the post of the markilux syncra, centre", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "79557", 165.50m, 42, null },
                    { 1021, null, "Fixture to the post of the markilux syncra, single", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "79558", 110.80m, 42, null },
                    { 1022, null, "Surcharge for top cable exit (markilux 776 tracfix)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 108m, 43, null },
                    { 1023, null, "Surcharge for panorama window - up to a unit height of 300 cm (widths up to 300 cm)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 621m, 43, null },
                    { 1024, null, "Surcharge for panorama window - up to a unit height of 300 cm (widths over 300 cm)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 929m, 43, null },
                    { 1025, null, "APCO Cristal Plus Cleaner - spray bottle 0.75 litre (for panorama window foil)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "7095079", 42m, 43, null },
                    { 1026, null, "Fixture type 10 - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 74m, 43, null },
                    { 1027, null, "Fixture type 10 - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 111m, 43, null },
                    { 1028, null, "Fixture type 15 (reveal fixture) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 146m, 43, null },
                    { 1029, null, "Fixture type 15 (reveal fixture) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 219m, 43, null },
                    { 1030, null, "Fixture type 20 (85 mm) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 140m, 43, null },
                    { 1031, null, "Fixture type 20 (85 mm) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 210m, 43, null },
                    { 1032, null, "Fixture type 21 (105 mm) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 166m, 43, null },
                    { 1033, null, "Fixture type 21 (105 mm) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 248m, 43, null },
                    { 1034, null, "Fixture type 22 (145 mm) - 4 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 241m, 43, null },
                    { 1035, null, "Fixture type 22 (145 mm) - 6 brackets", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 362m, 43, null },
                    { 1036, null, "Flat track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78548", 18.50m, 43, null },
                    { 1037, null, "Track bracket 80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73624", 35.00m, 43, null },
                    { 1038, null, "Track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76046", 41.30m, 43, null },
                    { 1039, null, "Track bracket 140 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76048", 60.20m, 43, null },
                    { 1040, null, "Universal track bracket 80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73629", 97.90m, 43, null },
                    { 1041, null, "Universal track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76054", 102.30m, 43, null },
                    { 1042, null, "Universal track bracket 140 - 500 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76053", 113.70m, 43, null },
                    { 1043, null, "Flat track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73627", 50.60m, 43, null },
                    { 1044, null, "Double track bracket 80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73631", 99.60m, 43, null },
                    { 1045, null, "Double track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73634", 105.10m, 43, null },
                    { 1046, null, "Double track bracket, adjustable at the top 140 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73636", 123.50m, 43, null },
                    { 1047, null, "Angled bracket 50x50x8x80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78719", 18.00m, 43, null },
                    { 1048, null, "Fixture to the post of the markilux pergola", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72203", 81.50m, 43, null },
                    { 1049, null, "Fixture to the post of the markilux syncra, double", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72206", 115.00m, 43, null },
                    { 1050, null, "Fixture to the post of the markilux syncra, corner", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "79556", 120.70m, 43, null },
                    { 1051, null, "Fixture to the post of the markilux syncra, centre", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "79557", 165.50m, 43, null },
                    { 1052, null, "Surcharge reveal fixture of cassette and cable tensioners on both sides", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 57m, 44, null },
                    { 1053, null, "Crank handle for interior operation", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 46m, 44, null },
                    { 1054, null, "Gearbox exit at rear", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 28m, 44, null },
                    { 1055, null, "Face fixture, cassette (each)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78797", 17.80m, 44, null },
                    { 1056, null, "Top fixture cassette bracket (each)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78859", 17.80m, 44, null },
                    { 1057, null, "Angle bracket for reveal fixture of the cassette 120x100x60 mm (each)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77220", 18.10m, 44, null },
                    { 1058, null, "Accessories for two angled brackets 77220 or 78565 (each)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "792931", 2.10m, 44, null },
                    { 1059, null, "Angle bracket for reveal fixture of the cable tensioners 40x42x50 mm (each)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78565", 9.00m, 44, null },
                    { 1060, null, "Stand-off angle bracket for lateral fixture of the cables 40x30x25 mm (each)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70950", 10.20m, 44, null },
                    { 1061, null, "Stand-off angle bracket for lateral fixture of the cables 60x40x25 mm (each)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70940", 11.30m, 44, null },
                    { 1062, null, "Stand-off angle bracket for lateral fixture of the cables 80x40x25 mm (each)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "70930", 15.10m, 44, null },
                    { 1063, null, "Crank handle for interior operation (widths up to 400 cm)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 46m, 45, null },
                    { 1064, null, "Gearbox exit at rear (widths up to 400 cm)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 28m, 45, null },
                    { 1065, null, "Wedge-in accro bars, per pair (widths up to 400 cm)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 592m, 45, null },
                    { 1066, null, "Face fixture, cassette (each)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78797", 17.80m, 45, null },
                    { 1067, null, "Top fixture cassette bracket (each)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78859", 17.80m, 45, null },
                    { 1068, null, "Angle for reveal fixture of the cassette (per pair)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78520", 38.20m, 45, null },
                    { 1069, null, "Angle for lateral arm fixture, gearbox operation (per pair)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76700", 27.40m, 45, null },
                    { 1070, null, "Angle for lateral arm fixture, motor operation (per pair)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76701", 27.40m, 45, null },
                    { 1071, null, "Crank handle for interior operation", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 46m, 46, null },
                    { 1072, null, "Gearbox exit at rear", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 28m, 46, null },
                    { 1073, null, "Fixture type 20 (80 mm), drop / extension up to 250 cm (4 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 140m, 47, null },
                    { 1074, null, "Fixture type 20 (80 mm), drop / extension from 251 cm (6 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 210m, 47, null },
                    { 1075, null, "Fixture type 21 (100 mm), drop / extension up to 250 cm (4 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 166m, 47, null },
                    { 1076, null, "Fixture type 21 (100 mm), drop / extension from 251 cm (6 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 248m, 47, null },
                    { 1077, null, "Fixture type 22 (140 mm), drop / extension up to 250 cm (4 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 241m, 47, null },
                    { 1078, null, "Fixture type 22 (140 mm), drop / extension from 251 cm (6 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 362m, 47, null },
                    { 1079, null, "Track bracket 80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73624", 35.00m, 47, null },
                    { 1080, null, "Track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76046", 41.30m, 47, null },
                    { 1081, null, "Track bracket 140 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76048", 60.20m, 47, null },
                    { 1082, null, "Track bracket 100-500 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76047", 67.50m, 47, null },
                    { 1083, null, "Universal track bracket 80 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73629", 97.90m, 47, null },
                    { 1084, null, "Universal track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76054", 102.30m, 47, null },
                    { 1085, null, "Universal track bracket 140 - 500 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76053", 113.70m, 47, null },
                    { 1086, null, "Flat track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76049", 62.40m, 47, null },
                    { 1087, null, "Surcharge for intermediate cassette sizes", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 184m, 48, null },
                    { 1088, null, "Surcharge for aluminium cover for footplate", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 208m, 48, null },
                    { 1089, null, "Surcharge for preparation of cable prelaid through post and cross-beam", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 245m, 48, null },
                    { 1090, null, "Surcharge for cross-beam fillet", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 11m, 48, null },
                    { 1091, null, "Surcharge for cross-beam dummy cassette for MX-1 compact", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 4972m, 49, null },
                    { 1092, null, "Surcharge for aluminium covers for footplates - for 3 posts", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 608m, 49, null },
                    { 1093, null, "Post fixture (clamp) of the guide track via single or double track brackets, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72206", 115.00m, 49, null },
                    { 1094, null, "Post fixture (clamp) of the guide track via single or double track brackets, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72232", 115.00m, 49, null },
                    { 1095, null, "Post fixture (clamp) of the guide track to the corner on both sides, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "79556", 120.70m, 49, null },
                    { 1096, null, "Post fixture (clamp) of the guide track to the corner on both sides, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72233", 120.70m, 49, null },
                    { 1097, null, "Post fixture (clamp) of the guide track in the centre on both sides, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "79557", 165.50m, 49, null },
                    { 1098, null, "Post fixture (clamp) of the guide track in the centre on both sides, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72234", 165.50m, 49, null },
                    { 1099, null, "Post fixture (clamp) of the guide track to the corner on one side, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "79558", 110.80m, 49, null },
                    { 1100, null, "Post fixture (clamp) of the guide track to the corner on one side, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72235", 110.80m, 49, null },
                    { 1101, null, "Post fixture (clamp) of the cassette, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72208", 94.10m, 49, null },
                    { 1102, null, "Post fixture (clamp) of the cassette, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72231", 94.10m, 49, null },
                    { 1103, null, "Surcharge for cross-beam fillet", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77768", 11.00m, 49, null },
                    { 1104, null, "Foot plate cover (opening in the centre), round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72263", 201.00m, 49, null },
                    { 1105, null, "Foot plate cover (opening in the centre), square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72261", 201.00m, 49, null },
                    { 1106, null, "Foot plate cover (opening to the side), round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72262", 201.00m, 49, null },
                    { 1107, null, "Foot plate cover (opening to the side), square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72260", 201.00m, 49, null },
                    { 1108, null, "Package containing 10 self-adhesive cable clips, cable diameter 16.5 - 20.1 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "8440429", 24.20m, 49, null },
                    { 1109, null, "Surcharge for cross-beam dummy cassette for MX-1 compact", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 2486m, 50, null },
                    { 1110, null, "Surcharge for 2 aluminium covers for the ballast boxes in the frame colour", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 441.00m, 50, null },
                    { 1111, null, "Surcharge for covers for the ballast boxes in a wood-look finish (WPC Megawood)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 597.00m, 50, null },
                    { 1112, null, "Post fixture (clamp) of the guide track via single or double track brackets, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72206", 115.00m, 50, null },
                    { 1113, null, "Post fixture (clamp) of the guide track via single or double track brackets, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72232", 115.00m, 50, null },
                    { 1114, null, "Post fixture (clamp) of the guide track to the corner on both sides, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "79556", 120.70m, 50, null },
                    { 1115, null, "Post fixture (clamp) of the guide track to the corner on both sides, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72233", 120.70m, 50, null },
                    { 1116, null, "Post fixture (clamp) of the guide track in the centre on both sides, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "79557", 165.50m, 50, null },
                    { 1117, null, "Post fixture (clamp) of the guide track in the centre on both sides, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72234", 165.50m, 50, null },
                    { 1118, null, "Post fixture (clamp) of the guide track to the corner on one side, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "79558", 110.80m, 50, null },
                    { 1119, null, "Post fixture (clamp) of the guide track to the corner on one side, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72235", 110.80m, 50, null },
                    { 1120, null, "Post fixture (clamp) of the cassette, round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72208", 94.10m, 50, null },
                    { 1121, null, "Post fixture (clamp) of the cassette, square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72231", 94.10m, 50, null },
                    { 1122, null, "Surcharge for cross-beam fillet", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77768", 11.00m, 50, null },
                    { 1123, null, "Foot plate cover (opening in the centre), round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72263", 201.00m, 50, null },
                    { 1124, null, "Foot plate cover (opening in the centre), square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72261", 201.00m, 50, null },
                    { 1125, null, "Foot plate cover (opening to the side), round post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72262", 201.00m, 50, null },
                    { 1126, null, "Foot plate cover (opening to the side), square post", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "72260", 201.00m, 50, null },
                    { 1127, null, "Package containing 10 self-adhesive cable clips, cable diameter 16.5 - 20.1 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "8440429", 24.20m, 50, null },
                    { 1128, null, "Surcharge for top fixture", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 86m, 51, null },
                    { 1129, null, "Surcharge for cross bar for pergola posts", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1374m, 51, null },
                    { 1130, null, "Telescopic post with crank handle (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 639m, 51, null },
                    { 1131, null, "Telescopic post with motor (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 973m, 51, null },
                    { 1132, null, "Ballast box for front post - to weigh down the posts (per piece)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 836m, 51, null },
                    { 1133, null, "Posts in a bespoke height > 250 cm and up to 300 cm (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 131m, 51, null },
                    { 1134, null, "Cassette face fixture bracket, left / 2 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60569", 80.10m, 51, null },
                    { 1135, null, "Cassette face fixture bracket, left / 2 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76063", 45.60m, 51, null },
                    { 1136, null, "Cassette face fixture bracket, right / 2 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60570", 80.10m, 51, null },
                    { 1137, null, "Cassette face fixture bracket, right / 2 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76064", 45.60m, 51, null },
                    { 1138, null, "Cassette face fixture bracket, wide left / 3 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60615", 121.60m, 51, null },
                    { 1139, null, "Cassette face fixture bracket, wide left / 3 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76231", 77.70m, 51, null },
                    { 1140, null, "Cassette face fixture bracket, wide right / 3 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60616", 121.60m, 51, null },
                    { 1141, null, "Cassette face fixture bracket, wide right / 3 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76232", 77.70m, 51, null },
                    { 1142, null, "Cover plate 210x230x2 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71844", 15.30m, 51, null },
                    { 1143, null, "Cover plate for external insulation 210x320x2 mm (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71842", 21.20m, 51, null },
                    { 1144, null, "Top fixture bracket / 2 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60577", 93.00m, 51, null },
                    { 1145, null, "Top fixture bracket / 2 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77058", 68.90m, 51, null },
                    { 1146, null, "Coupled face fixture bracket, middle / 2 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60575", 98.20m, 51, null },
                    { 1147, null, "Coupled face fixture bracket, middle / 2 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76181", 98.20m, 51, null },
                    { 1148, null, "Coupled top fixture bracket, middle / 4 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60578", 98.20m, 51, null },
                    { 1149, null, "Coupled top fixture bracket, middle / 4 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "73803", 137.60m, 51, null },
                    { 1150, null, "Eaves fixture bracket / 4", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77010", 40.40m, 51, null },
                    { 1151, null, "Fixing accessories for eaves fixture bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "767281", 12.30m, 51, null },
                    { 1152, null, "Stand-off bracket 80-300 mm for face fixture bracket / 4 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77967", 220.50m, 51, null },
                    { 1153, null, "Stand-off bracket 80-300 mm for face fixture bracket / 4 (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77956", 246.30m, 51, null },
                    { 1154, null, "Stand-off bracket for coupling bracket / 4 (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77970", 237.00m, 51, null },
                    { 1155, null, "Footplate for central post position to the side (incl. cover plate 62351)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60102", 95.00m, 51, null },
                    { 1156, null, "Footplate for post fixture in the corner (incl. cover plate 62352)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60103", 95.00m, 51, null },
                    { 1157, null, "Post side fixture bracket, distance to wall 70 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60100", 265.00m, 51, null },
                    { 1158, null, "Post side fixture bracket, distance to wall 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60101", 268.00m, 51, null },
                    { 1159, null, "Bracket for infrared heater (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60585", 77.00m, 51, null },
                    { 1160, null, "Bracket for infrared heater (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76973", 77.00m, 51, null },
                    { 1161, null, "Bracket for light and wind sensor", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76050", 62.40m, 51, null },
                    { 1162, null, "Bracket for light and wind sensor io", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76723", 62.40m, 51, null },
                    { 1163, null, "Storm safety bracket for the cassette (pergola cubic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60583", 94.80m, 51, null },
                    { 1164, null, "Storm safety bracket for the cassette (pergola classic)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76197", 94.80m, 51, null },
                    { 1165, null, "Surcharge for top fixture", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 26m, 52, null },
                    { 1166, null, "Telescopic post with crank handle (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 639m, 52, null },
                    { 1167, null, "Telescopic post with motor (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 973m, 52, null },
                    { 1168, null, "Ballast box for front post - to weigh down the posts (per piece)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 836m, 52, null },
                    { 1169, null, "Posts in a bespoke height > 250 cm and up to 300 cm (per post)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 131m, 52, null },
                    { 1170, null, "Cassette face fixture bracket, left / 2", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60569", 80.10m, 52, null },
                    { 1171, null, "Cassette face fixture bracket, right / 2", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60570", 80.10m, 52, null },
                    { 1172, null, "Cassette face fixture bracket, wide left / 3", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60615", 121.60m, 52, null },
                    { 1173, null, "Cassette face fixture bracket, wide right / 3", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60616", 121.60m, 52, null },
                    { 1174, null, "Cover plate 210x230x2 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71844", 15.30m, 52, null },
                    { 1175, null, "Cover plate for external insulation 210x350x2 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62375", 21.20m, 52, null },
                    { 1176, null, "Top fixture bracket / 2", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60577", 93.00m, 52, null },
                    { 1177, null, "Coupled face fixture bracket, middle / 2", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62362", 98.20m, 52, null },
                    { 1178, null, "Coupled top fixture bracket, middle / 4", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62364", 98.20m, 52, null },
                    { 1179, null, "Eaves fixture bracket / 4", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77010", 40.40m, 52, null },
                    { 1180, null, "Fixing accessories for eaves fixture bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "767281", 12.30m, 52, null },
                    { 1181, null, "Stand-off bracket 80-300 mm for face fixture bracket / 4", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77967", 220.50m, 52, null },
                    { 1182, null, "Stand-off bracket for coupling bracket / 4", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62366", 237.00m, 52, null },
                    { 1183, null, "Footplate for central post position to the side (incl. cover plate 62329)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60102", 95.00m, 52, null },
                    { 1184, null, "Footplate for post positioned in the corner (incl. footplate cover 62330)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60103", 95.00m, 52, null },
                    { 1185, null, "Post side fixture bracket, distance to wall 70 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60100", 265.00m, 52, null },
                    { 1186, null, "Post side fixture bracket, distance to wall 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60101", 268.00m, 52, null },
                    { 1187, null, "Bracket for infrared heater", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60585", 77.00m, 52, null },
                    { 1188, null, "Bracket for light and wind sensor", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62369", 62.40m, 52, null },
                    { 1189, null, "Bracket for light and wind sensor io", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "62368", 62.40m, 52, null },
                    { 1190, null, "Storm safety bracket for the cassette", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60583", 94.80m, 52, null },
                    { 1191, null, "Face cassette fixture left (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60569", 80.10m, 53, null },
                    { 1192, null, "Face cassette fixture left (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76063", 45.60m, 53, null },
                    { 1193, null, "Face cassette fixture right (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60570", 80.10m, 53, null },
                    { 1194, null, "Face cassette fixture right (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76064", 45.60m, 53, null },
                    { 1195, null, "Cassette face fixture bracket, wide left (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60615", 121.60m, 53, null },
                    { 1196, null, "Cassette face fixture bracket, wide left (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76231", 77.70m, 53, null },
                    { 1197, null, "Cassette face fixture bracket, wide right (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60616", 121.60m, 53, null },
                    { 1198, null, "Cassette face fixture bracket, wide right (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76232", 77.70m, 53, null },
                    { 1199, null, "Face fixture coupling bracket (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60575", 98.20m, 53, null },
                    { 1200, null, "Face fixture coupling bracket (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76181", 98.20m, 53, null },
                    { 1201, null, "Top fixture cassette bracket (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "77058", 68.90m, 53, null },
                    { 1202, null, "Bottom fixture bracket, left (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60557", 66.70m, 53, null },
                    { 1203, null, "Bottom fixture bracket, left (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76061", 33.40m, 53, null },
                    { 1204, null, "Bottom fixture bracket, right (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60558", 66.70m, 53, null },
                    { 1205, null, "Bottom fixture bracket, right (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76062", 33.40m, 53, null },
                    { 1206, null, "Bottom fixture bracket for reveal fixture, left (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76077", 37.70m, 53, null },
                    { 1207, null, "Bottom fixture bracket for reveal fixture, right (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76078", 37.70m, 53, null },
                    { 1208, null, "Bottom fixture coupling bracket (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60572", 88.00m, 53, null },
                    { 1209, null, "Bottom fixture coupling bracket (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76180", 88.00m, 53, null },
                    { 1210, null, "Raised bottom fixture bracket, left (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60605", 151.10m, 53, null },
                    { 1211, null, "Raised bottom fixture bracket, left (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76067", 143.30m, 53, null },
                    { 1212, null, "Raised bottom fixture bracket, right (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60606", 151.10m, 53, null },
                    { 1213, null, "Raised bottom fixture bracket, right (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76068", 143.30m, 53, null },
                    { 1214, null, "Raised bottom fixture coupling bracket (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60607", 195.40m, 53, null },
                    { 1215, null, "Raised bottom fixture coupling bracket (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76198", 189.90m, 53, null },
                    { 1216, null, "Cassette / housing support 100 mm (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76183", 21.40m, 53, null },
                    { 1217, null, "Cassette / housing support 140 mm (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76184", 29.40m, 53, null },
                    { 1218, null, "Cassette coupling bracket assembly for track fixture, rigid (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60602", 86.90m, 53, null },
                    { 1219, null, "Cassette coupling bracket assembly for track fixture, rigid (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76069", 55.90m, 53, null },
                    { 1220, null, "Storm safety bracket for the cassette (7800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "60583", 94.80m, 53, null },
                    { 1221, null, "Storm safety bracket for the cassette (8800)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76197", 94.80m, 53, null },
                    { 1222, null, "Track bracket 100 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76046", 41.30m, 53, null },
                    { 1223, null, "Track bracket 140 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76048", 60.20m, 53, null },
                    { 1224, null, "Track bracket 100-500 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76047", 67.50m, 53, null },
                    { 1225, null, "Track bracket 200-500 mm (x)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76045", 92.30m, 53, null },
                    { 1226, null, "Double track bracket 100 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76191", 111.30m, 53, null },
                    { 1227, null, "Double track bracket 140 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76192", 137.60m, 53, null },
                    { 1228, null, "Double track bracket 100-500 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76193", 143.30m, 53, null },
                    { 1229, null, "Double track bracket 200-500 mm (x)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76194", 160.60m, 53, null },
                    { 1230, null, "Bracket for track-only fixture (rigid)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76017", 18.00m, 53, null },
                    { 1231, null, "Side fixture bracket (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76049", 62.40m, 53, null },
                    { 1232, null, "Vario V bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76052", 160.60m, 53, null },
                    { 1233, null, "Universal track bracket 100 mm", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76054", 102.30m, 53, null },
                    { 1234, null, "Universal track bracket 140-500 mm (o)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76053", 113.70m, 53, null },
                    { 1235, null, "Spacer plate for track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78570", 16.80m, 53, null },
                    { 1236, null, "Adapter plate for track bracket", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "78165", 28.60m, 53, null },
                    { 1237, null, "Track bracket for transom", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76055", 85.20m, 53, null },
                    { 1238, null, "Track bracket with adapter plate", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76199", 77.40m, 53, null },
                    { 1239, null, "Angle bracket for Solarlux glass canopy", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76099", 32.90m, 53, null },
                    { 1240, null, "Bracket for light and wind sensor", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76050", 62.40m, 53, null },
                    { 1241, null, "Bracket for light and wind sensor io", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "76723", 62.40m, 53, null },
                    { 1242, null, "Diagonal tensioning kit (roll tensioning wire with 4 brackets)", "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "71790", 68.10m, 53, null }
                });

            migrationBuilder.InsertData(
                table: "Heaters",
                columns: new[] { "HeaterId", "CreatedBy", "DateCreated", "DateUpdated", "Description", "Price", "PriceNonRALColour", "ProductId", "SupplierId", "UpdatedBy" },
                values: new object[] { 45, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "markilux infrared heater 2500 Watt, dimmable in 3 steps via integrated radio receiver io", 1393m, 1635m, 27, null, null });

            migrationBuilder.InsertData(
                table: "Motors",
                columns: new[] { "MotorId", "ArmTypeId", "CreatedBy", "DateCreated", "DateUpdated", "Description", "Price", "ProductId", "UpdatedBy" },
                values: new object[,]
                {
                    { 191, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A hard-wired motor is included in the price shown", 0m, 30, null },
                    { 192, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 230m, 30, null },
                    { 193, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 116m, 30, null },
                    { 194, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "External receiver for io radio-controlled operation (per piece)", 263m, 30, null },
                    { 195, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A hard-wired motor is included in the price shown", 0m, 31, null },
                    { 196, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for silentec motor", 375m, 31, null },
                    { 197, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 230m, 31, null },
                    { 198, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 116m, 31, null },
                    { 199, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "External receiver for io radio-controlled operation (per piece)", 263m, 31, null },
                    { 200, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Radio-controlled motor io (without remote control) is included in the price shown", 0m, 32, null },
                    { 201, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Radio-controlled motor io (without remote control) is included in the price shown", 0m, 33, null },
                    { 202, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "External receiver for io radio-controlled operation (per piece)", 263m, 33, null },
                    { 203, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A hard-wired motor is included in the price shown", 0m, 34, null },
                    { 204, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 230m, 34, null },
                    { 205, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 116m, 34, null },
                    { 206, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A hard-wired motor is included in the price shown", 0m, 35, null },
                    { 207, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for silentec motor", 375m, 35, null },
                    { 208, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 230m, 35, null },
                    { 209, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 116m, 35, null },
                    { 210, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 470m, 36, null },
                    { 211, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 700m, 36, null },
                    { 212, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 586m, 36, null },
                    { 213, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A hard-wired motor is included in the price shown", 0m, 37, null },
                    { 214, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 230m, 37, null },
                    { 215, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 116m, 37, null },
                    { 216, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Radio-controlled motor io (without remote control) is included in the price shown", 0m, 38, null },
                    { 217, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A hard-wired motor is included in the price shown", 0m, 39, null },
                    { 218, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 230m, 39, null },
                    { 219, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 116m, 39, null },
                    { 220, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A hard-wired motor is included in the price shown", 0m, 40, null },
                    { 221, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 230m, 40, null },
                    { 222, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 116m, 40, null },
                    { 223, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for sundrive radio-controlled io/RTS motor (not available for the largest widths)", 786m, 40, null },
                    { 224, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A hard-wired motor is included in the price shown", 0m, 41, null },
                    { 225, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 230m, 41, null },
                    { 226, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 116m, 41, null },
                    { 227, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 470m, 42, null },
                    { 228, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 700m, 42, null },
                    { 229, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 586m, 42, null },
                    { 230, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A hard-wired motor is included in the price shown", 0m, 43, null },
                    { 231, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 230m, 43, null },
                    { 232, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 116m, 43, null },
                    { 233, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 470m, 44, null },
                    { 234, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 700m, 44, null },
                    { 235, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 586m, 44, null },
                    { 236, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor (widths up to 400 cm; included from 450 cm)", 470m, 45, null },
                    { 237, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter (widths up to 400 cm)", 700m, 45, null },
                    { 238, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter (widths up to 400 cm)", 586m, 45, null },
                    { 239, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter (widths from 450 cm)", 228m, 45, null },
                    { 240, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter (widths from 450 cm)", 114m, 45, null },
                    { 241, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for hard-wired motor", 470m, 46, null },
                    { 242, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 700m, 46, null },
                    { 243, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 586m, 46, null },
                    { 244, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A hard-wired motor is included in the price shown", 0m, 47, null },
                    { 245, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 230m, 47, null },
                    { 246, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 116m, 47, null },
                    { 247, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A hard-wired motor is included in the price shown (2 fields, 1 motor)", 0m, 51, null },
                    { 248, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 228m, 51, null },
                    { 249, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 114m, 51, null },
                    { 250, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "External receiver for io radio-controlled operation (per piece)", 263m, 51, null },
                    { 251, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "2 fields, 2 motors: surcharge for silentec motors", 1133m, 51, null },
                    { 252, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "2 fields, 2 motors: surcharge for second hard-wired motor", 383m, 51, null },
                    { 253, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "2 fields, 2 motors: surcharge for radio-contr. motors io/RTS (w/o remote control)", 501m, 51, null },
                    { 254, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Radio-controlled motor io (without remote control) is included in the price shown (2 fields, 1 motor)", 0m, 52, null },
                    { 255, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "External receiver for io radio-controlled operation (per piece)", 263m, 52, null },
                    { 256, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "2 fields, 2 motors: surcharge for io radio-controlled motors (without remote control)", 501m, 52, null },
                    { 257, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "A hard-wired motor is included in the price shown (2 fields, 1 motor)", 0m, 53, null },
                    { 258, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS + 1 ch. transmitter", 228m, 53, null },
                    { 259, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for radio-contr. motor io/RTS w/o transmitter", 114m, 53, null },
                    { 260, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "2 fields, 2 motors: surcharge for silentec motors", 1133m, 53, null },
                    { 261, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "2 fields, 2 motors: surcharge for second hard-wired motor", 383m, 53, null },
                    { 262, null, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "2 fields, 2 motors: surcharge for radio-contr. motors io/RTS (w/o remote control)", 501m, 53, null }
                });

            migrationBuilder.InsertData(
                table: "ProductTypes",
                columns: new[] { "ProductTypeId", "CreatedBy", "DateCreated", "DateUpdated", "Description", "SupplierId", "UpdatedBy" },
                values: new object[] { 11, "System", new DateTime(2023, 1, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), null, "Awning covers", 1, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                column: "ProductTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                column: "ProductTypeId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                column: "ProductTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                column: "ProductTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                column: "ProductTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21,
                column: "ProductTypeId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22,
                column: "ProductTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23,
                column: "ProductTypeId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24,
                column: "ProductTypeId",
                value: 4);

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "CreatedBy", "DateCreated", "DateUpdated", "Description", "ProductTypeId", "SupplierId", "UpdatedBy" },
                values: new object[,]
                {
                    { 25, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 790", 5, 1, null },
                    { 26, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux format", 5, 1, null },
                    { 27, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux markant", 6, 1, null },
                    { 28, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux planet fix", 7, 1, null },
                    { 29, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux syncra uno fix Single", 7, 1, null },
                    { 30, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux pergola compact", 8, 1, null },
                    { 31, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux pergola classic / cubic Single", 8, 1, null },
                    { 32, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux pergola stretch", 8, 1, null },
                    { 33, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux pergola style Single", 8, 1, null },
                    { 34, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 8850", 9, 1, null },
                    { 35, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 7800 / 8800 Single", 9, 1, null },
                    { 36, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 779 / 879", 9, 1, null },
                    { 37, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 779 tracfix / 879 tracfix", 9, 1, null },
                    { 38, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 679 tracfix", 9, 1, null },
                    { 39, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 770 tracfix / 870 tracfix", 9, 1, null },
                    { 40, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 620 tracfix", 10, 1, null },
                    { 41, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 625 tracfix", 10, 1, null },
                    { 42, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 776 / 876", 10, 1, null },
                    { 43, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 776 tracfix / 876 tracfix", 10, 1, null },
                    { 44, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 710", 10, 1, null },
                    { 45, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 730", 10, 1, null },
                    { 46, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 740", 10, 1, null },
                    { 47, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 893", 10, 1, null },
                    { 48, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux planet Easy Go", 7, 1, null },
                    { 49, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux syncra uno fix Coupler", 7, 1, null },
                    { 50, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux syncra uno flex", 7, 1, null },
                    { 51, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux pergola classic / cubic Coupler", 8, 1, null },
                    { 52, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux pergola style Coupler", 8, 1, null },
                    { 53, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Markilux 7800 / 8800 Coupler", 9, 1, null }
                });

            migrationBuilder.InsertData(
                table: "nonStandardRALColours",
                columns: new[] { "RALColourId", "CreatedBy", "DateCreated", "DateUpdated", "MultiplyBy", "Price", "ProductId", "UpdatedBy", "WidthCm" },
                values: new object[,]
                {
                    { 214, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 256m, 25, null, 173 },
                    { 215, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 272m, 25, null, 213 },
                    { 216, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 296m, 25, null, 250 },
                    { 217, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 135m, 26, null, 100 },
                    { 218, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 143m, 26, null, 150 },
                    { 219, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 152m, 26, null, 200 },
                    { 220, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 158m, 26, null, 250 },
                    { 221, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 172m, 26, null, 300 },
                    { 222, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 783m, 27, null, 300 },
                    { 223, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 831m, 27, null, 400 },
                    { 224, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 1038m, 27, null, 500 },
                    { 225, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 1274m, 27, null, 600 },
                    { 226, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 441m, 28, null, 400 },
                    { 227, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 459m, 28, null, 450 },
                    { 228, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 473m, 28, null, 500 },
                    { 229, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 489m, 28, null, 550 },
                    { 230, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 503m, 28, null, 600 },
                    { 231, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 265m, 29, null, 400 },
                    { 232, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 298m, 29, null, 450 },
                    { 233, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 339m, 29, null, 500 },
                    { 234, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 376m, 29, null, 550 },
                    { 235, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 420m, 29, null, 600 },
                    { 236, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 464m, 29, null, 650 },
                    { 237, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 503m, 29, null, 700 },
                    { 238, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 430m, 30, null, 200 },
                    { 239, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 439m, 30, null, 250 },
                    { 240, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 460m, 30, null, 300 },
                    { 241, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 479m, 30, null, 350 },
                    { 242, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 506m, 30, null, 400 },
                    { 243, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 537m, 30, null, 450 },
                    { 244, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 546m, 31, null, 300 },
                    { 245, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 552m, 31, null, 350 },
                    { 246, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 559m, 31, null, 400 },
                    { 247, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 572m, 31, null, 450 },
                    { 248, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 575m, 31, null, 500 },
                    { 249, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 588m, 31, null, 550 },
                    { 250, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 599m, 31, null, 600 },
                    { 251, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 810m, 32, null, 350 },
                    { 252, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 908m, 32, null, 400 },
                    { 253, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 999m, 32, null, 450 },
                    { 254, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 1165m, 32, null, 500 },
                    { 255, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 1282m, 32, null, 550 },
                    { 256, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 1416m, 32, null, 600 },
                    { 257, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 1551m, 32, null, 650 },
                    { 258, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 1660m, 32, null, 700 },
                    { 259, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 546m, 33, null, 300 },
                    { 260, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 552m, 33, null, 350 },
                    { 261, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 559m, 33, null, 400 },
                    { 262, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 572m, 33, null, 450 },
                    { 263, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 575m, 33, null, 500 },
                    { 264, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 588m, 33, null, 550 },
                    { 265, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 599m, 33, null, 600 },
                    { 266, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 449m, 34, null, 300 },
                    { 267, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 453m, 34, null, 350 },
                    { 268, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 463m, 34, null, 400 },
                    { 269, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 471m, 34, null, 450 },
                    { 270, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 477m, 34, null, 500 },
                    { 271, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 485m, 34, null, 550 },
                    { 272, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 493m, 34, null, 600 },
                    { 273, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 499m, 34, null, 650 },
                    { 274, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 411m, 35, null, 150 },
                    { 275, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 431m, 35, null, 200 },
                    { 276, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 435m, 35, null, 250 },
                    { 277, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 449m, 35, null, 300 },
                    { 278, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 453m, 35, null, 350 },
                    { 279, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 463m, 35, null, 400 },
                    { 280, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 471m, 35, null, 450 },
                    { 281, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 477m, 35, null, 500 },
                    { 282, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 485m, 35, null, 550 },
                    { 283, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 493m, 35, null, 600 },
                    { 284, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 499m, 35, null, 650 },
                    { 285, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 513m, 35, null, 700 },
                    { 286, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 217m, 36, null, 150 },
                    { 287, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 232m, 36, null, 200 },
                    { 288, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 242m, 36, null, 250 },
                    { 289, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 261m, 36, null, 300 },
                    { 290, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 283m, 36, null, 350 },
                    { 291, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 309m, 36, null, 400 },
                    { 292, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 341m, 36, null, 450 },
                    { 293, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 371m, 36, null, 500 },
                    { 294, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 408m, 36, null, 550 },
                    { 295, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 441m, 36, null, 600 },
                    { 296, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 217m, 37, null, 150 },
                    { 297, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 232m, 37, null, 200 },
                    { 298, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 242m, 37, null, 250 },
                    { 299, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 261m, 37, null, 300 },
                    { 300, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 283m, 37, null, 350 },
                    { 301, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 309m, 37, null, 400 },
                    { 302, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 341m, 37, null, 450 },
                    { 303, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 371m, 37, null, 500 },
                    { 304, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 408m, 37, null, 550 },
                    { 305, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 441m, 37, null, 600 },
                    { 306, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 411m, 38, null, 150 },
                    { 307, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 431m, 38, null, 200 },
                    { 308, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 435m, 38, null, 250 },
                    { 309, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 449m, 38, null, 300 },
                    { 310, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 453m, 38, null, 350 },
                    { 311, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 463m, 38, null, 400 },
                    { 312, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 471m, 38, null, 450 },
                    { 313, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 477m, 38, null, 500 },
                    { 314, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 485m, 38, null, 550 },
                    { 315, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 493m, 38, null, 600 },
                    { 316, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 217m, 39, null, 150 },
                    { 317, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 232m, 39, null, 200 },
                    { 318, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 242m, 39, null, 250 },
                    { 319, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 261m, 39, null, 300 },
                    { 320, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 283m, 39, null, 350 },
                    { 321, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 309m, 39, null, 400 },
                    { 322, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 341m, 39, null, 450 },
                    { 323, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 207m, 40, null, 100 },
                    { 324, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 218m, 40, null, 150 },
                    { 325, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 232m, 40, null, 200 },
                    { 326, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 244m, 40, null, 250 },
                    { 327, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 259m, 40, null, 300 },
                    { 328, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 280m, 40, null, 350 },
                    { 329, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 299m, 40, null, 400 },
                    { 330, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 338m, 40, null, 450 },
                    { 331, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 207m, 41, null, 100 },
                    { 332, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 217m, 41, null, 150 },
                    { 333, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 232m, 41, null, 200 },
                    { 334, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 242m, 41, null, 250 },
                    { 335, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 261m, 41, null, 300 },
                    { 336, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 283m, 41, null, 350 },
                    { 337, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 309m, 41, null, 400 },
                    { 338, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 341m, 41, null, 450 },
                    { 339, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 371m, 41, null, 500 },
                    { 340, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 408m, 41, null, 550 },
                    { 341, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 441m, 41, null, 600 },
                    { 342, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 217m, 42, null, 150 },
                    { 343, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 232m, 42, null, 200 },
                    { 344, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 242m, 42, null, 250 },
                    { 345, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 261m, 42, null, 300 },
                    { 346, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 283m, 42, null, 350 },
                    { 347, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 309m, 42, null, 400 },
                    { 348, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 341m, 42, null, 450 },
                    { 349, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 371m, 42, null, 500 },
                    { 350, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 408m, 42, null, 550 },
                    { 351, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 441m, 42, null, 600 },
                    { 352, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 217m, 43, null, 150 },
                    { 353, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 232m, 43, null, 200 },
                    { 354, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 242m, 43, null, 250 },
                    { 355, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 261m, 43, null, 300 },
                    { 356, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 283m, 43, null, 350 },
                    { 357, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 309m, 43, null, 400 },
                    { 358, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 341m, 43, null, 450 },
                    { 359, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 371m, 43, null, 500 },
                    { 360, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 408m, 43, null, 550 },
                    { 361, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 441m, 43, null, 600 },
                    { 362, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 162m, 44, null, 100 },
                    { 363, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 179m, 44, null, 150 },
                    { 364, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 186m, 44, null, 200 },
                    { 365, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 199m, 44, null, 250 },
                    { 366, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 211m, 44, null, 300 },
                    { 367, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 223m, 44, null, 350 },
                    { 368, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 236m, 44, null, 400 },
                    { 369, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 247m, 44, null, 450 },
                    { 370, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 258m, 44, null, 500 },
                    { 371, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 209m, 45, null, 100 },
                    { 372, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 223m, 45, null, 150 },
                    { 373, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 236m, 45, null, 200 },
                    { 374, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 250m, 45, null, 250 },
                    { 375, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 266m, 45, null, 300 },
                    { 376, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 280m, 45, null, 350 },
                    { 377, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 295m, 45, null, 400 },
                    { 378, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 333m, 45, null, 450 },
                    { 379, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 350m, 45, null, 500 },
                    { 380, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 359m, 45, null, 550 },
                    { 381, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 373m, 45, null, 600 },
                    { 382, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 384m, 45, null, 650 },
                    { 383, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 400m, 45, null, 700 },
                    { 384, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 265m, 46, null, 100 },
                    { 385, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 274m, 46, null, 150 },
                    { 386, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 297m, 46, null, 200 },
                    { 387, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 309m, 46, null, 250 },
                    { 388, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 332m, 46, null, 300 },
                    { 389, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 218m, 47, null, 150 },
                    { 390, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 232m, 47, null, 200 },
                    { 391, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 244m, 47, null, 250 },
                    { 392, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 259m, 47, null, 300 },
                    { 393, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 273m, 47, null, 350 },
                    { 394, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 287m, 47, null, 400 },
                    { 395, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 441m, 48, null, 400 },
                    { 396, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 459m, 48, null, 450 },
                    { 397, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 473m, 48, null, 500 },
                    { 398, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 489m, 48, null, 550 },
                    { 399, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 503m, 48, null, 600 },
                    { 400, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 520m, 49, null, 800 },
                    { 401, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 589m, 49, null, 900 },
                    { 402, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 666m, 49, null, 1000 },
                    { 403, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 748m, 49, null, 1100 },
                    { 404, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 834m, 49, null, 1200 },
                    { 405, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 919m, 49, null, 1300 },
                    { 406, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 1000m, 49, null, 1390 },
                    { 407, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 520m, 50, null, 400 },
                    { 408, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 589m, 50, null, 450 },
                    { 409, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 666m, 50, null, 500 },
                    { 410, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 748m, 50, null, 550 },
                    { 411, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 834m, 50, null, 600 },
                    { 412, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 919m, 50, null, 650 },
                    { 413, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 1000m, 50, null, 700 },
                    { 414, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 827m, 51, null, 600 },
                    { 415, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 840m, 51, null, 700 },
                    { 416, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 861m, 51, null, 800 },
                    { 417, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 875m, 51, null, 900 },
                    { 418, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 898m, 51, null, 1000 },
                    { 419, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 923m, 51, null, 1100 },
                    { 420, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 952m, 51, null, 1200 },
                    { 421, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 827m, 52, null, 600 },
                    { 422, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 840m, 52, null, 700 },
                    { 423, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 861m, 52, null, 800 },
                    { 424, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 875m, 52, null, 900 },
                    { 425, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 898m, 52, null, 1000 },
                    { 426, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 923m, 52, null, 1100 },
                    { 427, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 952m, 52, null, 1200 },
                    { 428, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 666m, 53, null, 500 },
                    { 429, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 680m, 53, null, 600 },
                    { 430, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 701m, 53, null, 700 },
                    { 431, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 716m, 53, null, 800 },
                    { 432, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 731m, 53, null, 900 },
                    { 433, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 748m, 53, null, 1000 },
                    { 434, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 767m, 53, null, 1100 },
                    { 435, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 793m, 53, null, 1200 },
                    { 436, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 827m, 53, null, 1300 },
                    { 437, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2.5m, 864m, 53, null, 1400 }
                });

            migrationBuilder.InsertData(
                table: "wallSealingProfiles",
                columns: new[] { "WallSealingProfileId", "CreatedBy", "DateCreated", "DateUpdated", "Price", "ProductId", "UpdatedBy", "WidthCm" },
                values: new object[,]
                {
                    { 120, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 72m, 30, null, 200 },
                    { 121, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 87m, 30, null, 250 },
                    { 122, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 101m, 30, null, 300 },
                    { 123, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 110m, 30, null, 350 },
                    { 124, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 126m, 30, null, 400 },
                    { 125, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 141m, 30, null, 450 },
                    { 126, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 101m, 31, null, 300 },
                    { 127, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 110m, 31, null, 350 },
                    { 128, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 126m, 31, null, 400 },
                    { 129, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 141m, 31, null, 450 },
                    { 130, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 157m, 31, null, 500 },
                    { 131, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 172m, 31, null, 550 },
                    { 132, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 187m, 31, null, 600 },
                    { 133, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 101m, 33, null, 300 },
                    { 134, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 110m, 33, null, 350 },
                    { 135, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 126m, 33, null, 400 },
                    { 136, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 141m, 33, null, 450 },
                    { 137, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 157m, 33, null, 500 },
                    { 138, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 172m, 33, null, 550 },
                    { 139, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 187m, 33, null, 600 },
                    { 140, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 191m, 51, null, 600 },
                    { 141, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 216m, 51, null, 700 },
                    { 142, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 245m, 51, null, 800 },
                    { 143, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 273m, 51, null, 900 },
                    { 144, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 304m, 51, null, 1000 },
                    { 145, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 337m, 51, null, 1100 },
                    { 146, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 367m, 51, null, 1200 },
                    { 147, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 191m, 52, null, 600 },
                    { 148, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 216m, 52, null, 700 },
                    { 149, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 245m, 52, null, 800 },
                    { 150, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 273m, 52, null, 900 },
                    { 151, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 304m, 52, null, 1000 },
                    { 152, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 337m, 52, null, 1100 },
                    { 153, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 367m, 52, null, 1200 }
                });

            migrationBuilder.InsertData(
                table: "LightingCassettes",
                columns: new[] { "LightingId", "CreatedBy", "DateCreated", "DateUpdated", "Description", "Price", "ProductId", "UpdatedBy" },
                values: new object[,]
                {
                    { 7, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line RGB-WW io / Zigbee in the frame all round, 1 field (width 201-300 cm)", 2339m, 27, null },
                    { 8, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line RGB-WW io / Zigbee in the frame all round, 2 fields outside only (width 301-600 cm)", 2815m, 27, null },
                    { 9, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line or LED Spots RGB-WW io / Zigbee on both sides of the rain gutter, 1 field (width 201-300 cm)", 2339m, 27, null },
                    { 10, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line or LED Spots RGB-WW io / Zigbee on both sides of the rain gutter, 2 fields (width 301-600 cm)", 2815m, 27, null },
                    { 11, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for LED Line RGB-WW in the cassette, io - dimmable w/o transmitter", 1511m, 30, null },
                    { 12, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for LED Line RGB-WW in the cassette, Zigbee - dimmable w/o transmitter", 1346m, 30, null },
                    { 13, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, radio io - dimmable (without transmitter)", 2176m, 30, null },
                    { 14, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, Zigbee - dimmable (without transmitter)", 1938m, 30, null },
                    { 15, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for LED Line RGB-WW in the cassette, io - dimmable w/o transmitter", 1511m, 31, null },
                    { 16, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for LED Line RGB-WW in the cassette, Zigbee - dimmable w/o transmitter", 1346m, 31, null },
                    { 17, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, radio io - dimmable, extension up to 400 cm", 2176m, 31, null },
                    { 18, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, Zigbee - dimmable, extension up to 400 cm", 1938m, 31, null },
                    { 19, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, radio io - dimmable, extension over 400 cm", 2618m, 31, null },
                    { 20, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, Zigbee - dimmable, extension over 400 cm", 2296m, 31, null },
                    { 21, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line cross-beam on both sides, radio io", 2176m, 32, null },
                    { 22, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line cross-beam on both sides, radio Zigbee", 1938m, 32, null },
                    { 23, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge LED Line RGB-WW in the cassette (io controlled)", 1511m, 33, null },
                    { 24, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge LED Line RGB-WW in the cassette (Zigbee controlled)", 1346m, 33, null },
                    { 25, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, radio io - dimmable (without transmitter)", 1770m, 33, null },
                    { 26, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, Zigbee - dimmable (without transmitter)", 1604m, 33, null },
                    { 27, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line in 2 rigid posts, io", 1346m, 33, null },
                    { 28, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line in 2 rigid posts, Zigbee", 1180m, 33, null },
                    { 29, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line in the footplate cover, 2 rigid posts with central footplate position, io", 1283m, 33, null },
                    { 30, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line in the footplate cover, 2 rigid posts with central footplate position, Zigbee", 1118m, 33, null },
                    { 31, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Uplights in the footplate, 2 rigid posts with central footplate position, io", 1170m, 33, null },
                    { 32, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Uplights in the footplate, 2 rigid posts with central footplate position, Zigbee", 1004m, 33, null },
                    { 33, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line, 1 rigid post, 1 telescopic post(s), io", 1128m, 33, null },
                    { 34, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line, 1 rigid post, 1 telescopic post(s), Zigbee", 1004m, 33, null },
                    { 35, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line in the footplate, 1 rigid post with central footplate, 1 telescopic post(s), io", 1014m, 33, null },
                    { 36, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line in the footplate, 1 rigid post with central footplate, 1 telescopic post(s), Zigbee", 890m, 33, null },
                    { 37, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Uplights in the footplate cover, 1 rigid post with central footplate, 1 telescopic post(s), io", 952m, 33, null },
                    { 38, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Uplights in the footplate cover, 1 rigid post with central footplate, 1 telescopic post(s), Zigbee", 828m, 33, null },
                    { 39, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for LED Line RGB-WW in the cassette, io - dimmable (markilux 779 only)", 1511m, 36, null },
                    { 40, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for LED Line RGB-WW in the cassette, Zigbee - dimmable w/o transmitter (markilux 779 only)", 1346m, 36, null },
                    { 41, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, radio io - dimmable, extension up to 400 cm", 2176m, 36, null },
                    { 42, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, Zigbee - dimmable, extension up to 400 cm", 1938m, 36, null },
                    { 43, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, radio io - dimmable, extension over 400 cm", 2618m, 36, null },
                    { 44, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, Zigbee - dimmable, extension over 400 cm", 2296m, 36, null },
                    { 45, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for LED Line RGB-WW in the cassette, io - dimmable w/o transmitter (markilux 779 tracfix only)", 1511m, 37, null },
                    { 46, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for LED Line RGB-WW in the cassette, Zigbee - dimmable w/o transmitter (markilux 779 tracfix only)", 1346m, 37, null },
                    { 47, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, radio io - dimmable, extension up to 400 cm", 2176m, 37, null },
                    { 48, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, Zigbee - dimmable, extension up to 400 cm", 1938m, 37, null },
                    { 49, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, radio io - dimmable, extension over 400 cm", 2618m, 37, null },
                    { 50, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, Zigbee - dimmable, extension over 400 cm", 2296m, 37, null },
                    { 51, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge LED Line RGB-WW in the cassette (io controlled)", 1511m, 38, null },
                    { 52, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge LED Line RGB-WW in the cassette (Zigbee controlled)", 1346m, 38, null },
                    { 53, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, radio io - dimmable (without transmitter)", 1770m, 38, null },
                    { 54, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, Zigbee - dimmable (without transmitter)", 1604m, 38, null },
                    { 55, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for LED Line RGB-WW in the cassette, io - dimmable w/o transmitter", 3022m, 51, null },
                    { 56, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for LED Line RGB-WW in the cassette, Zigbee - dimmable w/o transmitter", 2692m, 51, null },
                    { 57, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, radio io - dimmable, extension up to 400 cm", 4352m, 51, null },
                    { 58, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, Zigbee - dimmable, extension up to 400 cm", 3876m, 51, null },
                    { 59, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, radio io - dimmable, extension over 400 cm", 5236m, 51, null },
                    { 60, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, Zigbee - dimmable, extension over 400 cm", 4592m, 51, null },
                    { 61, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge LED Line RGB-WW in the cassette (io controlled)", 3022m, 52, null },
                    { 62, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge LED Line RGB-WW in the cassette (Zigbee controlled)", 2691m, 52, null },
                    { 63, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, radio io - dimmable (without transmitter)", 3540m, 52, null },
                    { 64, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line on the guide tracks, Zigbee - dimmable (without transmitter)", 3209m, 52, null },
                    { 65, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line in 3 rigid posts, io", 2474m, 52, null },
                    { 66, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line in 3 rigid posts, Zigbee", 2184m, 52, null },
                    { 67, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line in the footplate cover, 3 rigid posts with central footplate position, io", 2298m, 52, null },
                    { 68, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line in the footplate cover, 3 rigid posts with central footplate position, Zigbee", 2008m, 52, null },
                    { 69, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Uplights in the footplate, 3 rigid posts with central footplate position, io", 2122m, 52, null },
                    { 70, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Uplights in the footplate, 3 rigid posts with central footplate position, Zigbee", 1832m, 52, null },
                    { 71, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line, 1 rigid post, 2 telescopic post(s), io", 1128m, 52, null },
                    { 72, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line, 1 rigid post, 2 telescopic post(s), Zigbee", 1004m, 52, null },
                    { 73, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line in the footplate, 1 rigid post with central footplate, 2 telescopic post(s), io", 1014m, 52, null },
                    { 74, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Line in the footplate, 1 rigid post with central footplate, 2 telescopic post(s), Zigbee", 890m, 52, null },
                    { 75, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Uplights in the footplate cover, 1 rigid post with central footplate, 2 telescopic post(s), io", 952m, 52, null },
                    { 76, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "LED Uplights in the footplate cover, 1 rigid post with central footplate, 2 telescopic post(s), Zigbee", 828m, 52, null }
                });

            migrationBuilder.InsertData(
                table: "Projections",
                columns: new[] { "ProjectionId", "ArmTypeId", "CreatedBy", "DateCreated", "DateUpdated", "Price", "ProductId", "Projection_cm", "UpdatedBy", "Width_cm" },
                values: new object[,]
                {
                    { 897, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1152m, 25, 200, null, 173 },
                    { 898, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1229m, 25, 200, null, 213 },
                    { 899, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1324m, 25, 200, null, 250 },
                    { 900, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1187m, 25, 250, null, 173 },
                    { 901, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1277m, 25, 250, null, 213 },
                    { 902, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1388m, 25, 250, null, 250 },
                    { 903, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1229m, 25, 300, null, 173 },
                    { 904, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1325m, 25, 300, null, 213 },
                    { 905, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1441m, 25, 300, null, 250 },
                    { 906, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1269m, 25, 350, null, 173 },
                    { 907, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1384m, 25, 350, null, 213 },
                    { 908, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1514m, 25, 350, null, 250 },
                    { 909, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1306m, 25, 400, null, 173 },
                    { 910, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1429m, 25, 400, null, 213 },
                    { 911, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1570m, 25, 400, null, 250 },
                    { 912, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1346m, 25, 450, null, 173 },
                    { 913, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 744m, 26, 100, null, 100 },
                    { 914, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 802m, 26, 100, null, 150 },
                    { 915, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 896m, 26, 100, null, 200 },
                    { 916, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 985m, 26, 100, null, 250 },
                    { 917, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1042m, 26, 100, null, 300 },
                    { 918, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 802m, 26, 150, null, 100 },
                    { 919, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 875m, 26, 150, null, 150 },
                    { 920, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 979m, 26, 150, null, 200 },
                    { 921, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1079m, 26, 150, null, 250 },
                    { 922, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1154m, 26, 150, null, 300 },
                    { 923, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 896m, 26, 200, null, 100 },
                    { 924, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 979m, 26, 200, null, 150 },
                    { 925, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1091m, 26, 200, null, 200 },
                    { 926, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1204m, 26, 200, null, 250 },
                    { 927, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1294m, 26, 200, null, 300 },
                    { 928, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 985m, 26, 250, null, 100 },
                    { 929, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1079m, 26, 250, null, 150 },
                    { 930, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1204m, 26, 250, null, 200 },
                    { 931, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1336m, 26, 250, null, 250 },
                    { 932, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1431m, 26, 250, null, 300 },
                    { 933, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19193m, 27, 300, null, 300 },
                    { 934, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 24755m, 27, 300, null, 400 },
                    { 935, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 25319m, 27, 300, null, 500 },
                    { 936, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 25804m, 27, 300, null, 600 },
                    { 937, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19756m, 27, 400, null, 300 },
                    { 938, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 25481m, 27, 400, null, 400 },
                    { 939, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 26044m, 27, 400, null, 500 },
                    { 940, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 26608m, 27, 400, null, 600 },
                    { 941, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20240m, 27, 500, null, 300 },
                    { 942, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 26205m, 27, 500, null, 400 },
                    { 943, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 26852m, 27, 500, null, 500 },
                    { 944, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 27415m, 27, 500, null, 600 },
                    { 945, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20562m, 27, 600, null, 300 },
                    { 946, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 26608m, 27, 600, null, 400 },
                    { 947, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 27415m, 27, 600, null, 500 },
                    { 948, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 28219m, 27, 600, null, 600 },
                    { 949, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3243m, 28, 0, null, 400 },
                    { 950, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3332m, 28, 0, null, 450 },
                    { 951, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3416m, 28, 0, null, 500 },
                    { 952, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3503m, 28, 0, null, 550 },
                    { 953, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3588m, 28, 0, null, 600 },
                    { 954, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4511m, 29, 0, null, 400 },
                    { 955, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4724m, 29, 0, null, 450 },
                    { 956, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4993m, 29, 0, null, 500 },
                    { 957, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5247m, 29, 0, null, 550 },
                    { 958, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5666m, 29, 0, null, 600 },
                    { 959, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5766m, 29, 0, null, 650 },
                    { 960, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6042m, 29, 0, null, 700 },
                    { 961, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4350m, 30, 150, null, 200 },
                    { 962, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4445m, 30, 150, null, 250 },
                    { 963, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4533m, 30, 150, null, 300 },
                    { 964, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4630m, 30, 150, null, 350 },
                    { 965, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4740m, 30, 150, null, 400 },
                    { 966, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4843m, 30, 150, null, 450 },
                    { 967, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4461m, 30, 200, null, 200 },
                    { 968, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4559m, 30, 200, null, 250 },
                    { 969, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4670m, 30, 200, null, 300 },
                    { 970, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4767m, 30, 200, null, 350 },
                    { 971, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4928m, 30, 200, null, 400 },
                    { 972, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5107m, 30, 200, null, 450 },
                    { 973, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4551m, 30, 250, null, 200 },
                    { 974, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4668m, 30, 250, null, 250 },
                    { 975, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4785m, 30, 250, null, 300 },
                    { 976, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4918m, 30, 250, null, 350 },
                    { 977, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5057m, 30, 250, null, 400 },
                    { 978, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5264m, 30, 250, null, 450 },
                    { 979, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4670m, 30, 300, null, 200 },
                    { 980, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4788m, 30, 300, null, 250 },
                    { 981, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4965m, 30, 300, null, 300 },
                    { 982, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5152m, 30, 300, null, 350 },
                    { 983, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5352m, 30, 300, null, 400 },
                    { 984, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5517m, 30, 300, null, 450 },
                    { 985, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4769m, 30, 350, null, 200 },
                    { 986, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4934m, 30, 350, null, 250 },
                    { 987, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5152m, 30, 350, null, 300 },
                    { 988, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5417m, 30, 350, null, 350 },
                    { 989, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5654m, 30, 350, null, 400 },
                    { 990, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5836m, 30, 350, null, 450 },
                    { 991, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4971m, 30, 400, null, 200 },
                    { 992, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5110m, 30, 400, null, 250 },
                    { 993, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5352m, 30, 400, null, 300 },
                    { 994, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5616m, 30, 400, null, 350 },
                    { 995, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5865m, 30, 400, null, 400 },
                    { 996, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6006m, 30, 400, null, 450 },
                    { 997, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6076m, 31, 300, null, 300 },
                    { 998, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6208m, 31, 300, null, 350 },
                    { 999, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6468m, 31, 300, null, 400 },
                    { 1000, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6614m, 31, 300, null, 450 },
                    { 1001, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6886m, 31, 300, null, 500 },
                    { 1002, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7094m, 31, 300, null, 550 },
                    { 1003, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7284m, 31, 300, null, 600 },
                    { 1004, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6315m, 31, 350, null, 300 },
                    { 1005, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6386m, 31, 350, null, 350 },
                    { 1006, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6678m, 31, 350, null, 400 },
                    { 1007, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6834m, 31, 350, null, 450 },
                    { 1008, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7080m, 31, 350, null, 500 },
                    { 1009, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7285m, 31, 350, null, 550 },
                    { 1010, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7494m, 31, 350, null, 600 },
                    { 1011, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6485m, 31, 400, null, 300 },
                    { 1012, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6645m, 31, 400, null, 350 },
                    { 1013, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6959m, 31, 400, null, 400 },
                    { 1014, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7120m, 31, 400, null, 450 },
                    { 1015, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7594m, 31, 400, null, 500 },
                    { 1016, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7821m, 31, 400, null, 550 },
                    { 1017, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7984m, 31, 400, null, 600 },
                    { 1018, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6746m, 31, 450, null, 300 },
                    { 1019, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6910m, 31, 450, null, 350 },
                    { 1020, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7263m, 31, 450, null, 400 },
                    { 1021, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7430m, 31, 450, null, 450 },
                    { 1022, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7937m, 31, 450, null, 500 },
                    { 1023, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8175m, 31, 450, null, 550 },
                    { 1024, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8596m, 31, 450, null, 600 },
                    { 1025, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7164m, 31, 500, null, 300 },
                    { 1026, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7347m, 31, 500, null, 350 },
                    { 1027, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7744m, 31, 500, null, 400 },
                    { 1028, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7932m, 31, 500, null, 450 },
                    { 1029, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8344m, 31, 500, null, 500 },
                    { 1030, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8740m, 31, 500, null, 550 },
                    { 1031, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7464m, 31, 550, null, 300 },
                    { 1032, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7650m, 31, 550, null, 350 },
                    { 1033, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8084m, 31, 550, null, 400 },
                    { 1034, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8437m, 31, 550, null, 450 },
                    { 1035, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8818m, 31, 550, null, 500 },
                    { 1036, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7768m, 31, 600, null, 300 },
                    { 1037, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7967m, 31, 600, null, 350 },
                    { 1038, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8433m, 31, 600, null, 400 },
                    { 1039, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8873m, 31, 600, null, 450 },
                    { 1040, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9205m, 31, 600, null, 500 },
                    { 1041, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15844m, 32, 312, null, 350 },
                    { 1042, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16175m, 32, 312, null, 400 },
                    { 1043, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16627m, 32, 312, null, 450 },
                    { 1044, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19270m, 32, 312, null, 500 },
                    { 1045, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19732m, 32, 312, null, 550 },
                    { 1046, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20061m, 32, 312, null, 600 },
                    { 1047, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20526m, 32, 312, null, 650 },
                    { 1048, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20849m, 32, 312, null, 700 },
                    { 1049, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16293m, 32, 367, null, 350 },
                    { 1050, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16633m, 32, 367, null, 400 },
                    { 1051, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17099m, 32, 367, null, 450 },
                    { 1052, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19855m, 32, 367, null, 500 },
                    { 1053, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20327m, 32, 367, null, 550 },
                    { 1054, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20671m, 32, 367, null, 600 },
                    { 1055, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21143m, 32, 367, null, 650 },
                    { 1056, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21477m, 32, 367, null, 700 },
                    { 1057, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16980m, 32, 423, null, 350 },
                    { 1058, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17349m, 32, 423, null, 400 },
                    { 1059, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17837m, 32, 423, null, 450 },
                    { 1060, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20788m, 32, 423, null, 500 },
                    { 1061, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21323m, 32, 423, null, 550 },
                    { 1062, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21694m, 32, 423, null, 600 },
                    { 1063, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22230m, 32, 423, null, 650 },
                    { 1064, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22588m, 32, 423, null, 700 },
                    { 1065, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17435m, 32, 479, null, 350 },
                    { 1066, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17809m, 32, 479, null, 400 },
                    { 1067, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18310m, 32, 479, null, 450 },
                    { 1068, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21377m, 32, 479, null, 500 },
                    { 1069, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21925m, 32, 479, null, 550 },
                    { 1070, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22306m, 32, 479, null, 600 },
                    { 1071, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22856m, 32, 479, null, 650 },
                    { 1072, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 23222m, 32, 479, null, 700 },
                    { 1073, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17883m, 32, 534, null, 350 },
                    { 1074, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18268m, 32, 534, null, 400 },
                    { 1075, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18780m, 32, 534, null, 450 },
                    { 1076, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 21966m, 32, 534, null, 500 },
                    { 1077, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22525m, 32, 534, null, 550 },
                    { 1078, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22913m, 32, 534, null, 600 },
                    { 1079, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 23472m, 32, 534, null, 650 },
                    { 1080, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 23846m, 32, 534, null, 700 },
                    { 1081, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18494m, 32, 590, null, 350 },
                    { 1082, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18898m, 32, 590, null, 400 },
                    { 1083, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19456m, 32, 590, null, 450 },
                    { 1084, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 22804m, 32, 590, null, 500 },
                    { 1085, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 23395m, 32, 590, null, 550 },
                    { 1086, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 23808m, 32, 590, null, 600 },
                    { 1087, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 24395m, 32, 590, null, 650 },
                    { 1088, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 24799m, 32, 590, null, 700 },
                    { 1089, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18943m, 32, 646, null, 350 },
                    { 1090, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19361m, 32, 646, null, 400 },
                    { 1091, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19927m, 32, 646, null, 450 },
                    { 1092, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 23395m, 32, 646, null, 500 },
                    { 1093, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 23992m, 32, 646, null, 550 },
                    { 1094, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 24420m, 32, 646, null, 600 },
                    { 1095, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 25018m, 32, 646, null, 650 },
                    { 1096, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 25434m, 32, 646, null, 700 },
                    { 1097, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19392m, 32, 700, null, 350 },
                    { 1098, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 19818m, 32, 700, null, 400 },
                    { 1099, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 20390m, 32, 700, null, 450 },
                    { 1100, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 23980m, 32, 700, null, 500 },
                    { 1101, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 24587m, 32, 700, null, 550 },
                    { 1102, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 25022m, 32, 700, null, 600 },
                    { 1103, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 25633m, 32, 700, null, 650 },
                    { 1104, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 26053m, 32, 700, null, 700 },
                    { 1105, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6410m, 33, 300, null, 300 },
                    { 1106, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6544m, 33, 300, null, 350 },
                    { 1107, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6812m, 33, 300, null, 400 },
                    { 1108, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6962m, 33, 300, null, 450 },
                    { 1109, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7243m, 33, 300, null, 500 },
                    { 1110, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7456m, 33, 300, null, 550 },
                    { 1111, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7653m, 33, 300, null, 600 },
                    { 1112, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6654m, 33, 350, null, 300 },
                    { 1113, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6728m, 33, 350, null, 350 },
                    { 1114, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7029m, 33, 350, null, 400 },
                    { 1115, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7189m, 33, 350, null, 450 },
                    { 1116, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7443m, 33, 350, null, 500 },
                    { 1117, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7654m, 33, 350, null, 550 },
                    { 1118, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7869m, 33, 350, null, 600 },
                    { 1119, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6830m, 33, 400, null, 300 },
                    { 1120, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6995m, 33, 400, null, 350 },
                    { 1121, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7318m, 33, 400, null, 400 },
                    { 1122, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7483m, 33, 400, null, 450 },
                    { 1123, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7972m, 33, 400, null, 500 },
                    { 1124, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8205m, 33, 400, null, 550 },
                    { 1125, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8373m, 33, 400, null, 600 },
                    { 1126, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7099m, 33, 450, null, 300 },
                    { 1127, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7267m, 33, 450, null, 350 },
                    { 1128, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7630m, 33, 450, null, 400 },
                    { 1129, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7803m, 33, 450, null, 450 },
                    { 1130, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8325m, 33, 450, null, 500 },
                    { 1131, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8570m, 33, 450, null, 550 },
                    { 1132, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8920m, 33, 450, null, 600 },
                    { 1133, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7529m, 33, 500, null, 300 },
                    { 1134, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7718m, 33, 500, null, 350 },
                    { 1135, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8126m, 33, 500, null, 400 },
                    { 1136, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8319m, 33, 500, null, 450 },
                    { 1137, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8744m, 33, 500, null, 500 },
                    { 1138, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9047m, 33, 500, null, 550 },
                    { 1139, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9387m, 33, 500, null, 600 },
                    { 1140, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7838m, 33, 550, null, 300 },
                    { 1141, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8028m, 33, 550, null, 350 },
                    { 1142, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8476m, 33, 550, null, 400 },
                    { 1143, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8839m, 33, 550, null, 450 },
                    { 1144, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9231m, 33, 550, null, 500 },
                    { 1145, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9576m, 33, 550, null, 550 },
                    { 1146, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8150m, 33, 600, null, 300 },
                    { 1147, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8356m, 33, 600, null, 350 },
                    { 1148, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8835m, 33, 600, null, 400 },
                    { 1149, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9288m, 33, 600, null, 450 },
                    { 1150, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9615m, 33, 600, null, 500 },
                    { 1151, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4454m, 34, 150, null, 300 },
                    { 1152, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4575m, 34, 150, null, 350 },
                    { 1153, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4783m, 34, 150, null, 400 },
                    { 1154, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4916m, 34, 150, null, 450 },
                    { 1155, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5186m, 34, 150, null, 500 },
                    { 1156, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5332m, 34, 150, null, 550 },
                    { 1157, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5470m, 34, 150, null, 600 },
                    { 1158, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5721m, 34, 150, null, 650 },
                    { 1159, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4614m, 34, 200, null, 300 },
                    { 1160, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4749m, 34, 200, null, 350 },
                    { 1161, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4980m, 34, 200, null, 400 },
                    { 1162, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5126m, 34, 200, null, 450 },
                    { 1163, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5422m, 34, 200, null, 500 },
                    { 1164, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5575m, 34, 200, null, 550 },
                    { 1165, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5728m, 34, 200, null, 600 },
                    { 1166, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6009m, 34, 200, null, 650 },
                    { 1167, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4858m, 34, 250, null, 300 },
                    { 1168, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5003m, 34, 250, null, 350 },
                    { 1169, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5261m, 34, 250, null, 400 },
                    { 1170, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5412m, 34, 250, null, 450 },
                    { 1171, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5689m, 34, 250, null, 500 },
                    { 1172, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5848m, 34, 250, null, 550 },
                    { 1173, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5995m, 34, 250, null, 600 },
                    { 1174, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6311m, 34, 250, null, 650 },
                    { 1175, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5079m, 34, 300, null, 300 },
                    { 1176, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5231m, 34, 300, null, 350 },
                    { 1177, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5527m, 34, 300, null, 400 },
                    { 1178, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5689m, 34, 300, null, 450 },
                    { 1179, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5996m, 34, 300, null, 500 },
                    { 1180, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6173m, 34, 300, null, 550 },
                    { 1181, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6330m, 34, 300, null, 600 },
                    { 1182, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6681m, 34, 300, null, 650 },
                    { 1183, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5197m, 34, 350, null, 300 },
                    { 1184, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5355m, 34, 350, null, 350 },
                    { 1185, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5683m, 34, 350, null, 400 },
                    { 1186, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5850m, 34, 350, null, 450 },
                    { 1187, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6189m, 34, 350, null, 500 },
                    { 1188, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6362m, 34, 350, null, 550 },
                    { 1189, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6532m, 34, 350, null, 600 },
                    { 1190, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6963m, 34, 350, null, 650 },
                    { 1191, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5300m, 34, 400, null, 300 },
                    { 1192, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5473m, 34, 400, null, 350 },
                    { 1193, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5818m, 34, 400, null, 400 },
                    { 1194, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5995m, 34, 400, null, 450 },
                    { 1195, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6512m, 34, 400, null, 500 },
                    { 1196, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6691m, 34, 400, null, 550 },
                    { 1197, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6864m, 34, 400, null, 600 },
                    { 1198, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7271m, 34, 400, null, 650 },
                    { 1199, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5575m, 34, 450, null, 300 },
                    { 1200, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5754m, 34, 450, null, 350 },
                    { 1201, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6137m, 34, 450, null, 400 },
                    { 1202, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6315m, 34, 450, null, 450 },
                    { 1203, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6874m, 34, 450, null, 500 },
                    { 1204, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7065m, 34, 450, null, 550 },
                    { 1205, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7523m, 34, 450, null, 600 },
                    { 1206, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6021m, 34, 500, null, 300 },
                    { 1207, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6216m, 34, 500, null, 350 },
                    { 1208, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6646m, 34, 500, null, 400 },
                    { 1209, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6851m, 34, 500, null, 450 },
                    { 1210, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7307m, 34, 500, null, 500 },
                    { 1211, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3463m, 35, 150, null, 150 },
                    { 1212, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3606m, 35, 150, null, 200 },
                    { 1213, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3782m, 35, 150, null, 250 },
                    { 1214, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3899m, 35, 150, null, 300 },
                    { 1215, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4004m, 35, 150, null, 350 },
                    { 1216, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4185m, 35, 150, null, 400 },
                    { 1217, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4302m, 35, 150, null, 450 },
                    { 1218, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4541m, 35, 150, null, 500 },
                    { 1219, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4707m, 35, 150, null, 550 },
                    { 1220, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4872m, 35, 150, null, 600 },
                    { 1221, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5057m, 35, 150, null, 650 },
                    { 1222, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5232m, 35, 150, null, 700 },
                    { 1223, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3556m, 35, 200, null, 150 },
                    { 1224, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3719m, 35, 200, null, 200 },
                    { 1225, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3915m, 35, 200, null, 250 },
                    { 1226, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4035m, 35, 200, null, 300 },
                    { 1227, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4154m, 35, 200, null, 350 },
                    { 1228, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4357m, 35, 200, null, 400 },
                    { 1229, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4486m, 35, 200, null, 450 },
                    { 1230, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4752m, 35, 200, null, 500 },
                    { 1231, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4930m, 35, 200, null, 550 },
                    { 1232, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5109m, 35, 200, null, 600 },
                    { 1233, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5313m, 35, 200, null, 650 },
                    { 1234, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5500m, 35, 200, null, 700 },
                    { 1235, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3718m, 35, 250, null, 150 },
                    { 1236, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3899m, 35, 250, null, 200 },
                    { 1237, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4123m, 35, 250, null, 250 },
                    { 1238, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4254m, 35, 250, null, 300 },
                    { 1239, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4379m, 35, 250, null, 350 },
                    { 1240, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4604m, 35, 250, null, 400 },
                    { 1241, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4739m, 35, 250, null, 450 },
                    { 1242, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4980m, 35, 250, null, 500 },
                    { 1243, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5167m, 35, 250, null, 550 },
                    { 1244, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5356m, 35, 250, null, 600 },
                    { 1245, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5581m, 35, 250, null, 650 },
                    { 1246, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5780m, 35, 250, null, 700 },
                    { 1247, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3851m, 35, 300, null, 150 },
                    { 1248, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4057m, 35, 300, null, 200 },
                    { 1249, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4308m, 35, 300, null, 250 },
                    { 1250, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4447m, 35, 300, null, 300 },
                    { 1251, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4578m, 35, 300, null, 350 },
                    { 1252, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4836m, 35, 300, null, 400 },
                    { 1253, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4977m, 35, 300, null, 450 },
                    { 1254, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5251m, 35, 300, null, 500 },
                    { 1255, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5458m, 35, 300, null, 550 },
                    { 1256, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5646m, 35, 300, null, 600 },
                    { 1257, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5908m, 35, 300, null, 650 },
                    { 1258, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6122m, 35, 300, null, 700 },
                    { 1259, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4044m, 35, 350, null, 150 },
                    { 1260, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4124m, 35, 350, null, 200 },
                    { 1261, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4447m, 35, 350, null, 250 },
                    { 1262, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4661m, 35, 350, null, 300 },
                    { 1263, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4737m, 35, 350, null, 350 },
                    { 1264, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5022m, 35, 350, null, 400 },
                    { 1265, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5177m, 35, 350, null, 450 },
                    { 1266, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5419m, 35, 350, null, 500 },
                    { 1267, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5623m, 35, 350, null, 550 },
                    { 1268, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5831m, 35, 350, null, 600 },
                    { 1269, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6399m, 35, 350, null, 650 },
                    { 1270, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6630m, 35, 350, null, 700 },
                    { 1271, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4237m, 35, 400, null, 150 },
                    { 1272, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4346m, 35, 400, null, 200 },
                    { 1273, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4662m, 35, 400, null, 250 },
                    { 1274, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4811m, 35, 400, null, 300 },
                    { 1275, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4967m, 35, 400, null, 350 },
                    { 1276, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5281m, 35, 400, null, 400 },
                    { 1277, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5440m, 35, 400, null, 450 },
                    { 1278, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5908m, 35, 400, null, 500 },
                    { 1279, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6135m, 35, 400, null, 550 },
                    { 1280, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6296m, 35, 400, null, 600 },
                    { 1281, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6673m, 35, 400, null, 650 },
                    { 1282, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6984m, 35, 400, null, 700 },
                    { 1283, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4411m, 35, 450, null, 150 },
                    { 1284, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4544m, 35, 450, null, 200 },
                    { 1285, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4893m, 35, 450, null, 250 },
                    { 1286, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5053m, 35, 450, null, 300 },
                    { 1287, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5214m, 35, 450, null, 350 },
                    { 1288, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5562m, 35, 450, null, 400 },
                    { 1289, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5730m, 35, 450, null, 450 },
                    { 1290, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6230m, 35, 450, null, 500 },
                    { 1291, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6467m, 35, 450, null, 550 },
                    { 1292, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6881m, 35, 450, null, 600 },
                    { 1293, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7269m, 35, 450, null, 650 },
                    { 1294, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7598m, 35, 450, null, 700 },
                    { 1295, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4707m, 35, 500, null, 150 },
                    { 1296, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4879m, 35, 500, null, 200 },
                    { 1297, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5268m, 35, 500, null, 250 },
                    { 1298, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5440m, 35, 500, null, 300 },
                    { 1299, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5620m, 35, 500, null, 350 },
                    { 1300, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6012m, 35, 500, null, 400 },
                    { 1301, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6198m, 35, 500, null, 450 },
                    { 1302, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6611m, 35, 500, null, 500 },
                    { 1303, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7000m, 35, 500, null, 550 },
                    { 1304, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7186m, 35, 500, null, 600 },
                    { 1305, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7579m, 35, 500, null, 650 },
                    { 1306, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4900m, 35, 550, null, 150 },
                    { 1307, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5100m, 35, 550, null, 200 },
                    { 1308, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5530m, 35, 550, null, 250 },
                    { 1309, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5715m, 35, 550, null, 300 },
                    { 1310, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5900m, 35, 550, null, 350 },
                    { 1311, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6330m, 35, 550, null, 400 },
                    { 1312, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6679m, 35, 550, null, 450 },
                    { 1313, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7057m, 35, 550, null, 500 },
                    { 1314, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7325m, 35, 550, null, 550 },
                    { 1315, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7489m, 35, 550, null, 600 },
                    { 1316, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5109m, 35, 600, null, 150 },
                    { 1317, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5342m, 35, 600, null, 200 },
                    { 1318, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5800m, 35, 600, null, 250 },
                    { 1319, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5993m, 35, 600, null, 300 },
                    { 1320, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6187m, 35, 600, null, 350 },
                    { 1321, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6650m, 35, 600, null, 400 },
                    { 1322, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7089m, 35, 600, null, 450 },
                    { 1323, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7416m, 35, 600, null, 500 },
                    { 1324, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7636m, 35, 600, null, 550 },
                    { 1325, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7865m, 35, 600, null, 600 },
                    { 1326, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5204m, 35, 650, null, 150 },
                    { 1327, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5457m, 35, 650, null, 200 },
                    { 1328, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5944m, 35, 650, null, 250 },
                    { 1329, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6140m, 35, 650, null, 300 },
                    { 1330, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6340m, 35, 650, null, 350 },
                    { 1331, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6824m, 35, 650, null, 400 },
                    { 1332, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7303m, 35, 650, null, 450 },
                    { 1333, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7649m, 35, 650, null, 500 },
                    { 1334, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7984m, 35, 650, null, 550 },
                    { 1335, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5478m, 35, 700, null, 150 },
                    { 1336, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5758m, 35, 700, null, 200 },
                    { 1337, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6278m, 35, 700, null, 250 },
                    { 1338, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6495m, 35, 700, null, 300 },
                    { 1339, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6695m, 35, 700, null, 350 },
                    { 1340, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7193m, 35, 700, null, 400 },
                    { 1341, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7546m, 35, 700, null, 450 },
                    { 1342, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7898m, 35, 700, null, 500 },
                    { 1343, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1623m, 36, 150, null, 150 },
                    { 1344, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1667m, 36, 150, null, 200 },
                    { 1345, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1743m, 36, 150, null, 250 },
                    { 1346, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1821m, 36, 150, null, 300 },
                    { 1347, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1898m, 36, 150, null, 350 },
                    { 1348, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1987m, 36, 150, null, 400 },
                    { 1349, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2076m, 36, 150, null, 450 },
                    { 1350, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2157m, 36, 150, null, 500 },
                    { 1351, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2232m, 36, 150, null, 550 },
                    { 1352, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2329m, 36, 150, null, 600 },
                    { 1353, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1689m, 36, 200, null, 150 },
                    { 1354, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1743m, 36, 200, null, 200 },
                    { 1355, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1828m, 36, 200, null, 250 },
                    { 1356, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1917m, 36, 200, null, 300 },
                    { 1357, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2001m, 36, 200, null, 350 },
                    { 1358, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2132m, 36, 200, null, 400 },
                    { 1359, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2283m, 36, 200, null, 450 },
                    { 1360, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2373m, 36, 200, null, 500 },
                    { 1361, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2467m, 36, 200, null, 550 },
                    { 1362, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2570m, 36, 200, null, 600 },
                    { 1363, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1743m, 36, 250, null, 150 },
                    { 1364, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1804m, 36, 250, null, 200 },
                    { 1365, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1898m, 36, 250, null, 250 },
                    { 1366, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2001m, 36, 250, null, 300 },
                    { 1367, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2112m, 36, 250, null, 350 },
                    { 1368, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2226m, 36, 250, null, 400 },
                    { 1369, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2400m, 36, 250, null, 450 },
                    { 1370, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2502m, 36, 250, null, 500 },
                    { 1371, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2603m, 36, 250, null, 550 },
                    { 1372, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2712m, 36, 250, null, 600 },
                    { 1373, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1809m, 36, 300, null, 150 },
                    { 1374, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1887m, 36, 300, null, 200 },
                    { 1375, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1984m, 36, 300, null, 250 },
                    { 1376, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2132m, 36, 300, null, 300 },
                    { 1377, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2289m, 36, 300, null, 350 },
                    { 1378, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2454m, 36, 300, null, 400 },
                    { 1379, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2594m, 36, 300, null, 450 },
                    { 1380, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2716m, 36, 300, null, 500 },
                    { 1381, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2809m, 36, 300, null, 550 },
                    { 1382, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2934m, 36, 300, null, 600 },
                    { 1383, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1855m, 36, 350, null, 150 },
                    { 1384, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1950m, 36, 350, null, 200 },
                    { 1385, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2084m, 36, 350, null, 250 },
                    { 1386, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2271m, 36, 350, null, 300 },
                    { 1387, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2486m, 36, 350, null, 350 },
                    { 1388, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2684m, 36, 350, null, 400 },
                    { 1389, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2840m, 36, 350, null, 450 },
                    { 1390, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2971m, 36, 350, null, 500 },
                    { 1391, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3089m, 36, 350, null, 550 },
                    { 1392, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3293m, 36, 350, null, 600 },
                    { 1393, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1997m, 36, 400, null, 150 },
                    { 1394, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2094m, 36, 400, null, 200 },
                    { 1395, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2211m, 36, 400, null, 250 },
                    { 1396, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2411m, 36, 400, null, 300 },
                    { 1397, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2635m, 36, 400, null, 350 },
                    { 1398, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2841m, 36, 400, null, 400 },
                    { 1399, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2957m, 36, 400, null, 450 },
                    { 1400, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3114m, 36, 400, null, 500 },
                    { 1401, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3243m, 36, 400, null, 550 },
                    { 1402, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3469m, 36, 400, null, 600 },
                    { 1403, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2076m, 36, 450, null, 150 },
                    { 1404, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2189m, 36, 450, null, 200 },
                    { 1405, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2315m, 36, 450, null, 250 },
                    { 1406, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2552m, 36, 450, null, 300 },
                    { 1407, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2769m, 36, 450, null, 350 },
                    { 1408, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3006m, 36, 450, null, 400 },
                    { 1409, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3132m, 36, 450, null, 450 },
                    { 1410, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3317m, 36, 450, null, 500 },
                    { 1411, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3405m, 36, 450, null, 550 },
                    { 1412, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3650m, 36, 450, null, 600 },
                    { 1413, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2220m, 36, 500, null, 150 },
                    { 1414, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2335m, 36, 500, null, 200 },
                    { 1415, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2478m, 36, 500, null, 250 },
                    { 1416, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2650m, 36, 500, null, 300 },
                    { 1417, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2823m, 36, 500, null, 350 },
                    { 1418, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3088m, 36, 500, null, 400 },
                    { 1419, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2278m, 36, 550, null, 150 },
                    { 1420, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2413m, 36, 550, null, 200 },
                    { 1421, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2562m, 36, 550, null, 250 },
                    { 1422, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2745m, 36, 550, null, 300 },
                    { 1423, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2896m, 36, 550, null, 350 },
                    { 1424, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3161m, 36, 550, null, 400 },
                    { 1425, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2335m, 36, 600, null, 150 },
                    { 1426, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2478m, 36, 600, null, 200 },
                    { 1427, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2646m, 36, 600, null, 250 },
                    { 1428, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2832m, 36, 600, null, 300 },
                    { 1429, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3028m, 36, 600, null, 350 },
                    { 1430, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3239m, 36, 600, null, 400 },
                    { 1431, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2477m, 37, 150, null, 150 },
                    { 1432, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2517m, 37, 150, null, 200 },
                    { 1433, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2598m, 37, 150, null, 250 },
                    { 1434, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2671m, 37, 150, null, 300 },
                    { 1435, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2752m, 37, 150, null, 350 },
                    { 1436, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2842m, 37, 150, null, 400 },
                    { 1437, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2930m, 37, 150, null, 450 },
                    { 1438, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3011m, 37, 150, null, 500 },
                    { 1439, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3085m, 37, 150, null, 550 },
                    { 1440, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3186m, 37, 150, null, 600 },
                    { 1441, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2553m, 37, 200, null, 150 },
                    { 1442, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2610m, 37, 200, null, 200 },
                    { 1443, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2692m, 37, 200, null, 250 },
                    { 1444, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2784m, 37, 200, null, 300 },
                    { 1445, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2866m, 37, 200, null, 350 },
                    { 1446, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2998m, 37, 200, null, 400 },
                    { 1447, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3150m, 37, 200, null, 450 },
                    { 1448, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3239m, 37, 200, null, 500 },
                    { 1449, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3335m, 37, 200, null, 550 },
                    { 1450, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3436m, 37, 200, null, 600 },
                    { 1451, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2624m, 37, 250, null, 150 },
                    { 1452, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2686m, 37, 250, null, 200 },
                    { 1453, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2782m, 37, 250, null, 250 },
                    { 1454, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2881m, 37, 250, null, 300 },
                    { 1455, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2992m, 37, 250, null, 350 },
                    { 1456, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3105m, 37, 250, null, 400 },
                    { 1457, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3279m, 37, 250, null, 450 },
                    { 1458, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3380m, 37, 250, null, 500 },
                    { 1459, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3482m, 37, 250, null, 550 },
                    { 1460, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3595m, 37, 250, null, 600 },
                    { 1461, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2709m, 37, 300, null, 150 },
                    { 1462, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2784m, 37, 300, null, 200 },
                    { 1463, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2884m, 37, 300, null, 250 },
                    { 1464, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3030m, 37, 300, null, 300 },
                    { 1465, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3188m, 37, 300, null, 350 },
                    { 1466, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3353m, 37, 300, null, 400 },
                    { 1467, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3489m, 37, 300, null, 450 },
                    { 1468, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3615m, 37, 300, null, 500 },
                    { 1469, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3708m, 37, 300, null, 550 },
                    { 1470, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3833m, 37, 300, null, 600 },
                    { 1471, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2772m, 37, 350, null, 150 },
                    { 1472, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2868m, 37, 350, null, 200 },
                    { 1473, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3005m, 37, 350, null, 250 },
                    { 1474, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3188m, 37, 350, null, 300 },
                    { 1475, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3407m, 37, 350, null, 350 },
                    { 1476, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3605m, 37, 350, null, 400 },
                    { 1477, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3757m, 37, 350, null, 450 },
                    { 1478, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3892m, 37, 350, null, 500 },
                    { 1479, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4012m, 37, 350, null, 550 },
                    { 1480, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4216m, 37, 350, null, 600 },
                    { 1481, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2936m, 37, 400, null, 150 },
                    { 1482, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3035m, 37, 400, null, 200 },
                    { 1483, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3153m, 37, 400, null, 250 },
                    { 1484, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3353m, 37, 400, null, 300 },
                    { 1485, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3573m, 37, 400, null, 350 },
                    { 1486, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3780m, 37, 400, null, 400 },
                    { 1487, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3898m, 37, 400, null, 450 },
                    { 1488, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4054m, 37, 400, null, 500 },
                    { 1489, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4186m, 37, 400, null, 550 },
                    { 1490, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4409m, 37, 400, null, 600 },
                    { 1491, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3100m, 37, 450, null, 150 },
                    { 1492, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3201m, 37, 450, null, 200 },
                    { 1493, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3313m, 37, 450, null, 250 },
                    { 1494, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3520m, 37, 450, null, 300 },
                    { 1495, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3753m, 37, 450, null, 350 },
                    { 1496, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3966m, 37, 450, null, 400 },
                    { 1497, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4126m, 37, 450, null, 450 },
                    { 1498, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4320m, 37, 450, null, 500 },
                    { 1499, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4467m, 37, 450, null, 550 },
                    { 1500, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4697m, 37, 450, null, 600 },
                    { 1501, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3965m, 38, 150, null, 150 },
                    { 1502, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4112m, 38, 150, null, 200 },
                    { 1503, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4292m, 38, 150, null, 250 },
                    { 1504, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4413m, 38, 150, null, 300 },
                    { 1505, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4522m, 38, 150, null, 350 },
                    { 1506, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4707m, 38, 150, null, 400 },
                    { 1507, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4828m, 38, 150, null, 450 },
                    { 1508, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5074m, 38, 150, null, 500 },
                    { 1509, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5244m, 38, 150, null, 550 },
                    { 1510, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5414m, 38, 150, null, 600 },
                    { 1511, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4075m, 38, 200, null, 150 },
                    { 1512, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4241m, 38, 200, null, 200 },
                    { 1513, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4444m, 38, 200, null, 250 },
                    { 1514, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4567m, 38, 200, null, 300 },
                    { 1515, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4690m, 38, 200, null, 350 },
                    { 1516, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4899m, 38, 200, null, 400 },
                    { 1517, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5031m, 38, 200, null, 450 },
                    { 1518, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5304m, 38, 200, null, 500 },
                    { 1519, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5488m, 38, 200, null, 550 },
                    { 1520, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5672m, 38, 200, null, 600 },
                    { 1521, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4253m, 38, 250, null, 150 },
                    { 1522, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4439m, 38, 250, null, 200 },
                    { 1523, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4671m, 38, 250, null, 250 },
                    { 1524, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4804m, 38, 250, null, 300 },
                    { 1525, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4934m, 38, 250, null, 350 },
                    { 1526, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5165m, 38, 250, null, 400 },
                    { 1527, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5304m, 38, 250, null, 450 },
                    { 1528, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5553m, 38, 250, null, 500 },
                    { 1529, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5744m, 38, 250, null, 550 },
                    { 1530, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5939m, 38, 250, null, 600 },
                    { 1531, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4407m, 38, 300, null, 150 },
                    { 1532, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4618m, 38, 300, null, 200 },
                    { 1533, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4876m, 38, 300, null, 250 },
                    { 1534, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5020m, 38, 300, null, 300 },
                    { 1535, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5154m, 38, 300, null, 350 },
                    { 1536, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5419m, 38, 300, null, 400 },
                    { 1537, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5565m, 38, 300, null, 450 },
                    { 1538, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5847m, 38, 300, null, 500 },
                    { 1539, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6060m, 38, 300, null, 550 },
                    { 1540, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6253m, 38, 300, null, 600 },
                    { 1541, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4629m, 38, 350, null, 150 },
                    { 1542, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4711m, 38, 350, null, 200 },
                    { 1543, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5044m, 38, 350, null, 250 },
                    { 1544, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5263m, 38, 350, null, 300 },
                    { 1545, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5342m, 38, 350, null, 350 },
                    { 1546, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5635m, 38, 350, null, 400 },
                    { 1547, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5794m, 38, 350, null, 450 },
                    { 1548, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6043m, 38, 350, null, 500 },
                    { 1549, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6253m, 38, 350, null, 550 },
                    { 1550, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6468m, 38, 350, null, 600 },
                    { 1551, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4848m, 38, 400, null, 150 },
                    { 1552, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4960m, 38, 400, null, 200 },
                    { 1553, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5284m, 38, 400, null, 250 },
                    { 1554, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5438m, 38, 400, null, 300 },
                    { 1555, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5598m, 38, 400, null, 350 },
                    { 1556, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5921m, 38, 400, null, 400 },
                    { 1557, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6085m, 38, 400, null, 450 },
                    { 1558, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6566m, 38, 400, null, 500 },
                    { 1559, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6801m, 38, 400, null, 550 },
                    { 1560, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6966m, 38, 400, null, 600 },
                    { 1561, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5045m, 38, 450, null, 150 },
                    { 1562, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5181m, 38, 450, null, 200 },
                    { 1563, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5540m, 38, 450, null, 250 },
                    { 1564, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5705m, 38, 450, null, 300 },
                    { 1565, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5871m, 38, 450, null, 350 },
                    { 1566, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6229m, 38, 450, null, 400 },
                    { 1567, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6401m, 38, 450, null, 450 },
                    { 1568, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6917m, 38, 450, null, 500 },
                    { 1569, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7159m, 38, 450, null, 550 },
                    { 1570, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7586m, 38, 450, null, 600 },
                    { 1571, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5378m, 38, 500, null, 150 },
                    { 1572, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5555m, 38, 500, null, 200 },
                    { 1573, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5955m, 38, 500, null, 250 },
                    { 1574, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6132m, 38, 500, null, 300 },
                    { 1575, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6318m, 38, 500, null, 350 },
                    { 1576, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6721m, 38, 500, null, 400 },
                    { 1577, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6912m, 38, 500, null, 450 },
                    { 1578, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7336m, 38, 500, null, 500 },
                    { 1579, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7737m, 38, 500, null, 550 },
                    { 1580, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7936m, 38, 500, null, 600 },
                    { 1581, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5595m, 38, 550, null, 150 },
                    { 1582, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5801m, 38, 550, null, 200 },
                    { 1583, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6243m, 38, 550, null, 250 },
                    { 1584, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6435m, 38, 550, null, 300 },
                    { 1585, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6624m, 38, 550, null, 350 },
                    { 1586, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7067m, 38, 550, null, 400 },
                    { 1587, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7426m, 38, 550, null, 450 },
                    { 1588, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7814m, 38, 550, null, 500 },
                    { 1589, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8093m, 38, 550, null, 550 },
                    { 1590, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5715m, 38, 600, null, 150 },
                    { 1591, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5955m, 38, 600, null, 200 },
                    { 1592, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6426m, 38, 600, null, 250 },
                    { 1593, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6744m, 38, 600, null, 300 },
                    { 1594, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6945m, 38, 600, null, 350 },
                    { 1595, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7421m, 38, 600, null, 400 },
                    { 1596, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7872m, 38, 600, null, 450 },
                    { 1597, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8209m, 38, 600, null, 500 },
                    { 1598, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2477m, 39, 150, null, 150 },
                    { 1599, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2517m, 39, 150, null, 200 },
                    { 1600, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2598m, 39, 150, null, 250 },
                    { 1601, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2671m, 39, 150, null, 300 },
                    { 1602, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2752m, 39, 150, null, 350 },
                    { 1603, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2842m, 39, 150, null, 400 },
                    { 1604, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2930m, 39, 150, null, 450 },
                    { 1605, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2553m, 39, 200, null, 150 },
                    { 1606, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2610m, 39, 200, null, 200 },
                    { 1607, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2692m, 39, 200, null, 250 },
                    { 1608, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2784m, 39, 200, null, 300 },
                    { 1609, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2866m, 39, 200, null, 350 },
                    { 1610, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2998m, 39, 200, null, 400 },
                    { 1611, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3150m, 39, 200, null, 450 },
                    { 1612, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2624m, 39, 250, null, 150 },
                    { 1613, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2686m, 39, 250, null, 200 },
                    { 1614, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2782m, 39, 250, null, 250 },
                    { 1615, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2881m, 39, 250, null, 300 },
                    { 1616, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2992m, 39, 250, null, 350 },
                    { 1617, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3105m, 39, 250, null, 400 },
                    { 1618, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3279m, 39, 250, null, 450 },
                    { 1619, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2709m, 39, 300, null, 150 },
                    { 1620, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2784m, 39, 300, null, 200 },
                    { 1621, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2884m, 39, 300, null, 250 },
                    { 1622, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3030m, 39, 300, null, 300 },
                    { 1623, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3188m, 39, 300, null, 350 },
                    { 1624, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3353m, 39, 300, null, 400 },
                    { 1625, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3489m, 39, 300, null, 450 },
                    { 1626, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2772m, 39, 350, null, 150 },
                    { 1627, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2868m, 39, 350, null, 200 },
                    { 1628, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3005m, 39, 350, null, 250 },
                    { 1629, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3188m, 39, 350, null, 300 },
                    { 1630, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3407m, 39, 350, null, 350 },
                    { 1631, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3605m, 39, 350, null, 400 },
                    { 1632, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3757m, 39, 350, null, 450 },
                    { 1633, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2936m, 39, 400, null, 150 },
                    { 1634, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3035m, 39, 400, null, 200 },
                    { 1635, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3153m, 39, 400, null, 250 },
                    { 1636, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3353m, 39, 400, null, 300 },
                    { 1637, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3573m, 39, 400, null, 350 },
                    { 1638, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3780m, 39, 400, null, 400 },
                    { 1639, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3898m, 39, 400, null, 450 },
                    { 1640, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1344m, 40, 120, null, 100 },
                    { 1641, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1442m, 40, 120, null, 150 },
                    { 1642, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1542m, 40, 120, null, 200 },
                    { 1643, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1638m, 40, 120, null, 250 },
                    { 1644, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1737m, 40, 120, null, 300 },
                    { 1645, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1836m, 40, 120, null, 350 },
                    { 1646, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1935m, 40, 120, null, 400 },
                    { 1647, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2137m, 40, 120, null, 450 },
                    { 1648, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1403m, 40, 160, null, 100 },
                    { 1649, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1515m, 40, 160, null, 150 },
                    { 1650, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1627m, 40, 160, null, 200 },
                    { 1651, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1740m, 40, 160, null, 250 },
                    { 1652, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1851m, 40, 160, null, 300 },
                    { 1653, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1964m, 40, 160, null, 350 },
                    { 1654, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2080m, 40, 160, null, 400 },
                    { 1655, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2297m, 40, 160, null, 450 },
                    { 1656, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1489m, 40, 200, null, 100 },
                    { 1657, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1611m, 40, 200, null, 150 },
                    { 1658, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1735m, 40, 200, null, 200 },
                    { 1659, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1856m, 40, 200, null, 250 },
                    { 1660, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1977m, 40, 200, null, 300 },
                    { 1661, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2099m, 40, 200, null, 350 },
                    { 1662, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2219m, 40, 200, null, 400 },
                    { 1663, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2445m, 40, 200, null, 450 },
                    { 1664, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1591m, 40, 250, null, 100 },
                    { 1665, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1722m, 40, 250, null, 150 },
                    { 1666, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1857m, 40, 250, null, 200 },
                    { 1667, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1986m, 40, 250, null, 250 },
                    { 1668, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2119m, 40, 250, null, 300 },
                    { 1669, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2251m, 40, 250, null, 350 },
                    { 1670, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2387m, 40, 250, null, 400 },
                    { 1671, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2623m, 40, 250, null, 450 },
                    { 1672, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1684m, 40, 300, null, 100 },
                    { 1673, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1831m, 40, 300, null, 150 },
                    { 1674, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1977m, 40, 300, null, 200 },
                    { 1675, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2120m, 40, 300, null, 250 },
                    { 1676, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2271m, 40, 300, null, 300 },
                    { 1677, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2413m, 40, 300, null, 350 },
                    { 1678, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2559m, 40, 300, null, 400 },
                    { 1679, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2808m, 40, 300, null, 450 },
                    { 1680, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1785m, 40, 350, null, 100 },
                    { 1681, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1949m, 40, 350, null, 150 },
                    { 1682, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2111m, 40, 350, null, 200 },
                    { 1683, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2274m, 40, 350, null, 250 },
                    { 1684, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2435m, 40, 350, null, 300 },
                    { 1685, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1895m, 40, 400, null, 100 },
                    { 1686, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2065m, 40, 400, null, 150 },
                    { 1687, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2237m, 40, 400, null, 200 },
                    { 1688, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2407m, 40, 400, null, 250 },
                    { 1689, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2581m, 40, 400, null, 300 },
                    { 1690, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1385m, 41, 120, null, 100 },
                    { 1691, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1504m, 41, 120, null, 150 },
                    { 1692, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1621m, 41, 120, null, 200 },
                    { 1693, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1740m, 41, 120, null, 250 },
                    { 1694, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1858m, 41, 120, null, 300 },
                    { 1695, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1979m, 41, 120, null, 350 },
                    { 1696, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2097m, 41, 120, null, 400 },
                    { 1697, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2215m, 41, 120, null, 450 },
                    { 1698, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2332m, 41, 120, null, 500 },
                    { 1699, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2449m, 41, 120, null, 550 },
                    { 1700, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2569m, 41, 120, null, 600 },
                    { 1701, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1444m, 41, 160, null, 100 },
                    { 1702, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1578m, 41, 160, null, 150 },
                    { 1703, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1709m, 41, 160, null, 200 },
                    { 1704, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1840m, 41, 160, null, 250 },
                    { 1705, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1972m, 41, 160, null, 300 },
                    { 1706, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2105m, 41, 160, null, 350 },
                    { 1707, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2240m, 41, 160, null, 400 },
                    { 1708, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2371m, 41, 160, null, 450 },
                    { 1709, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2504m, 41, 160, null, 500 },
                    { 1710, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2635m, 41, 160, null, 550 },
                    { 1711, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2768m, 41, 160, null, 600 },
                    { 1712, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1531m, 41, 200, null, 100 },
                    { 1713, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1673m, 41, 200, null, 150 },
                    { 1714, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1815m, 41, 200, null, 200 },
                    { 1715, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1956m, 41, 200, null, 250 },
                    { 1716, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2098m, 41, 200, null, 300 },
                    { 1717, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2240m, 41, 200, null, 350 },
                    { 1718, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2381m, 41, 200, null, 400 },
                    { 1719, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2519m, 41, 200, null, 450 },
                    { 1720, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2664m, 41, 200, null, 500 },
                    { 1721, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2804m, 41, 200, null, 550 },
                    { 1722, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2946m, 41, 200, null, 600 },
                    { 1723, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1633m, 41, 250, null, 100 },
                    { 1724, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1783m, 41, 250, null, 150 },
                    { 1725, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1938m, 41, 250, null, 200 },
                    { 1726, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2089m, 41, 250, null, 250 },
                    { 1727, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2241m, 41, 250, null, 300 },
                    { 1728, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2393m, 41, 250, null, 350 },
                    { 1729, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2549m, 41, 250, null, 400 },
                    { 1730, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2700m, 41, 250, null, 450 },
                    { 1731, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2850m, 41, 250, null, 500 },
                    { 1732, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3005m, 41, 250, null, 550 },
                    { 1733, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3157m, 41, 250, null, 600 },
                    { 1734, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1725m, 41, 300, null, 100 },
                    { 1735, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1892m, 41, 300, null, 150 },
                    { 1736, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2057m, 41, 300, null, 200 },
                    { 1737, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2223m, 41, 300, null, 250 },
                    { 1738, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2389m, 41, 300, null, 300 },
                    { 1739, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2554m, 41, 300, null, 350 },
                    { 1740, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2719m, 41, 300, null, 400 },
                    { 1741, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2886m, 41, 300, null, 450 },
                    { 1742, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3050m, 41, 300, null, 500 },
                    { 1743, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3216m, 41, 300, null, 550 },
                    { 1744, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3381m, 41, 300, null, 600 },
                    { 1745, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1827m, 41, 350, null, 100 },
                    { 1746, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2008m, 41, 350, null, 150 },
                    { 1747, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2191m, 41, 350, null, 200 },
                    { 1748, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2372m, 41, 350, null, 250 },
                    { 1749, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2555m, 41, 350, null, 300 },
                    { 1750, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2738m, 41, 350, null, 350 },
                    { 1751, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2920m, 41, 350, null, 400 },
                    { 1752, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3100m, 41, 350, null, 450 },
                    { 1753, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3282m, 41, 350, null, 500 },
                    { 1754, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3464m, 41, 350, null, 550 },
                    { 1755, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3645m, 41, 350, null, 600 },
                    { 1756, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1935m, 41, 400, null, 100 },
                    { 1757, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2125m, 41, 400, null, 150 },
                    { 1758, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2317m, 41, 400, null, 200 },
                    { 1759, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2509m, 41, 400, null, 250 },
                    { 1760, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2702m, 41, 400, null, 300 },
                    { 1761, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2894m, 41, 400, null, 350 },
                    { 1762, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3084m, 41, 400, null, 400 },
                    { 1763, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3277m, 41, 400, null, 450 },
                    { 1764, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3467m, 41, 400, null, 500 },
                    { 1765, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3659m, 41, 400, null, 550 },
                    { 1766, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1621m, 42, 150, null, 150 },
                    { 1767, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1667m, 42, 150, null, 200 },
                    { 1768, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1743m, 42, 150, null, 250 },
                    { 1769, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1821m, 42, 150, null, 300 },
                    { 1770, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1898m, 42, 150, null, 350 },
                    { 1771, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1987m, 42, 150, null, 400 },
                    { 1772, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2076m, 42, 150, null, 450 },
                    { 1773, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2157m, 42, 150, null, 500 },
                    { 1774, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2232m, 42, 150, null, 550 },
                    { 1775, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2329m, 42, 150, null, 600 },
                    { 1776, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1689m, 42, 200, null, 150 },
                    { 1777, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1743m, 42, 200, null, 200 },
                    { 1778, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1828m, 42, 200, null, 250 },
                    { 1779, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1917m, 42, 200, null, 300 },
                    { 1780, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2001m, 42, 200, null, 350 },
                    { 1781, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2132m, 42, 200, null, 400 },
                    { 1782, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2283m, 42, 200, null, 450 },
                    { 1783, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2373m, 42, 200, null, 500 },
                    { 1784, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2467m, 42, 200, null, 550 },
                    { 1785, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2570m, 42, 200, null, 600 },
                    { 1786, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1743m, 42, 250, null, 150 },
                    { 1787, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1804m, 42, 250, null, 200 },
                    { 1788, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1898m, 42, 250, null, 250 },
                    { 1789, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2001m, 42, 250, null, 300 },
                    { 1790, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2112m, 42, 250, null, 350 },
                    { 1791, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2226m, 42, 250, null, 400 },
                    { 1792, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2400m, 42, 250, null, 450 },
                    { 1793, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2502m, 42, 250, null, 500 },
                    { 1794, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2603m, 42, 250, null, 550 },
                    { 1795, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2712m, 42, 250, null, 600 },
                    { 1796, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1809m, 42, 300, null, 150 },
                    { 1797, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1887m, 42, 300, null, 200 },
                    { 1798, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1984m, 42, 300, null, 250 },
                    { 1799, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2132m, 42, 300, null, 300 },
                    { 1800, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2289m, 42, 300, null, 350 },
                    { 1801, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2454m, 42, 300, null, 400 },
                    { 1802, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2594m, 42, 300, null, 450 },
                    { 1803, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2716m, 42, 300, null, 500 },
                    { 1804, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2809m, 42, 300, null, 550 },
                    { 1805, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2934m, 42, 300, null, 600 },
                    { 1806, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1855m, 42, 350, null, 150 },
                    { 1807, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1950m, 42, 350, null, 200 },
                    { 1808, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2084m, 42, 350, null, 250 },
                    { 1809, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2271m, 42, 350, null, 300 },
                    { 1810, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2486m, 42, 350, null, 350 },
                    { 1811, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2684m, 42, 350, null, 400 },
                    { 1812, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2840m, 42, 350, null, 450 },
                    { 1813, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2971m, 42, 350, null, 500 },
                    { 1814, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3089m, 42, 350, null, 550 },
                    { 1815, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3293m, 42, 350, null, 600 },
                    { 1816, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1997m, 42, 400, null, 150 },
                    { 1817, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2094m, 42, 400, null, 200 },
                    { 1818, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2211m, 42, 400, null, 250 },
                    { 1819, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2411m, 42, 400, null, 300 },
                    { 1820, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2635m, 42, 400, null, 350 },
                    { 1821, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2841m, 42, 400, null, 400 },
                    { 1822, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2957m, 42, 400, null, 450 },
                    { 1823, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3114m, 42, 400, null, 500 },
                    { 1824, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3243m, 42, 400, null, 550 },
                    { 1825, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2076m, 42, 450, null, 150 },
                    { 1826, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2189m, 42, 450, null, 200 },
                    { 1827, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2315m, 42, 450, null, 250 },
                    { 1828, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2552m, 42, 450, null, 300 },
                    { 1829, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2769m, 42, 450, null, 350 },
                    { 1830, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3006m, 42, 450, null, 400 },
                    { 1831, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3132m, 42, 450, null, 450 },
                    { 1832, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3317m, 42, 450, null, 500 },
                    { 1833, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2220m, 42, 500, null, 150 },
                    { 1834, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2335m, 42, 500, null, 200 },
                    { 1835, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2478m, 42, 500, null, 250 },
                    { 1836, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2650m, 42, 500, null, 300 },
                    { 1837, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2823m, 42, 500, null, 350 },
                    { 1838, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3088m, 42, 500, null, 400 },
                    { 1839, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2278m, 42, 550, null, 150 },
                    { 1840, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2413m, 42, 550, null, 200 },
                    { 1841, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2562m, 42, 550, null, 250 },
                    { 1842, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2745m, 42, 550, null, 300 },
                    { 1843, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2896m, 42, 550, null, 350 },
                    { 1844, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3161m, 42, 550, null, 400 },
                    { 1845, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2335m, 42, 600, null, 150 },
                    { 1846, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2478m, 42, 600, null, 200 },
                    { 1847, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2646m, 42, 600, null, 250 },
                    { 1848, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2832m, 42, 600, null, 300 },
                    { 1849, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3028m, 42, 600, null, 350 },
                    { 1850, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3239m, 42, 600, null, 400 },
                    { 1851, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2477m, 43, 150, null, 150 },
                    { 1852, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2517m, 43, 150, null, 200 },
                    { 1853, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2598m, 43, 150, null, 250 },
                    { 1854, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2671m, 43, 150, null, 300 },
                    { 1855, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2752m, 43, 150, null, 350 },
                    { 1856, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2842m, 43, 150, null, 400 },
                    { 1857, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2930m, 43, 150, null, 450 },
                    { 1858, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3011m, 43, 150, null, 500 },
                    { 1859, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3085m, 43, 150, null, 550 },
                    { 1860, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3186m, 43, 150, null, 600 },
                    { 1861, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2553m, 43, 200, null, 150 },
                    { 1862, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2610m, 43, 200, null, 200 },
                    { 1863, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2692m, 43, 200, null, 250 },
                    { 1864, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2784m, 43, 200, null, 300 },
                    { 1865, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2866m, 43, 200, null, 350 },
                    { 1866, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2998m, 43, 200, null, 400 },
                    { 1867, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3150m, 43, 200, null, 450 },
                    { 1868, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3239m, 43, 200, null, 500 },
                    { 1869, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3335m, 43, 200, null, 550 },
                    { 1870, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3436m, 43, 200, null, 600 },
                    { 1871, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2624m, 43, 250, null, 150 },
                    { 1872, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2686m, 43, 250, null, 200 },
                    { 1873, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2782m, 43, 250, null, 250 },
                    { 1874, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2881m, 43, 250, null, 300 },
                    { 1875, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2992m, 43, 250, null, 350 },
                    { 1876, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3105m, 43, 250, null, 400 },
                    { 1877, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3279m, 43, 250, null, 450 },
                    { 1878, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3380m, 43, 250, null, 500 },
                    { 1879, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3482m, 43, 250, null, 550 },
                    { 1880, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3595m, 43, 250, null, 600 },
                    { 1881, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2709m, 43, 300, null, 150 },
                    { 1882, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2784m, 43, 300, null, 200 },
                    { 1883, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2884m, 43, 300, null, 250 },
                    { 1884, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3030m, 43, 300, null, 300 },
                    { 1885, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3188m, 43, 300, null, 350 },
                    { 1886, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3353m, 43, 300, null, 400 },
                    { 1887, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3489m, 43, 300, null, 450 },
                    { 1888, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3615m, 43, 300, null, 500 },
                    { 1889, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3708m, 43, 300, null, 550 },
                    { 1890, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3833m, 43, 300, null, 600 },
                    { 1891, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2772m, 43, 350, null, 150 },
                    { 1892, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2868m, 43, 350, null, 200 },
                    { 1893, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3005m, 43, 350, null, 250 },
                    { 1894, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3188m, 43, 350, null, 300 },
                    { 1895, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3407m, 43, 350, null, 350 },
                    { 1896, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3605m, 43, 350, null, 400 },
                    { 1897, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3757m, 43, 350, null, 450 },
                    { 1898, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3892m, 43, 350, null, 500 },
                    { 1899, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4012m, 43, 350, null, 550 },
                    { 1900, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4216m, 43, 350, null, 600 },
                    { 1901, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2936m, 43, 400, null, 150 },
                    { 1902, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3035m, 43, 400, null, 200 },
                    { 1903, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3153m, 43, 400, null, 250 },
                    { 1904, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3353m, 43, 400, null, 300 },
                    { 1905, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3573m, 43, 400, null, 350 },
                    { 1906, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3780m, 43, 400, null, 400 },
                    { 1907, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3898m, 43, 400, null, 450 },
                    { 1908, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4054m, 43, 400, null, 500 },
                    { 1909, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4186m, 43, 400, null, 550 },
                    { 1910, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 704m, 44, 150, null, 100 },
                    { 1911, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 794m, 44, 150, null, 150 },
                    { 1912, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 925m, 44, 150, null, 200 },
                    { 1913, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1034m, 44, 150, null, 250 },
                    { 1914, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1181m, 44, 150, null, 300 },
                    { 1915, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1319m, 44, 150, null, 350 },
                    { 1916, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1441m, 44, 150, null, 400 },
                    { 1917, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1547m, 44, 150, null, 450 },
                    { 1918, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1650m, 44, 150, null, 500 },
                    { 1919, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 713m, 44, 200, null, 100 },
                    { 1920, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 830m, 44, 200, null, 150 },
                    { 1921, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 978m, 44, 200, null, 200 },
                    { 1922, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1094m, 44, 200, null, 250 },
                    { 1923, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1245m, 44, 200, null, 300 },
                    { 1924, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1398m, 44, 200, null, 350 },
                    { 1925, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1545m, 44, 200, null, 400 },
                    { 1926, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1654m, 44, 200, null, 450 },
                    { 1927, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1771m, 44, 200, null, 500 },
                    { 1928, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 737m, 44, 250, null, 100 },
                    { 1929, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 865m, 44, 250, null, 150 },
                    { 1930, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1027m, 44, 250, null, 200 },
                    { 1931, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1164m, 44, 250, null, 250 },
                    { 1932, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1334m, 44, 250, null, 300 },
                    { 1933, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1504m, 44, 250, null, 350 },
                    { 1934, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1656m, 44, 250, null, 400 },
                    { 1935, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1786m, 44, 250, null, 450 },
                    { 1936, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1926m, 44, 250, null, 500 },
                    { 1937, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 756m, 44, 300, null, 100 },
                    { 1938, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 905m, 44, 300, null, 150 },
                    { 1939, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1081m, 44, 300, null, 200 },
                    { 1940, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1235m, 44, 300, null, 250 },
                    { 1941, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1422m, 44, 300, null, 300 },
                    { 1942, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1610m, 44, 300, null, 350 },
                    { 1943, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1782m, 44, 300, null, 400 },
                    { 1944, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1930m, 44, 300, null, 450 },
                    { 1945, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2074m, 44, 300, null, 500 },
                    { 1946, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 782m, 44, 350, null, 100 },
                    { 1947, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 943m, 44, 350, null, 150 },
                    { 1948, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1143m, 44, 350, null, 200 },
                    { 1949, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1306m, 44, 350, null, 250 },
                    { 1950, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1510m, 44, 350, null, 300 },
                    { 1951, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1716m, 44, 350, null, 350 },
                    { 1952, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1899m, 44, 350, null, 400 },
                    { 1953, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2062m, 44, 350, null, 450 },
                    { 1954, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2228m, 44, 350, null, 500 },
                    { 1955, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 962m, 45, 80, null, 100 },
                    { 1956, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1099m, 45, 80, null, 150 },
                    { 1957, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1213m, 45, 80, null, 200 },
                    { 1958, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1337m, 45, 80, null, 250 },
                    { 1959, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1453m, 45, 80, null, 300 },
                    { 1960, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1570m, 45, 80, null, 350 },
                    { 1961, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1705m, 45, 80, null, 400 },
                    { 1962, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2001m, 45, 80, null, 450 },
                    { 1963, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2110m, 45, 80, null, 500 },
                    { 1964, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2216m, 45, 80, null, 550 },
                    { 1965, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2322m, 45, 80, null, 600 },
                    { 1966, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2436m, 45, 80, null, 650 },
                    { 1967, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2575m, 45, 80, null, 700 },
                    { 1968, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 987m, 45, 100, null, 100 },
                    { 1969, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1139m, 45, 100, null, 150 },
                    { 1970, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1261m, 45, 100, null, 200 },
                    { 1971, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1402m, 45, 100, null, 250 },
                    { 1972, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1530m, 45, 100, null, 300 },
                    { 1973, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1658m, 45, 100, null, 350 },
                    { 1974, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1796m, 45, 100, null, 400 },
                    { 1975, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2115m, 45, 100, null, 450 },
                    { 1976, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2233m, 45, 100, null, 500 },
                    { 1977, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2356m, 45, 100, null, 550 },
                    { 1978, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2468m, 45, 100, null, 600 },
                    { 1979, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2590m, 45, 100, null, 650 },
                    { 1980, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2748m, 45, 100, null, 700 },
                    { 1981, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1024m, 45, 120, null, 100 },
                    { 1982, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1172m, 45, 120, null, 150 },
                    { 1983, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1325m, 45, 120, null, 200 },
                    { 1984, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1479m, 45, 120, null, 250 },
                    { 1985, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1621m, 45, 120, null, 300 },
                    { 1986, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1768m, 45, 120, null, 350 },
                    { 1987, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1922m, 45, 120, null, 400 },
                    { 1988, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2263m, 45, 120, null, 450 },
                    { 1989, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2388m, 45, 120, null, 500 },
                    { 1990, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2518m, 45, 120, null, 550 },
                    { 1991, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2655m, 45, 120, null, 600 },
                    { 1992, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2785m, 45, 120, null, 650 },
                    { 1993, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2956m, 45, 120, null, 700 },
                    { 1994, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1029m, 45, 150, null, 100 },
                    { 1995, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1183m, 45, 150, null, 150 },
                    { 1996, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1333m, 45, 150, null, 200 },
                    { 1997, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1496m, 45, 150, null, 250 },
                    { 1998, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1634m, 45, 150, null, 300 },
                    { 1999, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1781m, 45, 150, null, 350 },
                    { 2000, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1931m, 45, 150, null, 400 },
                    { 2001, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2275m, 45, 150, null, 450 },
                    { 2002, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2403m, 45, 150, null, 500 },
                    { 2003, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2537m, 45, 150, null, 550 },
                    { 2004, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2674m, 45, 150, null, 600 },
                    { 2005, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2802m, 45, 150, null, 650 },
                    { 2006, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2968m, 45, 150, null, 700 },
                    { 2007, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1277m, 46, 120, null, 100 },
                    { 2008, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1360m, 46, 120, null, 150 },
                    { 2009, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1446m, 46, 120, null, 200 },
                    { 2010, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1542m, 46, 120, null, 250 },
                    { 2011, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1627m, 46, 120, null, 300 },
                    { 2012, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1311m, 46, 160, null, 100 },
                    { 2013, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1407m, 46, 160, null, 150 },
                    { 2014, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1505m, 46, 160, null, 200 },
                    { 2015, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1608m, 46, 160, null, 250 },
                    { 2016, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1701m, 46, 160, null, 300 },
                    { 2017, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1336m, 46, 200, null, 100 },
                    { 2018, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1434m, 46, 200, null, 150 },
                    { 2019, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1542m, 46, 200, null, 200 },
                    { 2020, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1644m, 46, 200, null, 250 },
                    { 2021, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1746m, 46, 200, null, 300 },
                    { 2022, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1373m, 46, 240, null, 100 },
                    { 2023, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1500m, 46, 240, null, 150 },
                    { 2024, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1620m, 46, 240, null, 200 },
                    { 2025, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1736m, 46, 240, null, 250 },
                    { 2026, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1856m, 46, 240, null, 300 },
                    { 2027, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1391m, 46, 280, null, 100 },
                    { 2028, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1516m, 46, 280, null, 150 },
                    { 2029, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1638m, 46, 280, null, 200 },
                    { 2030, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1768m, 46, 280, null, 250 },
                    { 2031, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1880m, 46, 280, null, 300 },
                    { 2032, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1396m, 46, 300, null, 100 },
                    { 2033, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1526m, 46, 300, null, 150 },
                    { 2034, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1645m, 46, 300, null, 200 },
                    { 2035, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1780m, 46, 300, null, 250 },
                    { 2036, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1893m, 46, 300, null, 300 },
                    { 2037, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2487m, 47, 100, null, 150 },
                    { 2038, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2603m, 47, 100, null, 200 },
                    { 2039, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2710m, 47, 100, null, 250 },
                    { 2040, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2822m, 47, 100, null, 300 },
                    { 2041, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3076m, 47, 100, null, 350 },
                    { 2042, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3182m, 47, 100, null, 400 },
                    { 2043, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2681m, 47, 150, null, 150 },
                    { 2044, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2796m, 47, 150, null, 200 },
                    { 2045, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2910m, 47, 150, null, 250 },
                    { 2046, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3021m, 47, 150, null, 300 },
                    { 2047, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3279m, 47, 150, null, 350 },
                    { 2048, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3394m, 47, 150, null, 400 },
                    { 2049, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2786m, 47, 200, null, 150 },
                    { 2050, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2923m, 47, 200, null, 200 },
                    { 2051, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3062m, 47, 200, null, 250 },
                    { 2052, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3196m, 47, 200, null, 300 },
                    { 2053, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3484m, 47, 200, null, 350 },
                    { 2054, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3620m, 47, 200, null, 400 },
                    { 2055, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2977m, 47, 250, null, 150 },
                    { 2056, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3115m, 47, 250, null, 200 },
                    { 2057, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3259m, 47, 250, null, 250 },
                    { 2058, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3399m, 47, 250, null, 300 },
                    { 2059, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3695m, 47, 250, null, 350 },
                    { 2060, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3831m, 47, 250, null, 400 },
                    { 2061, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3019m, 47, 300, null, 150 },
                    { 2062, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3164m, 47, 300, null, 200 },
                    { 2063, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3310m, 47, 300, null, 250 },
                    { 2064, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3454m, 47, 300, null, 300 },
                    { 2065, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3751m, 47, 300, null, 350 },
                    { 2066, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3898m, 47, 300, null, 400 },
                    { 2067, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3269m, 47, 350, null, 150 },
                    { 2068, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3440m, 47, 350, null, 200 },
                    { 2069, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3609m, 47, 350, null, 250 },
                    { 2070, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3779m, 47, 350, null, 300 },
                    { 2071, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4101m, 47, 350, null, 350 },
                    { 2072, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4272m, 47, 350, null, 400 },
                    { 2073, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3310m, 47, 400, null, 150 },
                    { 2074, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3484m, 47, 400, null, 200 },
                    { 2075, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3661m, 47, 400, null, 250 },
                    { 2076, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3837m, 47, 400, null, 300 },
                    { 2077, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4156m, 47, 400, null, 350 },
                    { 2078, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4333m, 47, 400, null, 400 },
                    { 2079, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3501m, 47, 450, null, 150 },
                    { 2080, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3689m, 47, 450, null, 200 },
                    { 2081, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3863m, 47, 450, null, 250 },
                    { 2082, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4038m, 47, 450, null, 300 },
                    { 2083, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4367m, 47, 450, null, 350 },
                    { 2084, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4542m, 47, 450, null, 400 },
                    { 2085, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3547m, 47, 500, null, 150 },
                    { 2086, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3728m, 47, 500, null, 200 },
                    { 2087, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3916m, 47, 500, null, 250 },
                    { 2088, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4095m, 47, 500, null, 300 },
                    { 2089, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4425m, 47, 500, null, 350 },
                    { 2090, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4607m, 47, 500, null, 400 },
                    { 2091, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4726m, 48, 0, null, 400 },
                    { 2092, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4821m, 48, 0, null, 450 },
                    { 2093, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4905m, 48, 0, null, 500 },
                    { 2094, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4992m, 48, 0, null, 550 },
                    { 2095, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5082m, 48, 0, null, 600 },
                    { 2096, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7738m, 49, 0, null, 800 },
                    { 2097, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8160m, 49, 0, null, 900 },
                    { 2098, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8704m, 49, 0, null, 1000 },
                    { 2099, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9207m, 49, 0, null, 1100 },
                    { 2100, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10049m, 49, 0, null, 1200 },
                    { 2101, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10251m, 49, 0, null, 1300 },
                    { 2102, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10800m, 49, 0, null, 1390 },
                    { 2103, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6650m, 50, 0, null, 400 },
                    { 2104, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 6857m, 50, 0, null, 450 },
                    { 2105, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7091m, 50, 0, null, 500 },
                    { 2106, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7485m, 50, 0, null, 550 },
                    { 2107, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7641m, 50, 0, null, 600 },
                    { 2108, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7877m, 50, 0, null, 650 },
                    { 2109, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8040m, 50, 0, null, 700 },
                    { 2110, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10977m, 51, 300, null, 600 },
                    { 2111, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11245m, 51, 300, null, 700 },
                    { 2112, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11762m, 51, 300, null, 800 },
                    { 2113, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12053m, 51, 300, null, 900 },
                    { 2114, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12598m, 51, 300, null, 1000 },
                    { 2115, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13021m, 51, 300, null, 1100 },
                    { 2116, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13397m, 51, 300, null, 1200 },
                    { 2117, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11368m, 51, 350, null, 600 },
                    { 2118, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11510m, 51, 350, null, 700 },
                    { 2119, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12092m, 51, 350, null, 800 },
                    { 2120, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12402m, 51, 350, null, 900 },
                    { 2121, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12894m, 51, 350, null, 1000 },
                    { 2122, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13311m, 51, 350, null, 1100 },
                    { 2123, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13729m, 51, 350, null, 1200 },
                    { 2124, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11767m, 51, 400, null, 600 },
                    { 2125, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12083m, 51, 400, null, 700 },
                    { 2126, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12714m, 51, 400, null, 800 },
                    { 2127, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13040m, 51, 400, null, 900 },
                    { 2128, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13980m, 51, 400, null, 1000 },
                    { 2129, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14438m, 51, 400, null, 1100 },
                    { 2130, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14765m, 51, 400, null, 1200 },
                    { 2131, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12269m, 51, 450, null, 600 },
                    { 2132, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12601m, 51, 450, null, 700 },
                    { 2133, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13300m, 51, 450, null, 800 },
                    { 2134, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13639m, 51, 450, null, 900 },
                    { 2135, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14652m, 51, 450, null, 1000 },
                    { 2136, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15130m, 51, 450, null, 1100 },
                    { 2137, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15969m, 51, 450, null, 1200 },
                    { 2138, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13095m, 51, 500, null, 600 },
                    { 2139, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13455m, 51, 500, null, 700 },
                    { 2140, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14247m, 51, 500, null, 800 },
                    { 2141, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14621m, 51, 500, null, 900 },
                    { 2142, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15453m, 51, 500, null, 1000 },
                    { 2143, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16241m, 51, 500, null, 1100 },
                    { 2144, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13685m, 51, 550, null, 600 },
                    { 2145, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14048m, 51, 550, null, 700 },
                    { 2146, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14925m, 51, 550, null, 800 },
                    { 2147, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15626m, 51, 550, null, 900 },
                    { 2148, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16395m, 51, 550, null, 1000 },
                    { 2149, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14275m, 51, 600, null, 600 },
                    { 2150, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14669m, 51, 600, null, 700 },
                    { 2151, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15602m, 51, 600, null, 800 },
                    { 2152, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16481m, 51, 600, null, 900 },
                    { 2153, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17144m, 51, 600, null, 1000 },
                    { 2154, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12184m, 52, 300, null, 600 },
                    { 2155, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12455m, 52, 300, null, 700 },
                    { 2156, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12989m, 52, 300, null, 800 },
                    { 2157, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13289m, 52, 300, null, 900 },
                    { 2158, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13850m, 52, 300, null, 1000 },
                    { 2159, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14279m, 52, 300, null, 1100 },
                    { 2160, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14670m, 52, 300, null, 1200 },
                    { 2161, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12675m, 52, 350, null, 600 },
                    { 2162, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12822m, 52, 350, null, 700 },
                    { 2163, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13422m, 52, 350, null, 800 },
                    { 2164, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13744m, 52, 350, null, 900 },
                    { 2165, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14251m, 52, 350, null, 1000 },
                    { 2166, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14672m, 52, 350, null, 1100 },
                    { 2167, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15103m, 52, 350, null, 1200 },
                    { 2168, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13025m, 52, 400, null, 600 },
                    { 2169, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13354m, 52, 400, null, 700 },
                    { 2170, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14001m, 52, 400, null, 800 },
                    { 2171, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14332m, 52, 400, null, 900 },
                    { 2172, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15308m, 52, 400, null, 1000 },
                    { 2173, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15777m, 52, 400, null, 1100 },
                    { 2174, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16111m, 52, 400, null, 1200 },
                    { 2175, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13563m, 52, 450, null, 600 },
                    { 2176, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13899m, 52, 450, null, 700 },
                    { 2177, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14626m, 52, 450, null, 800 },
                    { 2178, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14970m, 52, 450, null, 900 },
                    { 2179, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16015m, 52, 450, null, 1000 },
                    { 2180, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16505m, 52, 450, null, 1100 },
                    { 2181, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17205m, 52, 450, null, 1200 },
                    { 2182, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14423m, 52, 500, null, 600 },
                    { 2183, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14801m, 52, 500, null, 700 },
                    { 2184, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15616m, 52, 500, null, 800 },
                    { 2185, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16004m, 52, 500, null, 900 },
                    { 2186, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16852m, 52, 500, null, 1000 },
                    { 2187, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17459m, 52, 500, null, 1100 },
                    { 2188, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18140m, 52, 500, null, 1200 },
                    { 2189, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15041m, 52, 550, null, 600 },
                    { 2190, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15423m, 52, 550, null, 700 },
                    { 2191, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16317m, 52, 550, null, 800 },
                    { 2192, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17043m, 52, 550, null, 900 },
                    { 2193, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17828m, 52, 550, null, 1000 },
                    { 2194, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18517m, 52, 550, null, 1100 },
                    { 2195, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15666m, 52, 600, null, 600 },
                    { 2196, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 16077m, 52, 600, null, 700 },
                    { 2197, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17035m, 52, 600, null, 800 },
                    { 2198, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 17941m, 52, 600, null, 900 },
                    { 2199, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 18596m, 52, 600, null, 1000 },
                    { 2200, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7066m, 53, 150, null, 500 },
                    { 2201, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7288m, 53, 150, null, 600 },
                    { 2202, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7506m, 53, 150, null, 700 },
                    { 2203, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7865m, 53, 150, null, 800 },
                    { 2204, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8102m, 53, 150, null, 900 },
                    { 2205, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8577m, 53, 150, null, 1000 },
                    { 2206, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8915m, 53, 150, null, 1100 },
                    { 2207, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9239m, 53, 150, null, 1200 },
                    { 2208, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9606m, 53, 150, null, 1300 },
                    { 2209, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9959m, 53, 150, null, 1400 },
                    { 2210, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7335m, 53, 200, null, 500 },
                    { 2211, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7575m, 53, 200, null, 600 },
                    { 2212, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7811m, 53, 200, null, 700 },
                    { 2213, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8216m, 53, 200, null, 800 },
                    { 2214, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8475m, 53, 200, null, 900 },
                    { 2215, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9008m, 53, 200, null, 1000 },
                    { 2216, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9358m, 53, 200, null, 1100 },
                    { 2217, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9726m, 53, 200, null, 1200 },
                    { 2218, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10127m, 53, 200, null, 1300 },
                    { 2219, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10505m, 53, 200, null, 1400 },
                    { 2220, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7721m, 53, 250, null, 500 },
                    { 2221, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 7978m, 53, 250, null, 600 },
                    { 2222, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8223m, 53, 250, null, 700 },
                    { 2223, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8675m, 53, 250, null, 800 },
                    { 2224, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8944m, 53, 250, null, 900 },
                    { 2225, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9433m, 53, 250, null, 1000 },
                    { 2226, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9807m, 53, 250, null, 1100 },
                    { 2227, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10191m, 53, 250, null, 1200 },
                    { 2228, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10630m, 53, 250, null, 1300 },
                    { 2229, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11033m, 53, 250, null, 1400 },
                    { 2230, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8093m, 53, 300, null, 500 },
                    { 2231, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8368m, 53, 300, null, 600 },
                    { 2232, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8627m, 53, 300, null, 700 },
                    { 2233, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9141m, 53, 300, null, 800 },
                    { 2234, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9432m, 53, 300, null, 900 },
                    { 2235, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9970m, 53, 300, null, 1000 },
                    { 2236, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10385m, 53, 300, null, 1100 },
                    { 2237, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10766m, 53, 300, null, 1200 },
                    { 2238, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11286m, 53, 300, null, 1300 },
                    { 2239, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11716m, 53, 300, null, 1400 },
                    { 2240, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8277m, 53, 350, null, 500 },
                    { 2241, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8712m, 53, 350, null, 600 },
                    { 2242, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8852m, 53, 350, null, 700 },
                    { 2243, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9428m, 53, 350, null, 800 },
                    { 2244, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9735m, 53, 350, null, 900 },
                    { 2245, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10215m, 53, 350, null, 1000 },
                    { 2246, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10634m, 53, 350, null, 1100 },
                    { 2247, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11050m, 53, 350, null, 1200 },
                    { 2248, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12183m, 53, 350, null, 1300 },
                    { 2249, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12645m, 53, 350, null, 1400 },
                    { 2250, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 8772m, 53, 400, null, 500 },
                    { 2251, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9061m, 53, 400, null, 600 },
                    { 2252, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9377m, 53, 400, null, 700 },
                    { 2253, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10004m, 53, 400, null, 800 },
                    { 2254, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10326m, 53, 400, null, 900 },
                    { 2255, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11254m, 53, 400, null, 1000 },
                    { 2256, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11713m, 53, 400, null, 1100 },
                    { 2257, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12035m, 53, 400, null, 1200 },
                    { 2258, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12791m, 53, 400, null, 1300 },
                    { 2259, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13412m, 53, 400, null, 1400 },
                    { 2260, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9210m, 53, 450, null, 500 },
                    { 2261, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9523m, 53, 450, null, 600 },
                    { 2262, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9852m, 53, 450, null, 700 },
                    { 2263, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10543m, 53, 450, null, 800 },
                    { 2264, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10882m, 53, 450, null, 900 },
                    { 2265, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11882m, 53, 450, null, 1000 },
                    { 2266, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12356m, 53, 450, null, 1100 },
                    { 2267, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13189m, 53, 450, null, 1200 },
                    { 2268, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13960m, 53, 450, null, 1300 },
                    { 2269, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14615m, 53, 450, null, 1400 },
                    { 2270, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 9943m, 53, 500, null, 500 },
                    { 2271, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10290m, 53, 500, null, 600 },
                    { 2272, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10648m, 53, 500, null, 700 },
                    { 2273, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11432m, 53, 500, null, 800 },
                    { 2274, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11806m, 53, 500, null, 900 },
                    { 2275, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12628m, 53, 500, null, 1000 },
                    { 2276, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13407m, 53, 500, null, 1100 },
                    { 2277, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13779m, 53, 500, null, 1200 },
                    { 2278, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14561m, 53, 500, null, 1300 },
                    { 2279, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10457m, 53, 550, null, 500 },
                    { 2280, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10830m, 53, 550, null, 600 },
                    { 2281, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11195m, 53, 550, null, 700 },
                    { 2282, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12061m, 53, 550, null, 800 },
                    { 2283, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12755m, 53, 550, null, 900 },
                    { 2284, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13518m, 53, 550, null, 1000 },
                    { 2285, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14049m, 53, 550, null, 1100 },
                    { 2286, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14384m, 53, 550, null, 1200 },
                    { 2287, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 10981m, 53, 600, null, 500 },
                    { 2288, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11375m, 53, 600, null, 600 },
                    { 2289, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11760m, 53, 600, null, 700 },
                    { 2290, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12684m, 53, 600, null, 800 },
                    { 2291, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13556m, 53, 600, null, 900 },
                    { 2292, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14214m, 53, 600, null, 1000 },
                    { 2293, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14657m, 53, 600, null, 1100 },
                    { 2294, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15111m, 53, 600, null, 1200 },
                    { 2295, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11245m, 53, 650, null, 500 },
                    { 2296, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11635m, 53, 650, null, 600 },
                    { 2297, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12042m, 53, 650, null, 700 },
                    { 2298, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13010m, 53, 650, null, 800 },
                    { 2299, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13965m, 53, 650, null, 900 },
                    { 2300, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14657m, 53, 650, null, 1000 },
                    { 2301, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15320m, 53, 650, null, 1100 },
                    { 2302, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 11817m, 53, 700, null, 500 },
                    { 2303, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12247m, 53, 700, null, 600 },
                    { 2304, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 12648m, 53, 700, null, 700 },
                    { 2305, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 13644m, 53, 700, null, 800 },
                    { 2306, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 14351m, 53, 700, null, 900 },
                    { 2307, 1, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 15057m, 53, 700, null, 1000 }
                });

            migrationBuilder.InsertData(
                table: "ShadePlus",
                columns: new[] { "ShadePlusId", "CreatedBy", "DateCreated", "DateUpdated", "Description", "Price", "ProductId", "UpdatedBy", "WidthCm" },
                values: new object[,]
                {
                    { 239, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 628m, 30, null, 200 },
                    { 240, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 698m, 30, null, 250 },
                    { 241, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 775m, 30, null, 300 },
                    { 242, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 840m, 30, null, 350 },
                    { 243, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 918m, 30, null, 400 },
                    { 244, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 990m, 30, null, 450 },
                    { 245, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 898m, 31, null, 300 },
                    { 246, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 963m, 31, null, 350 },
                    { 247, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1042m, 31, null, 400 },
                    { 248, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1123m, 31, null, 450 },
                    { 249, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1203m, 31, null, 500 },
                    { 250, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1301m, 31, null, 550 },
                    { 251, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1387m, 31, null, 600 },
                    { 252, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm sundrive radio-controlled io/RTS motor-driven", 2265m, 31, null, 300 },
                    { 253, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm sundrive radio-controlled io/RTS motor-driven", 2328m, 31, null, 350 },
                    { 254, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm sundrive radio-controlled io/RTS motor-driven", 2407m, 31, null, 400 },
                    { 255, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm sundrive radio-controlled io/RTS motor-driven", 2489m, 31, null, 450 },
                    { 256, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm sundrive radio-controlled io/RTS motor-driven", 2568m, 31, null, 500 },
                    { 257, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm sundrive radio-controlled io/RTS motor-driven", 2666m, 31, null, 550 },
                    { 258, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm sundrive radio-controlled io/RTS motor-driven", 2753m, 31, null, 600 },
                    { 259, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 898m, 33, null, 300 },
                    { 260, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 963m, 33, null, 350 },
                    { 261, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1042m, 33, null, 400 },
                    { 262, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1123m, 33, null, 450 },
                    { 263, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1203m, 33, null, 500 },
                    { 264, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1301m, 33, null, 550 },
                    { 265, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1387m, 33, null, 600 },
                    { 266, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm and radio-controlled motor io sundrive solar module", 2265m, 33, null, 300 },
                    { 267, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm and radio-controlled motor io sundrive solar module", 2328m, 33, null, 350 },
                    { 268, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm and radio-controlled motor io sundrive solar module", 2407m, 33, null, 400 },
                    { 269, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm and radio-controlled motor io sundrive solar module", 2489m, 33, null, 450 },
                    { 270, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm and radio-controlled motor io sundrive solar module", 2568m, 33, null, 500 },
                    { 271, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm and radio-controlled motor io sundrive solar module", 2666m, 33, null, 550 },
                    { 272, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm and radio-controlled motor io sundrive solar module", 2753m, 33, null, 600 },
                    { 273, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 628m, 36, null, 200 },
                    { 274, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 698m, 36, null, 250 },
                    { 275, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 775m, 36, null, 300 },
                    { 276, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 840m, 36, null, 350 },
                    { 277, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 918m, 36, null, 400 },
                    { 278, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 990m, 36, null, 450 },
                    { 279, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1065m, 36, null, 500 },
                    { 280, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 628m, 37, null, 200 },
                    { 281, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 698m, 37, null, 250 },
                    { 282, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 775m, 37, null, 300 },
                    { 283, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 840m, 37, null, 350 },
                    { 284, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 918m, 37, null, 400 },
                    { 285, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 990m, 37, null, 450 },
                    { 286, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm with gearbox", 1065m, 37, null, 500 },
                    { 287, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 696m, 38, null, 150 },
                    { 288, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 750m, 38, null, 200 },
                    { 289, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 827m, 38, null, 250 },
                    { 290, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 898m, 38, null, 300 },
                    { 291, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 963m, 38, null, 350 },
                    { 292, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1042m, 38, null, 400 },
                    { 293, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1123m, 38, null, 450 },
                    { 294, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1203m, 38, null, 500 },
                    { 295, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1301m, 38, null, 550 },
                    { 296, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1387m, 38, null, 600 },
                    { 297, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1790m, 51, null, 600 },
                    { 298, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1917m, 51, null, 700 },
                    { 299, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 2080m, 51, null, 800 },
                    { 300, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 2241m, 51, null, 900 },
                    { 301, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 2400m, 51, null, 1000 },
                    { 302, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 2595m, 51, null, 1100 },
                    { 303, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 2768m, 51, null, 1200 },
                    { 304, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm sundrive radio-controlled io/RTS motor-driven", 4523m, 51, null, 600 },
                    { 305, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm sundrive radio-controlled io/RTS motor-driven", 4647m, 51, null, 700 },
                    { 306, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm sundrive radio-controlled io/RTS motor-driven", 4811m, 51, null, 800 },
                    { 307, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm sundrive radio-controlled io/RTS motor-driven", 4971m, 51, null, 900 },
                    { 308, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm sundrive radio-controlled io/RTS motor-driven", 5130m, 51, null, 1000 },
                    { 309, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm sundrive radio-controlled io/RTS motor-driven", 5326m, 51, null, 1100 },
                    { 310, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm sundrive radio-controlled io/RTS motor-driven", 5498m, 51, null, 1200 },
                    { 311, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1790m, 52, null, 600 },
                    { 312, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 1917m, 52, null, 700 },
                    { 313, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 2080m, 52, null, 800 },
                    { 314, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 2241m, 52, null, 900 },
                    { 315, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 2400m, 52, null, 1000 },
                    { 316, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 2595m, 52, null, 1100 },
                    { 317, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 230 cm gearbox-driven", 2768m, 52, null, 1200 },
                    { 318, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm and radio-controlled motor io sundrive solar module", 4523m, 52, null, 600 },
                    { 319, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm and radio-controlled motor io sundrive solar module", 4647m, 52, null, 700 },
                    { 320, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm and radio-controlled motor io sundrive solar module", 4811m, 52, null, 800 },
                    { 321, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm and radio-controlled motor io sundrive solar module", 4971m, 52, null, 900 },
                    { 322, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm and radio-controlled motor io sundrive solar module", 5130m, 52, null, 1000 },
                    { 323, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm and radio-controlled motor io sundrive solar module", 5326m, 52, null, 1100 },
                    { 324, "System", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Surcharge for height 210 cm and radio-controlled motor io sundrive solar module", 5498m, 52, null, 1200 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 693);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 694);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 695);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 696);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 697);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 698);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 699);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 700);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 701);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 702);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 703);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 704);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 705);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 706);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 707);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 708);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 709);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 710);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 711);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 712);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 713);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 714);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 715);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 716);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 717);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 718);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 719);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 720);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 721);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 722);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 723);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 724);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 725);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 726);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 727);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 728);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 729);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 730);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 731);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 732);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 733);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 734);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 735);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 736);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 737);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 738);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 739);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 740);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 741);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 742);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 743);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 744);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 745);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 746);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 747);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 748);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 749);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 750);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 751);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 752);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 753);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 754);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 755);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 756);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 757);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 758);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 759);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 760);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 761);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 762);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 763);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 764);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 765);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 766);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 767);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 768);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 769);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 770);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 771);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 772);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 773);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 774);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 775);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 776);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 777);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 778);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 779);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 780);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 781);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 782);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 783);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 784);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 785);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 786);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 787);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 788);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 789);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 790);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 791);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 792);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 793);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 794);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 795);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 796);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 797);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 798);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 799);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 800);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 801);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 802);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 803);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 804);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 805);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 806);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 807);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 808);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 809);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 810);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 811);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 812);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 813);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 814);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 815);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 816);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 817);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 818);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 819);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 820);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 821);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 822);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 823);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 824);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 825);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 826);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 827);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 828);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 829);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 830);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 831);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 832);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 833);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 834);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 835);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 836);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 837);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 838);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 839);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 840);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 841);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 842);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 843);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 844);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 845);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 846);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 847);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 848);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 849);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 850);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 851);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 852);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 853);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 854);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 855);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 856);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 857);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 858);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 859);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 860);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 861);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 862);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 863);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 864);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 865);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 866);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 867);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 868);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 869);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 870);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 871);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 872);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 873);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 874);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 875);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 876);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 877);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 878);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 879);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 880);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 881);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 882);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 883);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 884);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 885);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 886);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 887);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 888);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 889);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 890);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 891);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 892);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 893);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 894);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 895);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 896);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 897);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 898);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 899);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 900);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 901);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 902);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 903);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 904);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 905);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 906);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 907);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 908);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 909);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 910);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 911);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 912);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 913);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 914);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 915);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 916);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 917);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 918);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 919);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 920);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 921);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 922);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 923);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 924);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 925);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 926);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 927);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 928);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 929);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 930);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 931);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 932);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 933);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 934);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 935);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 936);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 937);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 938);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 939);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 940);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 941);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 942);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 943);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 944);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 945);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 946);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 947);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 948);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 949);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 950);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 951);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 952);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 953);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 954);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 955);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 956);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 957);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 958);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 959);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 960);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 961);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 962);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 963);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 964);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 965);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 966);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 967);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 968);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 969);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 970);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 971);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 972);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 973);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 974);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 975);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 976);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 977);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 978);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 979);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 980);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 981);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 982);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 983);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 984);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 985);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 986);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 987);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 988);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 989);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 990);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 991);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 992);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 993);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 994);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 995);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 996);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 997);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 998);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 999);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1000);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1006);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1007);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1008);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1009);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1010);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1014);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1015);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1016);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1017);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1018);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1019);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1020);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1021);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1022);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1023);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1024);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1025);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1026);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1027);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1028);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1029);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1030);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1031);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1032);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1033);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1034);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1035);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1036);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1037);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1038);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1039);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1040);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1041);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1042);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1043);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1044);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1045);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1046);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1047);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1048);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1049);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1050);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1051);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1052);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1053);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1054);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1055);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1056);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1057);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1058);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1059);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1060);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1061);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1062);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1063);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1064);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1065);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1066);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1067);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1068);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1069);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1070);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1071);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1072);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1073);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1074);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1075);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1076);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1077);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1078);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1079);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1080);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1081);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1082);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1083);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1084);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1085);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1086);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1087);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1088);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1089);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1090);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1091);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1092);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1093);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1094);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1095);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1096);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1097);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1098);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1099);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1100);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1101);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1102);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1103);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1104);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1105);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1106);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1107);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1108);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1109);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1110);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1111);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1112);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1113);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1114);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1115);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1116);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1117);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1118);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1119);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1120);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1121);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1122);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1123);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1124);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1125);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1126);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1127);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1128);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1129);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1130);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1131);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1132);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1133);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1134);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1135);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1136);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1137);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1138);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1139);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1140);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1141);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1142);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1143);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1144);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1145);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1146);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1147);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1148);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1149);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1150);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1151);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1152);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1153);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1154);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1155);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1156);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1157);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1158);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1159);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1160);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1161);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1162);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1163);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1164);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1165);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1166);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1167);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1168);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1169);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1170);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1171);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1172);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1173);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1174);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1175);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1176);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1177);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1178);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1179);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1180);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1181);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1182);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1183);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1184);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1185);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1186);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1187);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1188);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1189);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1190);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1191);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1192);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1193);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1194);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1195);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1196);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1197);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1198);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1199);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1200);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1201);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1202);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1203);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1204);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1205);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1206);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1207);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1208);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1209);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1210);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1211);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1212);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1213);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1214);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1215);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1216);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1217);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1218);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1219);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1220);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1221);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1222);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1223);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1224);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1225);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1226);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1227);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1228);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1229);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1230);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1231);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1232);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1233);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1234);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1235);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1236);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1237);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1238);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1239);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1240);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1241);

            migrationBuilder.DeleteData(
                table: "Brackets",
                keyColumn: "BracketId",
                keyValue: 1242);

            migrationBuilder.DeleteData(
                table: "Heaters",
                keyColumn: "HeaterId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "LightingCassettes",
                keyColumn: "LightingId",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 244);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 245);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 246);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 247);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 248);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 249);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 250);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 254);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 255);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 256);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 257);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 258);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 259);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 260);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "Motors",
                keyColumn: "MotorId",
                keyValue: 262);

            migrationBuilder.DeleteData(
                table: "ProductTypes",
                keyColumn: "ProductTypeId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 897);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 898);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 899);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 900);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 901);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 902);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 903);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 904);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 905);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 906);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 907);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 908);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 909);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 910);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 911);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 912);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 913);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 914);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 915);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 916);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 917);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 918);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 919);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 920);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 921);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 922);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 923);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 924);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 925);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 926);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 927);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 928);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 929);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 930);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 931);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 932);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 933);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 934);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 935);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 936);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 937);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 938);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 939);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 940);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 941);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 942);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 943);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 944);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 945);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 946);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 947);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 948);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 949);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 950);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 951);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 952);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 953);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 954);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 955);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 956);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 957);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 958);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 959);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 960);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 961);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 962);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 963);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 964);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 965);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 966);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 967);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 968);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 969);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 970);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 971);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 972);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 973);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 974);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 975);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 976);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 977);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 978);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 979);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 980);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 981);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 982);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 983);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 984);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 985);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 986);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 987);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 988);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 989);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 990);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 991);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 992);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 993);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 994);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 995);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 996);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 997);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 998);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 999);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1000);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1006);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1007);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1008);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1009);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1010);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1014);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1015);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1016);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1017);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1018);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1019);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1020);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1021);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1022);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1023);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1024);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1025);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1026);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1027);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1028);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1029);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1030);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1031);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1032);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1033);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1034);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1035);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1036);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1037);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1038);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1039);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1040);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1041);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1042);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1043);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1044);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1045);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1046);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1047);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1048);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1049);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1050);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1051);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1052);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1053);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1054);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1055);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1056);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1057);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1058);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1059);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1060);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1061);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1062);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1063);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1064);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1065);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1066);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1067);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1068);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1069);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1070);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1071);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1072);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1073);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1074);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1075);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1076);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1077);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1078);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1079);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1080);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1081);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1082);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1083);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1084);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1085);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1086);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1087);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1088);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1089);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1090);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1091);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1092);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1093);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1094);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1095);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1096);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1097);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1098);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1099);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1100);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1101);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1102);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1103);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1104);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1105);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1106);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1107);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1108);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1109);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1110);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1111);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1112);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1113);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1114);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1115);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1116);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1117);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1118);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1119);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1120);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1121);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1122);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1123);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1124);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1125);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1126);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1127);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1128);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1129);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1130);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1131);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1132);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1133);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1134);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1135);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1136);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1137);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1138);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1139);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1140);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1141);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1142);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1143);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1144);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1145);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1146);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1147);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1148);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1149);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1150);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1151);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1152);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1153);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1154);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1155);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1156);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1157);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1158);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1159);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1160);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1161);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1162);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1163);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1164);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1165);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1166);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1167);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1168);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1169);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1170);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1171);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1172);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1173);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1174);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1175);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1176);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1177);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1178);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1179);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1180);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1181);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1182);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1183);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1184);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1185);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1186);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1187);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1188);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1189);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1190);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1191);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1192);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1193);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1194);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1195);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1196);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1197);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1198);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1199);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1200);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1201);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1202);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1203);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1204);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1205);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1206);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1207);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1208);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1209);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1210);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1211);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1212);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1213);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1214);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1215);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1216);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1217);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1218);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1219);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1220);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1221);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1222);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1223);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1224);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1225);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1226);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1227);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1228);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1229);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1230);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1231);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1232);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1233);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1234);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1235);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1236);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1237);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1238);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1239);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1240);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1241);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1242);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1243);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1244);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1245);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1246);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1247);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1248);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1249);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1250);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1251);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1252);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1253);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1254);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1255);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1256);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1257);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1258);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1259);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1260);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1261);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1262);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1263);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1264);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1265);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1266);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1267);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1268);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1269);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1270);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1271);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1272);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1273);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1274);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1275);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1276);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1277);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1278);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1279);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1280);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1281);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1282);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1283);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1284);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1285);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1286);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1287);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1288);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1289);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1290);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1291);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1292);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1293);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1294);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1295);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1296);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1297);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1298);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1299);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1300);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1301);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1302);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1303);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1304);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1305);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1306);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1307);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1308);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1309);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1310);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1311);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1312);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1313);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1314);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1315);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1316);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1317);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1318);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1319);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1320);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1321);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1322);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1323);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1324);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1325);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1326);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1327);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1328);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1329);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1330);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1331);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1332);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1333);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1334);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1335);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1336);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1337);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1338);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1339);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1340);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1341);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1342);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1343);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1344);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1345);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1346);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1347);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1348);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1349);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1350);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1351);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1352);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1353);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1354);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1355);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1356);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1357);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1358);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1359);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1360);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1361);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1362);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1363);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1364);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1365);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1366);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1367);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1368);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1369);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1370);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1371);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1372);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1373);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1374);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1375);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1376);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1377);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1378);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1379);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1380);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1381);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1382);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1383);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1384);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1385);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1386);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1387);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1388);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1389);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1390);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1391);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1392);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1393);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1394);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1395);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1396);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1397);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1398);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1399);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1400);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1401);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1402);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1403);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1404);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1405);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1406);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1407);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1408);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1409);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1410);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1411);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1412);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1413);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1414);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1415);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1416);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1417);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1418);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1419);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1420);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1421);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1422);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1423);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1424);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1425);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1426);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1427);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1428);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1429);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1430);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1431);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1432);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1433);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1434);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1435);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1436);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1437);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1438);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1439);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1440);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1441);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1442);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1443);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1444);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1445);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1446);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1447);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1448);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1449);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1450);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1451);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1452);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1453);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1454);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1455);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1456);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1457);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1458);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1459);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1460);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1461);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1462);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1463);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1464);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1465);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1466);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1467);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1468);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1469);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1470);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1471);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1472);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1473);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1474);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1475);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1476);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1477);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1478);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1479);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1480);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1481);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1482);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1483);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1484);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1485);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1486);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1487);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1488);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1489);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1490);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1491);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1492);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1493);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1494);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1495);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1496);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1497);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1498);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1499);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1500);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1501);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1502);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1503);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1504);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1505);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1506);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1507);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1508);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1509);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1510);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1511);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1512);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1513);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1514);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1515);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1516);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1517);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1518);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1519);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1520);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1521);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1522);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1523);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1524);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1525);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1526);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1527);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1528);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1529);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1530);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1531);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1532);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1533);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1534);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1535);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1536);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1537);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1538);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1539);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1540);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1541);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1542);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1543);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1544);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1545);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1546);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1547);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1548);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1549);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1550);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1551);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1552);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1553);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1554);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1555);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1556);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1557);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1558);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1559);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1560);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1561);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1562);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1563);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1564);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1565);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1566);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1567);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1568);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1569);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1570);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1571);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1572);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1573);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1574);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1575);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1576);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1577);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1578);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1579);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1580);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1581);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1582);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1583);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1584);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1585);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1586);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1587);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1588);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1589);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1590);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1591);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1592);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1593);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1594);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1595);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1596);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1597);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1598);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1599);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1600);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1601);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1602);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1603);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1604);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1605);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1606);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1607);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1608);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1609);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1610);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1611);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1612);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1613);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1614);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1615);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1616);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1617);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1618);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1619);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1620);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1621);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1622);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1623);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1624);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1625);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1626);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1627);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1628);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1629);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1630);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1631);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1632);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1633);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1634);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1635);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1636);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1637);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1638);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1639);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1640);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1641);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1642);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1643);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1644);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1645);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1646);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1647);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1648);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1649);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1650);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1651);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1652);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1653);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1654);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1655);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1656);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1657);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1658);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1659);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1660);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1661);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1662);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1663);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1664);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1665);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1666);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1667);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1668);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1669);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1670);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1671);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1672);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1673);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1674);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1675);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1676);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1677);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1678);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1679);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1680);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1681);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1682);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1683);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1684);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1685);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1686);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1687);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1688);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1689);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1690);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1691);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1692);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1693);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1694);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1695);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1696);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1697);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1698);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1699);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1700);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1701);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1702);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1703);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1704);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1705);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1706);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1707);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1708);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1709);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1710);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1711);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1712);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1713);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1714);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1715);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1716);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1717);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1718);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1719);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1720);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1721);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1722);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1723);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1724);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1725);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1726);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1727);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1728);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1729);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1730);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1731);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1732);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1733);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1734);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1735);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1736);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1737);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1738);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1739);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1740);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1741);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1742);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1743);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1744);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1745);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1746);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1747);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1748);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1749);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1750);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1751);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1752);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1753);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1754);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1755);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1756);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1757);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1758);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1759);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1760);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1761);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1762);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1763);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1764);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1765);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1766);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1767);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1768);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1769);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1770);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1771);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1772);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1773);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1774);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1775);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1776);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1777);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1778);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1779);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1780);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1781);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1782);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1783);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1784);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1785);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1786);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1787);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1788);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1789);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1790);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1791);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1792);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1793);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1794);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1795);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1796);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1797);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1798);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1799);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1800);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1801);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1802);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1803);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1804);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1805);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1806);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1807);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1808);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1809);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1810);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1811);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1812);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1813);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1814);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1815);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1816);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1817);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1818);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1819);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1820);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1821);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1822);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1823);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1824);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1825);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1826);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1827);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1828);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1829);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1830);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1831);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1832);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1833);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1834);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1835);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1836);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1837);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1838);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1839);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1840);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1841);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1842);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1843);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1844);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1845);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1846);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1847);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1848);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1849);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1850);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1851);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1852);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1853);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1854);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1855);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1856);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1857);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1858);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1859);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1860);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1861);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1862);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1863);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1864);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1865);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1866);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1867);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1868);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1869);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1870);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1871);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1872);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1873);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1874);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1875);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1876);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1877);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1878);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1879);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1880);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1881);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1882);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1883);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1884);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1885);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1886);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1887);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1888);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1889);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1890);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1891);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1892);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1893);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1894);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1895);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1896);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1897);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1898);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1899);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1900);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1901);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1902);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1903);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1904);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1905);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1906);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1907);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1908);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1909);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1910);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1911);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1912);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1913);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1914);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1915);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1916);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1917);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1918);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1919);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1920);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1921);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1922);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1923);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1924);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1925);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1926);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1927);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1928);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1929);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1930);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1931);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1932);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1933);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1934);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1935);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1936);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1937);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1938);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1939);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1940);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1941);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1942);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1943);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1944);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1945);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1946);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1947);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1948);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1949);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1950);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1951);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1952);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1953);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1954);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1955);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1956);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1957);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1958);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1959);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1960);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1961);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1962);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1963);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1964);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1965);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1966);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1967);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1968);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1969);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1970);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1971);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1972);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1973);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1974);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1975);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1976);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1977);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1978);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1979);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1980);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1981);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1982);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1983);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1984);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1985);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1986);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1987);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1988);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1989);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1990);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1991);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1992);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1993);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1994);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1995);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1996);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1997);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1998);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 1999);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2000);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2001);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2002);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2003);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2004);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2005);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2006);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2007);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2008);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2009);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2010);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2011);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2012);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2013);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2014);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2015);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2016);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2017);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2018);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2019);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2020);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2021);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2022);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2023);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2024);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2025);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2026);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2027);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2028);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2029);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2030);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2031);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2032);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2033);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2034);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2035);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2036);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2037);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2038);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2039);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2040);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2041);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2042);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2043);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2044);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2045);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2046);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2047);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2048);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2049);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2050);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2051);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2052);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2053);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2054);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2055);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2056);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2057);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2058);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2059);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2060);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2061);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2062);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2063);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2064);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2065);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2066);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2067);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2068);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2069);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2070);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2071);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2072);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2073);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2074);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2075);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2076);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2077);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2078);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2079);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2080);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2081);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2082);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2083);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2084);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2085);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2086);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2087);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2088);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2089);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2090);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2091);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2092);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2093);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2094);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2095);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2096);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2097);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2098);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2099);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2100);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2101);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2102);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2103);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2104);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2105);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2106);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2107);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2108);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2109);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2110);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2111);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2112);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2113);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2114);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2115);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2116);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2117);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2118);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2119);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2120);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2121);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2122);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2123);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2124);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2125);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2126);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2127);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2128);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2129);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2130);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2131);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2132);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2133);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2134);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2135);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2136);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2137);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2138);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2139);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2140);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2141);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2142);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2143);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2144);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2145);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2146);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2147);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2148);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2149);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2150);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2151);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2152);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2153);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2154);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2155);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2156);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2157);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2158);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2159);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2160);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2161);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2162);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2163);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2164);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2165);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2166);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2167);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2168);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2169);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2170);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2171);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2172);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2173);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2174);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2175);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2176);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2177);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2178);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2179);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2180);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2181);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2182);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2183);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2184);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2185);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2186);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2187);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2188);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2189);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2190);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2191);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2192);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2193);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2194);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2195);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2196);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2197);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2198);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2199);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2200);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2201);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2202);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2203);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2204);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2205);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2206);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2207);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2208);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2209);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2210);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2211);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2212);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2213);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2214);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2215);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2216);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2217);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2218);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2219);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2220);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2221);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2222);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2223);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2224);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2225);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2226);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2227);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2228);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2229);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2230);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2231);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2232);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2233);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2234);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2235);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2236);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2237);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2238);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2239);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2240);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2241);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2242);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2243);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2244);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2245);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2246);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2247);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2248);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2249);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2250);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2251);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2252);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2253);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2254);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2255);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2256);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2257);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2258);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2259);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2260);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2261);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2262);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2263);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2264);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2265);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2266);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2267);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2268);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2269);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2270);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2271);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2272);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2273);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2274);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2275);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2276);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2277);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2278);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2279);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2280);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2281);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2282);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2283);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2284);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2285);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2286);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2287);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2288);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2289);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2290);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2291);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2292);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2293);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2294);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2295);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2296);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2297);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2298);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2299);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2300);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2301);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2302);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2303);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2304);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2305);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2306);

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "ProjectionId",
                keyValue: 2307);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 244);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 245);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 246);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 247);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 248);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 249);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 250);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 254);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 255);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 256);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 257);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 258);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 259);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 260);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 262);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 263);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 264);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 265);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 266);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 267);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 268);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 269);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 270);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 271);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 272);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 273);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 274);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 275);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 276);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 277);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 278);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 279);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 280);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 281);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 282);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 283);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 284);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 285);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 286);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 287);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 288);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 289);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 290);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 291);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 292);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 293);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 294);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 295);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 296);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 297);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 298);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 299);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 300);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 303);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 304);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 305);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 306);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 307);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 308);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 309);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 310);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 311);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 312);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 313);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 314);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 315);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 316);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 317);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 318);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 319);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 320);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 321);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 322);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 323);

            migrationBuilder.DeleteData(
                table: "ShadePlus",
                keyColumn: "ShadePlusId",
                keyValue: 324);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 244);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 245);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 246);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 247);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 248);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 249);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 250);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 254);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 255);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 256);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 257);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 258);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 259);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 260);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 262);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 263);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 264);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 265);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 266);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 267);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 268);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 269);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 270);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 271);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 272);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 273);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 274);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 275);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 276);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 277);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 278);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 279);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 280);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 281);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 282);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 283);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 284);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 285);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 286);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 287);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 288);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 289);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 290);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 291);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 292);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 293);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 294);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 295);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 296);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 297);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 298);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 299);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 300);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 303);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 304);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 305);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 306);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 307);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 308);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 309);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 310);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 311);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 312);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 313);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 314);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 315);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 316);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 317);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 318);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 319);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 320);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 321);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 322);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 323);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 324);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 325);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 326);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 327);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 328);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 329);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 330);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 331);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 332);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 333);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 334);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 335);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 336);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 337);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 338);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 339);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 340);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 341);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 342);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 343);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 344);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 345);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 346);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 347);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 348);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 349);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 350);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 351);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 352);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 353);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 354);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 355);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 356);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 357);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 358);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 359);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 360);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 361);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 362);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 363);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 364);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 365);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 366);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 367);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 368);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 369);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 370);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 371);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 372);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 373);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 374);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 375);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 376);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 377);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 378);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 379);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 380);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 381);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 382);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 383);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 384);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 385);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 386);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 387);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 388);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 389);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 390);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 391);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 392);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 393);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 394);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 395);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 396);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 397);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 398);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 399);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 400);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 401);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 402);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 403);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 404);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 405);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 406);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 407);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 408);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 409);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 410);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 411);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 412);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 413);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 414);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 415);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 416);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 417);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 418);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 419);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 420);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 421);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 422);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 423);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 424);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 425);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 426);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 427);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 428);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 429);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 430);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 431);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 432);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 433);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 434);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 435);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 436);

            migrationBuilder.DeleteData(
                table: "nonStandardRALColours",
                keyColumn: "RALColourId",
                keyValue: 437);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "wallSealingProfiles",
                keyColumn: "WallSealingProfileId",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 53);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                column: "ProductTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                column: "ProductTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                column: "ProductTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                column: "ProductTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                column: "ProductTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21,
                column: "ProductTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22,
                column: "ProductTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23,
                column: "ProductTypeId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24,
                column: "ProductTypeId",
                value: 1);
        }
    }
}
