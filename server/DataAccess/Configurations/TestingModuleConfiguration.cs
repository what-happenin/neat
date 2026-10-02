using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class TestingModuleConfiguration : IEntityTypeConfiguration<QuestionBank>,
                                              IEntityTypeConfiguration<QuestionCategory>,
                                              IEntityTypeConfiguration<Question>,
                                              IEntityTypeConfiguration<TestPaper>,
                                              IEntityTypeConfiguration<TestPaperQuestion>,
                                              IEntityTypeConfiguration<Quiz>,
                                              IEntityTypeConfiguration<AnswerSheet>,
                                              IEntityTypeConfiguration<AnswerSheetItem>,
                                              IEntityTypeConfiguration<TestPaperSection>,
                                              IEntityTypeConfiguration<TestPaperStrategy>
    {
        public void Configure(EntityTypeBuilder<QuestionBank> builder)
        {
            #region QuestionBank 配置
            // builder.ToTable("QuestionBank", "testing");
            // builder.HasIndex(x => x.CourseId);
            #endregion
        }

        public void Configure(EntityTypeBuilder<QuestionCategory> builder)
        {
            #region QuestionCategory 配置
            builder.ToTable("QuestionCategory", "testing");
            #endregion
        }

        public void Configure(EntityTypeBuilder<Question> builder)
        {
            #region Question 配置
            #endregion
        }

        public void Configure(EntityTypeBuilder<TestPaper> builder)
        {
            #region TestPaper 配置

            #endregion
        }

        public void Configure(EntityTypeBuilder<TestPaperQuestion> builder)
        {
            #region TestPaperQuestion 配置
            // builder.ToTable("PaperQuestion", "testing");
            // builder.HasIndex(x => x.TestPaperId);
            // builder.HasIndex(x => x.SectionId);
            // builder.HasIndex(x => x.QuestionId);
            // builder.HasIndex(x => x.QuestionCategoryId);

            // TestPaperQuestion -> TestPaper（可级联删除大题目）
            builder.HasOne<TestPaper>()
                   .WithMany()
                   .HasForeignKey(static x => x.TestPaperId)
                   .OnDelete(DeleteBehavior.NoAction);

            // TestPaperQuestion -> Question（不级联，避免多级联路径）
            builder.HasOne<Question>()
                   .WithMany()
                   .HasForeignKey(static x => x.QuestionId)
                   .OnDelete(DeleteBehavior.NoAction);
            #endregion
        }

        public void Configure(EntityTypeBuilder<Quiz> builder)
        {
            #region Quiz 配置
            // builder.ToTable("Quiz", "testing");
            // builder.HasIndex(x => x.TestPaperId);
            // builder.HasIndex(x => x.CourseId);

            // Quiz -> TestPaper（不级联，避免从 TestPaper 触发多路径级联）
            builder.HasOne(static x => x.TestPaper)
                   .WithMany(static tp => tp.Quizzes)
                   .HasForeignKey(static x => x.TestPaperId)
                   .OnDelete(DeleteBehavior.NoAction);
            #endregion
        }

        public void Configure(EntityTypeBuilder<AnswerSheet> builder)
        {
            #region AnswerSheet 配置
            builder.ToTable("AnswerSheet", "testing");
            builder.HasIndex(static x => x.TestPaperId);
            builder.HasIndex(static x => x.QuizId);
            builder.HasIndex(static x => x.MemberId);

            // AnswerSheet -> Quiz（不级联）
            builder.HasOne(static x => x.Quiz)
                   .WithMany()
                   .HasForeignKey(static x => x.QuizId)
                   .OnDelete(DeleteBehavior.NoAction);

            // AnswerSheet -> Members（不级联）
            builder.HasOne(static x => x.Member)
                   .WithMany()
                   .HasForeignKey(static x => x.MemberId)
                   .OnDelete(DeleteBehavior.NoAction);
            #endregion
        }

        public void Configure(EntityTypeBuilder<AnswerSheetItem> builder)
        {
            #region AnswerSheetItem 配置
            builder.ToTable("AnswerSheetItem", "testing");
            builder.HasIndex(static x => x.AnswerSheetId);
            builder.HasIndex(static x => x.TestPaperId);
            builder.HasIndex(static x => x.TestPaperQuestionId);
            builder.HasIndex(static x => x.QuestionId);

            // AnswerSheetItem -> AnswerSheet（允许父删子随删）
            builder.HasOne(static x => x.AnswerSheet)
                   .WithMany()
                   .HasForeignKey(static x => x.AnswerSheetId)
                   .OnDelete(DeleteBehavior.NoAction);

            // 以下关系均不级联，避免从 TestPaper 产生多条路径到 AnswerSheetItem
            builder.HasOne<TestPaper>()
                   .WithMany()
                   .HasForeignKey(static x => x.TestPaperId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(static x => x.TestPaperQuestion)
                   .WithMany()
                   .HasForeignKey(static x => x.TestPaperQuestionId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<Question>()
                   .WithMany()
                   .HasForeignKey(static x => x.QuestionId)
                   .OnDelete(DeleteBehavior.NoAction);
            #endregion
        }

        public void Configure(EntityTypeBuilder<TestPaperSection> builder)
        {
            #region PaperSection 配置
            // builder.ToTable("PaperSection", "testing");
            // builder.HasIndex(x => x.TestPaperId);
            #endregion
        }

        public void Configure(EntityTypeBuilder<TestPaperStrategy> builder)
        {
            #region TestPaperStrategy 配置
            // builder.ToTable("PaperStrategy", "testing");
            // builder.HasIndex(x => x.TestPaperId);
            #endregion
        }
    }
}
