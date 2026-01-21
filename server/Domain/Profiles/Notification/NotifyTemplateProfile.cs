using AutoMapper;
using Domain.Entities.Notification;
using Domain.Dtos.Notification;

namespace Domain.Profiles.Notification
{
    /// <summary>
    /// 通知模板实体映射
    /// </summary>
    public class NotifyTemplateProfile : Profile
    {
        public NotifyTemplateProfile()
        {
            //将源数据映射到DTO
            CreateMap<NotifyTemplate, NotifyTemplateDto>();
            //将DTO映射到源数据
            CreateMap<NotifyTemplateReqDto, NotifyTemplate>();
        }
    }
}
