namespace Core.Infrastructure.Security.Masking
{
    /// <summary>
    /// 敏感值脱敏工具（对「值本身」做部分掩码，供前端展示 / 导出等场景使用）
    /// </summary>
    /// <remarks>
    /// [L0 基础设施]
    /// 1. 语义：对值做部分掩码（保留头尾、中间打码），与「日志按 JSON 键整体擦除」正交——
    ///    审计落盘脱敏由 <c>Web.Filters.GlobalRequestFilter.MaskSensitiveData</c> 负责，勿混用。
    /// 2. 单一来源：服务层 / DTO 映射统一引用本工具，禁止各业务服务自写脱敏逻辑。
    /// </remarks>
    public static class SensitiveDataMasker
    {
        /// <summary>
        /// 邮箱脱敏：ab***@domain.com（本地名 ≤2 位时保留首字符）
        /// </summary>
        public static string? MaskEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return email;
            }

            var at = email.IndexOf('@');
            if (at <= 0)
            {
                return "***";
            }

            var name = email[..at];
            var domain = email[at..];
            var head = name.Length <= 2 ? name[..1] : name[..2];
            return $"{head}***{domain}";
        }

        /// <summary>
        /// 手机号脱敏：138****1234（长度 &lt; 7 时整体打码）
        /// </summary>
        public static string? MaskPhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return phone;
            }

            return phone.Length >= 7 ? $"{phone[..3]}****{phone[^4..]}" : "****";
        }

        /// <summary>
        /// 身份证号脱敏：110101********001X（保留前 4 后 4，长度 &lt; 8 时整体打码）
        /// </summary>
        public static string? MaskIdCard(string? idCard)
        {
            if (string.IsNullOrWhiteSpace(idCard))
            {
                return idCard;
            }

            return idCard.Length >= 8 ? $"{idCard[..4]}****{idCard[^4..]}" : "****";
        }
    }
}
