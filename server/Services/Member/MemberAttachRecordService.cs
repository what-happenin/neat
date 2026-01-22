using DataAccess.Database;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Contracts;

using Services.System;

namespace Services.Member
{
    /// <summary>
    /// 会员附件下载记录接口实现
    /// </summary>
    public class MemberAttachRecordService(AppDbContext context, ICacheService cacheService)
        : BaseService(context, cacheService), IMemberAttachRecordService { }
}
