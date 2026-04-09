namespace RandomTravelApi.Models
{
    public class TripPlan
    {
        public int Id { get; set; }

        public int DestinationId { get; set; }
        public Destination Destination { get; set; } = null!;

        public string Season { get; set; } = string.Empty;
        public string Lang { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;

        public List<TripPlanTheme> Themes { get; set; } = new();
        public List<TripPlanTip> Tips { get; set; } = new();
        public List<TripPlanBudgetItem> BudgetItems { get; set; } = new();
        public List<TripPlanDay> Days { get; set; } = new();
    }
}