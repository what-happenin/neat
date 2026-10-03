using DataAccess.Database;
using Core.Infrastructure.Cache;
using Contracts;

namespace Services.Modules.Member
{
    /// <summary>
    /// 会员附件下载记录接口实现
    /// </summary>
    public class MemberAttachRecordService(AppDbContext context, ICacheService cacheService)
        : BaseService(context, cacheService), IMemberAttachRecordService
    { }
}
