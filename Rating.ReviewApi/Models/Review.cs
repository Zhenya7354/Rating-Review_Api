using System.Text.Json.Serialization;

namespace Rating.ReviewApi.Models
{
    public class Review
    {
        public Guid Id { get; set; }
        public Guid ItemId { get; set; }
        public Guid UserId { get; set; }
        public string Content { get; set; } = string.Empty;
        public int Rating { get; set; } // Assuming rating is an integer value
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Navigation properties
        [JsonIgnore]
        public  Item Item { get; set; } = null!;
        [JsonIgnore]
        public  User User { get; set; } = null!;
    }
}
