using AutoMapper;
using Domain.Entities.Testing;
using Domain.Dtos.Testing;
using Domain.Enums.Testing;
using Newtonsoft.Json;
using Domain.Profiles.Resolvers;

using Core.Helpers;

namespace Domain.Profiles.Testing
{
    /// <summary>
    /// Testing 模块 AutoMapper 配置
    /// </summary>
    public class TestingProfile : Profile
    {
        public TestingProfile()
        {
            // QuestionBank -> DTO（封面出库转URL）
            CreateMap<QuestionBank, QuestionBankDto>()
                .ForMember(static d => d.Cover, static opt => opt.MapFrom<UrlFromPathResolver<QuestionBank, QuestionBankDto>, string?>(static src => src.Cover));
            // DTO -> QuestionBank
            CreateMap<QuestionBankReqDto, QuestionBank>();
            // 双向映射（用于 Patch 等场景）
            CreateMap<QuestionBank, QuestionBankReqDto>();

            // 实体 -> DTO（显示）
            CreateMap<Question, QuestionDto>()
                .ForMember(static d => d.Content, static opt => opt.MapFrom<HtmlToPublicUrlStringResolver<Question, QuestionDto>, string?>(static src => src.Content));
            // DTO（新增/编辑） -> 实体（富文本入库归一化）
            CreateMap<QuestionReqDto, Question>()
                .ForMember(static d => d.Content, static opt => opt.MapFrom<HtmlToRelativePathStringResolver<QuestionReqDto, Question>, string?>(static src => src.Content));
            CreateMap<Question, QuestionReqDto>();

            // 题目分类 -> 树/选项树/客户端
            CreateMap<QuestionCategory, QuestionCategoryDto>();
            CreateMap<QuestionCategoryReqDto, QuestionCategory>();
            CreateMap<QuestionCategory, QuestionCategoryReqDto>();
            CreateMap<QuestionCategory, Dtos.Common.OptionTreeDto>();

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

            // QoRecognizedQuestionDto -> QuestionReqDto（用于入库映射）
            CreateMap<QoRecognizedQuestionDto, QuestionReqDto>()
                .ForMember(static d => d.Type, static opt => opt.MapFrom(static s => MapQuestionType(s.type)))
                .ForMember(static d => d.Title, static opt => opt.MapFrom(static s => (string?)null))
                .ForMember(static d => d.Content, static opt => opt.MapFrom(static s => s.stem ?? string.Empty))
                .ForMember(static d => d.Options, static opt => opt.MapFrom(static s => s.options != null ? JsonConvert.SerializeObject(s.options) : null))
                .ForMember(static d => d.Answer, static opt => opt.MapFrom(static s => s.answer ?? string.Empty))
                .ForMember(static d => d.Explanation, static opt => opt.MapFrom(static s => s.analysis))
                .ForMember(static d => d.Difficulty, static opt => opt.MapFrom(static s => MapDifficulty(s.difficulty)))
                .ForMember(static d => d.Score, static opt => opt.MapFrom(static s => s.score))
                .ForMember(static d => d.Tags, static opt => opt.MapFrom(static s => s.knowledgePoints))
                // 其余由上层填写（题库、分类、可见性等）
                ;
        }

        private static QuestionType MapQuestionType(string? type)
        {
            // 使用 EnumHelper 进行模糊匹配（如 "单选" -> "单选题"）
            return EnumHelper.ParseEnum<QuestionType>(type) ?? QuestionType.SingleChoice;
        }

        private static QuestionDifficulty? MapDifficulty(string? difficulty)
        {
            return EnumHelper.ParseEnum<QuestionDifficulty>(difficulty);
        }
    }
}

