<script setup lang="ts">
import type { AiRoadmapItem } from '../data'

defineProps<{
  roadmap: AiRoadmapItem[]
}>()
</script>

<template>
  <el-card shadow="never" class="roadmap-card">
    <template #header>
      <div class="header-row">
        <div>
          <div class="section-title">
            接入规划
          </div>
          <div class="section-desc">
            先把“对管理员真正有价值”的能力做出来，再逐步补模型、工具和资产管理，不在 0.2.0 阶段一次堆满。
          </div>
        </div>
        <el-tag type="info" effect="light">
          方案视图
        </el-tag>
      </div>
    </template>

    <el-timeline>
      <el-timeline-item
        v-for="item in roadmap"
        :key="item.phase"
        :timestamp="item.phase"
        placement="top"
        type="primary"
      >
        <div class="timeline-title">
          {{ item.title }}
        </div>
        <div class="timeline-desc">
          {{ item.summary }}
        </div>
        <div class="tag-list">
          <el-tag v-for="tag in item.deliverables" :key="tag" size="small" effect="plain">
            {{ tag }}
          </el-tag>
        </div>
      </el-timeline-item>
    </el-timeline>
  </el-card>
</template>

<style scoped lang="scss">
.roadmap-card {
  border-radius: 12px;
}

.header-row {
  display: flex;
  justify-content: space-between;
  gap: 16px;
  align-items: flex-start;
}

.section-title,
.timeline-title {
  font-size: 16px;
  font-weight: 600;
  color: var(--el-text-color-primary);
}

.section-desc,
.timeline-desc {
  margin-top: 6px;
  font-size: 13px;
  line-height: 1.7;
  color: var(--el-text-color-secondary);
}

.tag-list {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-top: 10px;
}

@media only screen and (max-width: 768px) {
  .header-row {
    flex-direction: column;
  }
}
</style>
