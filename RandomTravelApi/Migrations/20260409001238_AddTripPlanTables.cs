using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RandomTravelApi.Migrations
{
    /// <inheritdoc />
    public partial class AddTripPlanTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TripPlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DestinationId = table.Column<int>(type: "INTEGER", nullable: false),
                    Season = table.Column<string>(type: "TEXT", nullable: false),
                    Lang = table.Column<string>(type: "TEXT", nullable: false),
                    Currency = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripPlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripPlans_Destinations_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "Destinations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TripPlanBudgetItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TripPlanId = table.Column<int>(type: "INTEGER", nullable: false),
                    Cat = table.Column<string>(type: "TEXT", nullable: false),
                    Amt = table.Column<string>(type: "TEXT", nullable: false),
                    Pct = table.Column<int>(type: "INTEGER", nullable: false),
                    Color = table.Column<string>(type: "TEXT", nullable: false),
                    Order = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripPlanBudgetItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripPlanBudgetItems_TripPlans_TripPlanId",
                        column: x => x.TripPlanId,
                        principalTable: "TripPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TripPlanDays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TripPlanId = table.Column<int>(type: "INTEGER", nullable: false),
                    DayNumber = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripPlanDays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripPlanDays_TripPlans_TripPlanId",
                        column: x => x.TripPlanId,
                        principalTable: "TripPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TripPlanThemes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TripPlanId = table.Column<int>(type: "INTEGER", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: false),
                    Order = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripPlanThemes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripPlanThemes_TripPlans_TripPlanId",
                        column: x => x.TripPlanId,
                        principalTable: "TripPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TripPlanTips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TripPlanId = table.Column<int>(type: "INTEGER", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: false),
                    Order = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripPlanTips", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripPlanTips_TripPlans_TripPlanId",
                        column: x => x.TripPlanId,
                        principalTable: "TripPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TripPlanActivities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TripPlanDayId = table.Column<int>(type: "INTEGER", nullable: false),
                    Time = table.Column<string>(type: "TEXT", nullable: false),
                    Dot = table.Column<string>(type: "TEXT", nullable: false),
                    Icon = table.Column<string>(type: "TEXT", nullable: false),
                    Activity = table.Column<string>(type: "TEXT", nullable: false),
                    Detail = table.Column<string>(type: "TEXT", nullable: false),
                    Tags = table.Column<string>(type: "TEXT", nullable: false),
                    Order = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripPlanActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripPlanActivities_TripPlanDays_TripPlanDayId",
                        column: x => x.TripPlanDayId,
                        principalTable: "TripPlanDays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "TripPlans",
                columns: new[] { "Id", "Currency", "DestinationId", "Lang", "Season" },
                values: new object[,]
                {
                    { 1, "VND (₫)", 1, "Vietnamese", "Mar – Aug" },
                    { 2, "JPY (¥)", 3, "Japanese", "Mar–May, Sep–Nov" },
                    { 3, "IDR (Rp)", 4, "Balinese / Indonesian", "Apr–Oct" }
                });

            migrationBuilder.InsertData(
                table: "TripPlanBudgetItems",
                columns: new[] { "Id", "Amt", "Cat", "Color", "Order", "Pct", "TripPlanId" },
                values: new object[,]
                {
                    { 1, "$25/night", "🏨 Accommodation", "#335C67", 1, 30, 1 },
                    { 2, "$15/day", "🍜 Food & Drinks", "#E09F3E", 2, 20, 1 },
                    { 3, "$8/day", "🚗 Transport", "#9E2A2B", 3, 12, 1 },
                    { 4, "$40 total", "🏄 Activities", "#6d28d9", 4, 25, 1 },
                    { 5, "$20 total", "🛍️ Shopping", "#059669", 5, 13, 1 },
                    { 6, "$80/night", "🏨 Accommodation", "#335C67", 1, 35, 2 },
                    { 7, "$40/day", "🍣 Food & Drinks", "#E09F3E", 2, 25, 2 },
                    { 8, "$15/day", "🚇 Transport", "#9E2A2B", 3, 15, 2 },
                    { 9, "$60 total", "🎮 Activities", "#6d28d9", 4, 18, 2 },
                    { 10, "$80 total", "🛍️ Shopping", "#059669", 5, 7, 2 },
                    { 11, "$30/night", "🏨 Accommodation", "#335C67", 1, 28, 3 },
                    { 12, "$20/day", "🍛 Food & Drinks", "#E09F3E", 2, 22, 3 },
                    { 13, "$10/day", "🛵 Transport", "#9E2A2B", 3, 15, 3 },
                    { 14, "$70 total", "🌺 Activities", "#6d28d9", 4, 25, 3 },
                    { 15, "$50 total", "🛍️ Shopping", "#059669", 5, 10, 3 }
                });

            migrationBuilder.InsertData(
                table: "TripPlanDays",
                columns: new[] { "Id", "DayNumber", "TripPlanId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 1 },
                    { 3, 3, 1 },
                    { 4, 1, 2 },
                    { 5, 2, 2 },
                    { 6, 3, 2 },
                    { 7, 1, 3 },
                    { 8, 2, 3 },
                    { 9, 3, 3 }
                });

            migrationBuilder.InsertData(
                table: "TripPlanThemes",
                columns: new[] { "Id", "Order", "TripPlanId", "Value" },
                values: new object[,]
                {
                    { 1, 1, 1, "Arrival & Beach" },
                    { 2, 2, 1, "Culture & Food" },
                    { 3, 3, 1, "Adventure Day" },
                    { 4, 1, 2, "Classic Tokyo" },
                    { 5, 2, 2, "Tradition Meets Future" },
                    { 6, 3, 2, "Hidden Gems" },
                    { 7, 1, 3, "Temple & Culture" },
                    { 8, 2, 3, "Nature & Rice Fields" },
                    { 9, 3, 3, "Beach & Surf" }
                });

            migrationBuilder.InsertData(
                table: "TripPlanTips",
                columns: new[] { "Id", "Order", "TripPlanId", "Value" },
                values: new object[,]
                {
                    { 1, 1, 1, "Grab a Grab bike – cheapest way around the city" },
                    { 2, 2, 1, "Try Bún Chả Cá at local markets for under $2" },
                    { 3, 3, 1, "Avoid plastic bags – bring a reusable bag" },
                    { 4, 4, 1, "Best sunset spot: My Khe Beach around 5:30 PM" },
                    { 5, 1, 2, "Get a Suica card — works on all trains and convenience stores" },
                    { 6, 2, 2, "Convenience stores (7-Eleven, Lawson) have incredible food" },
                    { 7, 3, 2, "Bow slightly when greeted — locals appreciate it" },
                    { 8, 4, 2, "Queue on the LEFT side of escalators in Tokyo" },
                    { 9, 1, 3, "Rent a scooter (~$5/day) — best way to get around Ubud" },
                    { 10, 2, 3, "Always carry a sarong for temple visits" },
                    { 11, 3, 3, "Bargain at markets but be respectful — start at 40% of price" },
                    { 12, 4, 3, "Try Nasi Campur — the ultimate Balinese mixed rice dish" }
                });

            migrationBuilder.InsertData(
                table: "TripPlanActivities",
                columns: new[] { "Id", "Activity", "Detail", "Dot", "Icon", "Order", "Tags", "Time", "TripPlanDayId" },
                values: new object[,]
                {
                    { 1, "Sunrise at My Khe Beach", "Start your trip with a peaceful walk along one of Asia's most beautiful beaches. Vendors sell fresh coconuts for just 10,000₫.", "morning", "🌅", 1, "relax,sight", "08:00", 1 },
                    { 2, "Breakfast at a local Bánh Mì stall", "Hunt down the famous Bánh Mì Phượng — voted best sandwich in the world by Anthony Bourdain. Queue early, it sells out!", "morning", "🍜", 2, "food", "10:00", 1 },
                    { 3, "Dragon Bridge & Han River Walk", "Walk across the Dragon Bridge and explore the Han riverside. Every weekend at 9PM the dragon breathes fire — plan accordingly!", "noon", "🌉", 3, "sight,culture", "13:00", 1 },
                    { 4, "Seafood dinner at Mỹ Khê", "Sit at a plastic table on the beach and order fresh grilled prawns, clams, and fish — all for under $10 per person.", "evening", "🦞", 4, "food", "19:00", 1 },
                    { 5, "Craft beer at An Thượng Street", "Da Nang's expat bar strip. Relax with a cold Đà Nẵng Craft Beer and meet fellow travelers.", "night", "🍺", 5, "night,relax", "21:00", 1 },
                    { 6, "Marble Mountains (Ngũ Hành Sơn)", "Five limestone hills with caves, temples, and panoramic views. Climb Thủy Sơn for the best vista. Entry: 40,000₫.", "morning", "🏛️", 1, "sight,culture,activity", "07:30", 2 },
                    { 7, "Lunch at Hội An Old Town", "Take a 30-min taxi to Hội An. Try Cao Lầu noodles — a dish made with water from a specific ancient well, found nowhere else.", "noon", "🌮", 2, "food,culture", "12:00", 2 },
                    { 8, "Hội An Ancient Town Exploration", "Wander the UNESCO-listed streets, cross the Japanese Covered Bridge, and browse the silk lantern shops.", "noon", "🏮", 3, "sight,culture", "15:00", 2 },
                    { 9, "Hội An Lantern Festival (if weekend)", "On the 14th of every lunar month, the town turns off electric lights and floats lanterns on the river. Magical.", "evening", "🕯️", 4, "culture,sight", "18:00", 2 },
                    { 10, "Night market street food crawl", "End the night at Hội An Night Market — White Rose dumplings, Phở, and Chè dessert soups under $5 total.", "night", "🛺", 5, "food,night", "20:30", 2 },
                    { 11, "Bà Nà Hills & Golden Bridge", "Take the cable car up (one of the world's longest) to reach the famous Golden Bridge held by giant stone hands. Book tickets online to skip queues.", "morning", "🏔️", 1, "activity,sight", "06:30", 3 },
                    { 12, "Buffet lunch at Bà Nà Summit", "The summit has a buffet restaurant with panoramic cloud views. Slightly pricey but the views are unmatched.", "noon", "🍱", 2, "food", "12:00", 3 },
                    { 13, "Surfing lesson at Non Nước Beach", "Da Nang has excellent surf from Sep–Dec. Grab a 2-hour beginner lesson with board rental for ~$20.", "noon", "🏄", 3, "activity,relax", "15:00", 3 },
                    { 14, "Final sunset & reflection", "Watch your last Da Nang sunset from the beach with a cold drink. The sky turns crimson over the South China Sea.", "evening", "🌊", 4, "relax,sight", "18:30", 3 },
                    { 15, "Souvenir shopping at Han Market", "Grab silk scarves, lacquerware, and Vietnamese coffee to take home. Bargain politely — start at 50% of asking price.", "night", "🛍️", 5, "activity", "20:00", 3 },
                    { 16, "Senso-ji Temple at dawn", "Arrive at Asakusa before 8AM to experience Senso-ji without the tourist crowds. The temple complex is free to enter.", "morning", "⛩️", 1, "culture,sight", "08:00", 4 },
                    { 17, "Tsukiji Outer Market breakfast", "Eat the freshest sushi of your life. Try a tuna sashimi bowl (tuna don) from Daiwa Sushi — expect a short queue.", "morning", "🍣", 2, "food", "10:30", 4 },
                    { 18, "Tokyo Tower & Zōjō-ji Temple", "Catch the classic Tokyo Tower view from Zōjō-ji Temple courtyard — free, and more photogenic than the tower itself.", "noon", "🗼", 3, "sight", "14:00", 4 },
                    { 19, "Shibuya Crossing at rush hour", "Stand on the second floor of Starbucks overlooking the world's busiest pedestrian crossing. Truly a spectacle.", "evening", "🌆", 4, "sight,culture", "17:00", 4 },
                    { 20, "Ramen at Ichiran Shibuya", "Solo ramen booths — no social pressure, pure focus on the bowl. The rich tonkotsu broth is worth every yen.", "night", "🍜", 5, "food,night", "20:00", 4 },
                    { 21, "Akihabara Electric Town", "Wander the floors of multi-story electronics and anime shops. Don't miss the retro game stores on the upper floors.", "morning", "🎮", 1, "activity,culture", "09:00", 5 },
                    { 22, "Conveyor belt sushi (Kaiten-zushi)", "Grab lunch at a kaiten-zushi chain like Sushiro. Pay per plate, average ¥110–¥330 per plate. Efficient and delicious.", "noon", "🍱", 2, "food", "12:00", 5 },
                    { 23, "Ueno Park & Museums", "Stroll through Ueno Park. In spring it's the best cherry blossom spot in Tokyo. The Tokyo National Museum costs ¥1000.", "noon", "🌸", 3, "sight,culture", "14:30", 5 },
                    { 24, "Shinjuku Kabukichō night walk", "Explore the neon-lit entertainment district. Don't miss the Godzilla head on top of the Gracery Hotel.", "evening", "🏙️", 4, "sight,night", "18:00", 5 },
                    { 25, "Golden Gai tiny bar experience", "Duck into one of the 200 tiny bars in Golden Gai. Most seat 6–8 people. Order whatever the bartender recommends.", "night", "🥃", 5, "night,culture", "20:30", 5 },
                    { 26, "TeamLab Planets (Toyosu)", "Arrive at opening for the immersive digital art experience. The floating flower garden and reflective water rooms are surreal.", "morning", "🐟", 1, "activity,sight", "07:00", 6 },
                    { 27, "Harajuku Takeshita Street", "The birthplace of Tokyo street fashion. Grab a rainbow cotton candy or a monster crepe while people-watching.", "noon", "🍡", 2, "food,culture", "12:00", 6 },
                    { 28, "Meiji Jingu Shrine & Forest", "Walk the peaceful forest path to Meiji Shrine — 70,000 trees surround it. A calm contrast to Harajuku's chaos.", "noon", "🌿", 3, "nature,culture", "15:00", 6 },
                    { 29, "Tokyo Skytree sunset view", "At 634m, the Skytree gives a 360° panorama of Tokyo glittering at dusk. Book tickets in advance to avoid queues.", "evening", "🗼", 4, "sight", "18:00", 6 },
                    { 30, "Farewell izakaya dinner", "End your Tokyo trip at a traditional izakaya. Order yakitori, edamame, karaage, and cold Sapporo beer. Kanpai!", "night", "🍶", 5, "food,night", "20:00", 6 },
                    { 31, "Sunrise at Pura Lempuyang", "The Gates of Heaven temple with Mount Agung as backdrop. Arrive before 6AM to beat the queue and get the shot.", "morning", "🌅", 1, "sight,culture", "06:00", 7 },
                    { 32, "Besakih Mother Temple", "Bali's holiest temple complex on the slopes of Mount Agung. Wear a sarong available to rent at entrance for free.", "morning", "🛕", 2, "culture,sight", "10:00", 7 },
                    { 33, "Lunch at a warung (local eatery)", "Find a roadside warung and order Nasi Goreng with a fresh coconut — total cost under $3.", "noon", "🥥", 3, "food", "13:00", 7 },
                    { 34, "Ubud Monkey Forest", "Walk among hundreds of macaques in a sacred forest. Keep your belongings secure — they will steal sunglasses!", "evening", "🐒", 4, "activity,nature", "16:00", 7 },
                    { 35, "Kecak Fire Dance at Uluwatu", "Watch the hypnotic Kecak dance performance at cliff-top Uluwatu Temple as the sun sets behind the Indian Ocean.", "night", "💃", 5, "culture,night", "19:30", 7 },
                    { 36, "Tegallalang Rice Terraces", "Walk through cascading emerald rice paddies. Go early before the tour buses arrive. A coffee with a view costs $3.", "morning", "🌾", 1, "nature,sight", "08:00", 8 },
                    { 37, "Kopi Luwak tasting experience", "Visit a coffee plantation and try the famous civet coffee. The plantation tour is free if you buy a cup.", "morning", "☕", 2, "food,culture", "11:00", 8 },
                    { 38, "Yoga class at The Yoga Barn", "Ubud is Bali's spiritual capital. A drop-in yoga class costs ~$12 and is set in a beautiful jungle shala.", "noon", "🧘", 3, "relax,activity", "14:00", 8 },
                    { 39, "Tirta Empul Holy Spring Temple", "Participate in the melukat purification ritual in the sacred spring pools. One of Bali's most authentic experiences.", "evening", "🛁", 4, "culture,relax", "17:00", 8 },
                    { 40, "Ubud Night Market satay & desserts", "The Ubud night market fills with satay skewers, jamu juice, and bubur injin (black rice pudding). Heaven for $5.", "night", "🍢", 5, "food,night", "20:00", 8 },
                    { 41, "Surf lesson at Kuta Beach", "Bali's most famous surf break. A 2-hour beginner lesson with equipment costs ~$20. Instructors are extremely patient!", "morning", "🏄", 1, "activity", "07:00", 9 },
                    { 42, "Snorkeling at Blue Lagoon", "Crystal waters and vibrant coral reefs near Padang Bai. Rent gear for $5 and jump right in.", "noon", "🌊", 2, "activity,nature", "12:00", 9 },
                    { 43, "Traditional Balinese massage", "End your active day with a 90-min Balinese massage at a spa in Seminyak. Costs $15–25 for full body.", "noon", "💆", 3, "relax", "15:00", 9 },
                    { 44, "Tanah Lot Temple at sunset", "Bali's most photographed sea temple perches on a rock surrounded by waves. The golden hour here is surreal.", "evening", "🌅", 4, "sight,culture", "18:00", 9 },
                    { 45, "Farewell cocktails at Seminyak rooftop", "Toast your Bali adventure at a Seminyak rooftop bar with a Bali Sunrise cocktail as the night lights up.", "night", "🍹", 5, "night,relax", "20:30", 9 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_TripPlanActivities_TripPlanDayId",
                table: "TripPlanActivities",
                column: "TripPlanDayId");

            migrationBuilder.CreateIndex(
                name: "IX_TripPlanBudgetItems_TripPlanId",
                table: "TripPlanBudgetItems",
                column: "TripPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_TripPlanDays_TripPlanId",
                table: "TripPlanDays",
                column: "TripPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_TripPlans_DestinationId",
                table: "TripPlans",
                column: "DestinationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TripPlanThemes_TripPlanId",
                table: "TripPlanThemes",
                column: "TripPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_TripPlanTips_TripPlanId",
                table: "TripPlanTips",
                column: "TripPlanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TripPlanActivities");

            migrationBuilder.DropTable(
                name: "TripPlanBudgetItems");

            migrationBuilder.DropTable(
                name: "TripPlanThemes");

            migrationBuilder.DropTable(
                name: "TripPlanTips");

            migrationBuilder.DropTable(
                name: "TripPlanDays");

            migrationBuilder.DropTable(
                name: "TripPlans");
        }
    }
}
