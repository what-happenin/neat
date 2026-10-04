using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Identity
{
    /// <summary>
    /// 后台菜单查询参数
    /// </summary>
    public class MenuParameter : BaseParameter
    {
        /// <summary>
        /// 父级ID
        /// </summary>
        public int? ParentId { get; set; }

        /// <summary>
        /// 是否包含隐藏菜单 (默认false)
        /// </summary>
        public bool IsIncludeHidden { get; set; }
    }
}
