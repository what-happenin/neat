using Microsoft.AspNetCore.Http;

namespace Common.Helpers
{
    public static class IpUtils
    {
        /// <summary>
        /// 获取客户端IP地址
        /// </summary>
        /// <param name="context">HttpContext</param>
        /// <returns>IP地址</returns>
        public static string GetClientIp(HttpContext context)
        {
            var ip = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (string.IsNullOrEmpty(ip))
            {
                ip = context.Connection.RemoteIpAddress?.ToString();
            }
            return ip ?? "0.0.0.0";
        }
    }
}
