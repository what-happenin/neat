using AutoMapper;
using Domain.Dtos.OAuth;
using Domain.Entities.OAuth;

namespace Domain.Profiles.OAuth
{
    /// <summary>
    /// 第三方开放平台映射
    /// </summary>
    public class OAuthProfile : Profile
    {
        public OAuthProfile()
        {
            //授权平台,将源数据映射到DTO
            CreateMap<OAuthProviders, OAuthProvidersDto>();
            CreateMap<OAuthProviders, OAuthProvidersEditDto>();
            //授权平台,将DTO映射到源数据
            CreateMap<OAuthProvidersEditDto, OAuthProviders>();

            //授权登录记录,将源数据映射到DTO
            CreateMap<OAuthLoginRecords, OAuthLoginRecordsDto>()
                .ForMember(
                    static dest => dest.UserName,
                    static opt => opt.MapFrom(static src => src.User != null ? src.User.UserName : null)
                ).ForMember(
                    static dest => dest.OAuthTitle,
                    static opt => opt.MapFrom(static src => src.OAuth != null ? src.OAuth.Title : null)
                );
            //授权登录记录,将DTO映射到源数据
            CreateMap<OAuthLoginRecordsEditDto, OAuthLoginRecords>();
        }
    }
}
