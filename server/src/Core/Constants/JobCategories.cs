namespace Core.Constants
{
    /// <summary>
    /// 统一任务类别代号（Job.JobCategory）常量。
    /// 前端「异步作业列表」按代号映射显示名称（见 clients/admin/src/pages/system/jobs/data.ts 的 jobCategoryMeta）。
    /// </summary>
    public static class JobCategories
    {
        /// <summary>
        /// 地区（行政区划）JSON 文件导入
        /// </summary>
        public const string RegionImport = "RegionImport";
    }
}