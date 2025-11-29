namespace AuthAPI.Models
{
    public class Artist
    {
        public int Id { get; set; }
        public string StageName { get; set; } = string.Empty;
        public int UserId { get; set; }
    }
}
