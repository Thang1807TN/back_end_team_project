namespace RandomTravelApi.Models
{
    public class TripPlanBudgetItem
    {
        public int Id { get; set; }

        public int TripPlanId { get; set; }
        public TripPlan TripPlan { get; set; } = null!;

        public string Cat { get; set; } = string.Empty;
        public string Amt { get; set; } = string.Empty;
        public int Pct { get; set; }
        public string Color { get; set; } = string.Empty;
        public int Order { get; set; }
    }
}