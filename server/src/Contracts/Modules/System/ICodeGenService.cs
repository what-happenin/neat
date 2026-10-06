using Domain.Dtos.System;

namespace Contracts.Modules.System
{
    /// <summary>
    /// 代码生成服务接口
    /// </summary>
    public interface ICodeGenService
    {
        /// <summary>
        /// 获取所有实体列表
        /// </summary>
        List<EntityDto> GetEntities();

        /// <summary>
        /// 预览生成代码
        /// </summary>
        List<GenPreviewDto> Preview(CodeGenConfigDto config);

        /// <summary>
        /// 执行代码生成
        /// </summary>
        void Generate(CodeGenConfigDto config);
    }
}
