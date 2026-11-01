// 首页仪表盘命名空间（dashboard.vue 及 home/components/* 子组件消费）
export default {
  stat: {
    todayActive: '今日活跃',
    userTotal: '用户总数',
    orgTotal: '组织数量',
    operation7d: '近7天操作',
    unitPeople: '人',
    unitUser: '位',
    unitOrg: '个',
    unitTimes: '次',
  },
  trend: {
    title: '登录趋势',
    range7d: '近7日',
    range30d: '近30日',
    range1y: '近一年',
    loginCount: '登录次数',
    empty: '暂无数据',
  },
  browser: {
    title: '浏览器分布',
    empty: '暂无数据',
  },
  health: {
    title: '系统健康度',
    series: '系统日志',
    normal: '正常',
    abnormal: '异常',
    empty: '暂无数据',
  },
  systemInfo: {
    title: '系统信息',
    loginIp: '登录IP',
    loginTime: '登录时间',
    systemName: '系统名称',
    systemVersion: '系统版本',
    runtimeEnv: '运行环境',
    database: '数据库',
    diskUsage: '磁盘使用',
    currentDisk: '当前盘',
  },
  updateLog: {
    title: '更新日志',
    items: {
      dashboard: {
        title: '首页仪表盘真实数据',
        desc: '顶部统计卡、登录趋势、浏览器分布、系统健康度、运行环境接入后端统计接口，去除演示占位数据。',
      },
      scheduled: {
        title: '定时任务扩展',
        desc: '日志清理与过期刷新令牌清理支持配置化（周期/Cron/开关由 appsettings 驱动），新增独立统计模块。',
      },
      settings: {
        title: '系统设置重构',
        desc: '配置全面动态化：账号设置聚合注册与安全策略，站点 SEO、存储切换提示优化，登录锁定策略可后台配置。',
      },
      frontend: {
        title: '前端打磨第一批',
        desc: '品牌图标、权限文案、列表排版统一，新增通用树选择组件，事件总线幂等修复。',
      },
      database: {
        title: '数据库与架构收敛',
        desc: '数据库连接统一 DefaultConnection 单库部署；移除 Autofac 依赖，落地事件总线基础架构。',
      },
      security: {
        title: '安全与部署加固',
        desc: '升级 NPOI 修复依赖漏洞；前端/后端 Docker 构建打通，文档站点构建门禁修复。',
      },
    },
  },
}
