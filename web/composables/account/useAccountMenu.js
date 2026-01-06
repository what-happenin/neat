/**
 * useAccountMenu
 * 
 * 会员中心菜单配置中心
 * 遵循 OCP (开闭原则)
 */
export const useAccountMenu = () => {
    
    const menuItems = [
        {
            id: 'dashboard',
            title: '账户总览',
            icon: 'ElIconHouse',
            path: '/account',
            index: '1'
        },
        {
            id: 'fund',
            title: '资金管理',
            icon: 'ElIconPostcard',
            index: '4',
            children: [
                { title: '余额记录', path: '/account/balance' },
                { title: '充值记录', path: '/account/recharge' },
                { title: '积分记录', path: '/account/point' },
            ]
        },
        {
            id: 'contribute',
            title: '投搞管理',
            icon: 'ElIconDocument',
            index: '5',
            children: [
                { title: '立即投稿', path: '/account/contribute/edit' },
                { title: '稿件管理', path: '/account/contribute' },
            ]
        },
        {
            id: 'security',
            title: '账户安全',
            icon: 'ElIconSetting',
            index: '6',
            children: [
                { title: '基本资料', path: '/account/setting/info' },
                { title: '账号绑定', path: '/account/setting/bind' },
                { title: '修改密码', path: '/account/setting/password' },
            ]
        },
        {
            id: 'refine',
            title: '数据精炼',
            icon: 'ElIconMagicStick',
            index: '7',
            children: [
                { title: '数据概览', path: '/account/refine/dashboard' },
                { title: '开始精炼', path: '/account/refine/create' },
                { title: '我的任务', path: '/account/refine/list' },
                { title: '模板管理', path: '/account/refine/templates' },
            ]
        }
    ]

    return {
        menuItems
    }
}