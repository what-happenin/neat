using System.Collections.Generic;

namespace Model.ViewModels.Common
{
    /// <summary>
    /// 课程分类选项树 DTO（轻量级，用于下拉选择器）
    /// 仅包含 Id、Name、ParentId、Children 等必要字段，大幅减少数据传输量
    /// </summary>
    public class OptionTreeDto
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 父级ID
        /// </summary>
        public long? ParentId { get; set; }

        /// <summary>
        /// 子分类集合
        /// </summary>
        public List<OptionTreeDto> Children { get; set; } = new();
    }
}

