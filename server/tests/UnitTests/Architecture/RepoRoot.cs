using System;
using System.IO;

namespace UnitTests.Architecture
{
    /// <summary>
    /// 仓库根目录定位工具。
    /// 架构围栏测试运行在 UnitTests/bin/{config}/net10.0 下，需要向上定位到 neat 仓库根
    /// （以 .git 目录为锚点），再以相对路径访问 server/src、clients 等被检查目标。
    /// </summary>
    public static class RepoRoot
    {
        /// <summary>
        /// 从测试程序集所在目录向上查找 .git，返回仓库根绝对路径；找不到即抛错。
        /// </summary>
        public static string Find()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (Directory.Exists(Path.Combine(dir.FullName, ".git")))
                {
                    return dir.FullName;
                }

                dir = dir.Parent;
            }

            throw new DirectoryNotFoundException(
                "未定位到 neat 仓库根（向上未找到 .git）。架构围栏测试必须在仓库内运行。");
        }
    }
}
