<script setup lang="ts">
import type { ChatSession } from '../composables/useAiChat'
import { Delete, Plus } from '@element-plus/icons-vue'
import { computed, ref } from 'vue'

/**
 * 会话侧栏：新建 / 搜索 / 会话列表（标题 + 消息数）/ 删除。
 * 状态均由父组件经 useAiChat 统一持有，本组件只做展示与事件转发。
 */
const props = defineProps<{
  sessions: ChatSession[]
  activeId: string
}>()

const emit = defineEmits<{
  (e: 'create'): void
  (e: 'select', id: string): void
  (e: 'remove', id: string): void
}>()

/** 会话标题搜索词 */
const keyword = ref('')

/** 按标题过滤会话列表 */
const filteredSessions = computed(() =>
  props.sessions.filter(session => session.title.toLowerCase().includes(keyword.value.trim().toLowerCase())),
)

/** 时间显示：今天显示时分，否则显示月日 */
function formatTime(timestamp: number): string {
  const date = new Date(timestamp)
  const today = new Date()
  const sameDay = date.toDateString() === today.toDateString()
  const mmdd = `${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`
  const hm = `${String(date.getHours()).padStart(2, '0')}:${String(date.getMinutes()).padStart(2, '0')}`
  return sameDay ? hm : mmdd
}
</script>

<template>
  <div class="chat-sidebar">
    <div class="sidebar-header">
      <span class="sidebar-title">会话</span>
      <el-button type="primary" size="small" :icon="Plus" @click="emit('create')">
        新建对话
      </el-button>
    </div>

    <el-input v-model="keyword" placeholder="搜索会话标题" size="small" clearable class="search-input" />

    <div class="session-list">
      <div
        v-for="session in filteredSessions"
        :key="session.id"
        class="session-item"
        :class="{ 'is-active': session.id === activeId }"
        @click="emit('select', session.id)"
      >
        <div class="session-info">
          <span class="session-title">{{ session.title }}</span>
          <span class="session-meta">{{ session.messages.filter(m => m.role === 'user').length }} 条 · {{ formatTime(session.createdAt) }}</span>
        </div>
        <el-icon class="session-delete" title="删除会话" @click.stop="emit('remove', session.id)">
          <Delete />
        </el-icon>
      </div>

      <div v-if="filteredSessions.length === 0" class="session-empty">
        {{ keyword ? '没有匹配的会话' : '还没有会话，点击上方按钮新建' }}
      </div>
    </div>
  </div>
</template>

<style scoped lang="scss">
.chat-sidebar {
  display: flex;
  flex-direction: column;
  height: 100%;
  border-right: 1px solid var(--el-border-color-light);
  background: var(--el-bg-color);
}

.sidebar-header {
  display: flex;
  flex-direction: column;
  gap: 10px;
  padding: 14px 12px 10px;

  :deep(.el-button) {
    width: 100%;
    margin-left: 0;
    border-radius: 8px;
  }
}

.sidebar-title {
  font-size: 15px;
  font-weight: 600;
  color: var(--el-text-color-primary);
}

.search-input {
  padding: 0 12px 10px;
}

.session-list {
  flex: 1;
  min-height: 0;
  overflow-y: auto;
  padding: 0 8px 8px;
}

.session-item {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 6px;
  padding: 10px;
  margin-bottom: 4px;
  border-radius: 6px;
  cursor: pointer;
  transition: background-color 0.2s;

  &:hover {
    background: var(--el-fill-color-light);
    .session-delete {
      visibility: visible;
    }
  }

  &.is-active {
    background: var(--el-color-primary-light-9);
  }
}

.session-info {
  display: flex;
  flex-direction: column;
  gap: 2px;
  min-width: 0;
}

.session-title {
  font-size: 13px;
  color: var(--el-text-color-primary);
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.session-meta {
  font-size: 12px;
  color: var(--el-text-color-secondary);
}

.session-delete {
  flex-shrink: 0;
  visibility: hidden;
  color: var(--el-text-color-secondary);
  cursor: pointer;

  &:hover {
    color: var(--el-color-danger);
  }
}

.session-empty {
  padding: 24px 0;
  text-align: center;
  font-size: 13px;
  color: var(--el-text-color-secondary);
}
</style>
