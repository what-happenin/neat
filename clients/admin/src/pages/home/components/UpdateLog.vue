<!--
  UpdateLog.vue
  功能：系统更新日志组件（手动维护静态数据）。
  包含：
  - 时间轴展示 (Timeline)
  - 版本号（与 git 标签同步）与更新内容
-->
<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'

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

const { t } = useI18n()

/** 更新日志（时间倒序，来源：近期 git 提交历史总结；文案走 i18n 词条，随语言切换） */
const updateLogs = computed<UpdateLogItem[]>(() => [
  {
    time: '2026-10-14',
    title: t('home.updateLog.items.dashboard.title'),
    desc: t('home.updateLog.items.dashboard.desc'),
  },
  {
    time: '2026-10-14',
    title: t('home.updateLog.items.scheduled.title'),
    desc: t('home.updateLog.items.scheduled.desc'),
  },
  {
    time: '2026-10-13',
    title: t('home.updateLog.items.settings.title'),
    desc: t('home.updateLog.items.settings.desc'),
  },
  {
    time: '2026-10-13',
    title: t('home.updateLog.items.frontend.title'),
    desc: t('home.updateLog.items.frontend.desc'),
  },
  {
    time: '2026-10-12',
    title: t('home.updateLog.items.database.title'),
    desc: t('home.updateLog.items.database.desc'),
  },
  {
    time: '2026-10-11',
    title: t('home.updateLog.items.security.title'),
    desc: t('home.updateLog.items.security.desc'),
  },
])
</script>

<template>
  <el-card shadow="hover" class="update-log-card" :body-style="{ padding: '10px 20px', height: 'calc(100% - 45px)' }">
    <template #header>
      <div class="card-header">
        <span>{{ $t('home.updateLog.title') }}</span>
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
