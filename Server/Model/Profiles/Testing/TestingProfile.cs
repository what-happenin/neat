using AutoMapper;
using Model.Entities.Testing;
using Model.Dtos.Testing;
using Model.Enums.Testing;
using Newtonsoft.Json;
using System;
using Model.Profiles.Resolvers;
using Model.Entities.Learning;
using Model.Dtos.Common;

namespace Model.Profiles.Testing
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
                .ForMember(d => d.Cover, opt => opt.MapFrom<UrlFromPathResolver<QuestionBank, QuestionBankDto>, string?>(src => src.Cover));
            // DTO -> QuestionBank
            CreateMap<QuestionBankReqDto, QuestionBank>();
            // 双向映射（用于 Patch 等场景）
            CreateMap<QuestionBank, QuestionBankReqDto>();

            // 实体 -> DTO（显示）
            CreateMap<Question, QuestionDto>()
                .ForMember(d => d.Content, opt => opt.MapFrom<HtmlToPublicUrlStringResolver<Question, QuestionDto>, string?>(src => src.Content));
            // DTO（新增/编辑） -> 实体（富文本入库归一化）
            CreateMap<QuestionReqDto, Question>()
                .ForMember(d => d.Content, opt => opt.MapFrom<HtmlToRelativePathStringResolver<QuestionReqDto, Question>, string?>(src => src.Content));
            CreateMap<Question, QuestionReqDto>();

            // 题目分类 -> 树/选项树/客户端
            CreateMap<QuestionCategory, QuestionCategoryDto>();
            CreateMap<QuestionCategoryReqDto, QuestionCategory>();
            CreateMap<QuestionCategory, QuestionCategoryReqDto>();
            CreateMap<QuestionCategory, Model.Dtos.Common.OptionTreeDto>();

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
                .ForMember(d => d.Type, opt => opt.MapFrom(s => MapQuestionType(s.type)))
                .ForMember(d => d.Title, opt => opt.MapFrom(s => (string?)null))
                .ForMember(d => d.Content, opt => opt.MapFrom(s => s.stem ?? string.Empty))
                .ForMember(d => d.Options, opt => opt.MapFrom(s => s.options != null ? JsonConvert.SerializeObject(s.options) : null))
                .ForMember(d => d.Answer, opt => opt.MapFrom(s => s.answer ?? string.Empty))
                .ForMember(d => d.Explanation, opt => opt.MapFrom(s => s.analysis))
                .ForMember(d => d.Difficulty, opt => opt.MapFrom(s => MapDifficulty(s.difficulty)))
                .ForMember(d => d.Score, opt => opt.MapFrom(s => s.score))
                .ForMember(d => d.Tags, opt => opt.MapFrom(s => s.knowledgePoints))
                // 其余由上层填写（题库、分类、可见性等）
                ;
        }

        private static QuestionType MapQuestionType(string? type)
        {
            var t = (type ?? string.Empty).Trim();
            return t switch
            {
                "单选" => QuestionType.SingleChoice,
                "多选" => QuestionType.MultipleChoice,
                "判断" => QuestionType.TrueFalse,
                "填空" => QuestionType.FillInBlank,
                "简答" => QuestionType.Essay,
                _ => QuestionType.SingleChoice
            };
        }

        private static QuestionDifficulty? MapDifficulty(string? difficulty)
        {
            var d = (difficulty ?? string.Empty).Trim();
            return d switch
            {
                "简单" => QuestionDifficulty.Easy,
                "中等" => QuestionDifficulty.Medium,
                "困难" => QuestionDifficulty.Hard,
                _ => null
            };
        }
    }
}

