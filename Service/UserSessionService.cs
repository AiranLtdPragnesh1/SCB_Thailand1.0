using ICS_Thailand.Interface;
using Microsoft.Extensions.Caching.Memory;

namespace ICS_Thailand.Service
{
    public class UserSessionService : IUserSessionService
    {
        private readonly IMemoryCache _cache;
        private const string CacheKeyPrefix = "UserLoggedIn_";

        public UserSessionService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public bool IsUserLoggedIn(string username)
        {
            return _cache.TryGetValue(CacheKeyPrefix + username, out _);
        }

        public void SetUserLogin(string username)
        {
            _cache.Set(CacheKeyPrefix + username, true, TimeSpan.FromMinutes(30));
        }

        public void RemoveUserLogin(string username)
        {
            _cache.Remove(CacheKeyPrefix + username);
        }
    }
}
