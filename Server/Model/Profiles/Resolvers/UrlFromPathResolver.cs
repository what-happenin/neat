using AutoMapper;
using Common.Infrastructure.Urls;

namespace Model.Profiles.Resolvers
{
    /// <summary>
    /// 通用的“相对路径/对象键 → 可访问URL”解析器。
    /// 作为 IMemberValueResolver 使用，以便在 MapFrom<TResolver, TSourceMember>(src => src.Member) 场景下工作。
    /// </summary>
    public class UrlFromPathResolver<TSource, TDestination> : IMemberValueResolver<TSource, TDestination, string?, string?>
    {
        private readonly IFileUrlProvider _provider;
        public UrlFromPathResolver(IFileUrlProvider provider)
        {
            _provider = provider;
        }

        public string? Resolve(TSource source, TDestination destination, string? sourceMember, string? destMember, ResolutionContext context)
        {
            return _provider.ToPublicUrl(sourceMember) ?? destMember;
        }
    }
}

