using Domain.Enums.System;
using Contracts;
using Core.Infrastructure.Cache;
using DataAccess.Repositories;
using Core.Infrastructure.Serialization;

namespace Services.Foundation.Config
{
    /// <summary>
    /// 系统配置接口实现
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 位于依赖最底层，禁止引用 User, File 等同层或上层服务
    /// 2. 严禁引用 L1 业务模块 (Learning, Member 等)
    /// </remarks>
    public class ConfigService(Repository repository, ICacheService cacheService) : BaseService(repository, cacheService), IConfigService
    {
        /// <summary>
        /// 根据配置类型返回相应数据
        /// </summary>
        public async Task<SystemConfig?> QueryByTypeAsync(ConfigType configType)
        {
            //连接数据库
            return await _repository.QueryAsync<SystemConfig>(x => x.Type == configType.ToString());
        }

        /// <summary>
        /// 根据配置类型返回相应数据(缓存)
        /// </summary>
        public async Task<SystemConfig?> QueryByTypeAsync(string cacheKey, ConfigType configType)
        {
            string className = nameof(SystemConfig); //获取类名的字符串
            string classKey = $"{className}:Show:{cacheKey}";

            return await _cacheService.GetOrSetAsync(classKey, async () =>
            {
                //连接数据库
                return await _repository.QueryAsync<SystemConfig>(x => x.Type == configType.ToString());
            });
        }

        /// <summary>
        /// 获取强类型配置 (泛型)
        /// </summary>
        public async Task<T> GetAsync<T>() where T : class, new()
        {
            string typeKey = GetTypeKey<T>();
            string cacheKey = $"SystemConfig:{typeKey}";

            return await _cacheService.GetOrSetAsync(cacheKey, async () =>
            {
                var entity = await _repository.QueryAsync<SystemConfig>(x => x.Type == typeKey);

                if (entity != null && !string.IsNullOrEmpty(entity.JsonData))
                {
                    return entity.JsonData.DeserializeJson<T>() ?? new T();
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
            string jsonData = config.SerializeJson();
            string cacheKey = $"SystemConfig:{typeKey}";

            var entity = await _repository.QueryAsync<SystemConfig>(x => x.Type == typeKey);

            if (entity == null)
            {
                entity = new SystemConfig
                {
                    Type = typeKey,
                    JsonData = jsonData
                };
                await _repository.AddAsync(entity, autoSave: false);
            }
            else
            {
                entity.JsonData = jsonData;
                await _repository.UpdateAsync(entity, autoSave: false);
            }

            await _repository.SaveChangesAsync();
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
