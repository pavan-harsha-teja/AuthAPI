namespace AuthAPI.Models
{
    public class UserLabelRole
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int LabelId { get; set; }
        public string Role { get; set; } = string.Empty;
    }
}
