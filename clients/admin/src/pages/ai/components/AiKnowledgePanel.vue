<script setup lang="ts">
import type { AiKnowledgeItem } from '../data'
import { computed, ref } from 'vue'

const props = defineProps<{
  items: AiKnowledgeItem[]
}>()

const keyword = ref('')

const filteredItems = computed(() => {
  const text = keyword.value.trim().toLowerCase()
  if (!text)
    return props.items

  return props.items.filter(item =>
    item.title.toLowerCase().includes(text)
    || item.summary.toLowerCase().includes(text)
    || item.tags.some(tag => tag.toLowerCase().includes(text)),
  )
})

const statusMap: Record<AiKnowledgeItem['status'], { label: string, type: 'success' | 'warning' | 'info' }> = {
  connected: { label: '已接入', type: 'success' },
  draft: { label: '待整理', type: 'warning' },
  planned: { label: '待规划', type: 'info' },
}
</script>

<template>
  <div class="knowledge-panel">
    <el-card shadow="never" class="header-card">
      <div class="header-row">
        <div>
          <div class="section-title">
            知识库原型
          </div>
          <div class="section-desc">
            `neat` 这类管理端最需要的是“拿你自己的规则和文档回答问题”，所以知识库应当是 AI 模块的必备菜单之一。
          </div>
        </div>
        <el-input v-model="keyword" clearable placeholder="筛选知识条目" class="search-input" />
      </div>
    </el-card>

    <div class="knowledge-list">
      <el-card v-for="item in filteredItems" :key="item.id" shadow="never" class="knowledge-item">
        <div class="knowledge-head">
          <div>
            <div class="item-title">
              {{ item.title }}
            </div>
            <div class="item-desc">
              {{ item.summary }}
            </div>
          </div>
          <el-tag :type="statusMap[item.status].type" effect="light">
            {{ statusMap[item.status].label }}
          </el-tag>
        </div>

        <div class="meta-grid">
          <div class="meta-item">
            <span class="meta-label">资料类型</span>
            <span>{{ item.type }}</span>
          </div>
          <div class="meta-item">
            <span class="meta-label">最近状态</span>
            <span>{{ item.updatedAt }}</span>
          </div>
        </div>

        <div class="tag-list">
          <el-tag v-for="tag in item.tags" :key="tag" size="small" effect="plain">
            {{ tag }}
          </el-tag>
        </div>
      </el-card>
    </div>
  </div>
</template>

<style scoped lang="scss">
.knowledge-panel,
.knowledge-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.header-card,
.knowledge-item {
  border-radius: 12px;
}

.header-row {
  display: flex;
  justify-content: space-between;
  gap: 16px;
  align-items: center;
}

.section-title,
.item-title {
  font-size: 16px;
  font-weight: 600;
  color: var(--el-text-color-primary);
}

.section-desc,
.item-desc,
.meta-item {
  margin-top: 6px;
  font-size: 13px;
  line-height: 1.7;
  color: var(--el-text-color-secondary);
}

.search-input {
  width: 260px;
  flex-shrink: 0;
}

.knowledge-head {
  display: flex;
  justify-content: space-between;
  gap: 16px;
  align-items: flex-start;
}

.meta-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 12px;
  margin-top: 12px;
}

.meta-item {
  margin-top: 0;
  padding: 12px;
  border-radius: 10px;
  background: var(--el-fill-color-light);
}

.meta-label {
  display: block;
  margin-bottom: 4px;
  color: var(--el-text-color-primary);
  font-weight: 500;
}

.tag-list {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-top: 12px;
}

@media only screen and (max-width: 768px) {
  .header-row,
  .knowledge-head {
    flex-direction: column;
  }

  .search-input {
    width: 100%;
  }

  .meta-grid {
    grid-template-columns: 1fr;
  }
}
</style>
