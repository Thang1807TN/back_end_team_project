using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RandomTravelApi.Data;
using RandomTravelApi.Models;
using RandomTravelApi.Models.DTOs;

namespace RandomTravelApi.Controllers
{
    [ApiController]
    [Route("tripplans")]
    public class TripPlansController : ControllerBase
    {
        private readonly TravelDbContext _context;

        public TripPlansController(TravelDbContext context)
        {
            _context = context;
        }

        [HttpGet("{destinationId:int}")]
        public async Task<ActionResult<TripPlanDto>> GetTripPlanByDestinationId(int destinationId)
        {
            var destination = await _context.Destinations
                .FirstOrDefaultAsync(d => d.Id == destinationId);

            if (destination == null)
            {
                return NotFound(new { message = "Destination not found." });
            }

            var tripPlan = await _context.TripPlans
                .Include(tp => tp.Themes)
                .Include(tp => tp.Tips)
                .Include(tp => tp.BudgetItems)
                .Include(tp => tp.Days)
                    .ThenInclude(d => d.Activities)
                .FirstOrDefaultAsync(tp => tp.DestinationId == destinationId);

            if (tripPlan == null)
            {
                return Ok(BuildGenericTripPlan(destination));
            }

            var dto = new TripPlanDto
            {
                DestinationId = tripPlan.DestinationId,
                Season = tripPlan.Season,
                Lang = tripPlan.Lang,
                Currency = tripPlan.Currency,
                Themes = tripPlan.Themes
                    .OrderBy(x => x.Order)
                    .Select(x => x.Value)
                    .ToList(),
                Tips = tripPlan.Tips
                    .OrderBy(x => x.Order)
                    .Select(x => x.Value)
                    .ToList(),
                Budget = tripPlan.BudgetItems
                    .OrderBy(x => x.Order)
                    .Select(x => new TripPlanBudgetItemDto
                    {
                        Cat = x.Cat,
                        Amt = x.Amt,
                        Pct = x.Pct,
                        Color = x.Color
                    })
                    .ToList(),
                Days = tripPlan.Days
                    .OrderBy(x => x.DayNumber)
                    .Select(day => day.Activities
                        .OrderBy(a => a.Order)
                        .Select(a => new TripPlanActivityDto
                        {
                            Time = a.Time,
                            Dot = a.Dot,
                            Icon = a.Icon,
                            Activity = a.Activity,
                            Detail = a.Detail,
                            Tags = string.IsNullOrWhiteSpace(a.Tags)
                                ? new List<string>()
                                : a.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(t => t.Trim())
                                        .ToList()
                        })
                        .ToList())
                    .ToList()
            };

            return Ok(dto);
        }

        private TripPlanDto BuildGenericTripPlan(Destination dest)
        {
            return new TripPlanDto
            {
                DestinationId = dest.Id,
                Season = "Year-round",
                Lang = "Local language",
                Currency = "Local currency",
                Themes = new List<string>
                {
                    "Arrival & Explore",
                    "Deep Dive",
                    "Hidden Gems"
                },
                Tips = new List<string>
                {
                    $"Research local customs before arriving in {dest.Country}",
                    "Always carry some local cash for markets and street food",
                    "Download offline maps — Google Maps works without WiFi",
                    "Ask hotel staff for their personal restaurant recommendations"
                },
                Budget = new List<TripPlanBudgetItemDto>
                {
                    new TripPlanBudgetItemDto { Cat = "🏨 Accommodation", Amt = dest.Budget, Pct = 35, Color = "#335C67" },
                    new TripPlanBudgetItemDto { Cat = "🍽️ Food & Drinks", Amt = "Varies", Pct = 25, Color = "#E09F3E" },
                    new TripPlanBudgetItemDto { Cat = "🚗 Transport", Amt = "Varies", Pct = 15, Color = "#9E2A2B" },
                    new TripPlanBudgetItemDto { Cat = "🎯 Activities", Amt = "Varies", Pct = 18, Color = "#6d28d9" },
                    new TripPlanBudgetItemDto { Cat = "🛍️ Shopping", Amt = "Varies", Pct = 7, Color = "#059669" }
                },
                Days = new List<List<TripPlanActivityDto>>
                {
                    new List<TripPlanActivityDto>
                    {
                        new TripPlanActivityDto
                        {
                            Time = "08:00",
                            Dot = "morning",
                            Icon = "🌅",
                            Activity = $"Arrive & explore {dest.Name}",
                            Detail = $"Get oriented with a morning walk through the heart of {dest.Name}. Find a local café and watch daily life unfold.",
                            Tags = new List<string> { "sight" }
                        },
                        new TripPlanActivityDto
                        {
                            Time = "12:00",
                            Dot = "noon",
                            Icon = "🍽️",
                            Activity = "Lunch at a local restaurant",
                            Detail = "Skip the tourist traps — find where locals eat. Ask your hotel for the best spot within walking distance.",
                            Tags = new List<string> { "food" }
                        },
                        new TripPlanActivityDto
                        {
                            Time = "15:00",
                            Dot = "noon",
                            Icon = "📍",
                            Activity = "Top landmark visit",
                            Detail = $"Visit the most iconic landmark in {dest.Name}. Book tickets online to skip queues where possible.",
                            Tags = new List<string> { "sight", "culture" }
                        },
                        new TripPlanActivityDto
                        {
                            Time = "19:00",
                            Dot = "evening",
                            Icon = "🌆",
                            Activity = "Sunset viewpoint",
                            Detail = "Find the city's best viewpoint or rooftop spot for golden hour. Ask locals — they always know the secret spots.",
                            Tags = new List<string> { "sight", "relax" }
                        },
                        new TripPlanActivityDto
                        {
                            Time = "21:00",
                            Dot = "night",
                            Icon = "🍻",
                            Activity = "Night market / local nightlife",
                            Detail = "Explore the evening scene — whether it's a buzzing night market, live music bar, or riverside dining.",
                            Tags = new List<string> { "food", "night" }
                        }
                    },
                    new List<TripPlanActivityDto>
                    {
                        new TripPlanActivityDto
                        {
                            Time = "09:00",
                            Dot = "morning",
                            Icon = "🗺️",
                            Activity = "Cultural deep dive",
                            Detail = $"Spend the morning at a museum or cultural site that tells the story of {dest.Country}. Context makes everything richer.",
                            Tags = new List<string> { "culture" }
                        },
                        new TripPlanActivityDto
                        {
                            Time = "12:30",
                            Dot = "noon",
                            Icon = "🥘",
                            Activity = "Signature local dish for lunch",
                            Detail = $"Every destination has one dish you must try. Ask locals what the regional specialty of {dest.Name} is.",
                            Tags = new List<string> { "food" }
                        },
                        new TripPlanActivityDto
                        {
                            Time = "14:30",
                            Dot = "noon",
                            Icon = "🚶",
                            Activity = "Neighborhood walking tour",
                            Detail = "Get off the main tourist drag. Pick a residential neighborhood and wander freely — the best discoveries are accidental.",
                            Tags = new List<string> { "sight", "activity" }
                        },
                        new TripPlanActivityDto
                        {
                            Time = "18:00",
                            Dot = "evening",
                            Icon = "🛍️",
                            Activity = "Local market shopping",
                            Detail = "Browse the local market for unique souvenirs, street snacks, and authentic crafts. Bargain respectfully.",
                            Tags = new List<string> { "activity" }
                        },
                        new TripPlanActivityDto
                        {
                            Time = "20:30",
                            Dot = "night",
                            Icon = "🍷",
                            Activity = "Dinner with a view",
                            Detail = "Treat yourself to a nice dinner at a restaurant with a great view of the city. You've earned it!",
                            Tags = new List<string> { "food", "relax" }
                        }
                    },
                    new List<TripPlanActivityDto>
                    {
                        new TripPlanActivityDto
                        {
                            Time = "07:00",
                            Dot = "morning",
                            Icon = "🌿",
                            Activity = "Nature or day trip",
                            Detail = $"Take a half-day trip to a natural attraction near {dest.Name} — mountains, coastline, or countryside.",
                            Tags = new List<string> { "nature", "activity" }
                        },
                        new TripPlanActivityDto
                        {
                            Time = "13:00",
                            Dot = "noon",
                            Icon = "☕",
                            Activity = "Café afternoon & journaling",
                            Detail = "Find a beautiful local café. Reflect on your trip, write postcards, or simply people-watch over great coffee.",
                            Tags = new List<string> { "relax" }
                        },
                        new TripPlanActivityDto
                        {
                            Time = "16:00",
                            Dot = "evening",
                            Icon = "🎭",
                            Activity = "Local performance or art",
                            Detail = $"Check if there's a local dance, music performance, or gallery in {dest.Name}. Culture is the soul of travel.",
                            Tags = new List<string> { "culture", "activity" }
                        },
                        new TripPlanActivityDto
                        {
                            Time = "19:00",
                            Dot = "evening",
                            Icon = "🌇",
                            Activity = "Final sunset walk",
                            Detail = $"Take one last slow walk through your favorite part of {dest.Name} as the day draws to a golden close.",
                            Tags = new List<string> { "sight", "relax" }
                        },
                        new TripPlanActivityDto
                        {
                            Time = "21:00",
                            Dot = "night",
                            Icon = "✈️",
                            Activity = "Pack & reminisce",
                            Detail = "Pack your bags, upload your photos, and start planning your next adventure. 🌍",
                            Tags = new List<string> { "relax" }
                        }
                    }
                }
            };
        }
    }
}