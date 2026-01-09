using AutoMapper;
using Model.Entities;
using Model.Dtos;
using Model.Entities.Apply;
using Model.Dtos.Apply;

namespace Model.Profiles
{
    public class FeedbackProfile : Profile
    {
        /// <summary>
        /// 留言反馈实体映射
        /// </summary>
        public FeedbackProfile()
        {
            //将源数据映射到DTO
            CreateMap<Feedbacks, FeedbacksDto>();
            CreateMap<Feedbacks, FeedbacksEditDto>();
            //将DTO映射到源数据
            CreateMap<FeedbacksEditDto, Feedbacks>();
            CreateMap<FeedbacksClientDto, Feedbacks>();
        }
    }
}
