using AuthAPI.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace AuthAPI.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly AppDbContext _context;
        public MembershipService(AppDbContext context) => _context = context;

        public async Task<bool> IsUserInEnterpriseAsync(int userId, int enterpriseId)
        {
            return await _context.EnterpriseUserRoles.AnyAsync(e => e.UserId == userId && e.EnterpriseId == enterpriseId);
        }
    }
}
