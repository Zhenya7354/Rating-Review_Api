namespace Rating.ReviewApi.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string Identifier { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
    }
}
