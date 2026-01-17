using System;
using Model.Abstractions.Dtos;

namespace Model.Dtos.Manager
{
    /// <summary>
    /// 后台菜单查询参数
    /// </summary>
    public class ManagerMenuParameter : BaseParameter
    {
        /// <summary>
        /// 父级ID
        /// </summary>
        public int? ParentId { get; set; }
    }
}
