using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Core.Infrastructure.Serialization;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 行政区划导入数据解析（兼容 slightlee 包装形态 {meta,data:[...]} 与顶层数组形态）。
    /// </summary>
    public static class AreasImportFormats
    {
        /// <summary>
        /// 解析导入 JSON（字符串）：优先顶层数组；否则回退包装对象取 data 字段
        /// </summary>
        public static List<AreasImportDto>? Parse(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }
            // 顶层数组形态
            var list = json.DeserializeJson<List<AreasImportDto>>();
            if (list is { Count: > 0 })
            {
                return list;
            }
            // slightlee 包装形态：{ "meta":..., "data":[...] }
            return json.DeserializeJson<AreasImportPayloadDto>()?.Data;
        }

        /// <summary>
        /// 解析导入 JSON（字节）：优先顶层数组；否则回退包装对象取 data 字段
        /// </summary>
        public static List<AreasImportDto>? Parse(byte[]? json)
        {
            if (json is null || json.Length == 0)
            {
                return null;
            }
            var list = json.DeserializeJson<List<AreasImportDto>>();
            if (list is { Count: > 0 })
            {
                return list;
            }
            return json.DeserializeJson<AreasImportPayloadDto>()?.Data;
        }
    }

    /// <summary>
    /// 行政区划导入数据包装形态（slightlee/regions-data 输出的 {meta,data} 结构）
    /// </summary>
    public class AreasImportPayloadDto
    {
        /// <summary>
        /// 元信息（爬取时间、总数等，仅载体，不参与导入）
        /// </summary>
        public object? Meta { get; set; }

        /// <summary>
        /// 行政区划数据列表
        /// </summary>
        public List<AreasImportDto>? Data { get; set; }
    }

    /// <summary>
    /// 省市区(显示)
    /// </summary>
    public class AreasDto : AreasEditDto
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        public int Id { get; set; }

        /// <summary>
        /// 层级 - 从1开始
        /// </summary>
        [Display(Name = "层级")]
        public int Level { get; set; } = 1;

        /// <summary>
        /// 是否存在子级（供前端展示展开箭头，避免按 level 猜测）
        /// </summary>
        [Display(Name = "是否存在子级")]
        public bool HasChildren { get; set; }

        /// <summary>
        /// 添加时间
        /// </summary>
        [Display(Name = "添加时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        public DateTime? ModifiedTime { get; set; }

        /// <summary>
        /// 是否搜索命中节点（化简树中命中节点标记，供前端高亮）
        /// </summary>
        [Display(Name = "是否搜索命中")]
        public bool IsMatched { get; set; }

        /// <summary>
        /// 祖先链 ID（从顶级到直接父级，不含自身；顺序即层级顺序）
        /// </summary>
        [Display(Name = "祖先链ID")]
        public List<int> ParentIds { get; set; } = [];

        /// <summary>
        /// 祖先链名称（与 ParentIds 同序，仅含实际存在的节点）
        /// </summary>
        [Display(Name = "祖先链名称")]
        public List<string> ParentNames { get; set; } = [];

        /// <summary>
        /// 子地区列表
        /// </summary>
        public List<AreasDto> Children { get; set; } = [];
    }

    /// <summary>
    /// 省市区(编辑)
    /// </summary>
    public class AreasEditDto
    {
        /// <summary>
        /// 父级地区ID（0 表示顶级）
        /// </summary>
        [Display(Name = "父级地区")]
        public int ParentId { get; set; } = 0;

        /// <summary>
        /// 地区名称
        /// </summary>
        [Display(Name = "地区名称")]
        [Required(ErrorMessage = "{0}不可为空")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 行政区划代码（2/4/6/9/12 位数字；可空表示自定义区划）
        /// </summary>
        [Display(Name = "行政区划代码")]
        [StringLength(12)]
        [RegularExpression(@"^(\d{2}|\d{4}|\d{6}|\d{9}|\d{12})$", ErrorMessage = "行政区划代码须为 2/4/6/9/12 位数字")]
        public string? Code { get; set; }

        /// <summary>
        /// 排序值 - 数值越小越靠前
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 99;

        /// <summary>
        /// 是否启用（null = 保持原值；false = 已废止，列表灰化显示）
        /// </summary>
        [Display(Name = "是否启用")]
        public bool? IsActive { get; set; }

        /// <summary>
        /// 备注描述
        /// </summary>
        [Display(Name = "备注描述")]
        [StringLength(500)]
        public string? Description { get; set; }
    }

    /// <summary>
    /// 省市区(导入)
    /// </summary>
    public class AreasImportDto
    {
        /// <summary>
        /// 行政区划代码（可空；为空则不参与幂等，仅作直接新增）
        /// </summary>
        [Display(Name = "行政区划代码")]
        [StringLength(12)]
        public string? Code { get; set; }

        /// <summary>
        /// 地区名称
        /// </summary>
        [Display(Name = "地区名称")]
        [Required(ErrorMessage = "{0}不可为空")]
        [StringLength(100)]
        public string? Name { get; set; }

        /// <summary>
        /// 父级行政区划代码（扁平形态；与 slightlee 的 parent_code 同义，两者取其一即可）
        /// </summary>
        [Display(Name = "父级行政区划代码")]
        [StringLength(12)]
        public string? Parent { get; set; }

        /// <summary>
        /// 父级行政区划代码（兼容 slightlee 原始字段名 parent_code）
        /// </summary>
        [Display(Name = "父级行政区划代码")]
        [StringLength(12)]
        [JsonPropertyName("parent_code")]
        public string? ParentCode { get; set; }

        /// <summary>
        /// 层级（扁平形态：1 省 / 2 市 / 3 区 / 4 镇）
        /// </summary>
        [Display(Name = "层级")]
        public int? Level { get; set; }

        /// <summary>
        /// 子地区列表（树形形态）
        /// </summary>
        public List<AreasImportDto> Children { get; set; } = [];
    }

    /// <summary>
    /// 省市区(导入)
    /// </summary>
    public class AreasImportEditDto
    {
        /// <summary>
        /// 地区数据
        /// </summary>
        [Display(Name = "地区数据")]
        [Required(ErrorMessage = "{0}不可为空")]
        public string? JsonData { get; set; }
    }
}
