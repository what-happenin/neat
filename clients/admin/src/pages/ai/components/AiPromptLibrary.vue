<script setup lang="ts">
import type { AiPromptTemplateItem } from '../data'

defineProps<{
  templates: AiPromptTemplateItem[]
}>()

const emit = defineEmits<{
  useTemplate: [template: AiPromptTemplateItem]
}>()
</script>

<template>
  <el-card shadow="never" class="prompt-card">
    <template #header>
      <div class="header-row">
        <div>
          <div class="section-title">
            提示词库原型
          </div>
          <div class="section-desc">
            先把高频场景沉淀为模板。后续真正落地时，再补版本、状态、权限和分类管理。
          </div>
        </div>
        <el-tag type="warning" effect="light">
          本期仅前端原型
        </el-tag>
      </div>
    </template>

    <div class="prompt-list">
      <div v-for="item in templates" :key="item.id" class="prompt-item">
        <div class="prompt-head">
          <div>
            <div class="prompt-title">
              {{ item.title }}
            </div>
            <div class="prompt-scene">
              {{ item.scene }}
            </div>
          </div>
          <el-button type="primary" plain @click="emit('useTemplate', item)">
            带入对话
          </el-button>
        </div>

        <div class="prompt-content">
          {{ item.content }}
        </div>

        <div class="prompt-meta">
          <div class="meta-line">
            <span class="meta-label">标签</span>
            <el-tag v-for="tag in item.tags" :key="tag" size="small" effect="plain">
              {{ tag }}
            </el-tag>
          </div>
          <div class="meta-line">
            <span class="meta-label">建议变量</span>
            <el-tag v-for="variable in item.variables" :key="variable" size="small" type="success" effect="light">
              {{ variable }}
            </el-tag>
          </div>
        </div>
      </div>
    </div>
  </el-card>
</template>

<style scoped lang="scss">
.prompt-card {
  border-radius: 12px;
}

.header-row,
.prompt-head {
  display: flex;
  justify-content: space-between;
  gap: 16px;
  align-items: flex-start;
}

.section-title,
.prompt-title {
  font-size: 16px;
  font-weight: 600;
  color: var(--el-text-color-primary);
}

.section-desc,
.prompt-scene {
  margin-top: 6px;
  font-size: 13px;
  line-height: 1.7;
  color: var(--el-text-color-secondary);
}

.prompt-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.prompt-item {
  padding: 16px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 12px;
  background: var(--el-fill-color-blank);
}

.prompt-content {
  margin-top: 12px;
  padding: 12px;
  border-radius: 10px;
  background: var(--el-fill-color-light);
  font-size: 14px;
  line-height: 1.8;
  color: var(--el-text-color-primary);
}

.prompt-meta {
  margin-top: 12px;
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.meta-line {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  align-items: center;
}

.meta-label {
  font-size: 13px;
  color: var(--el-text-color-secondary);
}

@media only screen and (max-width: 768px) {
  .header-row,
  .prompt-head {
    flex-direction: column;
  }
}
</style>
