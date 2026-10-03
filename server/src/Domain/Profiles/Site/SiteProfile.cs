using AutoMapper;
using Core.Helpers;
using Domain.Entities.Site;
using Domain.Dtos.Site;
using Domain.Dtos.Common;

namespace Domain.Profiles.Site
{
    /// <summary>
    /// 站点实体映射
    /// </summary>
    public class SiteProfile : Profile
    {
        public SiteProfile()
        {
            //站点信息,将源数据映射到DTO
            CreateMap<Sites, SitesDto>();
            CreateMap<Sites, SitesEditDto>();
            CreateMap<SiteDomains, SiteDomainsDto>();
            //站点信息,将DTO映射到源数据
            CreateMap<SitesEditDto, Sites>();
            CreateMap<SiteDomainsDto, SiteDomains>();

            //站点菜单,将源数据映射到DTO
            CreateMap<SiteMenus, SiteMenusDto>();
            CreateMap<SiteMenus, SiteMenusEditDto>();
            CreateMap<SiteMenusDto, OptionTreeDto>(); // For lightweight options
            //站点菜单,将DTO映射到源数据
            CreateMap<SiteMenusEditDto, SiteMenus>();

            //站点频道,将源数据映射到DTO
            CreateMap<SiteChannels, SiteChannelsDto>();
            CreateMap<SiteChannels, SiteChannelsEditDto>();
            CreateMap<SiteChannelFields, SiteChannelFieldsDto>()
                .ForMember(
                    static dest => dest.Options,
                    static opt => opt.MapFrom(static src => UtilHelper.GetCheckboxOrRadioOptions(src.ControlType, src.ItemOption))
                ).ForMember(
                    static dest => dest.FieldValue, static opt => opt.MapFrom(static src => UtilHelper.GetCheckboxDefaultValue(src.ControlType, src.DefaultValue))
                );
            //站点频道,将DTO映射到源数据
            CreateMap<SiteChannelsEditDto, SiteChannels>();
            CreateMap<SiteChannelFieldsDto, SiteChannelFields>();
        }

    }
}
