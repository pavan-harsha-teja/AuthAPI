using System.ComponentModel.DataAnnotations;

namespace AuthAPI.DTOs
{
    public class SwitchEntityRequest
    {
        [Required] public string EntityType { get; set; } = string.Empty;// "label"|"enterprise"|"artist"
        [Required] public int EntityId { get; set; }
    }
}
