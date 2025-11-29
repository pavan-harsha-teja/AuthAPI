using System.Threading.Tasks;

namespace AuthAPI.Services
{
    public interface IMembershipService
    {
        Task<bool> IsUserInEnterpriseAsync(int userId, int enterpriseId);
    }
}
