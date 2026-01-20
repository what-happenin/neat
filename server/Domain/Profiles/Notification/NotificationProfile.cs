using AutoMapper;
using Domain.Entities.Notification;
using Domain.Dtos.Notification;

namespace Domain.Profiles.Notification
{
    /// <summary>
    /// Notification 模块 AutoMapper 配置
    /// </summary>
    public class NotificationProfile : Profile
    {
        public NotificationProfile()
        {
            // UserMessage -> DTO
            CreateMap<UserMessage, UserMessageDto>();
            // ReqDto -> UserMessage
            CreateMap<UserMessageReqDto, UserMessage>();
            // UserMessage -> ReqDto (用于 Patch 等场景)
            CreateMap<UserMessage, UserMessageReqDto>();

            // Announcement -> DTO
            CreateMap<Announcement, AnnouncementDto>();
            // ReqDto -> Announcement
            CreateMap<AnnouncementReqDto, Announcement>();
            // Announcement -> ReqDto
            CreateMap<Announcement, AnnouncementReqDto>();

            // AnnouncementRead -> DTO
            CreateMap<AnnouncementRead, AnnouncementReadDto>();
        }
    }
}
