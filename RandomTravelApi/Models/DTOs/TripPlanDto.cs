namespace RandomTravelApi.Models.DTOs
{
    public class TripPlanDto
    {
        public int DestinationId { get; set; }
        public string Season { get; set; } = string.Empty;
        public string Lang { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;

        public List<string> Themes { get; set; } = new();
        public List<string> Tips { get; set; } = new();
        public List<TripPlanBudgetItemDto> Budget { get; set; } = new();
        public List<List<TripPlanActivityDto>> Days { get; set; } = new();
    }

    public class TripPlanBudgetItemDto
    {
        public string Cat { get; set; } = string.Empty;
        public string Amt { get; set; } = string.Empty;
        public int Pct { get; set; }
        public string Color { get; set; } = string.Empty;
    }

    public class TripPlanActivityDto
    {
        public string Time { get; set; } = string.Empty;
        public string Dot { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Activity { get; set; } = string.Empty;
        public string Detail { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
    }
}