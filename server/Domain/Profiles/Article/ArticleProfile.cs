using AutoMapper;
using Core.Helpers;
using Core.Extensions;
using Domain.Profiles.Resolvers;
using Domain.Entities.Article;
using Domain.Dtos.Article;

namespace Domain.Profiles
{
    /// <summary>
    /// 文章实体映射
    /// </summary>
    public class ArticleProfile : Profile
    {
        public ArticleProfile()
        {
            //文章，将源数据映射到DTO
            CreateMap<Articles, ArticlesListDto>()
                .ForMember(
                    static dest => dest.CategoryTitle,
                    static opt =>
                    {
                        opt.MapFrom(static src => string.Join(",", src.CategoryRelations.Select(static x => x.Category.Title).ToArray()));
                    }
                ).ForMember(
                    static dest => dest.LabelTitle,
                    static opt =>
                    {
                        opt.MapFrom(static src => string.Join(",", src.LabelRelations.Select(static x => x.Label.Title).ToArray()));
                    }
                ).ForMember(
                    static dest => dest.Fields,
                    static opt =>
                    {
                        opt.MapFrom(static src => GetFields(src.ArticleFields));
                    }
                ).ForMember(
                    static dest => dest.IsComment,
                    static opt =>
                    {
                        opt.MapFrom(static src => (src.SiteChannel != null && src.SiteChannel.IsComment == 1) ? src.IsComment : 0);
                    }
                )
                .ForMember(static d => d.ImgUrl, static opt => opt.MapFrom<UrlFromPathResolver<Articles, ArticlesListDto>, string?>(static src => src.ImgUrl))
                .ForMember(static d => d.VideoUrl, static opt => opt.MapFrom<UrlFromPathResolver<Articles, ArticlesListDto>, string?>(static src => src.VideoUrl));
            CreateMap<Articles, ArticlesClientListDto>()
                .ForMember(
                    static dest => dest.CategoryTitle,
                    static opt =>
                    {
                        opt.MapFrom(static src => string.Join(",", src.CategoryRelations.Select(static x => x.Category.Title).ToArray()));
                    }
                ).ForMember(
                    static dest => dest.LabelTitle,
                    static opt =>
                    {
                        opt.MapFrom(static src => string.Join(",", src.LabelRelations.Select(static x => x.Label.Title).ToArray()));
                    }
                ).ForMember(
                    static dest => dest.Fields,
                    static opt =>
                    {
                        opt.MapFrom(static src => GetFields(src.ArticleFields));
                    }
                ).ForMember(
                    static dest => dest.IsComment,
                    static opt =>
                    {
                        opt.MapFrom(static src => (src.SiteChannel != null && src.SiteChannel.IsComment == 1) ? src.IsComment : 0);
                    }
                )
                .ForMember(static d => d.ImgUrl, static opt => opt.MapFrom<UrlFromPathResolver<Articles, ArticlesClientListDto>, string?>(static src => src.ImgUrl))
                .ForMember(static d => d.VideoUrl, static opt => opt.MapFrom<UrlFromPathResolver<Articles, ArticlesClientListDto>, string?>(static src => src.VideoUrl));
            CreateMap<Articles, ArticlesDto>()
                .ForMember(static d => d.ImgUrl, static opt => opt.MapFrom<UrlFromPathResolver<Articles, ArticlesDto>, string?>(static src => src.ImgUrl))
                .ForMember(static d => d.VideoUrl, static opt => opt.MapFrom<UrlFromPathResolver<Articles, ArticlesDto>, string?>(static src => src.VideoUrl))
                .ForMember(static d => d.Content, static opt => opt.MapFrom<HtmlToPublicUrlResolver<Articles, ArticlesDto>, string?>(static src => src.Content));

            CreateMap<Articles, ArticlesClientDto>()
                .ForMember(static d => d.ImgUrl, static opt => opt.MapFrom<UrlFromPathResolver<Articles, ArticlesClientDto>, string?>(static src => src.ImgUrl))
                .ForMember(static d => d.VideoUrl, static opt => opt.MapFrom<UrlFromPathResolver<Articles, ArticlesClientDto>, string?>(static src => src.VideoUrl))
                .ForMember(static d => d.Content, static opt => opt.MapFrom<HtmlToPublicUrlResolver<Articles, ArticlesClientDto>, string?>(static src => src.Content));

            CreateMap<Articles, ArticlesEditDto>()
                .ForMember(static d => d.ImgUrl, static opt => opt.MapFrom<UrlFromPathResolver<Articles, ArticlesEditDto>, string?>(static src => src.ImgUrl))
                .ForMember(static d => d.VideoUrl, static opt => opt.MapFrom<UrlFromPathResolver<Articles, ArticlesEditDto>, string?>(static src => src.VideoUrl))
                .ForMember(static d => d.Content, static opt => opt.MapFrom<HtmlToPublicUrlResolver<Articles, ArticlesEditDto>, string?>(static src => src.Content));

            //文章，将DTO映射到源数据（入库归一化）
            CreateMap<ArticlesAddDto, Articles>()
                .ForMember(static d => d.ImgUrl, static opt => opt.MapFrom<PathNormalizeResolver<ArticlesAddDto, Articles>, string?>(static src => src.ImgUrl))
                .ForMember(static d => d.VideoUrl, static opt => opt.MapFrom<PathNormalizeResolver<ArticlesAddDto, Articles>, string?>(static src => src.VideoUrl))
                .ForMember(static d => d.Content, static opt => opt.MapFrom<HtmlToRelativePathResolver<ArticlesAddDto, Articles>, string?>(static src => src.Content));

            CreateMap<ArticlesEditDto, Articles>()
                .ForMember(static d => d.ImgUrl, static opt => opt.MapFrom<PathNormalizeResolver<ArticlesEditDto, Articles>, string?>(static src => src.ImgUrl))
                .ForMember(static d => d.VideoUrl, static opt => opt.MapFrom<PathNormalizeResolver<ArticlesEditDto, Articles>, string?>(static src => src.VideoUrl))
                .ForMember(static d => d.Content, static opt => opt.MapFrom<HtmlToRelativePathResolver<ArticlesEditDto, Articles>, string?>(static src => src.Content));

            //扩展字段，源数据映射到DTO
            CreateMap<ArticleFieldValues, ArticleFieldValuesDto>();
            //扩展字段，DTO映射到源数据
            CreateMap<ArticleFieldValuesDto, ArticleFieldValues>();

            //文章会员组,将源数据映射到DTO
            CreateMap<ArticleGroups, ArticleGroupsDto>();
            //文章会员组，将DTO映射到源数据
            CreateMap<ArticleGroupsDto, ArticleGroups>();

            //文章相册,将源数据映射到DTO
            CreateMap<ArticleAlbums, ArticleAlbumsDto>();
            //文章相册，将DTO映射到源数据
            CreateMap<ArticleAlbumsDto, ArticleAlbums>();

            //文章附件,将源数据映射到DTO
            CreateMap<ArticleAttachs, ArticleAttachsDto>()
                .ForMember(
                    static dest => dest.Size,
                    static opt =>
                    {
                        opt.MapFrom(static src => FileUtils.ByteConvertStorage(src.FileSize));
                    }
                );
            CreateMap<ArticleAttachs, ArticleAttachsClientDto>()
                .ForMember(
                    static dest => dest.Size,
                    static opt =>
                    {
                        opt.MapFrom(static src => FileUtils.ByteConvertStorage(src.FileSize));
                    }
                );
            //文章附件，将DTO映射到源数据
            CreateMap<ArticleAttachsDto, ArticleAttachs>();

            //文章评论，源数据映射到DTO
            CreateMap<ArticleComments, ArticleCommentsDto>()
                .ForMember(
                    static dest => dest.UserAvatar,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.User != null && src.User.Member != null ? src.User.Member.Avatar : null);
                    }
                )
                .ForMember(
                    static dest => dest.Content,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.IsDelete == 1 ? "原内容已删除" : src.Content);
                    }
                )
                .ForMember(
                    static dest => dest.DateDescription,
                    static opt =>
                    {
                        opt.MapFrom(static src => src.AddTime.ToTimeDifferNow());
                    }
                );
            CreateMap<ArticleComments, ArticleCommentsEditDto>();
            //文章评论，DTO映射到源数据
            CreateMap<ArticleCommentsDto, ArticleComments>();
            CreateMap<ArticleCommentsEditDto, ArticleComments>();

            //文章分类，将源数据映射到DTO
            CreateMap<ArticleCategorys, ArticleCategorysDto>();
            CreateMap<ArticleCategorys, ArticleCategorysEditDto>();
            CreateMap<ArticleCategoryRelations, ArticleCategoryRelationsDto>();
            //文章分类，将DTO映射到源数据
            CreateMap<ArticleCategorysEditDto, ArticleCategorys>();
            CreateMap<ArticleCategoryRelationsDto, ArticleCategoryRelations>();

            //文章标签，源数据映射到DTO
            CreateMap<ArticleLabels, ArticleLabelsDto>();
            CreateMap<ArticleLabels, ArticleLabelsEditDto>();
            CreateMap<ArticleLabelRelations, ArticleLabelRelationsDto>();
            //文章标签，DTO映射到源数据
            CreateMap<ArticleLabelsEditDto, ArticleLabels>();
            CreateMap<ArticleLabelRelationsDto, ArticleLabelRelations>();

            //文章点赞，源数据映射到DTO
            CreateMap<ArticleLikes, ArticleLikesDto>();
            //文章点赞，DTO映射到源数据
            CreateMap<ArticleLikesDto, ArticleLikes>();

            //文章投稿，源数据映射到DTO
            CreateMap<ArticleContributes, ArticleContributesDto>();
            CreateMap<ArticleContributes, ArticleContributesViewDto>()
                .ForMember(static dest => dest.Fields, static opt => opt.MapFrom(static src => JsonHelper.ToObject<List<ArticleContributeFieldsDto>>(src.FieldMeta)))
                .ForMember(static dest => dest.Albums, static opt => opt.MapFrom(static src => JsonHelper.ToObject<List<ArticleAlbumsDto>>(src.AlbumMeta)))
                .ForMember(static dest => dest.Attachs, static opt => opt.MapFrom(static src => JsonHelper.ToObject<List<ArticleAttachsDto>>(src.AttachMeta)));
            //文章投稿，DTO映射到源数据
            CreateMap<ArticleContributesAddDto, ArticleContributes>()
                .ForMember(static desc => desc.FieldMeta, static opt => opt.MapFrom(static src => src.Fields != null ? src.Fields.ToJson() : null))
                .ForMember(static desc => desc.AlbumMeta, static opt => opt.MapFrom(static src => src.Albums != null ? src.Albums.ToJson() : null))
                .ForMember(static desc => desc.AttachMeta, static opt => opt.MapFrom(static src => src.Attachs != null ? src.Attachs.ToJson() : null));
            CreateMap<ArticleContributesEditDto, ArticleContributes>()
                .ForMember(static desc => desc.FieldMeta, static opt => opt.MapFrom(static src => src.Fields != null ? src.Fields.ToJson() : null))
                .ForMember(static desc => desc.AlbumMeta, static opt => opt.MapFrom(static src => src.Albums != null ? src.Albums.ToJson() : null))
                .ForMember(static desc => desc.AttachMeta, static opt => opt.MapFrom(static src => src.Attachs != null ? src.Attachs.ToJson() : null));
        }

        /// <summary>
        /// 获得扩展字段键值对
        /// </summary>
        /// <param name="articleFields">扩展字段列表</param>
        public static Dictionary<string, string?> GetFields(ICollection<ArticleFieldValues> articleFields)
        {
            Dictionary<string, string?> dic = [];
            foreach (var item in articleFields)
            {
                if (item.FieldName != null)
                {
                    dic.Add(item.FieldName, item.FieldValue);
                }
            }
            return dic;
        }
    }
}
