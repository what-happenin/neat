using AutoMapper;
using Domain.Entities.Learning;
using Domain.Dtos.Common;
using Domain.Dtos.Learning;
using Domain.Profiles.Resolvers;

namespace Domain.Profiles.Learning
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
            CreateMap<Course, CourseDto>()
                .ForMember(static d => d.Cover, static opt => opt.MapFrom<UrlFromPathResolver<Course, CourseDto>, string?>(static src => src.Cover));
            // 课程，将DTO映射到源数据（实体）（封面入库归一化）
            CreateMap<CourseReqDto, Course>()
                .ForMember(static d => d.Cover, static opt => opt.MapFrom<PathNormalizeResolver<CourseReqDto, Course>, string?>(static src => src.Cover));
            // 课程，双向映射（PATCH操作需要）
            CreateMap<Course, CourseReqDto>();

            // 课程资源，将源数据（实体）映射到DTO  使用auto里面匹配塑形，简化服务层代码
            CreateMap<Resource, ResourceDto>()
                .ForMember(static d => d.CourseNames, static opt => opt.MapFrom(static src =>
                    string.Join("、",
                        (src.CourseRelations ?? new List<CourseResourceMap>())
                            .Select(static x => x.Course == null ? "" : x.Course.Name)
                            .Where(static n => !string.IsNullOrWhiteSpace(n))
                    )
                ))
                .ForMember(static d => d.FilePath, static opt => opt.MapFrom<UrlFromPathResolver<Resource, ResourceDto>, string?>(static src => src.FilePath));
            // 课程资源，将DTO映射到源数据（实体）（文件路径入库归一化）
            CreateMap<ResourceReqDto, Resource>()
                .ForMember(static d => d.FilePath, static opt => opt.MapFrom<PathNormalizeResolver<ResourceReqDto, Resource>, string?>(static src => src.FilePath));
            // 课程资源，双向映射（PATCH操作需要）
            CreateMap<Resource, ResourceReqDto>();

            // 章节内容，将源数据（实体）映射到DTO  使用auto里面匹配塑形，简化服务层代码
            CreateMap<Content, ContentDto>()
                .ForMember(static d => d.ChapterName, static opt => opt.MapFrom(static src =>
                    src.Chapter == null ? "" : src.Chapter.Name
                ))
                .ForMember(static d => d.Attachment, static opt => opt.MapFrom<UrlFromPathResolver<Content, ContentDto>, string?>(static src => src.Attachment))
                .ForMember(static d => d.ContentData, static opt => opt.MapFrom<HtmlToPublicUrlResolver<Content, ContentDto>, string?>(static src => src.ContentData));
            // 章节内容，将DTO映射到源数据（实体）
            CreateMap<ContentReqDto, Content>()
                .ForMember(static d => d.Attachment, static opt => opt.MapFrom<PathNormalizeResolver<ContentReqDto, Content>, string?>(static src => src.Attachment))
                .ForMember(static d => d.Video, static opt => opt.MapFrom<PathNormalizeResolver<ContentReqDto, Content>, string?>(static src => src.Video))
                .ForMember(static d => d.ContentData, static opt => opt.MapFrom<HtmlToRelativePathResolver<ContentReqDto, Content>, string?>(static src => src.ContentData));
            // 章节内容，双向映射（PATCH操作需要）
            CreateMap<Content, ContentReqDto>();

            // 课程章节，将源数据（实体）映射到DTO（分类图标/封面出库转URL）
            CreateMap<Chapter, ChapterDto>()
                .ForMember(static d => d.Icon, static opt => opt.MapFrom<UrlFromPathResolver<Chapter, ChapterDto>, string?>(static src => src.Icon))
                .ForMember(static d => d.Cover, static opt => opt.MapFrom<UrlFromPathResolver<Chapter, ChapterDto>, string?>(static src => src.Cover));
            // 课程章节，将DTO映射到源数据（实体）（图标/封面入库归一化）
            CreateMap<ChapterReqDto, Chapter>()
                .ForMember(static d => d.Icon, static opt => opt.MapFrom<PathNormalizeResolver<ChapterReqDto, Chapter>, string?>(static src => src.Icon))
                .ForMember(static d => d.Cover, static opt => opt.MapFrom<PathNormalizeResolver<ChapterReqDto, Chapter>, string?>(static src => src.Cover));
            // 课程章节，双向映射（PATCH操作需要）
            CreateMap<Chapter, ChapterReqDto>();
            // 课程章节 -> 选项树 DTO（轻量）
            CreateMap<Chapter, OptionTreeDto>();
        }
    }
}

