namespace AuthAPI.Models
{
    public class EnterpriseUserRole
    {
        public int Id { get; set; }
        public int EnterpriseId { get; set; }
        public int UserId { get; set; }
        public string Role { get; set; } = string.Empty;
    }
}
