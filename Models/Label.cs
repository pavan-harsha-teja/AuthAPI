namespace AuthAPI.Models
{
    public class Label
    {
        public int LabelId { get; set; }
        public string LabelName { get; set; } = string.Empty;
        public string PlanType { get; set; } = string.Empty;
    }
}
