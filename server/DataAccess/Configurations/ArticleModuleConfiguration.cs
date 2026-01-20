using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Article;

namespace DataAccess.Configurations
{
    public class ArticleModuleConfiguration : IEntityTypeConfiguration<Articles>,
                                              IEntityTypeConfiguration<ArticleAlbums>,
                                              IEntityTypeConfiguration<ArticleAttachs>,
                                              IEntityTypeConfiguration<ArticleCategoryRelations>,
                                              IEntityTypeConfiguration<ArticleCategorys>,
                                              IEntityTypeConfiguration<ArticleCommentLikes>,
                                              IEntityTypeConfiguration<ArticleComments>,
                                              IEntityTypeConfiguration<ArticleContributes>,
                                              IEntityTypeConfiguration<ArticleFieldValues>,
                                              IEntityTypeConfiguration<ArticleGroups>,
                                              IEntityTypeConfiguration<ArticleLabelRelations>,
                                              IEntityTypeConfiguration<ArticleLabels>,
                                              IEntityTypeConfiguration<ArticleLikes>
    {
        public void Configure(EntityTypeBuilder<Articles> builder)
        {
            builder.ToTable("Article", "article");
        }

        public void Configure(EntityTypeBuilder<ArticleAlbums> builder)
        {
            builder.ToTable("Album", "article");
        }

        public void Configure(EntityTypeBuilder<ArticleAttachs> builder)
        {
            builder.ToTable("Attach", "article");
        }

        public void Configure(EntityTypeBuilder<ArticleCategoryRelations> builder)
        {
            builder.ToTable("CategoryRelation", "article");
        }

        public void Configure(EntityTypeBuilder<ArticleCategorys> builder)
        {
            builder.ToTable("Category", "article");
        }

        public void Configure(EntityTypeBuilder<ArticleCommentLikes> builder)
        {
            builder.ToTable("CommentLike", "article");
        }

        public void Configure(EntityTypeBuilder<ArticleComments> builder)
        {
            builder.ToTable("Comment", "article");
        }

        public void Configure(EntityTypeBuilder<ArticleContributes> builder)
        {
            builder.ToTable("Contribute", "article");
        }

        public void Configure(EntityTypeBuilder<ArticleFieldValues> builder)
        {
            builder.ToTable("FieldValue", "article");
        }

        public void Configure(EntityTypeBuilder<ArticleGroups> builder)
        {
            builder.ToTable("Group", "article");
        }

        public void Configure(EntityTypeBuilder<ArticleLabelRelations> builder)
        {
            builder.ToTable("LabelRelation", "article");
        }

        public void Configure(EntityTypeBuilder<ArticleLabels> builder)
        {
            builder.ToTable("Label", "article");
        }

        public void Configure(EntityTypeBuilder<ArticleLikes> builder)
        {
            builder.ToTable("Like", "article");
        }
    }
}
