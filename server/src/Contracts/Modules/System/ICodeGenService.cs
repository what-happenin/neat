using Domain.Dtos.System;

namespace Contracts.Modules.System
{
    /// <summary>
    /// 代码生成服务接口
    /// </summary>
    public interface ICodeGenService
    {
        /// <summary>
        /// 获取所有可生成实体列表
        /// </summary>
        List<EntityDto> GetEntities();

        /// <summary>
        /// 获取某实体的表级元数据（命名信息 + 字段列表），供前端「字段配置」展示或模板渲染
        /// </summary>
        GenTableMeta GetTableMeta(CodeGenConfigDto config);

        /// <summary>
        /// 预览生成代码
        /// </summary>
        List<GenPreviewDto> Preview(CodeGenConfigDto config);

        /// <summary>
        /// 按配置生成代码并打包为 zip 字节流（不落盘），供前端下载压缩包
        /// </summary>
        byte[] BuildCodeZip(CodeGenConfigDto config);

        /// <summary>
        /// 执行代码生成（写入磁盘）
        /// </summary>
        void Generate(CodeGenConfigDto config);

        // ==================== 配置持久化 ====================

        /// <summary>
        /// 获取已保存的实体生成配置列表（按更新时间倒序）
        /// </summary>
        Task<List<CodeGenConfigViewDto>> GetConfigsAsync();

        /// <summary>
        /// 按实体名获取单条配置（不存在返回 null）
        /// </summary>
        Task<CodeGenConfigViewDto?> GetConfigAsync(string entityName);

        /// <summary>
        /// 保存/更新配置（upsert：实体名已存在则覆盖，否则插入）；返回保存后的记录
        /// </summary>
        Task<CodeGenConfigViewDto> SaveConfigAsync(CodeGenConfigDto config);

        /// <summary>
        /// 按实体名删除配置
        /// </summary>
        Task DeleteConfigAsync(string entityName);

        /// <summary>
        /// 生成成功后刷新累计生成次数与最近生成时间（Controller 在 Generate 成功后调用）
        /// </summary>
        Task BumpGenerateCountAsync(string entityName);
    }
}