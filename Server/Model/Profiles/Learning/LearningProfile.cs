using AutoMapper;
using Model.Models.Learning;
using Model.ViewModels.Common;
using Model.ViewModels.Learning;
using Model.Profiles.Resolvers;
using Model.Models;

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

            // 课程，将源数据（实体）映射到DTO（封面URL由通用解析器生成）
            CreateMap<Model.Models.Course, CourseDto>()
                .ForMember(d => d.Cover, opt => opt.MapFrom<UrlFromPathResolver<Course, CourseDto>, string?>(src => src.Cover));
            // 课程，将DTO映射到源数据（实体）（封面入库归一化）
            CreateMap<CourseReqDto, Model.Models.Course>()
                .ForMember(d => d.Cover, opt => opt.MapFrom<PathNormalizeResolver<CourseReqDto, Model.Models.Course>, string?>(src => src.Cover));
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
                ))
                .ForMember(d => d.FilePath, opt => opt.MapFrom<UrlFromPathResolver<Resource, ResourceDto>, string?>(src => src.FilePath));
            // 课程资源，将DTO映射到源数据（实体）（文件路径入库归一化）
            CreateMap<ResourceReqDto, Resource>()
                .ForMember(d => d.FilePath, opt => opt.MapFrom<PathNormalizeResolver<ResourceReqDto, Resource>, string?>(src => src.FilePath));
            // 课程资源，双向映射（PATCH操作需要）
            CreateMap<Resource, ResourceReqDto>();

            // 章节内容，将源数据（实体）映射到DTO  使用auto里面匹配塑形，简化服务层代码
            CreateMap<Content, ContentDto>()
                .ForMember(d => d.ChapterName, opt => opt.MapFrom(src =>
                    src.Chapter == null ? "" : src.Chapter.Name
                ))
                .ForMember(d => d.Attachment, opt => opt.MapFrom<UrlFromPathResolver<Content, ContentDto>, string?>(src => src.Attachment))
                .ForMember(d => d.ContentData, opt => opt.MapFrom<HtmlToPublicUrlResolver<Content, ContentDto>, string?>(src => src.ContentData));
            // 章节内容，将DTO映射到源数据（实体）
            CreateMap<ContentReqDto, Content>()
                .ForMember(d => d.Attachment, opt => opt.MapFrom<PathNormalizeResolver<ContentReqDto, Content>, string?>(src => src.Attachment))
                .ForMember(d => d.Video, opt => opt.MapFrom<PathNormalizeResolver<ContentReqDto, Content>, string?>(src => src.Video))
                .ForMember(d => d.ContentData, opt => opt.MapFrom<HtmlToRelativePathResolver<ContentReqDto, Content>, string?>(src => src.ContentData));
            // 章节内容，双向映射（PATCH操作需要）
            CreateMap<Content, ContentReqDto>();

            // 课程章节，将源数据（实体）映射到DTO（分类图标/封面出库转URL）
            CreateMap<Chapter, ChapterDto>()
                .ForMember(d => d.Icon, opt => opt.MapFrom<UrlFromPathResolver<Chapter, ChapterDto>, string?>(src => src.Icon))
                .ForMember(d => d.Cover, opt => opt.MapFrom<UrlFromPathResolver<Chapter, ChapterDto>, string?>(src => src.Cover));
            // 课程章节，将DTO映射到源数据（实体）（图标/封面入库归一化）
            CreateMap<ChapterReqDto, Chapter>()
                .ForMember(d => d.Icon, opt => opt.MapFrom<PathNormalizeResolver<ChapterReqDto, Chapter>, string?>(src => src.Icon))
                .ForMember(d => d.Cover, opt => opt.MapFrom<PathNormalizeResolver<ChapterReqDto, Chapter>, string?>(src => src.Cover));
            // 课程章节，双向映射（PATCH操作需要）
            CreateMap<Chapter, ChapterReqDto>();
            // 课程章节 -> 选项树 DTO（轻量）
            CreateMap<Chapter, OptionTreeDto>();
        }
    }
}
