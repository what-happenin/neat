namespace Core.Constants
{
    public partial class Permissions
    {
        /// <summary>
        /// System 保留域：平台内核能力（地区/日志/文件/开发者工具/设置/任务）。
        /// 前缀域段与保留域白名单对齐（TemplateFence.KeepDomains）。
        /// </summary>
        public static partial class System
        {
            public static class Area
            {
                public const string View = "system:area:view";
                public const string Add = "system:area:add";
                public const string Edit = "system:area:edit";
                public const string Delete = "system:area:delete";
            }

            public static class Log
            {
                public const string View = "system:log:view";
                public const string Delete = "system:log:delete"; // 通常只有查看和删除
            }

            public static class Job
            {
                public const string View = "system:job:view";
                public const string Add = "system:job:add";
                public const string Edit = "system:job:edit";
                public const string Delete = "system:job:delete";
            }

            public static class FileAsset
            {
                public const string View = "system:file:view";
                public const string Delete = "system:file:delete";
            }

            public static class Dict
            {
                public const string View = "system:dict:view";
                public const string Add = "system:dict:add";
                public const string Edit = "system:dict:edit";
                public const string Delete = "system:dict:delete";
            }

            public static class DevTool
            {
                public const string View = "system:devtool:view";
                public const string CodeGen = "system:devtool:codegen";
                public const string Components = "system:devtool:components";

                /// <summary>
                /// 代码生成的一步：真正写文件。
                /// 与 <see cref="CodeGen"/>（页面访问 + 预览）分开，便于只给"能看不执行"的角色（如审计/演示账号）。
                /// </summary>
                public const string CodeGenExecute = "system:devtool:codegen:execute";
            }

            public static class Setting
            {
                public const string View = "system:setting:view";
                public const string Edit = "system:setting:edit";
            }

            public static class Monitor
            {
                public const string View = "system:monitor:view";

                /// <summary>
                /// 缓存键管理（危险操作：单删 / 批量删 / 清空匹配）。
                /// </summary>
                public const string Cache = "system:monitor:cache";

                /// <summary>
                /// 在线用户强退（危险操作，与查看分离）
                /// </summary>
                public const string OnlineKick = "system:monitor:online:kick";
            }
        }
    }
}
