using AutoMapper;
using Domain.Dtos.Identity;
using Domain.Dtos.System;
using Domain.Dtos.Common;
using Domain.Entities.Identity;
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
            CreateMap<OrgUnit, OrgDto>();

            // DTO -> Entity
            CreateMap<OrgDto, OrgUnit>();

            // ReqDto -> Entity
            CreateMap<OrgReqDto, OrgUnit>();

            // Entity -> ReqDto
            CreateMap<OrgUnit, OrgReqDto>();

            CreateMap<OrgUnit, OptionTreeDto>();

            // DTO -> Entity
            CreateMap<OrgDto, OptionTreeDto>();

            // OpenApiClient -> DTO
            CreateMap<OpenApiClient, OpenApiClientDto>();
            // DTO -> OpenApiClient
            CreateMap<OpenApiClientDto, OpenApiClient>();
            CreateMap<OpenApiClientReqDto, OpenApiClient>();
            // 双向映射（用于 Patch 等场景）
            CreateMap<OpenApiClient, OpenApiClientReqDto>();
        }
    }
}

