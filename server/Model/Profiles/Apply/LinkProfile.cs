using AutoMapper;
using Model.Entities;
using Model.Dtos;
using Model.Entities.Apply;
using Model.Dtos.Apply;

namespace Model.Profiles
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
