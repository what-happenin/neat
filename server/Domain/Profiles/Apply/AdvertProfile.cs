using AutoMapper;
using Domain.Entities.Apply;
using Domain.Dtos.Apply;

namespace Domain.Profiles
{
    public class AdvertProfile : Profile
    {
        /// <summary>
        /// 广告实体映射
        /// </summary>
        public AdvertProfile()
        {
            //将源数据映射到DTO
            CreateMap<Adverts, AdvertsDto>();
            CreateMap<Adverts, AdvertsEditDto>();
            CreateMap<AdvertBanners, AdvertBannersDto>()
                .ForMember(
                    static dest => dest.AdvertTitle,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.Advert != null ? src.Advert.Title : null);
                    }
                );
            CreateMap<AdvertBanners, AdvertBannersEditDto>();
            //将DTO映射到源数据
            CreateMap<AdvertsEditDto, Adverts>();
            CreateMap<AdvertBannersEditDto, AdvertBanners>();
        }
    }
}
