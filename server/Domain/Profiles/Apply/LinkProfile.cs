using AutoMapper;
using Domain.Entities;
using Domain.Dtos;
using Domain.Entities.Apply;
using Domain.Dtos.Apply;

namespace Domain.Profiles
{
    public class LinkProfile : Profile
    {
        /// <summary>
        /// 友情链接实体映射
        /// </summary>
        public LinkProfile()
        {
            //将源数据映射到DTO
            CreateMap<Links, LinksDto>();
            CreateMap<Links, LinksEditDto>();
            //将DTO映射到源数据
            CreateMap<LinksEditDto, Links>();
            CreateMap<LinksClientDto, Links>();
        }
    }
}
