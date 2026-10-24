using System.Security.Claims;

namespace Core.Infrastructure.Security.Context
{
    /// <summary>
    /// 当前用户上下文接口
    /// </summary>
    public interface IUserContext
    {
        /// <summary>
        /// 当前用户ID
        /// </summary>
        int UserId { get; }

        /// <summary>
        /// 当前用户名
        /// </summary>
        string? UserName { get; }

        /// <summary>
        /// 是否已认证
        /// </summary>
        bool IsAuthenticated { get; }

        /// <summary>
        /// 获取当前用户声明
        /// </summary>
        IEnumerable<Claim> GetClaims();
    }
}
