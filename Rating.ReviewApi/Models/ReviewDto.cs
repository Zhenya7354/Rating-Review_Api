using System.Text.Json.Serialization;

namespace Rating.ReviewApi.Models
{
    public class ReviewDto
    {
        public string Content { get; set; } = string.Empty;
        public int Rating { get; set; } // Assuming rating is an integer value
        
    }
}
