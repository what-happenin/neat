using AutoMapper;

namespace Domain.Profiles
{
    /// <summary>
    /// 系统域映射 - 平台基础配置、支付方式字典等内核对象的投影规则
    /// </summary>
    public class SystemProfile : Profile
    {
        public SystemProfile()
        {
            // 已清理：废弃的 SysConfigDto → UploadConfigDto 死映射（2026-10-07，随 SysConfig 实体改名移除）
        }
    }
}