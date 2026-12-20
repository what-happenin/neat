namespace Core.Constants
{
    /// <summary>
    /// 开放的动作注册表：动作标识 → 中文名。
    /// 替代封闭枚举 <c>ActionType</c>，使用者可随时往这里加一行而无需改框架代码。
    /// 规则：标识符必须匹配 <c>^[a-z][a-z0-9_]*$</c>；权限码 = <c>{菜单.Permission}:{动作标识}</c>。
    /// 注册表里没有的动作不阻断使用，中文名回退显示标识本身（想显示中文就在此加一行）。
    /// </summary>
    public static class PermissionActions
    {
        /// <summary>
        /// 内置默认动作集（CRUD + auth）。这些是框架自带的授权动作，任何菜单都可用。
        /// 注意：<c>view</c> 同时充当"基础读取"——当动作是 view/show 时，权限码即菜单自身权限串。
        /// </summary>
        public static readonly IReadOnlyDictionary<string, string> BuiltIn = new Dictionary<string, string>
        {
            ["view"] = "查看",
            ["add"] = "新增",
            ["edit"] = "编辑",
            ["delete"] = "删除",
            ["auth"] = "授权",
            ["cache"] = "缓存管理",
        };

        /// <summary>
        /// 取动作标识的中文名；未注册时回退为标识本身。
        /// </summary>
        public static string GetTitle(string action)
            => BuiltIn.TryGetValue(action, out var title) ? title : action;
    }
}
