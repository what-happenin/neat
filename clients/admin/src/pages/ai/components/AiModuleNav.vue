<script setup lang="ts">
import type { AiModuleItem, AiModuleKey } from '../data'

const props = defineProps<{
  items: AiModuleItem[]
  activeKey: string
}>()

const emit = defineEmits<{
  select: [key: AiModuleKey]
}>()

const statusMap: Record<AiModuleItem['status'], { label: string, type: '' | 'success' | 'warning' | 'info' }> = {
  available: { label: '已可用', type: 'success' },
  prototype: { label: '原型中', type: 'warning' },
  planned: { label: '规划中', type: 'info' },
}

function selectModule(key: AiModuleKey) {
  emit('select', key)
}
</script>

<template>
  <div class="module-nav">
    <el-card shadow="never" class="nav-card">
      <template #header>
        <div class="card-title">
          <span>AI 功能</span>
          <el-tag type="primary" effect="light">
            可扩展
          </el-tag>
        </div>
      </template>

      <div class="nav-list">
        <button
          v-for="item in props.items"
          :key="item.key"
          type="button"
          class="nav-item"
          :class="{ 'is-active': item.key === props.activeKey }"
          @click="selectModule(item.key)"
        >
          <div class="nav-head">
            <span class="nav-title">{{ item.title }}</span>
            <el-tag size="small" effect="light" :type="statusMap[item.status].type">
              {{ statusMap[item.status].label }}
            </el-tag>
          </div>
          <div class="nav-subtitle">
            {{ item.subtitle }}
          </div>
          <div class="nav-footer">
            {{ item.nextMenu }}
          </div>
        </button>
      </div>
    </el-card>

    <el-card shadow="never" class="tip-card">
      <div class="tip-title">
        本期边界
      </div>
      <ul class="tip-list">
        <li>先看 AI 对话界面效果。</li>
        <li>提示词库、知识库先留扩展入口。</li>
        <li>后端接口与菜单 Seeder 暂不改。</li>
      </ul>
    </el-card>
  </div>
</template>

<style scoped lang="scss">
.module-nav {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.nav-card,
.tip-card {
  border-radius: 12px;
}

.card-title {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
}

.nav-list {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.nav-item {
  width: 100%;
  padding: 14px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 12px;
  background: var(--el-fill-color-blank);
  text-align: left;
  cursor: pointer;
  transition: all 0.2s ease;

  &:hover {
    border-color: var(--el-color-primary-light-5);
    transform: translateY(-1px);
  }

  &.is-active {
    border-color: var(--el-color-primary);
    background: var(--el-color-primary-light-9);
    box-shadow: 0 0 0 1px var(--el-color-primary-light-5) inset;
  }
}

.nav-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 8px;
}

.nav-title,
.tip-title {
  font-size: 15px;
  font-weight: 600;
  color: var(--el-text-color-primary);
}

.nav-subtitle,
.nav-footer,
.tip-list {
  font-size: 13px;
  line-height: 1.7;
  color: var(--el-text-color-secondary);
}

.nav-footer {
  margin-top: 8px;
}

.tip-list {
  margin: 10px 0 0;
  padding-left: 18px;
}
</style>
