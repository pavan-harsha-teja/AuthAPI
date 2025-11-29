using AuthAPI.Data;
using AuthAPI.Models;
using System.Threading.Tasks;

namespace AuthAPI.Services
{
    public class AuditService : IAuditService
    {
        private readonly AppDbContext _context;
        public AuditService(AppDbContext context) => _context = context;

        public async Task LogAsync(int? userId, string action, string ip, string? details = null)
        {
            _context.AuditLogs.Add(new AuditLog { UserId = userId, Action = action, IpAddress = ip ?? string.Empty, Details = details });
            await _context.SaveChangesAsync();
        }
    }
}
