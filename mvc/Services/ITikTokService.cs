using TikTokTopup.Models;

namespace TikTokTopup.Services
{
    public interface ITikTokService
    {
        Task<VerifyResponse?> VerifyAsync(string username);
    }
}