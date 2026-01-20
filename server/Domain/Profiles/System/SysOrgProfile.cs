using AutoMapper;
using Domain.Dtos.System;
using Domain.Entities.System;
using Domain.Entities.Testing;
using Domain.Dtos.Common;

namespace Domain.Profiles
{
    /// <summary>
    /// 组织架构映射配置
    /// </summary>
    public class SysOrgProfile : Profile
    {
        public SysOrgProfile()
        {
            // Entity -> DTO
            CreateMap<SysOrg, SysOrgDto>();
            
            // DTO -> Entity
            CreateMap<SysOrgDto, SysOrg>();

            // ReqDto -> Entity
            CreateMap<SysOrgReqDto, SysOrg>();
            
            // Entity -> ReqDto
            CreateMap<SysOrg, SysOrgReqDto>();

            CreateMap<SysOrg, OptionTreeDto>();

            // DTO -> Entity
            CreateMap<SysOrgDto, OptionTreeDto>();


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
