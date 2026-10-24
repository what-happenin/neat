<!--
  UpdateLog.vue
  功能：系统更新日志组件（手动维护静态数据）。
  包含：
  - 时间轴展示 (Timeline)
  - 版本号（与 git 标签同步）与更新内容
-->
<script setup lang="ts">
/**
 * 更新日志条目结构。
 * 当前为手动维护的静态数据（来源：git 提交历史总结），便于后续接入接口时复用。
 */
export interface UpdateLogItem {
  time: string
  title: string
  desc: string
}

/** 版本号由 dashboard.vue 从 environment 接口取 appVersion 后传入（与 SystemInfo 卡片同源） */
withDefaults(defineProps<{
  version?: string
}>(), {
  version: '--',
})

/** 更新日志（时间倒序，来源：近期 git 提交历史总结） */
const updateLogs: UpdateLogItem[] = [
  {
    time: '2026-10-14',
    title: '首页仪表盘真实数据',
    desc: '顶部统计卡、登录趋势、浏览器分布、系统健康度、运行环境接入后端统计接口，去除演示占位数据。',
  },
  {
    time: '2026-10-14',
    title: '定时任务扩展',
    desc: '日志清理与过期刷新令牌清理支持配置化（周期/Cron/开关由 appsettings 驱动），新增独立统计模块。',
  },
  {
    time: '2026-10-13',
    title: '系统设置重构',
    desc: '配置全面动态化：账号设置聚合注册与安全策略，站点 SEO、存储切换提示优化，登录锁定策略可后台配置。',
  },
  {
    time: '2026-10-13',
    title: '前端打磨第一批',
    desc: '品牌图标、权限文案、列表排版统一，新增通用树选择组件，事件总线幂等修复。',
  },
  {
    time: '2026-10-12',
    title: '数据库与架构收敛',
    desc: '数据库连接统一 DefaultConnection 单库部署；移除 Autofac 依赖，落地事件总线基础架构。',
  },
  {
    time: '2026-10-11',
    title: '安全与部署加固',
    desc: '升级 NPOI 修复依赖漏洞；前端/后端 Docker 构建打通，文档站点构建门禁修复。',
  },
]
</script>

<template>
  <el-card shadow="hover" class="update-log-card" :body-style="{ padding: '10px 20px', height: 'calc(100% - 45px)' }">
    <template #header>
      <div class="card-header">
        <span>更新日志</span>
        <el-tag size="small" effect="plain">
          {{ version }}
        </el-tag>
      </div>
    </template>
    <el-scrollbar>
      <el-timeline style="padding-top: 10px;">
        <el-timeline-item
          v-for="(log, index) in updateLogs"
          :key="log.time"
          :timestamp="log.time"
          placement="top"
          :type="index === 0 ? 'primary' : ''"
          :hollow="index === 0"
        >
          <h4>
            {{ log.title }}
          </h4>
          <p class="log-desc">
            {{ log.desc }}
          </p>
        </el-timeline-item>
      </el-timeline>
    </el-scrollbar>
  </el-card>
</template>

<style scoped>
.update-log-card {
  height: 100%;
  display: flex;
  flex-direction: column;
}
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.log-desc {
  font-size: 13px;
  color: var(--el-text-color-secondary);
  margin-top: 4px;
}
:deep(.el-card__header) {
    padding: 10px 15px;
    border-bottom: 1px solid var(--el-border-color-light);
}
:deep(.el-card__body) {
    flex: 1;
    overflow: hidden;
}
</style>
