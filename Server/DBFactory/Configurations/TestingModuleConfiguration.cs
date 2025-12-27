using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Entities.Testing;

namespace DBFactory.Configurations
{
    public class TestingModuleConfiguration : IEntityTypeConfiguration<QuestionBank>,
                                              IEntityTypeConfiguration<QuestionCategory>,
                                              IEntityTypeConfiguration<Question>,
                                              IEntityTypeConfiguration<TestPaper>,
                                              IEntityTypeConfiguration<TestPaperQuestion>,
                                              IEntityTypeConfiguration<Quiz>,
                                              IEntityTypeConfiguration<AnswerSheet>,
                                              IEntityTypeConfiguration<AnswerSheetItem>
    {
        public void Configure(EntityTypeBuilder<QuestionBank> builder)
        {
            #region QuestionBank 配置
            builder.ToTable("QuestionBanks");
            builder.HasIndex(x => x.CourseId);
            #endregion
        }

        public void Configure(EntityTypeBuilder<QuestionCategory> builder)
        {
            #region QuestionCategory 配置
            builder.ToTable("QuestionCategories");
            builder.HasIndex(x => x.QuestionBankId);
            builder.HasIndex(x => x.ParentId);
            builder.HasIndex(x => x.CourseId);
            #endregion
        }

        public void Configure(EntityTypeBuilder<Question> builder)
        {
            #region Question 配置
            builder.ToTable("Questions");
            builder.HasIndex(x => x.CategoryId);
            builder.HasIndex(x => x.CourseId);
            #endregion
        }

        public void Configure(EntityTypeBuilder<TestPaper> builder)
        {
            #region TestPaper 配置
            builder.ToTable("TestPapers");
            builder.HasIndex(x => x.QuestionBankId);
            builder.HasIndex(x => x.Code);
            #endregion
        }

        public void Configure(EntityTypeBuilder<TestPaperQuestion> builder)
        {
            #region TestPaperQuestion 配置
            builder.ToTable("TestPaperQuestions");
            builder.HasIndex(x => x.TestPaperId);
            builder.HasIndex(x => x.SectionId);
            builder.HasIndex(x => x.QuestionId);
            builder.HasIndex(x => x.QuestionCategoryId);

            // TestPaperQuestion -> TestPaper（可级联删除大题目）
            builder.HasOne<TestPaper>()
                   .WithMany()
                   .HasForeignKey(x => x.TestPaperId)
                   .OnDelete(DeleteBehavior.NoAction);

            // TestPaperQuestion -> Question（不级联，避免多级联路径）
            builder.HasOne<Question>()
                   .WithMany()
                   .HasForeignKey(x => x.QuestionId)
                   .OnDelete(DeleteBehavior.NoAction);
            #endregion
        }

        public void Configure(EntityTypeBuilder<Quiz> builder)
        {
            #region Quiz 配置
            builder.ToTable("Quizzes");
            builder.HasIndex(x => x.TestPaperId);
            builder.HasIndex(x => x.CourseId);

            // Quiz -> TestPaper（不级联，避免从 TestPaper 触发多路径级联）
            builder.HasOne<TestPaper>()
                   .WithMany(tp => tp.Quizzes)
                   .HasForeignKey(x => x.TestPaperId)
                   .OnDelete(DeleteBehavior.NoAction);
            #endregion
        }

        public void Configure(EntityTypeBuilder<AnswerSheet> builder)
        {
            #region AnswerSheet 配置
            builder.ToTable("AnswerSheets");
            builder.HasIndex(x => x.TestPaperId);
            builder.HasIndex(x => x.QuizId);
            builder.HasIndex(x => x.MemberId);

            // AnswerSheet -> Quiz（不级联）
            builder.HasOne<Quiz>(x => x.Quiz)
                   .WithMany()
                   .HasForeignKey(x => x.QuizId)
                   .OnDelete(DeleteBehavior.NoAction);

            // AnswerSheet -> Members（不级联）
            builder.HasOne(x => x.Member)
                   .WithMany()
                   .HasForeignKey(x => x.MemberId)
                   .OnDelete(DeleteBehavior.NoAction);
            #endregion
        }

        public void Configure(EntityTypeBuilder<AnswerSheetItem> builder)
        {
            #region AnswerSheetItem 配置
            builder.ToTable("AnswerSheetItems");
            builder.HasIndex(x => x.AnswerSheetId);
            builder.HasIndex(x => x.TestPaperId);
            builder.HasIndex(x => x.TestPaperQuestionId);
            builder.HasIndex(x => x.QuestionId);

            // AnswerSheetItem -> AnswerSheet（允许父删子随删）
            builder.HasOne(x => x.AnswerSheet)
                   .WithMany()
                   .HasForeignKey(x => x.AnswerSheetId)
                   .OnDelete(DeleteBehavior.NoAction);

            // 以下关系均不级联，避免从 TestPaper 产生多条路径到 AnswerSheetItem
            builder.HasOne<TestPaper>()
                   .WithMany()
                   .HasForeignKey(x => x.TestPaperId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<TestPaperQuestion>()
                   .WithMany()
                   .HasForeignKey(x => x.TestPaperQuestionId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<Question>()
                   .WithMany()
                   .HasForeignKey(x => x.QuestionId)
                   .OnDelete(DeleteBehavior.NoAction);
            #endregion
        }
    }
}
