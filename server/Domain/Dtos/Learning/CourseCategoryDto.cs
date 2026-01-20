using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Dtos;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Learning
{
    /// <summary>
    /// 课程分类（显示）
    /// </summary>
    public class CourseCategoryDto : CourseCategoryReqDto
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        [Display(Name = "分类ID")]
        public long Id { get; set; }

        /// <summary>
        /// 分类层级
        /// </summary>
        [Display(Name = "分类层级")]
        public int Level { get; set; }

        /// <summary>
        /// 分类路径
        /// </summary>
        [Display(Name = "分类路径")]
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// 课程数量
        /// </summary>
        [Display(Name = "课程数量")]
        public int CourseCount { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 子分类列表
        /// </summary>
        public List<CourseCategoryDto> Children { get; set; } = new List<CourseCategoryDto>();
    }

    /// <summary>
    /// 课程分类（编辑）
    /// </summary>
    public class CourseCategoryReqDto:CategoryReqDto
    {

        /// <summary>
        /// 分类颜色
        /// </summary>
        [Display(Name = "分类颜色")]
        [StringLength(20)]
        public string? Color { get; set; }

        /// <summary>
        /// 是否显示在导航中
        /// </summary>
        [Display(Name = "显示在导航")]
        public bool ShowInNav { get; set; } = true;

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        [StringLength(1000)]
        public string? Remark { get; set; }

        
    }

    /// <summary>
    /// 课程分类（客户端）
    /// </summary>
    public class CourseCategoryClientDto
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        [Display(Name = "分类ID")]
        public long Id { get; set; }

        /// <summary>
        /// 父分类ID
        /// </summary>
        [Display(Name = "父分类")]
        public long? ParentId { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        [Display(Name = "分类名称")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 分类编码
        /// </summary>
        [Display(Name = "分类编码")]
        public string? Code { get; set; }

        /// <summary>
        /// 分类图标
        /// </summary>
        [Display(Name = "分类图标")]
        public string? Icon { get; set; }

        /// <summary>
        /// 子分类列表
        /// </summary>
        public List<CourseCategoryClientDto> Children { get; set; } = new List<CourseCategoryClientDto>();
    }

    /// <summary>
    /// 课程分类查询参数
    /// </summary>
    public class CourseCategoryParameter : BaseParameter
    {
        /// <summary>
        /// 父级ID
        /// </summary>
        public long? ParentId { get; set; }

        /// <summary>
        /// 启用状态
        /// </summary>
        [Obsolete("使用IsActive替代")]
        public bool? Enable { get; set; }

        public bool? IsActive { get; set; }


        /// <summary>
        /// 是否包含虚拟节点（"请选择"）
        /// </summary>
        public bool IncludeNone { get; set; } = false;

        /// <summary>
        /// 返回条数上限（用于下拉选择器）
        /// </summary>
        public int Limit { get; set; } = 100;
    }
}
