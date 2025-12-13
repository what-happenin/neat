using AutoMapper;
using Model.Models.Learning;
using Model.ViewModels.Common;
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
            CreateMap<CourseCategory, OptionTreeDto>();

            // 课程分类，将DTO映射到源数据（实体）
            CreateMap<CourseCategoryReqDto, CourseCategory>();
            
            // 课程分类，双向映射（PATCH操作需要）
            CreateMap<CourseCategory, CourseCategoryReqDto>();

            // 课程，将源数据（实体）映射到DTO
            CreateMap<Model.Models.Course, CourseDto>();
            // 课程，将DTO映射到源数据（实体）
            CreateMap<CourseReqDto, Model.Models.Course>();
            // 课程，双向映射（PATCH操作需要）
            CreateMap<Model.Models.Course, CourseReqDto>();

            // 课程资源，将源数据（实体）映射到DTO  使用auto里面匹配塑形，简化服务层代码
            CreateMap<Resource, ResourceDto>()
                .ForMember(d => d.CourseNames, opt => opt.MapFrom(src =>
                    string.Join("、",
                        (src.CourseRelations ?? new List<CourseResourceMap>())
                            .Select(x => x.Course == null ? "": x.Course.Name)
                            .Where(n => !string.IsNullOrWhiteSpace(n))!
                    )
                ));
            // 课程资源，将DTO映射到源数据（实体）
            CreateMap<ResourceReqDto, Resource>();
            // 课程资源，双向映射（PATCH操作需要）
            CreateMap<Resource, ResourceReqDto>();

            // 章节内容，将源数据（实体）映射到DTO  使用auto里面匹配塑形，简化服务层代码
            CreateMap<Content, ContentDto>()
                .ForMember(d => d.ChapterName, opt => opt.MapFrom(src =>
                    src.Chapter == null ? "" : src.Chapter.Name
                ));
            // 章节内容，将DTO映射到源数据（实体）
            CreateMap<ContentReqDto, Content>();
            // 章节内容，双向映射（PATCH操作需要）
            CreateMap<Content, ContentReqDto>();

            // 课程章节，将源数据（实体）映射到DTO
            CreateMap<Chapter, ChapterDto>();
            // 课程章节，将DTO映射到源数据（实体）
            CreateMap<ChapterReqDto, Chapter>();
            // 课程章节，双向映射（PATCH操作需要）
            CreateMap<Chapter, ChapterReqDto>();
            // 课程章节 -> 选项树 DTO（轻量）
            CreateMap<Chapter, OptionTreeDto>();
        }
    }
}
