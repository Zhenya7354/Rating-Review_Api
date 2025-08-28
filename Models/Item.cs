using System.Text.Json.Serialization;

namespace Rating.ReviewApi.Models
{
    public class Item
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public double AverageRating { get; set; } 

        //[JsonIgnore]
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
