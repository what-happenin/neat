namespace Contracts.Modules.Auth
{
    /// <summary>
    /// 注册流程服务。
    /// </summary>
    public interface IRegistrationService
    {
        /// <summary>
        /// 公开注册。
        /// </summary>
        /// <param name="dto">注册参数。</param>
        /// <returns>注册结果。</returns>
        Task<UserRegisterResultDto> RegisterAsync(UserRegisterDto dto);
    }
}
