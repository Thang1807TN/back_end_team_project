namespace RandomTravelApi.Models
{
    public class TripPlanTip
    {
        public int Id { get; set; }

        public int TripPlanId { get; set; }
        public TripPlan TripPlan { get; set; } = null!;

        public string Value { get; set; } = string.Empty;
        public int Order { get; set; }
    }
}