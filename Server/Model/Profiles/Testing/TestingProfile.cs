using AutoMapper;
using Model.Models.Testing;
using Model.ViewModels.Testing;

namespace Model.Profiles.Testing
{
    /// <summary>
    /// 测评模块实体映射配置（QuestionBank 等）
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
        }
    }
}
