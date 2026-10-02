using Core.Abstractions.Auth;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Core.Infrastructure.Auth
{
    /// <summary>
    /// 当前用户上下文实现
    /// </summary>
    public class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public int UserId
        {
            get
            {
                var user = _httpContextAccessor.HttpContext?.User;
                if (user == null)
                {
                    return 0;
                }

                var strUserId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(strUserId, out int userId))
                {
                    return userId;
                }
                return 0;
            }
        }

        public string? UserName => _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value;

        public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

        public IEnumerable<Claim> GetClaims()
        {
            return _httpContextAccessor.HttpContext?.User?.Claims ?? [];
        }
    }
}
