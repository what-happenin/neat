using AutoMapper;
using Domain.Entities.Notification;
using Domain.Dtos.Notification;
using Domain.Enums.Notification;

namespace Domain.Profiles.Notification
{
    /// <summary>
    /// 通知模板实体映射
    /// </summary>
    public class NotifyTemplateProfile : Profile
    {
        public NotifyTemplateProfile()
        {
            // 模板实体 Type 存 byte，DTO 用 NotifyTemplateType 枚举，需显式互转
            CreateMap<NotifyTemplate, NotifyTemplateDto>()
                .ForMember(d => d.Type, o => o.MapFrom(s => (NotifyTemplateType)s.Type));
            CreateMap<NotifyTemplateReqDto, NotifyTemplate>()
                .ForMember(d => d.Type, o => o.MapFrom(s => (byte)s.Type));
        }
    }
}
