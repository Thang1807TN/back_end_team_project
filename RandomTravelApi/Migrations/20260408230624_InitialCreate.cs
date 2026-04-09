using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RandomTravelApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Destinations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Country = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Budget = table.Column<string>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Destinations", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Destinations",
                columns: new[] { "Id", "Budget", "Country", "Description", "ImageUrl", "Name", "Type" },
                values: new object[,]
                {
                    { 1, "$300–$500", "Vietnam", "A coastal gem with white sandy beaches, the iconic Dragon Bridge, and some of the best seafood in Southeast Asia. Perfect for budget travelers who want sun and culture.", "https://images.unsplash.com/photo-1559592413-7cec4d0cae2b?w=800&h=600&fit=crop", "Da Nang", "beach" },
                    { 2, "$2000–$3500", "Switzerland", "Breathtaking snow-capped peaks, crystal-clear lakes, and charming alpine villages. A dream destination for hikers and nature lovers seeking dramatic landscapes.", "https://images.unsplash.com/photo-1506905925346-21bda4d32df4?w=800&h=600&fit=crop", "Swiss Alps", "nature" },
                    { 3, "$1200–$2000", "Japan", "Where ancient temples meet futuristic neon lights. Tokyo is a city of contrasts — from the serene Shinjuku Gyoen to the electric buzz of Akihabara.", "https://images.unsplash.com/photo-1540959733332-eab4deabeeaf?w=800&h=600&fit=crop", "Tokyo", "city" },
                    { 4, "$600–$1000", "Indonesia", "The Island of Gods — lush rice terraces, sacred temples, vibrant surf culture, and stunning sunsets over Tanah Lot make Bali an irresistible paradise.", "https://images.unsplash.com/photo-1537953773345-d172ccf13cf1?w=800&h=600&fit=crop", "Bali", "beach" },
                    { 5, "$1500–$2800", "Argentina", "At the end of the world lies one of Earth's most dramatic landscapes. Torres del Paine's jagged peaks, glaciers, and roaring winds call to the boldest adventurers.", "https://images.unsplash.com/photo-1531761535209-180857e963b9?w=800&h=600&fit=crop", "Patagonia", "adventure" },
                    { 6, "$200–$400", "Vietnam", "Wander narrow streets of the Old Quarter, sip egg coffee, and eat the world's best pho for $1. Hanoi is the budget traveler's ultimate dream city.", "https://images.unsplash.com/photo-1555921015-5532091f6026?w=800&h=600&fit=crop", "Hanoi", "cheap" },
                    { 7, "$2000–$3200", "New Zealand", "Bungee jumping, skydiving, jet-boating — Queenstown is the adrenaline capital of the world, set against the jaw-dropping backdrop of the Remarkables mountains.", "https://images.unsplash.com/photo-1507699622108-4be3abd695ad?w=800&h=600&fit=crop", "Queenstown", "adventure" },
                    { 8, "$900–$1500", "Spain", "Gaudí's surreal architecture, tapas at midnight, sun-kissed beaches, and an electrifying nightlife. Barcelona lives and breathes culture around every corner.", "https://images.unsplash.com/photo-1523531294919-4bcd7c65e216?w=800&h=600&fit=crop", "Barcelona", "city" },
                    { 9, "$3000–$6000", "Maldives", "Overwater bungalows, fluorescent blue lagoons, and coral reefs teeming with life. The Maldives is the ultimate luxury beach escape — sheer bliss.", "https://images.unsplash.com/photo-1514282401047-d79a71a590e8?w=800&h=600&fit=crop", "Maldives", "beach" },
                    { 10, "$1400–$2500", "Canada", "Emerald turquoise lakes, snow-dusted peaks, and wildlife at every turn. Banff National Park is Canada's crown jewel and a photographer's paradise.", "https://images.unsplash.com/photo-1502481851512-e9e2529bfbf9?w=800&h=600&fit=crop", "Banff", "nature" },
                    { 11, "$250–$450", "Thailand", "Ancient temples, vibrant night markets, cooking classes, and elephant sanctuaries — Chiang Mai packs incredible experiences at wallet-friendly prices.", "https://images.unsplash.com/photo-1506665531195-3566af2b4dfa?w=800&h=600&fit=crop", "Chiang Mai", "cheap" },
                    { 12, "$1800–$3000", "Greece", "Iconic blue-domed churches, cliffside whitewashed villages, and sunsets that paint the Aegean gold. Santorini is romance bottled in an island.", "https://images.unsplash.com/photo-1570077188670-e3a8d69ac5ff?w=800&h=600&fit=crop", "Santorini", "beach" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Destinations");
        }
    }
}
