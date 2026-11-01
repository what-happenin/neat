// Dashboard namespace (consumed by dashboard.vue and home/components/*)
export default {
  stat: {
    todayActive: 'Active Today',
    userTotal: 'Total Users',
    orgTotal: 'Organizations',
    operation7d: 'Ops (7d)',
    unitPeople: 'users',
    unitUser: 'users',
    unitOrg: 'orgs',
    unitTimes: 'times',
  },
  trend: {
    title: 'Login Trend',
    range7d: '7 Days',
    range30d: '30 Days',
    range1y: '1 Year',
    loginCount: 'Logins',
    empty: 'No Data',
  },
  browser: {
    title: 'Browser Distribution',
    empty: 'No Data',
  },
  health: {
    title: 'System Health',
    series: 'System Logs',
    normal: 'Normal',
    abnormal: 'Abnormal',
    empty: 'No Data',
  },
  systemInfo: {
    title: 'System Info',
    loginIp: 'Login IP',
    loginTime: 'Login Time',
    systemName: 'System Name',
    systemVersion: 'Version',
    runtimeEnv: 'Runtime',
    database: 'Database',
    diskUsage: 'Disk Usage',
    currentDisk: 'Current Disk',
  },
  updateLog: {
    title: 'Update Log',
    items: {
      dashboard: {
        title: 'Real Dashboard Data',
        desc: 'Stat cards, login trend, browser distribution, system health and runtime now read from backend statistics APIs; demo placeholders removed.',
      },
      scheduled: {
        title: 'Scheduled Job Expansion',
        desc: 'Log cleanup and expired token cleanup are now configurable (interval/cron/switch driven by appsettings); added a standalone statistics module.',
      },
      settings: {
        title: 'Settings Refactor',
        desc: 'Fully dynamic configuration: account settings aggregate registration & security policies; site SEO and storage switch hints optimized; login lockout strategy configurable via admin.',
      },
      frontend: {
        title: 'Frontend Polish (Batch 1)',
        desc: 'Brand icons, permission texts and list layouts unified; added a generic tree select component; fixed event bus idempotency.',
      },
      database: {
        title: 'Database & Architecture Converge',
        desc: 'Unified DefaultConnection single-database deployment; removed Autofac dependency and landed the event bus infrastructure.',
      },
      security: {
        title: 'Security & Deployment Hardening',
        desc: 'Upgraded NPOI to fix dependency vulnerabilities; frontend/backend Docker builds connected; docs site build gate fixed.',
      },
    },
  },
}
