using AutoMapper;
using Model.Dtos.System;
using Model.Entities.System;
using Model.Entities.Testing;
using Model.Dtos.Common;

namespace Model.Profiles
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
        }
    }
}
