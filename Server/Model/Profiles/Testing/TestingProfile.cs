using AutoMapper;
using Model.Models.Testing;
using Model.ViewModels.Testing;

namespace Model.Profiles.Testing
{
    /// <summary>
    /// Testing 模块 AutoMapper 配置
    /// </summary>
    public class TestingProfile : Profile
    {
        public TestingProfile()
        {   
            // QuestionBank -> DTO
            CreateMap<QuestionBank, QuestionBankDto>();
            // DTO -> QuestionBank
            CreateMap<QuestionBankReqDto, QuestionBank>();
            // 双向映射（用于 Patch 等场景）
            CreateMap<QuestionBank, QuestionBankReqDto>();

            // 实体 -> DTO（显示）
            CreateMap<Question, QuestionDto>();
            // DTO（新增/编辑） -> 实体
            CreateMap<QuestionReqDto, Question>();
            CreateMap<Question, QuestionReqDto>();

            // 题目分类 -> 树/选项树/客户端
            CreateMap<QuestionCategory, QuestionCategoryDto>();
            CreateMap<QuestionCategoryReqDto, QuestionCategory>();
            CreateMap<QuestionCategory, QuestionCategoryReqDto>();
            CreateMap<QuestionCategory, Model.ViewModels.Common.OptionTreeDto>();

            // 试卷
            CreateMap<TestPaper, TestPaperDto>();
            CreateMap<TestPaperReqDto, TestPaper>();
            CreateMap<TestPaper, TestPaperReqDto>();

            // 试卷题目
            CreateMap<TestPaperQuestion, TestPaperQuestionDto>();
            CreateMap<TestPaperQuestionReqDto, TestPaperQuestion>();
            CreateMap<TestPaperQuestion, TestPaperQuestionReqDto>();

            // 测验
            CreateMap<Quiz, QuizDto>();
            CreateMap<QuizReqDto, Quiz>();
            CreateMap<Quiz, QuizReqDto>();

            // 答卷
            CreateMap<AnswerSheet, AnswerSheetDto>();
            CreateMap<AnswerSheetReqDto, AnswerSheet>();
            CreateMap<AnswerSheet, AnswerSheetReqDto>();

            // 答卷明细
            CreateMap<AnswerSheetItem, AnswerSheetItemDto>();
            CreateMap<AnswerSheetItemReqDto, AnswerSheetItem>();
            CreateMap<AnswerSheetItem, AnswerSheetItemReqDto>();
        }
    }
}
