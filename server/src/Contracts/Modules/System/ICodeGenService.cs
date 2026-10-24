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
        /// 执行代码生成（写入磁盘）
        /// </summary>
        void Generate(CodeGenConfigDto config);
    }
}