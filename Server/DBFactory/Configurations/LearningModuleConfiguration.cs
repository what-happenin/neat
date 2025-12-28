using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities;
using Model.Entities.Learning;

namespace DBFactory.Configurations
{
    public class LearningModuleConfiguration : IEntityTypeConfiguration<Course>,
                                               IEntityTypeConfiguration<CourseCategory>,
                                               IEntityTypeConfiguration<Chapter>,
                                               IEntityTypeConfiguration<Resource>,
                                               IEntityTypeConfiguration<CourseResourceMap>,
                                               IEntityTypeConfiguration<Content>,
                                               IEntityTypeConfiguration<Work>,
                                               IEntityTypeConfiguration<WorkReview>,
                                               IEntityTypeConfiguration<WorkSubmit>,
                                               IEntityTypeConfiguration<WorkTemplate>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            #region Course 配置
            builder.ToTable("Course", "learning");
            #endregion
        }

        public void Configure(EntityTypeBuilder<CourseCategory> builder)
        {
            #region CourseCategory 配置
            builder.ToTable("CourseCategory", "learning");
            #endregion
        }

        public void Configure(EntityTypeBuilder<Chapter> builder)
        {
            #region Chapter 配置
            builder.ToTable("Chapter", "learning");
            #endregion
        }

        public void Configure(EntityTypeBuilder<Resource> builder)
        {
            #region Resource 配置
            builder.ToTable("Resource", "learning");
            #endregion
        }

        public void Configure(EntityTypeBuilder<CourseResourceMap> builder)
        {
            #region CourseResourceMap 配置
            builder.ToTable("CourseResourceMap", "learning");
            #endregion
        }

        public void Configure(EntityTypeBuilder<Content> builder)
        {
            #region Content 配置
            builder.ToTable("Content", "learning");
            #endregion
        }

        public void Configure(EntityTypeBuilder<Work> builder)
        {
            #region Work 配置
            builder.ToTable("Work", "learning");
            #endregion
        }

        public void Configure(EntityTypeBuilder<WorkReview> builder)
        {
            #region WorkReview 配置
            builder.ToTable("WorkReview", "learning");
            #endregion
        }

        public void Configure(EntityTypeBuilder<WorkSubmit> builder)
        {
            #region WorkSubmit 配置
            builder.ToTable("WorkSubmit", "learning");
            #endregion
        }

        public void Configure(EntityTypeBuilder<WorkTemplate> builder)
        {
            #region WorkTemplate 配置
            builder.ToTable("WorkTemplate", "learning");
            #endregion
        }
    }
}
