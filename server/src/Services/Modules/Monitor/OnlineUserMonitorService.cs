using Contracts;
using Contracts.Foundation.Security;
using Contracts.Modules.Monitor;
using Core.Infrastructure.Cache;
using Core.Infrastructure.Geo;
using Core.Infrastructure.Parsing;
using Core.Models;
using DataAccess.Repositories;
using Domain.Dtos.Monitor;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Services.Modules.Monitor
{
    /// <summary>
    /// 在线用户监控服务实现（管理员视角：统计 / 在线会话列表 / 强退）
    /// </summary>
    /// <remarks>
    /// [L0 监控服务]
    /// 1. 在线会话数据源 = 会话服务（Redis）的跨用户全量查询，只读不落库
    /// 2. 今日统计数据源 = LoginLog 表当日记录（与后台登录日志同源）
    /// 3. IP 归属：ip2region 离线库（<see cref="Core.Infrastructure.Geo.IpRegionLookup"/>，xdb 随 Web 输出目录复制）
    ///    - 内网/保留段标注「内网」；中国区解析省/市/运营商；海外解析国家英文名（供全球视图）
    ///    - 库缺失/解析失败返回「未知」，不抛异常、不阻塞主体功能
    /// </remarks>
    public class OnlineUserMonitorService(
        Repository repository,
        ICacheService cacheService,
        IAuthSessionService authSessionService,
        ILogger<OnlineUserMonitorService> logger) : BaseService(repository, cacheService), IOnlineUserMonitorService
    {
        private readonly IAuthSessionService _authSessionService = authSessionService;
        private readonly ILogger<OnlineUserMonitorService> _logger = logger;

        /// <summary>IP 归属返回「未知」时的占位文案（前端亦按空处理）</summary>
        private const string UnknownLocation = "";

        /// <inheritdoc />
        public async Task<OnlineMonitorStatsDto> GetStatsAsync()
        {
            var sessions = await _authSessionService.GetAllSessionsAsync();

            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            var loginLogs = await _repository.Query<LoginLog>(asNoTracking: true)
                .Where(x => x.LoginTime >= today && x.LoginTime < tomorrow)
                .Select(x => new { x.UserId, x.IsSuccess })
                .ToListAsync();

            var todaySuccess = loginLogs.Where(x => x.IsSuccess).ToList();

            return new OnlineMonitorStatsDto
            {
                OnlineSessions = sessions.Count,
                OnlineUsers = sessions.Select(x => x.UserId).Distinct().Count(),
                TodayLogins = todaySuccess.Count,
                TodayIndependentUsers = todaySuccess.Select(x => x.UserId).Distinct().Count(u => u > 0),
                TodayFailedLogins = loginLogs.Count(x => !x.IsSuccess),
            };
        }

        /// <inheritdoc />
        public async Task<PaginationList<OnlineSessionDto>> GetOnlineSessionsAsync(OnlineSessionParameter param)
        {
            var sessions = await _authSessionService.GetAllSessionsAsync();

            // 组装展示字段（账号/姓名/设备/IP归属），并做 IP / 位置包含筛选
            // 注：GetAllSessionsAsync 已过滤过期会话，列表内会话均为存活（在线），故不产离线态
            var rows = sessions.Select(x => new OnlineSessionDto
            {
                SessionId = x.SessionId,
                UserId = x.UserId,
                UserName = x.UserName,
                RealName = x.RealName,
                Ip = x.Ip,
                Location = ResolveLocation(x.Ip),
                Device = DeviceSummary(x.UserAgent),
                LoginTime = x.LoginTime,
                ExpiredTime = x.ExpiredTime,
            }).ToList();

            if (!string.IsNullOrWhiteSpace(param.Ip))
            {
                var keyword = param.Ip.Trim();
                rows = rows.Where(x => x.Ip != null && x.Ip.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(param.Location))
            {
                var keyword = param.Location.Trim();
                rows = rows.Where(x => x.Location != null && x.Location.Contains(keyword, StringComparison.Ordinal)).ToList();
            }

            var page = rows
                .OrderByDescending(x => x.LoginTime)
                .Skip((param.PageIndex - 1) * param.PageSize)
                .Take(param.PageSize)
                .ToList();

            return PaginationList<OnlineSessionDto>.Create(param.PageIndex, param.PageSize, rows.Count, page);
        }

        /// <inheritdoc />
        public async Task<bool> KickSessionAsync(string sessionId)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
            {
                return false;
            }

            // 服务端按 sessionId 反查所属用户（不信任客户端传 userId，防 IDOR/误踢）：
            // 命中即吊销该会话；未命中视为已离线（幂等）
            var sessions = await _authSessionService.GetAllSessionsAsync();
            var target = sessions.FirstOrDefault(x => string.Equals(x.SessionId, sessionId, StringComparison.Ordinal));
            if (target == null)
            {
                _logger.LogWarning("[Monitor] 强退会话未命中（可能已离线）SessionId={SessionId}", sessionId);
                return false;
            }

            var removed = await _authSessionService.RevokeSessionAsync(target.UserId, sessionId);
            _logger.LogInformation("[Monitor] 管理员强退会话 UserId={UserId} SessionId={SessionId}，命中={Removed}",
                target.UserId, sessionId, removed);
            return removed;
        }

        /// <inheritdoc />
        public async Task<OnlineMonitorMapDto> GetMapDataAsync()
        {
            var sessions = await _authSessionService.GetAllSessionsAsync();

            var provinceStats = new Dictionary<string, ProvinceAcc>(StringComparer.Ordinal);
            var countryStats = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var located = 0;

            foreach (var session in sessions)
            {
                var info = IpRegionLookup.Resolve(session.Ip);
                if (info is null || info.IsPrivate)
                {
                    continue; // 内网/不可解析：不计入可定位
                }

                located++;

                // 全球视图：按国家聚合（海外记录为英文名；中国→China 与 world.json 匹配）
                var country = NormalizeCountry(info.Country);
                if (country is not null)
                {
                    countryStats[country] = countryStats.TryGetValue(country, out var c) ? c + 1 : 1;
                }

                // 中国视图：按省份聚合（取官方全称匹配 china.json；收集城市明细供热门提示）
                if (!string.Equals(info.Country, "中国", StringComparison.Ordinal))
                {
                    continue;
                }

                var province = CanonicalizeProvince(info.Province);
                if (province is null)
                {
                    continue;
                }

                if (!provinceStats.TryGetValue(province, out var acc))
                {
                    acc = new ProvinceAcc();
                    provinceStats[province] = acc;
                }

                acc.Count++;
                if (!string.IsNullOrWhiteSpace(info.City))
                {
                    if (!acc.Cities.TryGetValue(info.City!, out var cityEntry))
                    {
                        cityEntry = (0, info.Isp);
                        acc.Cities[info.City!] = cityEntry;
                    }

                    acc.Cities[info.City!] = (cityEntry.Count + 1, cityEntry.Isp ?? info.Isp);
                }
            }

            var china = provinceStats
                .Select(kv => new ProvinceMapDto
                {
                    Name = kv.Key,
                    Count = kv.Value.Count,
                    Cities = kv.Value.Cities
                        .Select(c => new CityMapDto { Name = c.Key, Count = c.Value.Count, Isp = c.Value.Isp })
                        .OrderByDescending(c => c.Count)
                        .Take(5)
                        .ToList(),
                })
                .OrderByDescending(p => p.Count)
                .ToList();

            var world = countryStats
                .Select(kv => new CountryMapDto { Name = kv.Key, Count = kv.Value })
                .OrderByDescending(c => c.Count)
                .ToList();

            return new OnlineMonitorMapDto
            {
                TotalSessions = sessions.Count,
                LocatedSessions = located,
                China = china,
                World = world,
            };
        }

        /// <summary>
        /// 全球视图国家名归一：中文名（ip2region 标准库的 country 字段为中文）→ world.json 英文 feature name，
        /// 保证 ECharts 能落到图中；已是英文名则透传；未收录的中文例外保持原样（tooltip 仍可显示）。
        /// 注：匹配不区分大小写——ip2region 对部分国家返回 "united States"（小写 u）等非标准写法。
        /// </summary>
        private static readonly Dictionary<string, string> CountryEnglishName = new(StringComparer.OrdinalIgnoreCase)
        {
            ["中国"] = "China", ["美国"] = "United States", ["日本"] = "Japan",
            ["英国"] = "United Kingdom", ["德国"] = "Germany", ["法国"] = "France",
            ["意大利"] = "Italy", ["西班牙"] = "Spain", ["葡萄牙"] = "Portugal",
            ["荷兰"] = "Netherlands", ["比利时"] = "Belgium", ["瑞士"] = "Switzerland",
            ["奥地利"] = "Austria", ["瑞典"] = "Sweden", ["挪威"] = "Norway",
            ["芬兰"] = "Finland", ["丹麦"] = "Denmark", ["波兰"] = "Poland",
            ["乌克兰"] = "Ukraine", ["希腊"] = "Greece", ["爱尔兰"] = "Ireland",
            ["匈牙利"] = "Hungary", ["俄罗斯"] = "Russia", ["俄罗斯联邦"] = "Russia",
            ["土耳其"] = "Turkey", ["韩国"] = "Korea", ["朝鲜"] = "North Korea",
            ["蒙古"] = "Mongolia", ["蒙古国"] = "Mongolia", ["哈萨克斯坦"] = "Kazakhstan",
            ["印度"] = "India", ["巴基斯坦"] = "Pakistan", ["孟加拉国"] = "Bangladesh",
            ["尼泊尔"] = "Nepal", ["斯里兰卡"] = "Sri Lanka", ["缅甸"] = "Myanmar",
            ["泰国"] = "Thailand", ["越南"] = "Vietnam", ["菲律宾"] = "Philippines",
            ["马来西亚"] = "Malaysia", ["印度尼西亚"] = "Indonesia", ["新加坡"] = "Singapore",
            ["伊朗"] = "Iran", ["沙特阿拉伯"] = "Saudi Arabia", ["以色列"] = "Israel",
            ["阿联酋"] = "United Arab Emirates", ["阿拉伯联合酋长国"] = "United Arab Emirates",
            ["埃及"] = "Egypt", ["南非"] = "South Africa", ["加拿大"] = "Canada",
            ["墨西哥"] = "Mexico", ["巴西"] = "Brazil", ["阿根廷"] = "Argentina",
            ["智利"] = "Chile", ["哥伦比亚"] = "Colombia", ["秘鲁"] = "Peru",
            ["古巴"] = "Cuba", ["澳大利亚"] = "Australia", ["新西兰"] = "New Zealand",
            ["冰岛"] = "Iceland", ["卢森堡"] = "Luxembourg",
        };

        private static string? NormalizeCountry(string? country)
        {
            if (string.IsNullOrWhiteSpace(country) || country == "0")
            {
                return null;
            }

            return CountryEnglishName.TryGetValue(country, out var english) ? english : country;
        }

        /// <summary>
        /// 省份名规范化→官方全称（与 DataV china.json 的 feature name 一致，保证 ECharts 落到图中）
        /// </summary>
        private static string? CanonicalizeProvince(string? province)
        {
            if (string.IsNullOrWhiteSpace(province) || province == "0")
            {
                return null;
            }

            var name = province.Trim();
            if (name.EndsWith("特别行政区", StringComparison.Ordinal)
                || name.EndsWith("自治区", StringComparison.Ordinal)
                || name.EndsWith("省", StringComparison.Ordinal)
                || name.EndsWith("市", StringComparison.Ordinal))
            {
                return name;
            }

            return name switch
            {
                "北京" => "北京市",
                "天津" => "天津市",
                "上海" => "上海市",
                "重庆" => "重庆市",
                "黑龙江" => "黑龙江省",
                "内蒙古" => "内蒙古自治区",
                "广西" => "广西壮族自治区",
                "西藏" => "西藏自治区",
                "宁夏" => "宁夏回族自治区",
                "新疆" => "新疆维吾尔自治区",
                "香港" => "香港特别行政区",
                "澳门" => "澳门特别行政区",
                "台湾" => "台湾省",
                _ => name + "省",
            };
        }

        /// <summary>
        /// 设备摘要（浏览器 · 操作系统），对齐登录日志口径
        /// </summary>
        private static string DeviceSummary(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent))
            {
                return "";
            }

            return $"{UserAgentClassifier.ClassifyBrowser(userAgent)} · {UserAgentClassifier.GetOperatingSystem(userAgent)}";
        }

        /// <summary>
        /// IP 归属显示文案（ip2region 离线库解析；内网「内网」，不可解析返回空）
        /// 实现 <see cref="IOnlineUserMonitorService.ResolveLocation"/>，供在线会话列表与最近登录行复用。
        /// </summary>
        public string ResolveLocation(string? ip)
        {
            var info = IpRegionLookup.Resolve(ip);
            if (info is null)
            {
                return UnknownLocation;
            }

            if (info.IsPrivate)
            {
                return "内网";
            }

            var parts = new List<string>(3);
            if (!string.Equals(info.Country, "中国", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(info.Country))
            {
                parts.Add(info.Country); // 海外会话带国家名（英文，与解析原文一致）
            }

            var province = CanonicalizeProvince(info.Province);
            if (province is not null)
            {
                parts.Add(province);
            }

            if (!string.IsNullOrWhiteSpace(info.City))
            {
                parts.Add(info.City);
            }

            if (!string.IsNullOrWhiteSpace(info.Isp))
            {
                parts.Add(info.Isp);
            }

            return parts.Count == 0 ? UnknownLocation : string.Join(" ", parts);
        }

        /// <summary>省份聚合累加器（内部可变容器，仅本服务使用）</summary>
        private sealed class ProvinceAcc
        {
            public int Count;

            public Dictionary<string, (int Count, string? Isp)> Cities = new(StringComparer.Ordinal);
        }
    }
}