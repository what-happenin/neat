using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Dtos.Login
{
    /// <summary>
    /// 通讯密钥Token
    /// </summary>
    public class Tokens(string accessToken, string refreshToken)
    {
        /// <summary>
        /// 正式使用的Token
        /// </summary>
        public string? AccessToken { get; set; } = accessToken;

        /// <summary>
        /// 用于刷新的Token
        /// </summary>
        public string? RefreshToken { get; set; } = refreshToken;

        /// <summary>
        /// 是否强制修改密码
        /// </summary>
        public bool ForceChangePassword { get; set; } = false;
    }
}
