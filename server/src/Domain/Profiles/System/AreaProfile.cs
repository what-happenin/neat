using AutoMapper;
using Domain.Entities.System;
using Domain.Dtos.System;

namespace Domain.Profiles
{
    /// <summary>
    /// 省市区实体映射
    /// </summary>
    public class AreaProfile : Profile
    {
        public AreaProfile()
        {
            //将源数据映射到DTO
            CreateMap<Areas, AreasDto>();
            CreateMap<Areas, AreasEditDto>();
            CreateMap<Areas, AreaOptionDto>();
            //将DTO映射到源数据
            // IsActive/Code 等可空字段在源为 null 时保持目标原值（null = 不更新，保护老客户端调用）
            CreateMap<AreasEditDto, Areas>()
                .ForMember(dest => dest.IsActive, opt => opt.Condition(src => src.IsActive.HasValue));
            // 导入 DTO 与实体同名字段（Code/Name/Children）自动匹配，无需显式配置
        }
    }
}
