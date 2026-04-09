namespace RandomTravelApi.Models
{
    public class TripPlanDay
    {
        public int Id { get; set; }

        public int TripPlanId { get; set; }
        public TripPlan TripPlan { get; set; } = null!;

        public int DayNumber { get; set; }

        public List<TripPlanActivity> Activities { get; set; } = new();
    }
}