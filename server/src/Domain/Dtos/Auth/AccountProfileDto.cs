using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Auth
{
    /// <summary>
    /// 个人资料（当前登录用户，禁止传 userId）
    /// </summary>
    public class AccountProfileDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 用户编码
        /// </summary>
        public string? UserCode { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string? RealName { get; set; }

        /// <summary>
        /// 头像地址
        /// </summary>
        public string? Avatar { get; set; }

        /// <summary>
        /// 邮箱（脱敏）
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// 手机号（脱敏）
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// 角色显示名集合（Title 优先，回退 Name；多角色为多项）
        /// </summary>
        public List<string> Roles { get; set; } = [];
    }

    /// <summary>
    /// 个人资料修改入参（仅允许改姓名与头像，防 IDOR：不接受 userId）
    /// </summary>
    public class ProfileUpdateDto
    {
        /// <summary>
        /// 姓名
        /// </summary>
        [Display(Name = "姓名")]
        [MaxLength(30, ErrorMessage = "{0}最多{1}位字符")]
        public string? RealName { get; set; }

        /// <summary>
        /// 头像地址（对接 FileAsset/OSS 返回的 URL）
        /// </summary>
        [Display(Name = "头像")]
        [MaxLength(512, ErrorMessage = "{0}最多{1}位字符")]
        public string? Avatar { get; set; }
    }

    /// <summary>
    /// 账号注销入参
    /// </summary>
    public class AccountCancelDto
    {
        /// <summary>
        /// 登录密码（账号已设置密码时必填，用于防止会话被盗后恶意注销）
        /// </summary>
        [Display(Name = "登录密码")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        /// <summary>
        /// 二次确认（必须为 true）
        /// </summary>
        [Display(Name = "二次确认")]
        public bool Confirm { get; set; }

        /// <summary>
        /// 注销原因（可不填）
        /// </summary>
        [Display(Name = "注销原因")]
        [MaxLength(200, ErrorMessage = "{0}最多{1}位字符")]
        public string? Reason { get; set; }
    }
}
