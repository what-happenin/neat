using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.OpenApi
{
    public class TokenRequestDto
    {
        [Required]
        [Display(Name = "客户端ID")]
        public string ClientId { get; set; } = string.Empty;

        [Required]
        [Display(Name = "客户端密钥")]
        public string ClientSecret { get; set; } = string.Empty;
    }

    public class TokenResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public string TokenType { get; set; } = "Bearer";
        public int ExpiresIn { get; set; } = 7200;
        public string? Scope { get; set; }
        public long AppId { get; set; }
    }
}

