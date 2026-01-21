using Core.Enums;
using DataAccess.Database;
using Contracts;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Domain.Entities;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;
using Services;
using Core.Helpers;

using Domain.Dtos.Config;

namespace Services.System
{
    /// <summary>
    /// 系统配置接口实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 位于依赖最底层，禁止引用 User, File 等同层或上层服务
    /// 2. 严禁引用 L1 业务模块 (Learning, Member 等)
    /// </remarks>
    public class ConfigService(IDbContextFactory contentFactory, ICacheService cacheService) : BaseService(contentFactory, cacheService), IConfigService
    {
        /// <summary>
        /// 根据配置类型返回相应数据
        /// </summary>
        public async Task<SysConfig?> QueryByTypeAsync(ConfigType configType, WriteRoRead writeAndRead = WriteRoRead.Read)
        {
            _context = _contextFactory.CreateContext(writeAndRead);//连接数据库
            return await _context.Set<SysConfig>().FirstOrDefaultAsync(x => x.Type== configType.ToString());
        }

        /// <summary>
        /// 根据配置类型返回相应数据(缓存)
        /// </summary>
        public async Task<SysConfig?> QueryByTypeAsync(string cacheKey, ConfigType configType)
        {
            string className = typeof(SysConfig).Name; //获取类名的字符串
            string classKey = $"{className}:Show:{cacheKey}";

            return await _cacheService.GetOrSetAsync<SysConfig>(classKey, async () =>
            {
                _context = _contextFactory.CreateContext(WriteRoRead.Read);//连接数据库
                return await _context.Set<SysConfig>().FirstOrDefaultAsync(x => x.Type == configType.ToString());
            });
        }

        /// <summary>
        /// 获取强类型配置 (泛型)
        /// </summary>
        public async Task<T> GetAsync<T>() where T : class, new()
        {
            string typeKey = GetTypeKey<T>();
            string cacheKey = $"SysConfig:{typeKey}";

            return await _cacheService.GetOrSetAsync(cacheKey, async () =>
            {
                _context = _contextFactory.CreateContext(WriteRoRead.Read);
                var entity = await _context.Set<SysConfig>().FirstOrDefaultAsync(x => x.Type == typeKey);
                
                if (entity != null && !string.IsNullOrEmpty(entity.JsonData))
                {
                    return JsonHelper.ToJson<T>(entity.JsonData) ?? new T();
                }

                // 懒迁移逻辑：如果新结构不存在，尝试从旧的 monolithic SysConfig 读取并映射
                var legacyEntity = await _context.Set<SysConfig>().FirstOrDefaultAsync(x => x.Type == "SysConfig");
                if (legacyEntity != null && !string.IsNullOrEmpty(legacyEntity.JsonData))
                {
                    var legacyDto = JsonHelper.ToJson<SysConfigDto>(legacyEntity.JsonData);
                    if (legacyDto != null)
                    {
                        // 鸭子类型映射：通过 JSON 序列化/反序列化，提取 T 所需字段
                        string legacyJson = JsonHelper.ToJson(legacyDto);
                        return JsonHelper.ToJson<T>(legacyJson) ?? new T();
                    }
                }
                
                return new T();
            }) ?? new T();
        }

        /// <summary>
        /// 保存配置 (泛型)
        /// </summary>
        public async Task SaveConfigAsync<T>(T config) where T : class, new()
        {
            string typeKey = GetTypeKey<T>();
            string jsonData = JsonHelper.ToJson(config);
            string cacheKey = $"SysConfig:{typeKey}";

            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var entity = await _context.Set<SysConfig>().FirstOrDefaultAsync(x => x.Type == typeKey);

            if (entity == null)
            {
                entity = new SysConfig
                {
                    Type = typeKey,
                    JsonData = jsonData
                };
                await _context.Set<SysConfig>().AddAsync(entity);
            }
            else
            {
                entity.JsonData = jsonData;
                _context.Set<SysConfig>().Update(entity);
            }

            await _context.SaveChangesAsync();
            await _cacheService.RemoveAsync(cacheKey);
        }

        private string GetTypeKey<T>()
        {
            var name = typeof(T).Name;
            // 简单约定：SiteBaseConfig -> SiteBase
            return name.Replace("Config", "");
        }
    }
}
