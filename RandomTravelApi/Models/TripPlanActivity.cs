namespace RandomTravelApi.Models
{
    public class TripPlanActivity
    {
        public int Id { get; set; }

        public int TripPlanDayId { get; set; }
        public TripPlanDay TripPlanDay { get; set; } = null!;

        public string Time { get; set; } = string.Empty;
        public string Dot { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Activity { get; set; } = string.Empty;
        public string Detail { get; set; } = string.Empty;

        public string Tags { get; set; } = string.Empty; // lưu dạng "food,night"
        public int Order { get; set; }
    }
}