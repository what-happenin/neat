using AutoMapper;
using Model.Models.Learning;
using Model.ViewModels.Learning;

namespace Model.Profiles.Learning
{
    /// <summary>
    /// 学习模块实体映射
    /// </summary>
    public class LearningProfile : Profile
    {
        public LearningProfile()
        {
            // 课程分类，将源数据（实体）映射到DTO
            CreateMap<CourseCategory, CourseCategoryDto>();
            CreateMap<CourseCategory, CourseCategoryClientDto>();

            // 课程分类，将DTO映射到源数据（实体）
            CreateMap<CourseCategoryReqDto, CourseCategory>();
        }
    }
}
