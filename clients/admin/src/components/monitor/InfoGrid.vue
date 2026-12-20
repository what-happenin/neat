<script setup lang="ts">
/**
 * 信息网格：label 浅灰小字 + 数字粗体醒目（小卡片式）。
 * 纯展示组件：数据在父组件派生为 { label, value }[]，此处只渲染。
 * columns：列数（默认 4，用于整行铺满；右侧窄栏可传 2）。
 */
export interface InfoGridItem {
  label: string
  value: string
}

withDefaults(defineProps<{ items: InfoGridItem[], columns?: number }>(), { columns: 4 })
</script>

<template>
  <div class="info-grid" :style="{ gridTemplateColumns: `repeat(${columns}, 1fr)` }">
    <div v-for="item in items" :key="item.label" class="info-card">
      <span class="info-card__label">{{ item.label }}</span>
      <span class="info-card__value">{{ item.value }}</span>
    </div>
  </div>
</template>

<style scoped>
.info-grid { display: grid; column-gap: 8px; row-gap: 8px; }
.info-card { display: flex; flex-direction: column; align-items: center; justify-content: center; gap: 2px; padding: 10px 4px; background: #f5f7fa; border-radius: 4px; text-align: center; }
.info-card__label { font-size: 12px; color: #909399; line-height: 1.4; width: 100%; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.info-card__value { font-size: 16px; font-weight: 600; color: #303133; line-height: 1.4; font-variant-numeric: tabular-nums; max-width: 100%; word-break: break-all; }
@media (max-width: 992px) {
  .info-grid { grid-template-columns: repeat(2, 1fr) !important; }
}
</style>
