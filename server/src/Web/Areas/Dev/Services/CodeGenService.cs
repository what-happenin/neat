using System.Reflection;
using System.ComponentModel;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Domain.Dtos.Dev;
using Scriban;
using Scriban.Runtime;

namespace Services.Dev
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

    /// <summary>
    /// 代码生成服务实现
    /// </summary>
    public partial class CodeGenService : ICodeGenService
    {
        /// <summary>
        /// 扫描 Domain 程序集获取所有实体
        /// </summary>
        /// <returns>实体列表</returns>
        public List<EntityDto> GetEntities()
        {
            var entityType = typeof(IEntity);
            // 获取 Domain 程序集
            var assembly = entityType.Assembly;

            // 扫描所有实现 IEntity<> 或位于 Domain.Entities 命名空间且包含 Id 属性的类
            var entities = assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract &&
                    (
                        // 1. 实现 IEntity<T> 接口
                        t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEntity<>))
                        ||
                        // 2. 或者在 Domain.Entities 命名空间下且包含 Id 属性 (兼容 SysConfig/IdentityUser 等)
                        (t.Namespace?.StartsWith("Domain.Entities") == true && t.GetProperty("Id") != null)
                    )
                )
                .Select(t => new EntityDto
                {
                    Name = t.Name,
                    FullName = t.FullName ?? t.Name,
                    // 优先读取 CommentAttribute (EF Core)，其次 DescriptionAttribute
                    Description = GetEntityDescription(t)
                })
                .OrderBy(x => x.Name)
                .ToList();

            return entities;
        }

        /// <summary>
        /// 获取实体描述信息
        /// </summary>
        private string GetEntityDescription(Type t)
        {
            var commentAttr = t.GetCustomAttribute<CommentAttribute>();
            if (commentAttr != null)
            {
                return commentAttr.Comment;
            }

            var descAttr = t.GetCustomAttribute<DescriptionAttribute>();
            if (descAttr != null)
            {
                return descAttr.Description;
            }

            return t.Name; // 默认返回类名
        }

        /// <summary>
        /// 预览生成的代码
        /// </summary>
        /// <param name="config">生成配置</param>
        /// <returns>预览结果列表</returns>
        public List<GenPreviewDto> Preview(CodeGenConfigDto config)
        {
            var results = new List<GenPreviewDto>();
            var featureName = config.FeatureName ?? config.EntityName;
            var moduleName = config.ModuleName;
            var camelFeatureName = ToCamelCase(featureName);
            var kebabFeatureName = ToKebabCase(featureName);
            var kebabModuleName = ToKebabCase(moduleName);

            // 1. 准备模板数据 (Context)
            // 构造 Scriban 渲染上下文
            var scriptObject = new ScriptObject();
            scriptObject.Add("EntityName", config.EntityName);
            scriptObject.Add("ModuleName", moduleName);
            scriptObject.Add("FeatureName", featureName);
            scriptObject.Add("CamelFeatureName", camelFeatureName);
            scriptObject.Add("ChineseName", config.ChineseName);

            var context = new TemplateContext();
            context.PushGlobal(scriptObject);

            // 2. 定义模板映射
            var templates = new List<(bool Condition, string TplName, string OutPath, string FileName)>
            {
                // Service Interface
                (config.GenerateService, "Service.scriban",
                 $"server/src/Contracts/{moduleName}/I{featureName}Service.cs",
                 $"I{featureName}Service.cs"),
                
                // Service Implementation
                (config.GenerateService, "ServiceImpl.scriban",
                 $"server/src/Services/Modules/{moduleName}/{featureName}Service.cs",
                 $"{featureName}Service.cs"),
                 
                // Controller
                (config.GenerateController, "Controller.scriban",
                 $"server/src/Web/Controllers/{moduleName}/{featureName}Controller.cs",
                 $"{featureName}Controller.cs"),
                 
                // DTOs
                (true, "Dto.scriban",
                 $"server/src/Domain/Dtos/{moduleName}/{featureName}Dtos.cs",
                 $"{featureName}Dtos.cs"),
                 
                // Vue List Page
                (config.GenerateVuePages, "VueIndex.scriban",
                 $"admin/src/pages/{kebabModuleName}/{kebabFeatureName}/list.vue",
                 "list.vue"),
                 
                // Vue Edit Page
                (config.GenerateVuePages, "VueForm.scriban",
                 $"admin/src/pages/{kebabModuleName}/{kebabFeatureName}/edit.vue",
                 "edit.vue")
            };

            foreach (var (Condition, TplName, OutPath, FileName) in templates)
            {
                if (Condition)
                {
                    var content = GetTemplateContent(TplName);
                    if (!string.IsNullOrEmpty(content))
                    {
                        var rendered = RenderTemplate(content, context);
                        results.Add(new GenPreviewDto
                        {
                            FileName = FileName,
                            FilePath = OutPath,
                            Content = rendered
                        });
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// 执行生成 (写入文件)
        /// </summary>
        public void Generate(CodeGenConfigDto config)
        {
            // 获取预览内容
            var previewFiles = Preview(config);
            var solutionRoot = GetSolutionRoot();

            foreach (var file in previewFiles)
            {
                // file.FilePath 示例: "server/src/Contracts/System/ISysUserService.cs"
                // 拼接绝对路径
                var fullPath = Path.Combine(solutionRoot, file.FilePath);

                // 确保目录存在
                var dir = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                // 写入文件 (覆盖模式)
                File.WriteAllText(fullPath, file.Content);
            }
        }

        /// <summary>
        /// 获取解决方案根目录
        /// </summary>
        private string GetSolutionRoot()
        {
            var current = AppDomain.CurrentDomain.BaseDirectory;
            // 向上查找 .sln 文件
            while (!string.IsNullOrEmpty(current))
            {
                if (Directory.GetFiles(current, "*.sln").Any())
                {
                    // .sln 在 server 目录下，我们需要返回 repo root (server 的父目录)
                    // 如果 .sln 就在 repo root，直接返回
                    // 这里假设结构是 repo/server/*.sln
                    var parent = Directory.GetParent(current);
                    return parent?.FullName ?? current;
                }
                current = Directory.GetParent(current)?.FullName;
            }

            // 如果没找到，回退到硬编码逻辑 (假设在 server/src/Web/bin/Debug/net10.0)
            // 回退 5 层到达 server，再回退 1 层到达 repo root
            var serverRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../../../"));
            return Directory.GetParent(serverRoot)?.FullName ?? serverRoot;
        }

        /// <summary>
        /// 渲染模板
        /// </summary>
        private string RenderTemplate(string templateContent, TemplateContext context)
        {
            var template = Template.Parse(templateContent);
            return template.Render(context);
        }

        /// <summary>
        /// 转换为小驼峰命名
        /// </summary>
        private string ToCamelCase(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return str;
            }

            return char.ToLowerInvariant(str[0]) + str.Substring(1);
        }

        /// <summary>
        /// 转换为短横线命名 (Kebab Case)
        /// </summary>
        private string ToKebabCase(string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return source;
            }
            // SysUser -> sys-user
            // XMLHttp -> xml-http
            return MyRegex().Replace(source, "$1-$2").ToLower();
        }

        /// <summary>
        /// 获取模板内容
        /// </summary>
        private string GetTemplateContent(string templateName)
        {
            // 1. 尝试从 AppDomainBase/Templates/CodeGen 读取 (发布/运行模式)
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var path = Path.Combine(baseDir, "Templates", "CodeGen", templateName);
            if (File.Exists(path))
            {
                return File.ReadAllText(path);
            }

            // 2. 尝试从源码目录读取 (调试模式)
            var solutionRoot = GetSolutionRoot();
            path = Path.Combine(solutionRoot, "server/src/Web/Templates/CodeGen", templateName);
            if (File.Exists(path))
            {
                return File.ReadAllText(path);
            }

            return $"// Template not found: {templateName}";
        }

        [GeneratedRegex("([a-z0-9])([A-Z])")]
        private static partial Regex MyRegex();
    }
}
