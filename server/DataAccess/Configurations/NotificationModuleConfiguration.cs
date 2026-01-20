using Domain.Entities.Notification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class NotificationModuleConfiguration : IEntityTypeConfiguration<Announcement>,
                                                   IEntityTypeConfiguration<UserMessage>,
                                                   IEntityTypeConfiguration<AnnouncementRead>
    {
        public void Configure(EntityTypeBuilder<Announcement> builder)
        {
            #region Announcement 配置
            builder.ToTable("Announcement");
            #endregion
        }

        public void Configure(EntityTypeBuilder<UserMessage> builder)
        {
            #region UserMessage 配置
            builder.ToTable("UserMessage");
            #endregion
        }

        public void Configure(EntityTypeBuilder<AnnouncementRead> builder)
        {
            #region AnnouncementRead 配置
            builder.ToTable("AnnouncementRead");
            #endregion
        }
    }
}
