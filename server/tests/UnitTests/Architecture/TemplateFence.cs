using System;

namespace UnitTests.Architecture
{
    /// <summary>
    /// 底座剪裁围栏常量。
    /// 这些值必须与 scripts/template/prune_template.py 的 KEEP_DOMAINS / 删除集 / ARTIFACT_*
    /// 保持一一对应；若脚本口径变更，必须同步更新此处，否则会出现「测试绿但脚本口径已漂移」的假绿。
    /// </summary>
    public static class TemplateFence
    {
        /// <summary>
        /// 白名单保留域（对应 prune_template.py KEEP_DOMAINS）。
        /// </summary>
        public static readonly string[] KeepDomains =
        {
            "System", "Identity", "OAuth", "Notification", "OpenApi",
        };

        /// <summary>
        /// 按域删除集 = 扫描域 − 保留域（对应脚本打印的「删除集」）。
        /// </summary>
        public static readonly string[] DroppedDomains =
        {
            "Apply", "Article", "DataOrg", "Learning", "Member", "Order", "Site", "Testing",
        };

        /// <summary>
        /// 额外整体退出、不在 Entities 扫描范围内的域（Payment 在 Domain/Payment）。
        /// </summary>
        public static readonly string[] ExtraDroppedDomains = { "Payment" };

        /// <summary>
        /// 所有删除域（Entities 扫描删除集 + 额外整体退出域），供中央引用断言使用。
        /// </summary>
        public static readonly string[] AllDroppedDomains =
            DroppedDomains.Concat(ExtraDroppedDomains).ToArray();

        /// <summary>
        /// Entities 下有实体的域（保留 + 删除；OpenApi 无实体不含在内）。
        /// </summary>
        public static readonly string[] EntityDomains =
        {
            "Apply", "Article", "DataOrg", "Learning", "Identity", "Member",
            "Notification", "OAuth", "Order", "Site", "System", "Testing",
        };

        /// <summary>
        /// clients/ 产物基线允许的目录（对应 ARTIFACT_CLIENTS_ALLOWED）。
        /// </summary>
        public static readonly string[] AllowedClientDirs = { "admin", "docs" };

        /// <summary>
        /// clients/ 中被排除出公开模板的目录（对应 ARTIFACT_EXCLUDE_DIRS）。
        /// </summary>
        public static readonly string[] ExcludedClientDirs = { "web" };

        /// <summary>
        /// Program.cs 里允许出现、但不属于业务域的基础设施模块（Add{X}Module）。
        /// </summary>
        public static readonly string[] InfraModules =
        {
            "Database", "Identity", "Controllers", "Cors", "Http", "Storage", "Ai",
            "Cache", "Hangfire", "IO", "Parsing", "Swagger", "HealthCheck", "Web",
        };

        /// <summary>
        /// 禁止出现在模板出口的版权痕迹（DTcms 旧系统标识）。
        /// </summary>
        public static readonly string[] ForbiddenMarks = { "DTcms", "dtcms" };
    }
}
