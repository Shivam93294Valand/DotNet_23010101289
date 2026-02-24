using DotNet_23010101289.Models;

namespace DotNet_23010101289.Services
{
    public interface IAuthService
    {
        Task<string> GenrateTokenAsync(Users user);
        Task<string> LoginAsync(string username, string password);
    }
}