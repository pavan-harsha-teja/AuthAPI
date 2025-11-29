using System.Threading.Tasks;

namespace AuthAPI.Services
{
    public interface IAuditService
    {
        Task LogAsync(int? userId, string action, string ip, string? details = null);
    }
}
