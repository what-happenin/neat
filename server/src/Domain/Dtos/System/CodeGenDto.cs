namespace Domain.Dtos.System
{
    /// <summary>
    /// 代码生成配置 DTO：描述一次代码生成的实体与模块信息及生成开关
    /// </summary>
    public class CodeGenConfigDto
    {
        public string EntityName { get; set; }
        public string ModuleName { get; set; } // e.g. "System", "Logistics"
        public string FeatureName { get; set; } // e.g. "Order" (Default to EntityName)
        public string ChineseName { get; set; } // e.g. "物流订单"

        // 生成选项
        public bool GenerateService { get; set; } = true;
        public bool GenerateController { get; set; } = true;
        public bool GenerateVueApi { get; set; } = true;
        public bool GenerateVuePages { get; set; } = true; // List & Edit

        /// <summary>
        /// 唯一字段（C# 属性名列表）：勾选的字段在 Add/Update 时生成 ExistsAsync 防重校验
        /// </summary>
        public List<string> UniqueFields { get; set; } = [];

        /// <summary>
        /// 字段级自定义快照：前端对每个字段的控件/必填/勾选集合覆盖（键=属性名，值=覆盖项）
        /// 仅存储与回显，模板渲染消费留后续扩展。
        /// 类型用 object 承载（MVC 走 Newtonsoft.Json，绑定为 JObject/JArray/JValue，
        /// 序列化时原样透传原始 JSON）；Service 层负责与实体 JSON 字符串互转。
        /// </summary>
        public object? FieldOverrides { get; set; }
    }

    /// <summary>
    /// 代码生成配置持久化 DTO：接口层出参（含展示字段）
    /// </summary>
    public class CodeGenConfigViewDto : CodeGenConfigDto
    {
        /// <summary>
        /// 主键 Id（后端记录）
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 累计生成次数
        /// </summary>
        public int GenerateCount { get; set; } = 0;

        /// <summary>
        /// 最近生成时间
        /// </summary>
        public DateTime? LastGeneratedAt { get; set; }

        /// <summary>
        /// 配置更新时间（保存即更新）
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }

    /// <summary>
    /// 实体元数据 DTO：代码生成时从 Domain 程序集扫描出的实体信息
    /// </summary>
    public class EntityDto
    {
        public string Name { get; set; }
        public string FullName { get; set; }
        public string Description { get; set; }
    }

    /// <summary>
    /// 代码生成预览 DTO：单条待生成文件的路径与内容
    /// </summary>
    public class GenPreviewDto
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string Content { get; set; }
    }

    /// <summary>
    /// 字段元数据（供模板按字段循环渲染）
    /// </summary>
    /// <remarks>
    /// 属性名/类型为 C# 侧；TypeScript / 控件类型 / 是否参与列表/表单由 <c>CodeGenService</c> 依据 CLR 类型映射推导。
    /// </remarks>
    public class GenFieldMeta
    {
        /// <summary>
        /// 字段属性名（PascalCase，如 AppKey）
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 小驼峰名（如 appKey）
        /// </summary>
        public string CamelName { get; set; } = string.Empty;

        /// <summary>
        /// C# CLR 类型短名（如 string / int / long / DateTime / bool）
        /// </summary>
        public string ClrType { get; set; } = string.Empty;

        /// <summary>
        /// 是否可空（引用类型或 Nullable&lt;T&gt;）
        /// </summary>
        public bool IsNullable { get; set; }

        /// <summary>
        /// 是否主键（Id）
        /// </summary>
        public bool IsPrimaryKey { get; set; }

        /// <summary>
        /// 是否审计/系统字段（CreatedTime/CreateId/ModifiedTime/...），不进入 ReqDto
        /// </summary>
        public bool IsAuditField { get; set; }

        /// <summary>
        /// 业务字段注释/显示名（[Comment] 或 [Display] 或属性名）
        /// </summary>
        public string Comment { get; set; } = string.Empty;

        /// <summary>
        /// 是否必填（[Required] 或值类型非空）
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// 字符串最大长度（[StringLength]，0 表示未限定）
        /// </summary>
        public int MaxLength { get; set; }

        /// <summary>
        /// 数据库列名（驼峰转下划线）
        /// </summary>
        public string ColumnName { get; set; } = string.Empty;

        /// <summary>
        /// 映射后的 C# 可空声明（如 string? / int? / string）
        /// </summary>
        public string CsNullableType { get; set; } = string.Empty;

        /// <summary>
        /// TypeScript 类型（number/string/boolean）
        /// </summary>
        public string TsType { get; set; } = string.Empty;

        /// <summary>
        /// 前端字段控件类型（input/number/switch/date/time/textarea）
        /// </summary>
        public string ControlType { get; set; } = "input";
    }

    /// <summary>
    /// 一次代码生成的表级元数据：命名信息 + 字段列表，作为 Scriban 数据模型的根对象
    /// </summary>
    public class GenTableMeta
    {
        /// <summary>
        /// 实体类名（如 OpenApiClient）
        /// </summary>
        public string EntityName { get; set; } = string.Empty;

        /// <summary>
        /// 实体基类名（如 FullAuditableEntity<long>），供 Entity 模板还原继承关系
        /// </summary>
        public string BaseEntityType { get; set; } = string.Empty;

        /// <summary>
        /// 模块名（如 System），用于命名空间与路径分组
        /// </summary>
        public string ModuleName { get; set; } = string.Empty;

        /// <summary>
        /// 功能名（如 Client），去掉通用前缀/后缀后的业务名
        /// </summary>
        public string FeatureName { get; set; } = string.Empty;

        /// <summary>
        /// 中文名（如 客户端）
        /// </summary>
        public string ChineseName { get; set; } = string.Empty;

        /// <summary>
        /// 小驼峰功能名（featureName）
        /// </summary>
        public string FeatureCamel { get; set; } = string.Empty;

        /// <summary>
        /// 短横线功能名（client）
        /// </summary>
        public string FeatureKebab { get; set; } = string.Empty;

        /// <summary>
        /// 下划线功能名（user_message），权限码与数据库命名对齐
        /// </summary>
        public string FeatureSnake { get; set; } = string.Empty;

        /// <summary>
        /// 短横线模块名（system）
        /// </summary>
        public string ModuleKebab { get; set; } = string.Empty;

        /// <summary>
        /// Controller 类名（如 ClientController）
        /// </summary>
        public string ControllerName { get; set; } = string.Empty;

        /// <summary>
        /// API 路由（如 api/admin/system/clients）
        /// </summary>
        public string Route { get; set; } = string.Empty;

        /// <summary>
        /// 列表 Api 方法名（如 apiAdminSystemClientsGet）供前端自动对齐（生成 Api 由 OpenAPI 提供）
        /// </summary>
        public string ApiNamespace { get; set; } = string.Empty;

        /// <summary>
        /// 文档/注释标题（如 客户端管理）
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 业务字段列表（已过滤审计字段）
        /// </summary>
        public List<GenFieldMeta> Fields { get; set; } = [];

        /// <summary>
        /// 全字段（含审计，用于 DTO 展示层）
        /// </summary>
        public List<GenFieldMeta> AllFields { get; set; } = [];

        /// <summary>
        /// 是否有字符串字段（模板中判断是否需要 StringLength 等）
        /// </summary>
        public bool HasString { get; set; }

        /// <summary>
        /// 是否有主键之外的必填值类型字段（用于 ReqDto 校验）
        /// </summary>
        public bool HasRequired { get; set; }
    }
}
