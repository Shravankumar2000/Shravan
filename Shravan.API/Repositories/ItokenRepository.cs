using Microsoft.AspNetCore.Identity;

namespace Shravan.API.Repositories
{
    public interface ItokenRepository
    {
        string CreateJWTToken(IdentityUser user, List<string> roles);
    }
}
