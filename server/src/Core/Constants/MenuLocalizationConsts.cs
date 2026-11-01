namespace Core.Constants
{
    /// <summary>
    /// 菜单多语言（i18n）相关常量
    /// </summary>
    public static class MenuLocalizationConsts
    {
        /// <summary>
        /// 菜单名多语言 Key 前缀：种子默认 <c>menu.{code}</c>，前端按 <c>menu.{code}</c> 从 i18n 取词条，
        /// 词条平铺在 locales/*/modules/menu.ts（模块打包后路径即 menu.{code}），无词条时回退中文名。
        /// </summary>
        public const string NameKeyPrefix = "menu.";
    }
}