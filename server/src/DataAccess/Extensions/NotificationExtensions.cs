using Domain.Entities.Notification;
using Domain.Dtos.Notification;

namespace DataAccess.Extensions
{
    public static class NotificationExtensions
    {
        /// <summary>
        /// 应用系统公告查询过滤条件
        /// </summary>
        public static IQueryable<Announcement> ApplyFilters(this IQueryable<Announcement> query, AnnouncementParameter? searchParam)
        {
            if (searchParam == null)
            {
                return query;
            }

            if (searchParam.AnnouncementStatus.HasValue)
            {
                query = query.Where(x => x.Status == searchParam.AnnouncementStatus.Value);
            }

            if (searchParam.Scope.HasValue)
            {
                query = query.Where(x => x.Scope == searchParam.Scope.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchParam.Title))
            {
                query = query.Where(x => x.Title.Contains(searchParam.Title));
            }

            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword.Trim();
                query = query.Where(x => x.Title.Contains(kw) || x.Content.Contains(kw));
            }

            return query;
        }

        /// <summary>
        /// 应用站内信查询过滤条件
        /// </summary>
        public static IQueryable<UserMessage> ApplyFilters(this IQueryable<UserMessage> query, UserMessageParameter? searchParam)
        {
            if (searchParam == null)
            {
                return query;
            }

            if (searchParam.UserId.HasValue)
            {
                query = query.Where(x => x.UserId == searchParam.UserId.Value);
            }

            if (searchParam.SenderId.HasValue)
            {
                query = query.Where(x => x.SenderId == searchParam.SenderId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchParam.SendChannels))
            {
                query = query.Where(x => x.SendChannels != null && x.SendChannels.Contains(searchParam.SendChannels));
            }

            if (!string.IsNullOrWhiteSpace(searchParam.BizType))
            {
                query = query.Where(x => x.BizType == searchParam.BizType);
            }

            if (searchParam.Type.HasValue)
            {
                query = query.Where(x => x.Type == searchParam.Type.Value);
            }

            if (searchParam.IsRead.HasValue)
            {
                query = query.Where(x => x.IsRead == searchParam.IsRead.Value);
            }

            if (searchParam.StartDate.HasValue)
            {
                query = query.Where(x => x.CreatedTime >= searchParam.StartDate.Value);
            }

            if (searchParam.EndDate.HasValue)
            {
                query = query.Where(x => x.CreatedTime <= searchParam.EndDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword.Trim();
                query = query.Where(x => x.Title.Contains(kw) || x.Content.Contains(kw));
            }

            return query;
        }
    }
}
