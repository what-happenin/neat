using AutoMapper;
using Domain.Dtos.Config;
using Domain.Dtos.System;
using Domain.Entities.System;
using Domain.Enums.System;

namespace Domain.Profiles
{
    /// <summary>
    /// 系统域映射 - 平台基础配置、支付方式字典等内核对象的投影规则
    /// </summary>
    public class SystemProfile : Profile
    {
        public SystemProfile()
        {
            // 平台基础配置：从系统配置投影出上传相关配置
            CreateMap<SysConfigDto, UploadConfigDto>();
        }
    }
}
