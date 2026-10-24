<!--
  StatCard.vue
  功能：统计卡片组件，用于展示单个核心指标。
  包含：
  - 图标展示 (支持动态颜色)
  - 标题、数值、单位展示
-->
<script setup lang="ts">
/** StatCard 属性 */
interface StatCardProps {
  /** 标题 */
  title?: string
  /** 数值 */
  value?: string | number
  /** 单位 */
  unit?: string
  /** 图标组件名（Element Plus 图标） */
  icon: string
  /** 图标底色（支持 CSS 变量） */
  color?: string
}

withDefaults(defineProps<StatCardProps>(), {
  color: 'var(--el-color-primary)',
})
</script>

<template>
  <el-card shadow="hover" class="stat-card" :body-style="{ padding: '15px 20px' }">
    <div class="stat-content">
      <div class="stat-icon" :style="{ backgroundColor: color, color: '#fff' }">
        <el-icon :size="24">
          <component :is="icon" />
        </el-icon>
      </div>
      <div class="stat-info">
        <div class="stat-title">
          {{ title }}
        </div>
        <div class="stat-value">
          <span class="num">{{ value }}</span>
          <span v-if="unit" class="unit">{{ unit }}</span>
        </div>
      </div>
    </div>
  </el-card>
</template>

<style scoped>
.stat-card {
  height: 100%;
  display: flex;
  flex-direction: column;
  justify-content: center;
}
.stat-content {
  display: flex;
  align-items: center;
}
.stat-icon {
  width: 48px;
  height: 48px;
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-right: 16px;
  /* Support CSS variables for background */
}
.stat-info {
  flex: 1;
}
.stat-title {
  font-size: 14px;
  color: var(--el-text-color-secondary);
  margin-bottom: 4px;
}
.stat-value {
  font-size: 24px;
  font-weight: bold;
  color: var(--el-text-color-primary);
}
.unit {
  font-size: 12px;
  color: var(--el-text-color-secondary);
  margin-left: 4px;
  font-weight: normal;
}
</style>
