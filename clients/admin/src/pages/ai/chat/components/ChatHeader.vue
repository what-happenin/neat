<script setup lang="ts">
import { Delete } from '@element-plus/icons-vue'
import { ElMessageBox } from 'element-plus'

/**
 * 聊天区头部：当前会话标题 + 消息数 + 清空会话。
 * 清空仅清消息不删会话（保留侧栏条目）。
 */
defineProps<{
  title: string
  messageCount: number
}>()

const emit = defineEmits<{
  (e: 'clear'): void
}>()

/** 二次确认后清空消息 */
async function handleClear() {
  await ElMessageBox.confirm('清空后当前会话的对话记录将被移除，确定继续吗？', '清空会话', {
    type: 'warning',
    confirmButtonText: '清空',
    cancelButtonText: '取消',
  })
  emit('clear')
}
</script>

<template>
  <div class="chat-header">
    <div class="header-info">
      <span class="header-title">{{ title }}</span>
      <span class="header-count">{{ messageCount }} 条消息</span>
    </div>
    <el-button text :icon="Delete" @click="handleClear">
      清空会话
    </el-button>
  </div>
</template>

<style scoped lang="scss">
.chat-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 54px;
  padding: 0 18px;
  border-bottom: 1px solid var(--el-border-color-light);
}

.header-info {
  display: flex;
  align-items: baseline;
  gap: 10px;
  min-width: 0;
}

.header-title {
  font-size: 16px;
  font-weight: 600;
  color: var(--el-text-color-primary);
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.header-count {
  flex-shrink: 0;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}

:deep(.el-button) {
  &:hover {
    color: var(--el-color-danger);
  }
}
</style>
