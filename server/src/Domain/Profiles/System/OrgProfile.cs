using AutoMapper;
using Domain.Dtos.System;
using Domain.Dtos.Common;
using Domain.Entities.System;

namespace Domain.Profiles
{
    /// <summary>
    /// 组织架构映射配置
    /// </summary>
    public class OrgProfile : Profile
    {
        public OrgProfile()
        {
            // Entity -> DTO
            CreateMap<Domain.Entities.System.Org, OrgDto>();

            // DTO -> Entity
            CreateMap<OrgDto, Domain.Entities.System.Org>();

            // ReqDto -> Entity
            CreateMap<OrgReqDto, Domain.Entities.System.Org>();

            // Entity -> ReqDto
            CreateMap<Domain.Entities.System.Org, OrgReqDto>();

            CreateMap<Domain.Entities.System.Org, OptionTreeDto>();

            // DTO -> Entity
            CreateMap<OrgDto, OptionTreeDto>();

            // SysApp -> DTO
            CreateMap<SysApp, SysAppDto>();
            // DTO -> SysApp
            CreateMap<SysAppDto, SysApp>();
            CreateMap<SysAppReqDto, SysApp>();
            // 双向映射（用于 Patch 等场景）
            CreateMap<SysApp, SysAppReqDto>();
        }
    }
}

