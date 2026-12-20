using System.Reflection;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using System.IO.Compression;
using Microsoft.EntityFrameworkCore;
using Domain.Abstractions.Entities;
using Domain.Dtos.System;
using Scriban;
using Scriban.Runtime;
using Contracts.Modules.System;
using DataAccess.Repositories;
using Core.Exceptions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace Services.Modules.System
{
    /// <summary>
    /// 代码生成服务实现（CodeGen v2）
    /// </summary>
    /// <remarks>
    /// 相比 v1 的关键升级事件域：
    /// 1. <b>字段级元数据</b>：反射实体属性，识别列名/类型/可空/主键/审计/注释/必填/长度，
    ///    喂给模板按字段循环生成，产物从「空壳」升级为「含完整字段、可编译」。
    /// 2. <b>类型映射</b>：CLR 类型 → TypeScript / 前端控件，前端列表与表单据此渲染。
    /// 3. <b>命名工具</b>：Pascal / 小驼峰 / Kebab / 复数路由 / 权限码统一推导。
    /// 4. <b>安全护栏</b>：仅 dev 环境可写盘、输出路径白名单、防目录穿越。
    /// </remarks>
    public partial class CodeGenService : ICodeGenService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ITextProvider _textProvider;
        private readonly Repository _repository;

        /// <summary>
        /// 审计/系统字段：不进 ReqDto（新增/编辑），不参与表单
        /// </summary>
        private static readonly HashSet<string> AuditFieldNames =
        [
            "CreatedTime", "CreatedBy", "CreateId",
            "ModifiedTime", "ModifiedBy",
            "OrgId", "IsDeleted", "DeletedTime", "DeletedBy"
        ];

        /// <summary>
        /// 输出路径白名单（相对仓库根）
        /// </summary>
        private static readonly string[] WriteAllowedPrefixes =
        [
            "server/src/", "clients/admin/src/", "database/scripts/"
        ];

        /// <summary>
        /// 无 BOM 的 UTF-8 编码：避免生成文件带字节序标记，
        /// 否则 eslint 的 unicode-bom 规则会报错（前端产物 lint 门禁）。
        /// </summary>
        private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

        public CodeGenService(IWebHostEnvironment env, ITextProvider textProvider, Repository repository)
        {
            _env = env;
            _textProvider = textProvider;
            _repository = repository;
        }

        /// <inheritdoc />
        public List<EntityDto> GetEntities()
        {
            var entityType = typeof(IEntity);
            var assembly = entityType.Assembly;

            var entities = assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract
                    && !typeof(IDisposable).IsAssignableFrom(t)
                    && !t.GetCustomAttributes<NotMappedAttribute>().Any()
                    && !t.GetCustomAttributes<ObsoleteAttribute>().Any()
                    && !t.Name.EndsWith("Dto", StringComparison.Ordinal)
                    && (t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEntity<>))
                        || (t.Namespace?.StartsWith("Domain.Entities") == true && t.GetProperty("Id") != null)))
                .Select(t => new EntityDto
                {
                    Name = t.Name,
                    FullName = t.FullName ?? t.Name,
                    Description = GetEntityDescription(t)
                })
                .OrderBy(x => x.Name)
                .ToList();

            return entities;
        }

        /// <inheritdoc />
        public GenTableMeta GetTableMeta(CodeGenConfigDto config)
        {
            var type = ResolveEntityType(config.EntityName)
                ?? throw new ResponseException(_textProvider.Get("System.CodeGen.EntityNotFound", config.EntityName));

            return BuildTableMeta(type, config);
        }

        /// <inheritdoc />
        public List<GenPreviewDto> Preview(CodeGenConfigDto config)
        {
            var type = ResolveEntityType(config.EntityName)
                ?? throw new ResponseException(_textProvider.Get("System.CodeGen.EntityNotFound", config.EntityName));

            var table = BuildTableMeta(type, config);
            var context = BuildTemplateContext(table, config);

            return RenderFiles(table, config, context, write: false);
        }

        /// <inheritdoc />
        public void Generate(CodeGenConfigDto config)
        {
            // 安全护栏 1：仅 dev 环境允许写盘，防止生产被恶意覆盖源码
            if (!_env.IsDevelopment())
            {
                throw new ResponseException(_textProvider.Get("System.CodeGen.DevOnly"));
            }

            var type = ResolveEntityType(config.EntityName)
                ?? throw new ResponseException(_textProvider.Get("System.CodeGen.EntityNotFound", config.EntityName));
            var table = BuildTableMeta(type, config);
            var context = BuildTemplateContext(table, config);

            var files = RenderFiles(table, config, context, write: true);
            _ = files;
        }

        /// <inheritdoc />
        public byte[] BuildCodeZip(CodeGenConfigDto config)
        {
            var files = Preview(config);

            using var ms = new MemoryStream();
            using (var archive = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var file in files)
                {
                    // Content 空（理论上除权限文件外均有内容）则跳过，避免空文件误导
                    if (string.IsNullOrEmpty(file.Content))
                    {
                        continue;
                    }

                    var entry = archive.CreateEntry(NormalizeZipEntryPath(file.FilePath), CompressionLevel.Optimal);
                    using var writer = new StreamWriter(entry.Open(), Utf8NoBom);
                    writer.Write(file.Content);
                }
            }

            return ms.ToArray();
        }

        /// <summary>
        /// 把 GenPreviewDto.FilePath 规范化为 zip 条目路径：
        /// 常规文件形如 <c>server/src/Domain/Entities/System/Announcement.cs</c>，原样保留仓库相对结构；
        /// 权限文件是展示文本「xx.cs 或 xx.Gen.cs（待合并片段）」，取第一个路径 token。
        /// </summary>
        private static string NormalizeZipEntryPath(string filePath)
        {
            var rel = filePath.Split(' ', '\t')[0].Trim();
            return rel.Replace('\\', '/').TrimStart('/');
        }

        // ====================================================================================
        // 元数据构建
        // ====================================================================================

        /// <summary>
        /// 按类名解析实体类型
        /// </summary>
        private static Type? ResolveEntityType(string entityName)
        {
            if (string.IsNullOrWhiteSpace(entityName))
                return null;
            return typeof(IEntity).Assembly.GetTypes()
                .FirstOrDefault(t => !t.IsAbstract && string.Equals(t.Name, entityName, StringComparison.Ordinal));
        }

        /// <summary>
        /// 构建表级元数据（命名 + 字段）
        /// </summary>
        private static GenTableMeta BuildTableMeta(Type entityType, CodeGenConfigDto config)
        {
            var entityName = entityType.Name;
            var featureName = ResolveFeatureName(entityName, config.FeatureName);
            var moduleName = string.IsNullOrWhiteSpace(config.ModuleName)
                ? InferModuleName(entityType) : config.ModuleName;
            var chineseName = string.IsNullOrWhiteSpace(config.ChineseName)
                ? GetEntityDescription(entityType) : config.ChineseName;

            var allFields = entityType.GetProperties()
                .Where(p => p.GetIndexParameters().Length == 0 && p.CanRead)
                .Select(p => BuildField(p))
                .Where(f => f.Name is not null)
                .ToList();

            // 业务字段：过滤审计/主键之外可写的字段
            var businessFields = allFields
                .Where(f => !f.IsAuditField && !f.IsPrimaryKey)
                .ToList();

            var table = new GenTableMeta
            {
                EntityName = entityName,
                BaseEntityType = FormatBaseType(entityType.BaseType),
                ModuleName = moduleName,
                FeatureName = featureName,
                ChineseName = chineseName,
                FeatureCamel = ToCamelCase(featureName),
                FeatureKebab = ToKebabCase(featureName),
                FeatureSnake = ToSnakeCase(featureName),
                ModuleKebab = ToKebabCase(moduleName),
                ControllerName = $"{featureName}Controller",
                Route = $"/api/admin/{ToKebabCase(moduleName)}/{ToKebabCase(Pluralize(featureName))}",
                ApiNamespace = moduleName,
                Title = $"{chineseName}管理",
                Fields = businessFields,
                AllFields = allFields,
                HasString = businessFields.Any(f => f.ClrType == "string"),
                HasRequired = businessFields.Any(f => f.IsRequired),
            };
            return table;
        }

        /// <summary>
        /// 构建单个字段元数据
        /// </summary>
        private static GenFieldMeta BuildField(PropertyInfo prop)
        {
            var name = prop.Name;
            var isAudit = AuditFieldNames.Contains(name);
            // 主键：属性名为 Id（是否审计字段优先级更高）
            var isPk = !isAudit && name == "Id";

            // CLR 类型（统一为 C# 关键字小写形式，模板判断统一用小写：string/int/bool/long 等）
            var underlying = Nullable.GetUnderlyingType(prop.PropertyType);
            var isNullable = underlying != null || (prop.PropertyType.IsClass && prop.PropertyType != typeof(string))
                || prop.PropertyType == typeof(string);
            var clrType = NormalizeClrType(underlying?.Name ?? prop.PropertyType.Name);

            // 枚举按 int 承载（DTO/参数/前端统一用 number，规避生成时的类型名解析）
            if (prop.PropertyType.IsEnum || (underlying?.IsEnum ?? false))
            {
                clrType = "int";
            }

            var commentAttr = prop.GetCustomAttribute<CommentAttribute>();
            var displayAttr = prop.GetCustomAttribute<DisplayAttribute>();
            var comment = commentAttr?.Comment ?? displayAttr?.Name ?? name;

            var required = prop.GetCustomAttribute<RequiredAttribute>() != null;
            // 值类型非可空 => 默认必填（如 int/bool/decimal 默认有默认值，但视为必填语义）
            if (!isNullable && clrType is "int" or "long" or "decimal" or "double" or "float" or "bool" or "DateTime")
            {
                required = true;
            }

            // 长度约束：优先 StringLength（面向 DTO），其次 MaxLength（实体标注，如 [MaxLength(200)]）
            var stringLength = prop.GetCustomAttribute<StringLengthAttribute>()?.MaximumLength;
            var maxLengthAttr = prop.GetCustomAttribute<MaxLengthAttribute>();
            var maxLength = stringLength ?? (maxLengthAttr != null ? maxLengthAttr.Length : 0);

            var field = new GenFieldMeta
            {
                Name = name,
                CamelName = ToCamelCase(name),
                ClrType = clrType,
                IsNullable = isNullable,
                IsPrimaryKey = isPk,
                IsAuditField = isAudit,
                Comment = comment,
                IsRequired = required,
                MaxLength = maxLength,
                ColumnName = ToSnakeCase(name),
                TsType = MapToTsType(clrType),
                ControlType = MapToControlType(clrType, name),
                CsNullableType = BuildCsNullableType(prop.PropertyType, clrType, isNullable, name),
            };
            return field;
        }

        /// <summary>
        /// 解析下拉选项的显示字段：优先 Name/Title/xxxName 名称类 string 字段；找不到则返回空串（模板用 Id 兜底）。
        /// 避免实体无 Name 字段时生成 `a.Name` 编译失败（如 JobItem 这类无名称字段的表）。
        /// </summary>
        private static string ResolveOptionsLabelField(IEnumerable<GenFieldMeta> fields)
        {
            var nameCandidates = fields
                .Where(f => f.ClrType == "string")
                .Select(f => f.Name)
                .Where(n => n == "Name" || n == "Title" || n.EndsWith("Name", StringComparison.Ordinal))
                .ToList();
            return nameCandidates.Count > 0
                ? (nameCandidates.Contains("Name") ? "Name" : nameCandidates[0])
                : string.Empty;
        }

        /// <summary>
        /// 将反射类型名统一为 C# 关键字小写（String→string、Int32→int、Boolean→bool 等），
        /// 保证模板中 `ClrType == "string"` 这类判断跨反射结果稳定命中。
        /// </summary>
        private static string NormalizeClrType(string raw)
            => raw switch
            {
                "String" => "string",
                "Boolean" => "bool",
                "Int32" => "int",
                "Int64" => "long",
                "Decimal" => "decimal",
                "Double" => "double",
                "Single" => "float",
                _ => raw, // DateTime / Guid / 其它引用类型保持原名
            };

        /// <summary>
        /// 格式化实体基类（泛型展开真实参数，如 FullAuditableEntity&lt;long&gt;，避免反射反引号名）
        /// </summary>
        private static string FormatBaseType(Type? baseType)
        {
            if (baseType == null)
                return "Entity";
            if (!baseType.IsGenericType)
                return baseType.Name;
            var generic = baseType.Name.Split('`')[0];
            var args = string.Join(", ", baseType.GetGenericArguments().Select(FormatTypeName));
            return $"{generic}<{args}>";
        }

        /// <summary>
        /// 反射类型名 → C# 代码类型名（值类型映射关键字）
        /// </summary>
        private static string FormatTypeName(Type type)
        {
            if (type.IsGenericType)
                return $"{type.Name.Split('`')[0]}<{string.Join(", ", type.GetGenericArguments().Select(FormatTypeName))}>";
            return NormalizeClrType(type.Name);
        }

        /// <summary>
        /// 构建 C# 的属性声明类型（含可空）
        /// </summary>
        private static string BuildCsNullableType(Type propType, string clrType, bool isNullable, string name)
        {
            var nullableMarker = isNullable ? "?" : "";
            // 主键固定 long 便于对外统一
            if (name == "Id")
                return "long";

            // 枚举直接以 int 承载
            if (clrType == "Enum")
                return $"int{nullableMarker}";

            return clrType switch
            {
                "string" => $"string{nullableMarker}",
                "Boolean" or "bool" => $"bool{nullableMarker}",
                "Int32" or "int" => $"int{nullableMarker}",
                "Int64" or "long" => $"long{nullableMarker}",
                "Decimal" or "decimal" => $"decimal{nullableMarker}",
                "Double" or "double" => $"double{nullableMarker}",
                "Single" or "float" => $"float{nullableMarker}",
                "DateTime" => $"DateTime{nullableMarker}",
                _ => clrType + nullableMarker,
            };
        }

        /// <summary>
        /// 解析功能名：优先用户指定；否则去掉通用前后缀（Sys/System/Entity）后的业务名。
        /// 例：OpenApiClient → Client；SysConfig → Config。
        /// </summary>
        private static string ResolveFeatureName(string entityName, string? featureName)
        {
            var f = string.IsNullOrWhiteSpace(featureName) ? entityName : featureName.Trim();
            if (f.StartsWith("Sys", StringComparison.Ordinal) && f.Length > 3
                && char.IsUpper(f[3]))
            {
                f = f[3..];
            }
            if (f.EndsWith("Entity", StringComparison.Ordinal) && f.Length > 6)
            {
                f = f[..^6];
            }
            return f;
        }

        /// <summary>
        /// 从实体命名空间推断模块名（Domain.Entities.System.X → System）
        /// </summary>
        private static string InferModuleName(Type type)
        {
            var ns = type.Namespace ?? "";
            var parts = ns.Split('.');
            if (parts.Length >= 3 && parts[0] == "Domain" && parts[1] == "Entities")
                return parts[2];
            // 取命名空间最后一段兜底
            return parts.Length > 0 ? parts[^1] : "System";
        }

        /// <summary>
        /// 获取实体描述：优先 [Comment]，其次 [Description]，兜底类名
        /// </summary>
        private static string GetEntityDescription(Type t)
            => t.GetCustomAttribute<CommentAttribute>()?.Comment
               ?? t.GetCustomAttribute<DescriptionAttribute>()?.Description
               ?? t.Name;

        // ====================================================================================
        // 类型映射
        // ====================================================================================

        /// <summary>
        /// CLR 类型 → TypeScript 类型
        /// </summary>
        private static string MapToTsType(string clrType)
            => clrType switch
            {
                "string" or "String" => "string",
                "bool" or "Boolean" => "boolean",
                "Enum" => "number",
                _ => "number", // int/long/decimal/double/float/DateTime
            };

        /// <summary>
        /// CLR 类型 + 属性名 → 前端控件类型
        /// </summary>
        private static string MapToControlType(string clrType, string name)
            => clrType switch
            {
                "bool" or "Boolean" => "switch",
                "DateTime" => IsDateOnly(name) ? "date" : "datetime",
                "decimal" or "Decimal" or "double" or "Double" or "float" or "Single" or "int" or "Int32" or "long" or "Int64" or "Enum" => "number",
                _ => IsLongText(name) ? "textarea" : "input", // string
            };

        /// <summary>
        /// 长文本字段判定：名称命中备注/描述/正文类约定，或 [StringLength] 超长
        /// </summary>
        private static bool IsLongText(string name)
            => name.StartsWith("Remark", StringComparison.Ordinal)
            || name.StartsWith("Description", StringComparison.Ordinal)
            || name.StartsWith("Content", StringComparison.Ordinal)
            || name.StartsWith("Note", StringComparison.Ordinal)
            || name.StartsWith("Summary", StringComparison.Ordinal)
            || name.StartsWith("Body", StringComparison.Ordinal);

        private static bool IsDateOnly(string name)
            => Regex.IsMatch(name, "Date$", RegexOptions.IgnoreCase) && !Regex.IsMatch(name, "Time$", RegexOptions.IgnoreCase);

        // ====================================================================================
        // 命名工具（复数 / 大小写 / 蛇形）
        // ====================================================================================

        private static string ToCamelCase(string s)
        {
            if (string.IsNullOrEmpty(s))
                return s;
            return char.ToLowerInvariant(s[0]) + s[1..];
        }

        private static string ToKebabCase(string source)
        {
            if (string.IsNullOrEmpty(source))
                return source;
            return Regex.Replace(source, "([a-z0-9])([A-Z])", "$1-$2").ToLower();
        }

        private static string ToSnakeCase(string source)
        {
            if (string.IsNullOrEmpty(source))
                return source;
            return Regex.Replace(source, "([a-z0-9])([A-Z])", "$1_$2").ToLower();
        }

        /// <summary>
        /// 简易复数化（服务请求路由用）
        /// </summary>
        private static string Pluralize(string word)
        {
            if (string.IsNullOrEmpty(word))
                return word;
            // 已有 s/x/z/ch/sh 结尾 → 加 es
            if (Regex.IsMatch(word, "(s|x|z|ch|sh)$", RegexOptions.IgnoreCase))
                return word + "es";
            // 辅音 + y 结尾 → 改 ies
            if (Regex.IsMatch(word, "[^aeiou]y$", RegexOptions.IgnoreCase))
                return word[..^1] + "ies";
            return word + "s";
        }

        // ====================================================================================
        // 模板渲染
        // ====================================================================================

        /// <summary>
        /// 构建 Scriban 上下文，注入表数据与内置辅助函数
        /// </summary>
        /// <remarks>
        /// 关键约定：Scriban 对 ScriptObject 中的 .NET POCO 成员反射不可靠（实测 7.5.0 无法访问
        /// <c>Table.Fields</c> 等对象属性，会静默输出空），因此字段类数据必须扁平化为
        /// <c>ScriptArray&lt;ScriptObject&gt;</c>（字典树）注入，模板统一使用 <c>Fields</c>/<c>AllFields</c>。
        /// </remarks>
        private static TemplateContext BuildTemplateContext(GenTableMeta table, CodeGenConfigDto config)
        {
            var scriptObject = new ScriptObject();
            scriptObject.Add("Table", table);
            scriptObject.Add("EntityName", table.EntityName);
            scriptObject.Add("ModuleName", table.ModuleName);
            scriptObject.Add("FeatureName", table.FeatureName);
            scriptObject.Add("FeatureCamel", table.FeatureCamel);
            scriptObject.Add("FeatureKebab", table.FeatureKebab);
            scriptObject.Add("FeatureSnake", table.FeatureSnake);
            scriptObject.Add("ModuleKebab", table.ModuleKebab);
            scriptObject.Add("ChineseName", table.ChineseName);
            scriptObject.Add("ControllerName", table.ControllerName);
            scriptObject.Add("Route", table.Route);
            scriptObject.Add("Title", table.Title);
            scriptObject.Add("ApiNamespace", table.ApiNamespace);
            scriptObject.Add("BaseEntityType", table.BaseEntityType);
            // 下拉选项的显示字段：优先名称类字段（Name/Title/xxxName），无则用 Id 兜底（"ID:" + 实体 Id）
            scriptObject.Add("OptionsLabelField", ResolveOptionsLabelField(table.Fields));
            // 字段扁平化（Scriban 字典树，避免 .NET 对象反射失败导致字段遗漏）
            scriptObject.Add("Fields", ToFieldScriptArray(table.Fields));
            scriptObject.Add("AllFields", ToFieldScriptArray(table.AllFields));
            // 字符串字段子集：关键词模糊查询 OR 连接，for.last 语义必须基于过滤后的集合
            scriptObject.Add("StringFields", ToFieldScriptArray(table.Fields.Where(f => f.ClrType == "string")));
            scriptObject.Add("HasString", table.HasString);
            scriptObject.Add("HasRequired", table.HasRequired);
            // 唯一字段（用户勾选，生成 ExistsAsync 防重校验）
            scriptObject.Add("UniqueFields", config.UniqueFields ?? []);
            // 表单字段数：代码生成的前端编辑页按字段量选弹窗宽度档（>=12 用 DIALOG_WIDTH.xl，否则 lg）
            scriptObject.Add("FieldCount", table.Fields.Count(x => !x.IsAuditField && !x.IsPrimaryKey));

            var context = new TemplateContext();
            context.PushGlobal(scriptObject);
            return context;
        }

        /// <summary>
        /// 把字段元数据转换为 Scriban 字典数组（Keys 与 GenFieldMeta 属性一一对应，模板直接字段名访问）
        /// </summary>
        private static ScriptArray ToFieldScriptArray(IEnumerable<GenFieldMeta> fields)
        {
            var array = new ScriptArray();
            foreach (var f in fields)
            {
                var o = new ScriptObject();
                o.Add("Name", f.Name);
                o.Add("CamelName", f.CamelName);
                o.Add("ClrType", f.ClrType);
                o.Add("IsNullable", f.IsNullable);
                o.Add("IsPrimaryKey", f.IsPrimaryKey);
                o.Add("IsAuditField", f.IsAuditField);
                o.Add("Comment", f.Comment);
                o.Add("IsRequired", f.IsRequired);
                o.Add("MaxLength", f.MaxLength);
                o.Add("ColumnName", f.ColumnName);
                o.Add("CsNullableType", f.CsNullableType);
                o.Add("TsType", f.TsType);
                o.Add("ControlType", f.ControlType);
                array.Add(o);
            }
            return array;
        }

        /// <summary>
        /// 渲染并（可选）写入所有文件；按生成开关过滤（Service/Controller/Vue 可通过配置开关控制）
        /// </summary>
        private List<GenPreviewDto> RenderFiles(GenTableMeta table, CodeGenConfigDto config, TemplateContext context, bool write)
        {
            var files = new List<GenPreviewDto>();

            // ---- 后端：实体 ----（数据源即实体反射，若目标文件已存在则跳过写入，避免破坏源实体；Preview 仍展示供比对）----
            AddFile(files, table, config, context, write, overwrite: false, "Entity", "Entity.scriban",
                $"server/src/Domain/Entities/{table.ModuleName}/{table.EntityName}.cs");

            // 后端：DTO（含 Req / Parameter）
            AddFile(files, table, config, context, write, overwrite: true, "Dto", "Dto.scriban",
                $"server/src/Domain/Dtos/{table.ModuleName}/{table.FeatureName}Dtos.cs");

            // 后端：Service 接口 + 实现
            if (config.GenerateService)
            {
                AddFile(files, table, config, context, write, overwrite: true, "IService", "Service.scriban",
                    $"server/src/Contracts/Modules/{table.ModuleName}/I{table.FeatureName}Service.cs");
                AddFile(files, table, config, context, write, overwrite: true, "ServiceImpl", "ServiceImpl.scriban",
                    $"server/src/Services/Modules/{table.ModuleName}/{table.FeatureName}Service.cs");
            }

            // 后端：Controller
            if (config.GenerateController)
            {
                AddFile(files, table, config, context, write, overwrite: true, "Controller", "Controller.scriban",
                    $"server/src/Web/Areas/Admin/Controllers/{table.ModuleName}/{table.FeatureName}Controller.cs");
            }

            // 后端：AutoMapper Profile
            AddFile(files, table, config, context, write, overwrite: true, "Profile", "Profile.scriban",
                $"server/src/Domain/Profiles/{table.ModuleName}/{table.FeatureName}Profile.cs");

            // 后端：EF 表配置（独立类，注册方式见文件头部注释）
            AddFile(files, table, config, context, write, overwrite: true, "TableConfig", "TableConfig.scriban",
                $"server/src/DataAccess/Configurations/{table.FeatureName}TableConfiguration.cs");

            // 数据库：建表脚本（参考脚本，落 release；正式建表走 EF Migration）
            AddFile(files, table, config, context, write, overwrite: true, "Sql", "Table.sql.scriban",
                $"database/scripts/release/{table.FeatureName}Table.sql");

            // 数据库：DbSet 注册片段（可粘贴到 AppDbContext，更多见生成说明）
            AddFile(files, table, config, context, write, overwrite: true, "DbSet", "DbSetRegister.cs.scriban",
                $"database/scripts/release/{table.FeatureName}DbSet.cs");

            // 权限码：独立于 Service 开关，任何代码生成都产出（见 AddPermissionFile 的落盘策略）
            AddPermissionFile(files, table, context, write);

            // 前端：列表页 / 编辑页
            if (config.GenerateVuePages)
            {
                AddFile(files, table, config, context, write, overwrite: true, "VueList", "VueIndex.scriban",
                    $"clients/admin/src/pages/{table.ModuleKebab}/{table.FeatureKebab}/list.vue");
                AddFile(files, table, config, context, write, overwrite: true, "VueEdit", "VueForm.scriban",
                    $"clients/admin/src/pages/{table.ModuleKebab}/{table.FeatureKebab}/edit.vue");
            }

            return files;
        }

        /// <summary>
        /// 权限码落盘策略（模板输出为 Feature 类片段）：
        /// 1. 模块权限文件（Permissions.{Module}.cs）不存在 → 首次生成完整文件（namespace + partial class 包装）；
        /// 2. 已存在（手工维护/历史生成）→ 追加到独立合并文件 Permissions.{Module}.Gen.cs——
        ///    利用 `partial class Permissions` 跨文件扩展，新功能权限码零手动合并、立即可编译。
        /// </summary>
        private void AddPermissionFile(List<GenPreviewDto> files, GenTableMeta table, TemplateContext context, bool write)
        {
            var fragment = Render(fileName: "Permission.scriban",
                templateContent: GetTemplateContent("Permission.scriban"), context);
            var module = table.ModuleName;
            var primaryRel = $"server/src/Core/Constants/Permissions/Permissions.{module}.cs";
            var genRel = $"server/src/Core/Constants/Permissions/Permissions.{module}.Gen.cs";

            files.Add(new GenPreviewDto
            {
                FileName = "Permission",
                FilePath = $"{primaryRel} 或 {genRel}（待合并片段）",
                Content = fragment
            });
            if (!write)
                return;

            var root = RepositoryRoot();
            var primaryAbs = Path.GetFullPath(Path.Combine(root, primaryRel.Replace('\\', Path.DirectorySeparatorChar)));
            if (!File.Exists(primaryAbs))
            {
                WriteSafe(primaryRel, WrapPermissionFragment(module, fragment), overwrite: false);
                return;
            }

            // 已有模块权限文件 → 追加到 Gen 合并文件
            var genAbs = Path.GetFullPath(Path.Combine(root, genRel.Replace('\\', Path.DirectorySeparatorChar)));
            if (File.Exists(genAbs))
            {
                // 幂等：同功能重复生成时不再重复插入相同权限类（模板中 `{` 在下一行，marker 只匹配类名行）
                var existing = File.ReadAllText(genAbs);
                if (!existing.Contains($"public static class {table.FeatureName}", StringComparison.Ordinal))
                {
                    File.WriteAllText(genAbs, AppendPermissionFragment(existing, module, fragment), Utf8NoBom);
                }
            }
            else
            {
                WriteSafe(genRel, WrapPermissionFragment(module, fragment), overwrite: false);
            }
        }

        /// <summary>
        /// 用 Feature 片段组装完整权限文件（namespace + partial class + 模块嵌套类 + 片段）。
        /// 产物形如：Permissions.System.JobItem，与 Controller 的 [PermissionAuthorize(Permissions.{Module}.{Feature}.View)] 对齐。
        /// </summary>
        private static string WrapPermissionFragment(string module, string fragment)
            => "namespace Core.Constants\n{\n    public partial class Permissions\n    {\n"
               + "        public static partial class " + module + "\n        {\n"
               + fragment.TrimEnd() + "\n        }\n    }\n}\n";

        /// <summary>
        /// 把 Feature 片段追加进 Gen 合并文件：
        /// 模块类（public static class {Module}）已存在 → 括号匹配定位其闭合大括号，在其内插入 Feature；
        /// 模块类不存在 → 以"模块嵌套类"整体插入 partial class Permissions 内。
        /// </summary>
        private static string AppendPermissionFragment(string existing, string module, string fragment)
        {
            var moduleMarker = $"public static partial class {module}";
            var moduleStart = existing.IndexOf(moduleMarker, StringComparison.Ordinal);
            if (moduleStart < 0)
            {
                // 无模块类：整体插入（含模块 wrapper）
                var moduleBlock = "        public static partial class " + module + "\n        {\n"
                                  + fragment.TrimEnd() + "\n        }";
                var permClose = FindClosingBrace(existing, existing.IndexOf("public partial class Permissions", StringComparison.Ordinal));
                return existing.Insert(permClose, "\n" + moduleBlock);
            }

            // 模块类已存在：在其闭括号前插入 Feature 片段
            var moduleClose = FindClosingBrace(existing, moduleStart);
            return existing.Insert(moduleClose, "\n" + fragment.TrimEnd());
        }

        /// <summary>
        /// 从指定起始位置返回第一个平衡闭合大括号的索引（括号必须在同一字符串内平衡）
        /// </summary>
        private static int FindClosingBrace(string text, int start)
        {
            var open = text.IndexOf('{', start);
            if (open < 0)
                return text.Length;
            var depth = 0;
            for (var i = open; i < text.Length; i++)
            {
                if (text[i] == '{') depth++;
                else if (text[i] == '}')
                {
                    depth--;
                    if (depth == 0)
                        return i;
                }
            }
            return text.Length;
        }

        /// <summary>
        /// 渲染单文件；write=true 时物理写入（前置路径白名单 + 防穿越）
        /// </summary>
        private void AddFile(List<GenPreviewDto> files, GenTableMeta table, CodeGenConfigDto config, TemplateContext context,
            bool write, bool overwrite, string tag, string templateName, string relPath)
        {
            var content = Render(fileName: templateName, templateContent: GetTemplateContent(templateName), context);
            var preview = new GenPreviewDto
            {
                FileName = tag,
                FilePath = relPath,
                Content = content
            };
            files.Add(preview);

            if (write)
            {
                WriteSafe(relPath, content, overwrite);
            }
        }

        /// <summary>
        /// 渲染模板内容
        /// </summary>
        private static string Render(string fileName, string templateContent, TemplateContext context)
        {
            if (string.IsNullOrEmpty(templateContent) || templateContent.StartsWith("// Template not found"))
                return $"// Template not found: {fileName}";
            var template = Template.Parse(templateContent);
            if (template.HasErrors)
                return $"// Scriban error: {string.Join("; ", template.Messages)}";
            return template.Render(context);
        }

        private string GetTemplateContent(string templateName)
        {
            // 1. 源码目录优先（调试时改模板立即可见，避免读到 bin 里的旧副本）
            var solutionRoot = GetSolutionRoot();
            var path = Path.Combine(solutionRoot, "server/src/Web/Templates/CodeGen", templateName);
            if (File.Exists(path))
            {
                return File.ReadAllText(path);
            }

            // 2. 发布/运行目录兜底
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            path = Path.Combine(baseDir, "Templates", "CodeGen", templateName);
            if (File.Exists(path))
            {
                return File.ReadAllText(path);
            }

            return $"// Template not found: {templateName}";
        }

        /// <summary>
        /// 获取解决方案仓库根目录（复用 RepositoryRoot，统一向上查找）
        /// </summary>
        private string GetSolutionRoot()
        {
            var root = RepositoryRoot();
            var sln = Directory.GetFiles(root, "*.sln").FirstOrDefault();
            if (sln != null)
            {
                return Directory.GetParent(sln)?.FullName ?? root;
            }

            // 仓库存根无 sln（多解决方案/子目录）时，从运行目录向上找 sln 兜底
            var current = AppDomain.CurrentDomain.BaseDirectory;
            while (!string.IsNullOrEmpty(current))
            {
                if (Directory.GetFiles(current, "*.sln").Any())
                    return Directory.GetParent(current)?.FullName ?? current;
                current = Directory.GetParent(current)?.FullName;
            }
            return root;
        }

        /// <summary>
        /// 安全写入：路径白名单校验 + 防目录穿越 + UTF-8 写盘（避免中文乱码）。
        /// overwrite=false 时若目标已存在则跳过（用于保护已有实体等源文件）。
        /// </summary>
        private void WriteSafe(string relPath, string content, bool overwrite)
        {
            var rel = relPath.Replace("\\", "/").TrimStart('/');

            // 拒绝 Windows 绝对路径（C:\ 等）
            if (rel.Contains(':'))
                throw new ResponseException(_textProvider.Get("System.CodeGen.InvalidTargetPath", relPath));

            var root = RepositoryRoot();
            var target = Path.GetFullPath(Path.Combine(root, rel));

            // 防目录穿越：最终绝对路径必须落在仓库根之下
            if (!target.StartsWith(Path.GetFullPath(root), StringComparison.OrdinalIgnoreCase))
                throw new ResponseException(_textProvider.Get("System.CodeGen.TargetPathOutOfRange", relPath));

            // 白名单：只允许 server/src、clients/admin/src、database/scripts 前缀
            if (!WriteAllowedPrefixes.Any(p => rel.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
                throw new ResponseException(_textProvider.Get("System.CodeGen.TargetPathNotInWhitelist", relPath));

            // 保护源文件：overwrite=false 时已存在则跳过写入
            if (!overwrite && File.Exists(target))
                return;

            var dir = Path.GetDirectoryName(target);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllText(target, content, Utf8NoBom);
        }

        /// <summary>
        /// 定位仓库根（含 server/ 子目录的多层向上查找）
        /// </summary>
        private static string RepositoryRoot()
        {
            var cwd = Directory.GetCurrentDirectory();
            var dir = new DirectoryInfo(cwd);
            for (int i = 0; i < 8 && dir != null; i++)
            {
                if (Directory.Exists(Path.Combine(dir.FullName, "server"))
                    && Directory.Exists(Path.Combine(dir.FullName, "clients")))
                {
                    return dir.FullName;
                }
                dir = dir.Parent;
            }
            return cwd;
        }
    }
}
