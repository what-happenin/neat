<script setup lang="ts">
import type { TaskHistoryItem } from '../data'
/**
 * 单个任务的执行日志 / 报错信息抽屉（原型）。
 * 展示该任务最近执行记录 + 日志片段 + 失败异常堆栈。
 */
import { computed } from 'vue'
import { formatDuration, historyStatusMap } from '../data'

const props = defineProps<{
  visible: boolean
  taskName: string
  taskId: string
  history: TaskHistoryItem[]
}>()

const emit = defineEmits<{
  (e: 'update:visible', v: boolean): void
}>()

/** 抽屉最多展示的执行记录条数 */
const MAX_LOG_ITEMS = 15

const taskHistory = computed(() => {
  const all = props.history.filter(h => h.taskId === props.taskId)
  // 高频任务近 30 天可能产生成百上千条记录，只展示最近 N 条避免刷屏
  return all.slice(-MAX_LOG_ITEMS).reverse()
})
</script>

<template>
  <el-drawer
    :model-value="visible"
    :title="`执行日志：${taskName}`"
    size="640px"
    class="log-drawer"
    @update:model-value="(v: boolean) => emit('update:visible', v)"
  >
    <!-- 内容区用 el-scrollbar 接管滚动，滚动条样式与系统统一 -->
    <el-scrollbar class="log-scroll">
      <div v-if="taskHistory.length === 0" class="empty">
        该任务暂无执行记录
      </div>

      <template v-else>
        <div v-for="item in taskHistory" :key="item.id" class="log-block">
          <div class="log-head">
            <span class="run-at">{{ item.runAt }}</span>
            <el-tag :type="historyStatusMap[item.status].type" size="small">
              {{ historyStatusMap[item.status].label }}
            </el-tag>
            <span class="duration">{{ formatDuration(item.durationMs ?? 0) }}</span>
          </div>

          <template v-if="item.status === 'failed' && item.exception">
            <el-alert class="error-banner" type="error" :closable="false" show-icon title="执行失败">
              <template #default>
                <pre class="exception">{{ item.exception }}</pre>
              </template>
            </el-alert>
          </template>
          <el-divider v-if="taskHistory.length > 1" />
        </div>
      </template>
    </el-scrollbar>

    <!-- 抽屉底部操作区：关闭按钮（右下角） -->
    <template #footer>
      <div class="drawer-footer">
        <el-button type="primary" plain @click="emit('update:visible', false)">
          关 闭
        </el-button>
      </div>
    </template>
  </el-drawer>
</template>

<style scoped lang="scss">
.log-drawer {
  // body 改为纵向 flex：内容区交给内部 el-scrollbar 接管滚动
  :deep(.el-drawer__body) {
    display: flex;
    flex-direction: column;
    padding: 16px 20px 0;
    overflow: hidden;
  }
}

.log-scroll {
  flex: 1;
  min-height: 0;

  // 底部留白给 footer 与内容分隔
  :deep(.el-scrollbar__view) {
    padding-bottom: 12px;
  }
}

.empty {
  color: var(--el-text-color-secondary);
  text-align: center;
  margin: 40px 0;
}

.drawer-footer {
  display: flex;
  justify-content: flex-end;
}

.log-block { margin-bottom: 8px; }

.log-head {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-bottom: 8px;

  .run-at {
    font-size: 13px;
    font-weight: 600;
  }
  .duration {
    margin-left: auto;
    font-size: 12px;
    color: var(--el-text-color-secondary);
  }
}

.error-banner {
  margin-bottom: 8px;

  .exception {
    margin: 4px 0 0;
    font-family: ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, monospace;
    font-size: 12px;
    line-height: 1.6;
    white-space: pre-wrap;
    word-break: break-all;
  }
}
</style>
