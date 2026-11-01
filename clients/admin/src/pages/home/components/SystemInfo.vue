<!--
  SystemInfo.vue
  功能：系统信息展示卡片（真实数据：用户登录信息 + 站点配置 + 运行环境）
  - 登录 IP / 登录时间（user，缺省显示 --）
  - 系统名称（config，缺省显示 --）
  - 系统版本 / 运行环境 / 数据库 / 磁盘使用率（environment，取不到显示 --）
  - 滚动条用 el-scrollbar，与 UpdateLog 卡片样式一致
-->
<script setup lang="ts">
import type { DashboardConfig, DashboardUser } from '../dashboard.vue'
import type { SystemEnvironmentDto } from '@/api/generated/system'
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'

const props = withDefaults(defineProps<{
  user?: DashboardUser
  config?: DashboardConfig
  /** 运行环境信息（来自 environment 接口，允许缺失） */
  environment?: SystemEnvironmentDto
}>(), {
  user: () => ({}),
  config: () => ({}),
  environment: () => ({}),
})

const { t } = useI18n()

/** 运行环境描述：runtime 与 OS 拼接，缺段自动过滤，避免出现 "xx / undefined" */
const environmentText = computed(() => {
  const parts = [props.environment?.runtime, props.environment?.osDescription].filter(Boolean) as string[]
  return parts.length > 0 ? parts.join(' / ') : '--'
})

/** 磁盘使用描述：盘符 + 百分比，缺段兜底 */
const diskLabel = computed(() => {
  const name = props.environment?.diskName
  return name ? `${name}` : t('home.systemInfo.currentDisk')
})
</script>

<template>
  <el-card shadow="hover" class="system-info-card" :body-style="{ padding: '0', height: 'calc(100% - 45px)', overflow: 'hidden' }">
    <template #header>
      <div class="card-header">
        <span>{{ $t('home.systemInfo.title') }}</span>
      </div>
    </template>
    <el-scrollbar>
      <div class="info-content">
        <el-descriptions :column="1" border size="small">
          <el-descriptions-item :label="$t('home.systemInfo.loginIp')">
            {{ user.lastLoginIp || '--' }}
          </el-descriptions-item>
          <el-descriptions-item :label="$t('home.systemInfo.loginTime')">
            {{ user.lastLoginTime || '--' }}
          </el-descriptions-item>
          <el-descriptions-item :label="$t('home.systemInfo.systemName')">
            {{ config.webName || '--' }}
          </el-descriptions-item>
          <el-descriptions-item :label="$t('home.systemInfo.systemVersion')">
            {{ environment.appVersion || '--' }}
          </el-descriptions-item>
          <el-descriptions-item :label="$t('home.systemInfo.runtimeEnv')">
            {{ environmentText }}
          </el-descriptions-item>
          <el-descriptions-item :label="$t('home.systemInfo.database')">
            {{ environment.databaseType || '--' }}
          </el-descriptions-item>
          <el-descriptions-item :label="`${diskLabel} ${$t('home.systemInfo.diskUsage')}`">
            <el-progress
              v-if="environment.diskUsedPercent != null"
              :percentage="environment.diskUsedPercent"
              :stroke-width="15"
              :text-inside="true"
            />
            <span v-else>--</span>
          </el-descriptions-item>
        </el-descriptions>
      </div>
    </el-scrollbar>
  </el-card>
</template>

<style scoped>
.system-info-card {
  height: 100%;
  display: flex;
  flex-direction: column;
}
.info-content {
  padding: 15px 20px;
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
