using System.Text.Json.Serialization;

namespace RandomTravelApi.Models
{
    public class Destination
    {
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("country")]
        public string Country { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        // Frontend của bạn đang hiển thị dạng "$300–$500"
        [JsonPropertyName("budget")]
        public string Budget { get; set; } = string.Empty;

        [JsonPropertyName("image_url")]
        public string ImageUrl { get; set; } = string.Empty;

        public TripPlan? TripPlan { get; set; }
    }
}