using Common.Enums;
using Model.Entities;

namespace IServices
{
    /// <summary>
    /// 系统配置接口
    /// </summary>
    public interface IConfigService : IBaseService
    {
        /// <summary>
        /// 根据配置类型返回相应数据
        /// </summary>
        Task<SysConfig?> QueryByTypeAsync(ConfigType configType, WriteRoRead writeAndRead = WriteRoRead.Read);

        /// <summary>
        /// 根据配置类型返回相应数据(缓存)
        /// </summary>
        Task<SysConfig?> QueryByTypeAsync(string cacheKey, ConfigType configType);

        /// <summary>
        /// 获取强类型配置 (泛型)
        /// </summary>
        /// <typeparam name="T">配置DTO类型</typeparam>
        Task<T> GetAsync<T>() where T : class, new();

        /// <summary>
        /// 保存配置 (泛型)
        /// </summary>
        /// <typeparam name="T">配置DTO类型</typeparam>
        /// <param name="config">配置对象</param>
        Task SaveConfigAsync<T>(T config) where T : class, new();
    }
}
