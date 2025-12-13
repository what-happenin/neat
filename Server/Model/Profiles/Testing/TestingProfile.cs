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
            // 双向映射（用于 Patch 等场景）
            CreateMap<Question, QuestionReqDto>();    
                
        }
    }
}
