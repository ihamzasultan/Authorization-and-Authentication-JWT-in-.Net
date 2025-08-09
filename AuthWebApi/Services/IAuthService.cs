using AuthWebApi.Entities;
using AuthWebApi.Models;

namespace AuthWebApi.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(Userdto request);
        Task<string?> LoginAsync(Userdto request);
        // Task<string> CreateJwtToken(User user); // Uncomment if needed
    }
}