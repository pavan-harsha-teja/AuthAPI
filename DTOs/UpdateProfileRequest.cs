namespace AuthAPI.DTOs
{
    public class UpdateProfileRequest
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }
        public string? CountryCode { get; set; }
    }
}
