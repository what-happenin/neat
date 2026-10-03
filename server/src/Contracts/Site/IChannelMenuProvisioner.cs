namespace Contracts.Site
{
    /// <summary>
    /// 频道菜单扩展点：频道创建/变更后由内容侧同步对应的后台菜单
    /// </summary>
    /// <remarks>
    /// 系统内核只负责维护"频道"本身；具体频道要挂哪些内容菜单（内容管理、栏目、标签、评论、投稿…）
    /// 属于内容域语义，由内容模块实现本接口接入。未接入时内核侧跳过菜单同步，
    /// 因此内核可以脱离内容模块独立发布。
    /// </remarks>
    public interface IChannelMenuProvisioner
    {
        /// <summary>
        /// 频道创建后同步内容菜单
        /// </summary>
        /// <param name="channel">新建的频道</param>
        Task ProvisionAsync(SiteChannels channel);

        /// <summary>
        /// 频道信息变更后同步菜单显示名
        /// </summary>
        /// <param name="channel">已更新的频道</param>
        Task SyncAsync(SiteChannels channel);
    }
}
