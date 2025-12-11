using System.Collections.Generic;

namespace Model.ViewModels.Common
{
    /// <summary>
    /// 轻量下拉/选择结果集
    /// </summary>
    public class OptionsResult<T>
    {
        /// <summary>
        /// 结果项
        /// </summary>
        public IReadOnlyList<T> Items { get; set; } = new List<T>();

        /// <summary>
        /// 是否还有更多（用于前端懒加载/分页下拉）
        /// </summary>
        public bool HasMore { get; set; }
    }
}
