<script setup lang="ts">
import type { AiModuleItem, AiRoadmapItem, AiStatItem } from '../data'

defineProps<{
  stats: AiStatItem[]
  modules: AiModuleItem[]
  roadmap: AiRoadmapItem[]
}>()

const emit = defineEmits<{
  openModule: [key: string]
}>()
</script>

<template>
  <div class="overview">
    <el-card shadow="never" class="hero-card">
      <div class="hero-header">
        <div>
          <div class="hero-title">
            AI 工作台
          </div>
          <div class="hero-desc">
            这次先把 AI 模块做成适合 `neat` 后台的统一工作台：一个入口，承接对话、生图、提示词和知识库原型，
            等后端资产管理能力成熟后，再自然拆成独立菜单。
          </div>
        </div>
        <div class="hero-actions">
          <el-button type="primary" @click="emit('openModule', 'chat')">
            进入 AI 对话
          </el-button>
          <el-button plain @click="emit('openModule', 'prompts')">
            查看提示词库
          </el-button>
        </div>
      </div>
    </el-card>

    <el-row :gutter="16" class="stat-row">
      <el-col v-for="item in stats" :key="item.label" :xs="24" :sm="12" :xl="6">
        <el-card shadow="never" class="stat-card">
          <div class="stat-label">
            {{ item.label }}
          </div>
          <div class="stat-value">
            {{ item.value }}
          </div>
          <div class="stat-tip">
            {{ item.tip }}
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-card shadow="never" class="menu-card">
      <template #header>
        <div class="section-title">
          建议的 AI 功能结构
        </div>
      </template>

      <el-row :gutter="16">
        <el-col v-for="item in modules.filter(module => String(module.key) !== 'overview')" :key="item.key" :xs="24" :md="12" :xl="8">
          <div class="module-card">
            <div class="module-title">
              {{ item.title }}
            </div>
            <div class="module-desc">
              {{ item.subtitle }}
            </div>
            <div class="module-next">
              {{ item.nextMenu }}
            </div>
            <el-button text type="primary" @click="emit('openModule', item.key)">
              查看原型
            </el-button>
          </div>
        </el-col>
      </el-row>
    </el-card>

    <el-card shadow="never" class="roadmap-card">
      <template #header>
        <div class="section-title">
          分阶段落地建议
        </div>
      </template>

      <div class="roadmap-list">
        <div v-for="item in roadmap" :key="item.phase" class="roadmap-item">
          <div class="roadmap-phase">
            {{ item.phase }}
          </div>
          <div class="roadmap-body">
            <div class="roadmap-title">
              {{ item.title }}
            </div>
            <div class="roadmap-summary">
              {{ item.summary }}
            </div>
            <div class="roadmap-tags">
              <el-tag v-for="tag in item.deliverables" :key="tag" size="small" effect="plain">
                {{ tag }}
              </el-tag>
            </div>
          </div>
        </div>
      </div>
    </el-card>
  </div>
</template>

<style scoped lang="scss">
.overview {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.hero-card,
.stat-card,
.menu-card,
.roadmap-card {
  border-radius: 12px;
}

.hero-header {
  display: flex;
  justify-content: space-between;
  gap: 20px;
  align-items: flex-start;
}

.hero-title,
.section-title,
.module-title,
.roadmap-title {
  font-size: 18px;
  font-weight: 600;
  color: var(--el-text-color-primary);
}

.hero-desc,
.stat-label,
.stat-tip,
.module-desc,
.module-next,
.roadmap-summary {
  font-size: 14px;
  line-height: 1.75;
  color: var(--el-text-color-secondary);
}

.hero-actions {
  display: flex;
  gap: 12px;
  flex-shrink: 0;
}

.stat-row {
  margin: 0;
}

.stat-value {
  margin: 10px 0 6px;
  font-size: 28px;
  font-weight: 700;
  color: var(--el-color-primary);
}

.module-card {
  height: 100%;
  padding: 16px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 12px;
  background: var(--el-fill-color-blank);
}

.module-desc,
.module-next {
  margin-top: 8px;
}

.roadmap-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.roadmap-item {
  display: flex;
  gap: 16px;
  padding: 16px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 12px;
}

.roadmap-phase {
  min-width: 44px;
  height: 44px;
  border-radius: 12px;
  background: var(--el-color-primary-light-9);
  color: var(--el-color-primary);
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 700;
}

.roadmap-tags {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-top: 10px;
}

@media only screen and (max-width: 768px) {
  .hero-header,
  .hero-actions,
  .roadmap-item {
    flex-direction: column;
  }
}
</style>
