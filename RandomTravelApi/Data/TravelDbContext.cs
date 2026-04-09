using Microsoft.EntityFrameworkCore;
using RandomTravelApi.Models;

namespace RandomTravelApi.Data
{
    public class TravelDbContext : DbContext
    {
        public TravelDbContext(DbContextOptions<TravelDbContext> options)
            : base(options)
        {
        }

        public DbSet<Destination> Destinations => Set<Destination>();
        public DbSet<TripPlan> TripPlans => Set<TripPlan>();
        public DbSet<TripPlanTheme> TripPlanThemes => Set<TripPlanTheme>();
        public DbSet<TripPlanTip> TripPlanTips => Set<TripPlanTip>();
        public DbSet<TripPlanBudgetItem> TripPlanBudgetItems => Set<TripPlanBudgetItem>();
        public DbSet<TripPlanDay> TripPlanDays => Set<TripPlanDay>();
        public DbSet<TripPlanActivity> TripPlanActivities => Set<TripPlanActivity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Destination>().HasData(
                new Destination
                {
                    Id = 1,
                    Name = "Da Nang",
                    Country = "Vietnam",
                    Type = "beach",
                    Description = "A coastal gem with white sandy beaches, the iconic Dragon Bridge, and some of the best seafood in Southeast Asia. Perfect for budget travelers who want sun and culture.",
                    Budget = "$300–$500",
                    ImageUrl = "https://images.unsplash.com/photo-1559592413-7cec4d0cae2b?w=800&h=600&fit=crop"
                },
                new Destination
                {
                    Id = 2,
                    Name = "Swiss Alps",
                    Country = "Switzerland",
                    Type = "nature",
                    Description = "Breathtaking snow-capped peaks, crystal-clear lakes, and charming alpine villages. A dream destination for hikers and nature lovers seeking dramatic landscapes.",
                    Budget = "$2000–$3500",
                    ImageUrl = "https://images.unsplash.com/photo-1506905925346-21bda4d32df4?w=800&h=600&fit=crop"
                },
                new Destination
                {
                    Id = 3,
                    Name = "Tokyo",
                    Country = "Japan",
                    Type = "city",
                    Description = "Where ancient temples meet futuristic neon lights. Tokyo is a city of contrasts — from the serene Shinjuku Gyoen to the electric buzz of Akihabara.",
                    Budget = "$1200–$2000",
                    ImageUrl = "https://images.unsplash.com/photo-1540959733332-eab4deabeeaf?w=800&h=600&fit=crop"
                },
                new Destination
                {
                    Id = 4,
                    Name = "Bali",
                    Country = "Indonesia",
                    Type = "beach",
                    Description = "The Island of Gods — lush rice terraces, sacred temples, vibrant surf culture, and stunning sunsets over Tanah Lot make Bali an irresistible paradise.",
                    Budget = "$600–$1000",
                    ImageUrl = "https://images.unsplash.com/photo-1537953773345-d172ccf13cf1?w=800&h=600&fit=crop"
                },
                new Destination
                {
                    Id = 5,
                    Name = "Patagonia",
                    Country = "Argentina",
                    Type = "adventure",
                    Description = "At the end of the world lies one of Earth's most dramatic landscapes. Torres del Paine's jagged peaks, glaciers, and roaring winds call to the boldest adventurers.",
                    Budget = "$1500–$2800",
                    ImageUrl = "https://images.unsplash.com/photo-1531761535209-180857e963b9?w=800&h=600&fit=crop"
                },
                new Destination
                {
                    Id = 6,
                    Name = "Hanoi",
                    Country = "Vietnam",
                    Type = "cheap",
                    Description = "Wander narrow streets of the Old Quarter, sip egg coffee, and eat the world's best pho for $1. Hanoi is the budget traveler's ultimate dream city.",
                    Budget = "$200–$400",
                    ImageUrl = "https://images.unsplash.com/photo-1555921015-5532091f6026?w=800&h=600&fit=crop"
                },
                new Destination
                {
                    Id = 7,
                    Name = "Queenstown",
                    Country = "New Zealand",
                    Type = "adventure",
                    Description = "Bungee jumping, skydiving, jet-boating — Queenstown is the adrenaline capital of the world, set against the jaw-dropping backdrop of the Remarkables mountains.",
                    Budget = "$2000–$3200",
                    ImageUrl = "https://images.unsplash.com/photo-1507699622108-4be3abd695ad?w=800&h=600&fit=crop"
                },
                new Destination
                {
                    Id = 8,
                    Name = "Barcelona",
                    Country = "Spain",
                    Type = "city",
                    Description = "Gaudí's surreal architecture, tapas at midnight, sun-kissed beaches, and an electrifying nightlife. Barcelona lives and breathes culture around every corner.",
                    Budget = "$900–$1500",
                    ImageUrl = "https://images.unsplash.com/photo-1523531294919-4bcd7c65e216?w=800&h=600&fit=crop"
                },
                new Destination
                {
                    Id = 9,
                    Name = "Maldives",
                    Country = "Maldives",
                    Type = "beach",
                    Description = "Overwater bungalows, fluorescent blue lagoons, and coral reefs teeming with life. The Maldives is the ultimate luxury beach escape — sheer bliss.",
                    Budget = "$3000–$6000",
                    ImageUrl = "https://images.unsplash.com/photo-1514282401047-d79a71a590e8?w=800&h=600&fit=crop"
                },
                new Destination
                {
                    Id = 10,
                    Name = "Banff",
                    Country = "Canada",
                    Type = "nature",
                    Description = "Emerald turquoise lakes, snow-dusted peaks, and wildlife at every turn. Banff National Park is Canada's crown jewel and a photographer's paradise.",
                    Budget = "$1400–$2500",
                    ImageUrl = "https://images.unsplash.com/photo-1502481851512-e9e2529bfbf9?w=800&h=600&fit=crop"
                },
                new Destination
                {
                    Id = 11,
                    Name = "Chiang Mai",
                    Country = "Thailand",
                    Type = "cheap",
                    Description = "Ancient temples, vibrant night markets, cooking classes, and elephant sanctuaries — Chiang Mai packs incredible experiences at wallet-friendly prices.",
                    Budget = "$250–$450",
                    ImageUrl = "https://images.unsplash.com/photo-1506665531195-3566af2b4dfa?w=800&h=600&fit=crop"
                },
                new Destination
                {
                    Id = 12,
                    Name = "Santorini",
                    Country = "Greece",
                    Type = "beach",
                    Description = "Iconic blue-domed churches, cliffside whitewashed villages, and sunsets that paint the Aegean gold. Santorini is romance bottled in an island.",
                    Budget = "$1800–$3000",
                    ImageUrl = "https://images.unsplash.com/photo-1570077188670-e3a8d69ac5ff?w=800&h=600&fit=crop"
                }
            );

            modelBuilder.Entity<TripPlan>().HasData(
                new TripPlan { Id = 1, DestinationId = 1, Season = "Mar – Aug", Lang = "Vietnamese", Currency = "VND (₫)" },
                new TripPlan { Id = 2, DestinationId = 3, Season = "Mar–May, Sep–Nov", Lang = "Japanese", Currency = "JPY (¥)" },
                new TripPlan { Id = 3, DestinationId = 4, Season = "Apr–Oct", Lang = "Balinese / Indonesian", Currency = "IDR (Rp)" }
            );

            modelBuilder.Entity<TripPlanTheme>().HasData(
                new TripPlanTheme { Id = 1, TripPlanId = 1, Value = "Arrival & Beach", Order = 1 },
                new TripPlanTheme { Id = 2, TripPlanId = 1, Value = "Culture & Food", Order = 2 },
                new TripPlanTheme { Id = 3, TripPlanId = 1, Value = "Adventure Day", Order = 3 },

                new TripPlanTheme { Id = 4, TripPlanId = 2, Value = "Classic Tokyo", Order = 1 },
                new TripPlanTheme { Id = 5, TripPlanId = 2, Value = "Tradition Meets Future", Order = 2 },
                new TripPlanTheme { Id = 6, TripPlanId = 2, Value = "Hidden Gems", Order = 3 },

                new TripPlanTheme { Id = 7, TripPlanId = 3, Value = "Temple & Culture", Order = 1 },
                new TripPlanTheme { Id = 8, TripPlanId = 3, Value = "Nature & Rice Fields", Order = 2 },
                new TripPlanTheme { Id = 9, TripPlanId = 3, Value = "Beach & Surf", Order = 3 }
            );

            modelBuilder.Entity<TripPlanTip>().HasData(
                new TripPlanTip { Id = 1, TripPlanId = 1, Value = "Grab a Grab bike – cheapest way around the city", Order = 1 },
                new TripPlanTip { Id = 2, TripPlanId = 1, Value = "Try Bún Chả Cá at local markets for under $2", Order = 2 },
                new TripPlanTip { Id = 3, TripPlanId = 1, Value = "Avoid plastic bags – bring a reusable bag", Order = 3 },
                new TripPlanTip { Id = 4, TripPlanId = 1, Value = "Best sunset spot: My Khe Beach around 5:30 PM", Order = 4 },

                new TripPlanTip { Id = 5, TripPlanId = 2, Value = "Get a Suica card — works on all trains and convenience stores", Order = 1 },
                new TripPlanTip { Id = 6, TripPlanId = 2, Value = "Convenience stores (7-Eleven, Lawson) have incredible food", Order = 2 },
                new TripPlanTip { Id = 7, TripPlanId = 2, Value = "Bow slightly when greeted — locals appreciate it", Order = 3 },
                new TripPlanTip { Id = 8, TripPlanId = 2, Value = "Queue on the LEFT side of escalators in Tokyo", Order = 4 },

                new TripPlanTip { Id = 9, TripPlanId = 3, Value = "Rent a scooter (~$5/day) — best way to get around Ubud", Order = 1 },
                new TripPlanTip { Id = 10, TripPlanId = 3, Value = "Always carry a sarong for temple visits", Order = 2 },
                new TripPlanTip { Id = 11, TripPlanId = 3, Value = "Bargain at markets but be respectful — start at 40% of price", Order = 3 },
                new TripPlanTip { Id = 12, TripPlanId = 3, Value = "Try Nasi Campur — the ultimate Balinese mixed rice dish", Order = 4 }
            );

            modelBuilder.Entity<TripPlanBudgetItem>().HasData(
                new TripPlanBudgetItem { Id = 1, TripPlanId = 1, Cat = "🏨 Accommodation", Amt = "$25/night", Pct = 30, Color = "#335C67", Order = 1 },
                new TripPlanBudgetItem { Id = 2, TripPlanId = 1, Cat = "🍜 Food & Drinks", Amt = "$15/day", Pct = 20, Color = "#E09F3E", Order = 2 },
                new TripPlanBudgetItem { Id = 3, TripPlanId = 1, Cat = "🚗 Transport", Amt = "$8/day", Pct = 12, Color = "#9E2A2B", Order = 3 },
                new TripPlanBudgetItem { Id = 4, TripPlanId = 1, Cat = "🏄 Activities", Amt = "$40 total", Pct = 25, Color = "#6d28d9", Order = 4 },
                new TripPlanBudgetItem { Id = 5, TripPlanId = 1, Cat = "🛍️ Shopping", Amt = "$20 total", Pct = 13, Color = "#059669", Order = 5 },

                new TripPlanBudgetItem { Id = 6, TripPlanId = 2, Cat = "🏨 Accommodation", Amt = "$80/night", Pct = 35, Color = "#335C67", Order = 1 },
                new TripPlanBudgetItem { Id = 7, TripPlanId = 2, Cat = "🍣 Food & Drinks", Amt = "$40/day", Pct = 25, Color = "#E09F3E", Order = 2 },
                new TripPlanBudgetItem { Id = 8, TripPlanId = 2, Cat = "🚇 Transport", Amt = "$15/day", Pct = 15, Color = "#9E2A2B", Order = 3 },
                new TripPlanBudgetItem { Id = 9, TripPlanId = 2, Cat = "🎮 Activities", Amt = "$60 total", Pct = 18, Color = "#6d28d9", Order = 4 },
                new TripPlanBudgetItem { Id = 10, TripPlanId = 2, Cat = "🛍️ Shopping", Amt = "$80 total", Pct = 7, Color = "#059669", Order = 5 },

                new TripPlanBudgetItem { Id = 11, TripPlanId = 3, Cat = "🏨 Accommodation", Amt = "$30/night", Pct = 28, Color = "#335C67", Order = 1 },
                new TripPlanBudgetItem { Id = 12, TripPlanId = 3, Cat = "🍛 Food & Drinks", Amt = "$20/day", Pct = 22, Color = "#E09F3E", Order = 2 },
                new TripPlanBudgetItem { Id = 13, TripPlanId = 3, Cat = "🛵 Transport", Amt = "$10/day", Pct = 15, Color = "#9E2A2B", Order = 3 },
                new TripPlanBudgetItem { Id = 14, TripPlanId = 3, Cat = "🌺 Activities", Amt = "$70 total", Pct = 25, Color = "#6d28d9", Order = 4 },
                new TripPlanBudgetItem { Id = 15, TripPlanId = 3, Cat = "🛍️ Shopping", Amt = "$50 total", Pct = 10, Color = "#059669", Order = 5 }
            );

            modelBuilder.Entity<TripPlanDay>().HasData(
                new TripPlanDay { Id = 1, TripPlanId = 1, DayNumber = 1 },
                new TripPlanDay { Id = 2, TripPlanId = 1, DayNumber = 2 },
                new TripPlanDay { Id = 3, TripPlanId = 1, DayNumber = 3 },

                new TripPlanDay { Id = 4, TripPlanId = 2, DayNumber = 1 },
                new TripPlanDay { Id = 5, TripPlanId = 2, DayNumber = 2 },
                new TripPlanDay { Id = 6, TripPlanId = 2, DayNumber = 3 },

                new TripPlanDay { Id = 7, TripPlanId = 3, DayNumber = 1 },
                new TripPlanDay { Id = 8, TripPlanId = 3, DayNumber = 2 },
                new TripPlanDay { Id = 9, TripPlanId = 3, DayNumber = 3 }
            );

            modelBuilder.Entity<TripPlanActivity>().HasData(
                new TripPlanActivity { Id = 1, TripPlanDayId = 1, Time = "08:00", Dot = "morning", Icon = "🌅", Activity = "Sunrise at My Khe Beach", Detail = "Start your trip with a peaceful walk along one of Asia's most beautiful beaches. Vendors sell fresh coconuts for just 10,000₫.", Tags = "relax,sight", Order = 1 },
                new TripPlanActivity { Id = 2, TripPlanDayId = 1, Time = "10:00", Dot = "morning", Icon = "🍜", Activity = "Breakfast at a local Bánh Mì stall", Detail = "Hunt down the famous Bánh Mì Phượng — voted best sandwich in the world by Anthony Bourdain. Queue early, it sells out!", Tags = "food", Order = 2 },
                new TripPlanActivity { Id = 3, TripPlanDayId = 1, Time = "13:00", Dot = "noon", Icon = "🌉", Activity = "Dragon Bridge & Han River Walk", Detail = "Walk across the Dragon Bridge and explore the Han riverside. Every weekend at 9PM the dragon breathes fire — plan accordingly!", Tags = "sight,culture", Order = 3 },
                new TripPlanActivity { Id = 4, TripPlanDayId = 1, Time = "19:00", Dot = "evening", Icon = "🦞", Activity = "Seafood dinner at Mỹ Khê", Detail = "Sit at a plastic table on the beach and order fresh grilled prawns, clams, and fish — all for under $10 per person.", Tags = "food", Order = 4 },
                new TripPlanActivity { Id = 5, TripPlanDayId = 1, Time = "21:00", Dot = "night", Icon = "🍺", Activity = "Craft beer at An Thượng Street", Detail = "Da Nang's expat bar strip. Relax with a cold Đà Nẵng Craft Beer and meet fellow travelers.", Tags = "night,relax", Order = 5 },

                new TripPlanActivity { Id = 6, TripPlanDayId = 2, Time = "07:30", Dot = "morning", Icon = "🏛️", Activity = "Marble Mountains (Ngũ Hành Sơn)", Detail = "Five limestone hills with caves, temples, and panoramic views. Climb Thủy Sơn for the best vista. Entry: 40,000₫.", Tags = "sight,culture,activity", Order = 1 },
                new TripPlanActivity { Id = 7, TripPlanDayId = 2, Time = "12:00", Dot = "noon", Icon = "🌮", Activity = "Lunch at Hội An Old Town", Detail = "Take a 30-min taxi to Hội An. Try Cao Lầu noodles — a dish made with water from a specific ancient well, found nowhere else.", Tags = "food,culture", Order = 2 },
                new TripPlanActivity { Id = 8, TripPlanDayId = 2, Time = "15:00", Dot = "noon", Icon = "🏮", Activity = "Hội An Ancient Town Exploration", Detail = "Wander the UNESCO-listed streets, cross the Japanese Covered Bridge, and browse the silk lantern shops.", Tags = "sight,culture", Order = 3 },
                new TripPlanActivity { Id = 9, TripPlanDayId = 2, Time = "18:00", Dot = "evening", Icon = "🕯️", Activity = "Hội An Lantern Festival (if weekend)", Detail = "On the 14th of every lunar month, the town turns off electric lights and floats lanterns on the river. Magical.", Tags = "culture,sight", Order = 4 },
                new TripPlanActivity { Id = 10, TripPlanDayId = 2, Time = "20:30", Dot = "night", Icon = "🛺", Activity = "Night market street food crawl", Detail = "End the night at Hội An Night Market — White Rose dumplings, Phở, and Chè dessert soups under $5 total.", Tags = "food,night", Order = 5 },

                new TripPlanActivity { Id = 11, TripPlanDayId = 3, Time = "06:30", Dot = "morning", Icon = "🏔️", Activity = "Bà Nà Hills & Golden Bridge", Detail = "Take the cable car up (one of the world's longest) to reach the famous Golden Bridge held by giant stone hands. Book tickets online to skip queues.", Tags = "activity,sight", Order = 1 },
                new TripPlanActivity { Id = 12, TripPlanDayId = 3, Time = "12:00", Dot = "noon", Icon = "🍱", Activity = "Buffet lunch at Bà Nà Summit", Detail = "The summit has a buffet restaurant with panoramic cloud views. Slightly pricey but the views are unmatched.", Tags = "food", Order = 2 },
                new TripPlanActivity { Id = 13, TripPlanDayId = 3, Time = "15:00", Dot = "noon", Icon = "🏄", Activity = "Surfing lesson at Non Nước Beach", Detail = "Da Nang has excellent surf from Sep–Dec. Grab a 2-hour beginner lesson with board rental for ~$20.", Tags = "activity,relax", Order = 3 },
                new TripPlanActivity { Id = 14, TripPlanDayId = 3, Time = "18:30", Dot = "evening", Icon = "🌊", Activity = "Final sunset & reflection", Detail = "Watch your last Da Nang sunset from the beach with a cold drink. The sky turns crimson over the South China Sea.", Tags = "relax,sight", Order = 4 },
                new TripPlanActivity { Id = 15, TripPlanDayId = 3, Time = "20:00", Dot = "night", Icon = "🛍️", Activity = "Souvenir shopping at Han Market", Detail = "Grab silk scarves, lacquerware, and Vietnamese coffee to take home. Bargain politely — start at 50% of asking price.", Tags = "activity", Order = 5 },

                new TripPlanActivity { Id = 16, TripPlanDayId = 4, Time = "08:00", Dot = "morning", Icon = "⛩️", Activity = "Senso-ji Temple at dawn", Detail = "Arrive at Asakusa before 8AM to experience Senso-ji without the tourist crowds. The temple complex is free to enter.", Tags = "culture,sight", Order = 1 },
                new TripPlanActivity { Id = 17, TripPlanDayId = 4, Time = "10:30", Dot = "morning", Icon = "🍣", Activity = "Tsukiji Outer Market breakfast", Detail = "Eat the freshest sushi of your life. Try a tuna sashimi bowl (tuna don) from Daiwa Sushi — expect a short queue.", Tags = "food", Order = 2 },
                new TripPlanActivity { Id = 18, TripPlanDayId = 4, Time = "14:00", Dot = "noon", Icon = "🗼", Activity = "Tokyo Tower & Zōjō-ji Temple", Detail = "Catch the classic Tokyo Tower view from Zōjō-ji Temple courtyard — free, and more photogenic than the tower itself.", Tags = "sight", Order = 3 },
                new TripPlanActivity { Id = 19, TripPlanDayId = 4, Time = "17:00", Dot = "evening", Icon = "🌆", Activity = "Shibuya Crossing at rush hour", Detail = "Stand on the second floor of Starbucks overlooking the world's busiest pedestrian crossing. Truly a spectacle.", Tags = "sight,culture", Order = 4 },
                new TripPlanActivity { Id = 20, TripPlanDayId = 4, Time = "20:00", Dot = "night", Icon = "🍜", Activity = "Ramen at Ichiran Shibuya", Detail = "Solo ramen booths — no social pressure, pure focus on the bowl. The rich tonkotsu broth is worth every yen.", Tags = "food,night", Order = 5 },

                new TripPlanActivity { Id = 21, TripPlanDayId = 5, Time = "09:00", Dot = "morning", Icon = "🎮", Activity = "Akihabara Electric Town", Detail = "Wander the floors of multi-story electronics and anime shops. Don't miss the retro game stores on the upper floors.", Tags = "activity,culture", Order = 1 },
                new TripPlanActivity { Id = 22, TripPlanDayId = 5, Time = "12:00", Dot = "noon", Icon = "🍱", Activity = "Conveyor belt sushi (Kaiten-zushi)", Detail = "Grab lunch at a kaiten-zushi chain like Sushiro. Pay per plate, average ¥110–¥330 per plate. Efficient and delicious.", Tags = "food", Order = 2 },
                new TripPlanActivity { Id = 23, TripPlanDayId = 5, Time = "14:30", Dot = "noon", Icon = "🌸", Activity = "Ueno Park & Museums", Detail = "Stroll through Ueno Park. In spring it's the best cherry blossom spot in Tokyo. The Tokyo National Museum costs ¥1000.", Tags = "sight,culture", Order = 3 },
                new TripPlanActivity { Id = 24, TripPlanDayId = 5, Time = "18:00", Dot = "evening", Icon = "🏙️", Activity = "Shinjuku Kabukichō night walk", Detail = "Explore the neon-lit entertainment district. Don't miss the Godzilla head on top of the Gracery Hotel.", Tags = "sight,night", Order = 4 },
                new TripPlanActivity { Id = 25, TripPlanDayId = 5, Time = "20:30", Dot = "night", Icon = "🥃", Activity = "Golden Gai tiny bar experience", Detail = "Duck into one of the 200 tiny bars in Golden Gai. Most seat 6–8 people. Order whatever the bartender recommends.", Tags = "night,culture", Order = 5 },

                new TripPlanActivity { Id = 26, TripPlanDayId = 6, Time = "07:00", Dot = "morning", Icon = "🐟", Activity = "TeamLab Planets (Toyosu)", Detail = "Arrive at opening for the immersive digital art experience. The floating flower garden and reflective water rooms are surreal.", Tags = "activity,sight", Order = 1 },
                new TripPlanActivity { Id = 27, TripPlanDayId = 6, Time = "12:00", Dot = "noon", Icon = "🍡", Activity = "Harajuku Takeshita Street", Detail = "The birthplace of Tokyo street fashion. Grab a rainbow cotton candy or a monster crepe while people-watching.", Tags = "food,culture", Order = 2 },
                new TripPlanActivity { Id = 28, TripPlanDayId = 6, Time = "15:00", Dot = "noon", Icon = "🌿", Activity = "Meiji Jingu Shrine & Forest", Detail = "Walk the peaceful forest path to Meiji Shrine — 70,000 trees surround it. A calm contrast to Harajuku's chaos.", Tags = "nature,culture", Order = 3 },
                new TripPlanActivity { Id = 29, TripPlanDayId = 6, Time = "18:00", Dot = "evening", Icon = "🗼", Activity = "Tokyo Skytree sunset view", Detail = "At 634m, the Skytree gives a 360° panorama of Tokyo glittering at dusk. Book tickets in advance to avoid queues.", Tags = "sight", Order = 4 },
                new TripPlanActivity { Id = 30, TripPlanDayId = 6, Time = "20:00", Dot = "night", Icon = "🍶", Activity = "Farewell izakaya dinner", Detail = "End your Tokyo trip at a traditional izakaya. Order yakitori, edamame, karaage, and cold Sapporo beer. Kanpai!", Tags = "food,night", Order = 5 },

                new TripPlanActivity { Id = 31, TripPlanDayId = 7, Time = "06:00", Dot = "morning", Icon = "🌅", Activity = "Sunrise at Pura Lempuyang", Detail = "The Gates of Heaven temple with Mount Agung as backdrop. Arrive before 6AM to beat the queue and get the shot.", Tags = "sight,culture", Order = 1 },
                new TripPlanActivity { Id = 32, TripPlanDayId = 7, Time = "10:00", Dot = "morning", Icon = "🛕", Activity = "Besakih Mother Temple", Detail = "Bali's holiest temple complex on the slopes of Mount Agung. Wear a sarong available to rent at entrance for free.", Tags = "culture,sight", Order = 2 },
                new TripPlanActivity { Id = 33, TripPlanDayId = 7, Time = "13:00", Dot = "noon", Icon = "🥥", Activity = "Lunch at a warung (local eatery)", Detail = "Find a roadside warung and order Nasi Goreng with a fresh coconut — total cost under $3.", Tags = "food", Order = 3 },
                new TripPlanActivity { Id = 34, TripPlanDayId = 7, Time = "16:00", Dot = "evening", Icon = "🐒", Activity = "Ubud Monkey Forest", Detail = "Walk among hundreds of macaques in a sacred forest. Keep your belongings secure — they will steal sunglasses!", Tags = "activity,nature", Order = 4 },
                new TripPlanActivity { Id = 35, TripPlanDayId = 7, Time = "19:30", Dot = "night", Icon = "💃", Activity = "Kecak Fire Dance at Uluwatu", Detail = "Watch the hypnotic Kecak dance performance at cliff-top Uluwatu Temple as the sun sets behind the Indian Ocean.", Tags = "culture,night", Order = 5 },

                new TripPlanActivity { Id = 36, TripPlanDayId = 8, Time = "08:00", Dot = "morning", Icon = "🌾", Activity = "Tegallalang Rice Terraces", Detail = "Walk through cascading emerald rice paddies. Go early before the tour buses arrive. A coffee with a view costs $3.", Tags = "nature,sight", Order = 1 },
                new TripPlanActivity { Id = 37, TripPlanDayId = 8, Time = "11:00", Dot = "morning", Icon = "☕", Activity = "Kopi Luwak tasting experience", Detail = "Visit a coffee plantation and try the famous civet coffee. The plantation tour is free if you buy a cup.", Tags = "food,culture", Order = 2 },
                new TripPlanActivity { Id = 38, TripPlanDayId = 8, Time = "14:00", Dot = "noon", Icon = "🧘", Activity = "Yoga class at The Yoga Barn", Detail = "Ubud is Bali's spiritual capital. A drop-in yoga class costs ~$12 and is set in a beautiful jungle shala.", Tags = "relax,activity", Order = 3 },
                new TripPlanActivity { Id = 39, TripPlanDayId = 8, Time = "17:00", Dot = "evening", Icon = "🛁", Activity = "Tirta Empul Holy Spring Temple", Detail = "Participate in the melukat purification ritual in the sacred spring pools. One of Bali's most authentic experiences.", Tags = "culture,relax", Order = 4 },
                new TripPlanActivity { Id = 40, TripPlanDayId = 8, Time = "20:00", Dot = "night", Icon = "🍢", Activity = "Ubud Night Market satay & desserts", Detail = "The Ubud night market fills with satay skewers, jamu juice, and bubur injin (black rice pudding). Heaven for $5.", Tags = "food,night", Order = 5 },

                new TripPlanActivity { Id = 41, TripPlanDayId = 9, Time = "07:00", Dot = "morning", Icon = "🏄", Activity = "Surf lesson at Kuta Beach", Detail = "Bali's most famous surf break. A 2-hour beginner lesson with equipment costs ~$20. Instructors are extremely patient!", Tags = "activity", Order = 1 },
                new TripPlanActivity { Id = 42, TripPlanDayId = 9, Time = "12:00", Dot = "noon", Icon = "🌊", Activity = "Snorkeling at Blue Lagoon", Detail = "Crystal waters and vibrant coral reefs near Padang Bai. Rent gear for $5 and jump right in.", Tags = "activity,nature", Order = 2 },
                new TripPlanActivity { Id = 43, TripPlanDayId = 9, Time = "15:00", Dot = "noon", Icon = "💆", Activity = "Traditional Balinese massage", Detail = "End your active day with a 90-min Balinese massage at a spa in Seminyak. Costs $15–25 for full body.", Tags = "relax", Order = 3 },
                new TripPlanActivity { Id = 44, TripPlanDayId = 9, Time = "18:00", Dot = "evening", Icon = "🌅", Activity = "Tanah Lot Temple at sunset", Detail = "Bali's most photographed sea temple perches on a rock surrounded by waves. The golden hour here is surreal.", Tags = "sight,culture", Order = 4 },
                new TripPlanActivity { Id = 45, TripPlanDayId = 9, Time = "20:30", Dot = "night", Icon = "🍹", Activity = "Farewell cocktails at Seminyak rooftop", Detail = "Toast your Bali adventure at a Seminyak rooftop bar with a Bali Sunrise cocktail as the night lights up.", Tags = "night,relax", Order = 5 }
            );
        }
    }
}