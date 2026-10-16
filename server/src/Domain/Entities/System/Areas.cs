using Domain.Abstractions.Entities;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 全国省市区（行政区划树）
    /// </summary>
    /// <remarks>
    /// 采用通用分类实体基类承载树形结构：
    /// Name 为地区名称，ParentId 为上级地区（0 表示省/直辖市），Level/Path 由导入与新增时维护。
    /// </remarks>
    [Comment("全国省市区")]
    [Index(nameof(ParentId))]
    [Index(nameof(SortOrder))]
    [Index(nameof(Code), IsUnique = true)]
    public class Areas : CategoryEntity<int>
    {
    }
}
