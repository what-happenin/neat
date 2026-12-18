<script setup lang="ts">
import type { RecurringTask, TaskHistoryItem } from './data'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
/*
  定时任务管理页（原型·v3）。
  数据为页面内硬编码演示数据，待后端任务管理 API（api/admin/system/tasks）就绪后替换为真实请求。
  功能拆分说明：
    - 本页（list.vue）：任务列表 + 搜索筛选 + 富配置编辑 + 启停 + 单任务执行日志（含执行历史）+ 删除 + 执行统计弹框
    - 每任务的执行历史/日志统一收在「执行日志」抽屉；全局统计走「执行统计」弹框（不新开页签）
*/
import { Calendar, CircleCheck, CircleClose, Clock, CopyDocument, Delete, Document, Edit, Plus, Refresh, Timer, TrendCharts, VideoPlay } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { computed, reactive, ref } from 'vue'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import TaskEditDialog from './components/TaskEditDialog.vue'
import TaskLogDrawer from './components/TaskLogDrawer.vue'
import TaskStatsDialog from './components/TaskStatsDialog.vue'
import { collectTags, computeStats, demoHistoryItems, demoRecurringTasks, formatDuration, taskTag } from './data'

/* ---------------- 执行统计弹框 ---------------- */

const statsVisible = ref(false)

/* ---------------- 列表数据 ---------------- */

const tasks = reactive<RecurringTask[]>([...demoRecurringTasks])
const historyItems = reactive<TaskHistoryItem[]>([...demoHistoryItems])
const loading = ref(false)

/** 本地分页（原型：数据量小用前端切片；接后端后走接口分页） */
const page = ref(1)
const pageSize = ref(10)

/* ---------------- 搜索 ---------------- */

interface SearchParam {
  keyword: string
  taskId: string
  tag: string
  enabled: '' | 'true' | 'false'
  /** 日期区间（SearchForm 内置 DateRangePicker 输出，value-format 为 YYYY-MM-DD HH:mm:ss） */
  createdRange: unknown
}

const searchParam = reactive<SearchParam>({
  keyword: '',
  taskId: '',
  tag: '',
  enabled: '',
  createdRange: [],
})

const searchParamModel = computed<SearchFormModel>({
  get: () => searchParam as unknown as SearchFormModel,
  set: (v) => { Object.assign(searchParam, v) },
})

/** 分组标签选项（由任务数据动态收集，非写死映射） */
const tagOptions = computed(() => collectTags(tasks).map(t => ({ label: t, value: t })))

const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: '任务名称' },
  { prop: 'tag', type: 'select', placeholder: '分组', options: tagOptions.value },
  { prop: 'taskId', label: '任务 ID' },
  { prop: 'enabled', type: 'select', placeholder: '状态', options: [{ label: '已启用', value: 'true' }, { label: '已停用', value: 'false' }] },
  { prop: 'createdRange', type: 'date-picker', props: { type: 'datetimerange', startPlaceholder: '创建开始', endPlaceholder: '创建结束' } },
])

const filteredTasks = computed(() => tasks.filter((t) => {
  if (searchParam.keyword && !t.displayName.includes(searchParam.keyword.trim()))
    return false
  if (searchParam.tag && taskTag(t) !== searchParam.tag)
    return false
  if (searchParam.taskId && !t.id.includes(searchParam.taskId.trim()))
    return false
  if (searchParam.enabled !== '' && String(t.enabled) !== searchParam.enabled)
    return false
  // DateRangePicker 输出 Date 数组；为与 task.createdAt 字符串比较，统一转时间戳
  const range = searchParam.createdRange as unknown as Array<Date | string> | string
  const arr = Array.isArray(range) ? range : range ? String(range).split(',') : []
  if (arr.length === 2) {
    const [start, end] = arr.map(v => new Date(v as string).getTime())
    const created = new Date(t.createdAt).getTime()
    if (Number.isFinite(start) && created < start)
      return false
    if (Number.isFinite(end) && created > end)
      return false
  }
  return true
}))

/** 当前页数据（本地切片） */
const pagedTasks = computed(() => {
  const start = (page.value - 1) * pageSize.value
  return filteredTasks.value.slice(start, start + pageSize.value)
})

function resetSearch() {
  Object.assign(searchParam, { keyword: '', taskId: '', tag: '', enabled: '', createdRange: [] })
  page.value = 1
}

/* ---------------- 顶部统计 ---------------- */

const stats = computed(() => computeStats(tasks, historyItems))

/* ---------------- 行内操作 ---------------- */

// 编辑弹窗（支持新增/复制：task 为空时表示新建）
const editVisible = ref(false)
const editingTask = ref<RecurringTask | null>(null)
const editingMode = ref<'create' | 'edit' | 'copy'>('edit')

function openCreate() {
  // 说明：当前周期任务由 appsettings RecurringJobs 配置驱动，运行时「新增/复制」仅原型演示（本地内存生效）。
  // 真实持久化新增需等 T1 后端「周期配置落库 + DB 优先」改造完成后才可用。
  editingMode.value = 'create'
  editingTask.value = null
  editVisible.value = true
}

function openCopy(task: RecurringTask) {
  editingMode.value = 'copy'
  editingTask.value = {
    ...task,
    // 复制时清空运行态字段，仅保留配置
    id: '',
    displayName: `${task.displayName}（副本）`,
    enabled: false,
    runCount: 0,
    successRate: 0,
    lastError: undefined,
    lastRunAt: '',
    lastRunResult: 'none',
    nextRunAt: '--',
  }
  editVisible.value = true
}

function openEdit(task: RecurringTask) {
  editingMode.value = 'edit'
  editingTask.value = task
  editVisible.value = true
}

function onSaved(task: RecurringTask) {
  if (editingMode.value === 'create' || editingMode.value === 'copy') {
    // 复制/新增：追加到列表；若复制时未改 ID 则自动补全唯一后缀
    if (!task.id) {
      task.id = `custom:${Date.now().toString(36)}`
    }
    tasks.push(task)
  }
  else {
    const idx = tasks.findIndex(t => t.id === task.id)
    if (idx >= 0)
      tasks[idx] = task
  }
}

// 立即执行
function runNow(task: RecurringTask) {
  ElMessage.success(`已触发「${task.displayName}」立即执行（原型态仅提示）`)
}

// 单任务日志抽屉
const logDrawer = reactive<{ visible: boolean, task: RecurringTask | null }>({ visible: false, task: null })

function openLog(task: RecurringTask) {
  logDrawer.task = task
  logDrawer.visible = true
}

// 删除任务
async function removeTask(task: RecurringTask) {
  try {
    await ElMessageBox.confirm(
      `确认删除「${task.displayName}」？该操作将移除调度任务，不影响已生成的执行记录。`,
      '删除任务',
      { type: 'warning', confirmButtonText: '删除', cancelButtonText: '取消' },
    )
  }
  catch { return }
  const idx = tasks.findIndex(t => t.id === task.id)
  if (idx >= 0)
    tasks.splice(idx, 1)
  ElMessage.success(`已删除「${task.displayName}」（原型态仅本地移除，待接后端）`)
}

/* ---------------- 批量启停 ---------------- */

const selectedIds = ref<string[]>([])

function toggleAll(enable: boolean) {
  if (selectedIds.value.length === 0) {
    ElMessage.warning('请先勾选任务')
    return
  }
  tasks.forEach((t) => {
    if (selectedIds.value.includes(t.id))
      t.enabled = enable
  })
  ElMessage.success(`已批量${enable ? '启用' : '停用'} ${selectedIds.value.length} 个任务（原型态仅本地生效）`)
}

defineExpose({})
</script>

<template>
  <PageContainer>
    <!-- 顶部状态概览 -->
    <div class="stat-grid">
      <div class="stat-card">
        <div class="stat-icon is-primary">
          <el-icon><Timer /></el-icon>
        </div>
        <div class="stat-body">
          <div class="stat-num">
            {{ stats.total }}
          </div>
          <div class="stat-label">
            定时任务总数
          </div>
        </div>
      </div>
      <div class="stat-card">
        <div class="stat-icon is-success">
          <el-icon><CircleCheck /></el-icon>
        </div>
        <div class="stat-body">
          <div class="stat-num">
            {{ stats.enabled }}
          </div>
          <div class="stat-label">
            已启用
          </div>
        </div>
      </div>
      <div class="stat-card">
        <div class="stat-icon is-info">
          <el-icon><Clock /></el-icon>
        </div>
        <div class="stat-body">
          <div class="stat-num">
            {{ stats.totalRuns }}
          </div>
          <div class="stat-label">
            累计执行次数
          </div>
        </div>
      </div>
      <div class="stat-card">
        <div class="stat-icon is-warning">
          <el-icon><Calendar /></el-icon>
        </div>
        <div class="stat-body">
          <div class="stat-num">
            {{ stats.todayRuns }}
          </div>
          <div class="stat-label">
            今日执行次数
          </div>
        </div>
      </div>
      <div class="stat-card">
        <div class="stat-icon is-danger">
          <el-icon><CircleClose /></el-icon>
        </div>
        <div class="stat-body">
          <div class="stat-num">
            {{ stats.failed7d }}
          </div>
          <div class="stat-label">
            近 7 天失败次数
          </div>
        </div>
      </div>
      <div class="stat-card">
        <div class="stat-icon is-info">
          <el-icon><VideoPlay /></el-icon>
        </div>
        <div class="stat-body">
          <div class="stat-num">
            {{ formatDuration(stats.avgDurationMs) }}
          </div>
          <div class="stat-label">
            平均执行耗时
          </div>
        </div>
      </div>
    </div>

    <!-- 搜索区域 -->
    <el-card shadow="never" class="search-card">
      <SearchForm
        v-model="searchParamModel"
        :columns="searchColumns"
        @search="() => {}"
        @reset="resetSearch"
      />
    </el-card>

    <!-- 批量操作条 -->
    <div v-if="selectedIds.length > 0" class="batch-bar">
      <span class="batch-tip">
        已选 {{ selectedIds.length }} 个任务
      </span>
      <el-button size="small" type="success" plain @click="toggleAll(true)">
        批量启用
      </el-button>
      <el-button size="small" type="warning" plain @click="toggleAll(false)">
        批量停用
      </el-button>
    </div>

    <!-- 表格区域 -->
    <el-card shadow="never" class="table-card">
      <ProTable
        v-model:page="page"
        v-model:page-size="pageSize"
        :data="pagedTasks"
        :total="filteredTasks.length"
        :loading="loading"
        :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }"
        row-key="id"
        @refresh="ElMessage.success('已刷新（原型态仅提示）')"
        @selection-change="(rows: RecurringTask[]) => { selectedIds = rows.map(r => r.id) }"
      >
        <template #toolbar-right>
          <el-button type="primary" plain :icon="Plus" title="新增任务" @click="openCreate" />
          <el-button plain :icon="TrendCharts" title="执行统计" @click="statsVisible = true" />
          <el-button :icon="Refresh" title="刷新" @click="ElMessage.success('已刷新（原型态仅提示）')" />
        </template>

        <el-table-column type="selection" width="44" align="center" reserve-selection />
        <el-table-column label="任务名称" min-width="260">
          <template #default="{ row }">
            <div class="task-name-cell">
              <div class="task-title-row">
                <span class="name-text" :title="row.displayName">{{ row.displayName }}</span>
                <el-tag :type="row.enabled ? 'success' : 'info'" size="small">
                  {{ row.enabled ? '启用' : '停用' }}
                </el-tag>
                <el-tag size="small" type="info" effect="plain" class="domain-tag">
                  {{ taskTag(row) }}
                </el-tag>
              </div>
              <div class="task-id" :title="row.id">
                {{ row.id }}
              </div>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="调度周期" width="110">
          <template #default="{ row }">
            <span class="nowrap" :title="row.cron">{{ row.cron }}</span>
          </template>
        </el-table-column>
        <el-table-column label="执行次数" width="150" align="center">
          <template #default="{ row }">
            <span class="nowrap">{{ row.runCount }}</span>
            <span class="rate-text nowrap">（{{ row.successRate }}%）</span>
          </template>
        </el-table-column>
        <el-table-column label="下次执行" prop="nextRunAt" min-width="160">
          <template #default="{ row }">
            <span :class="{ 'text-muted': row.nextRunAt === '--' }" class="nowrap">{{ row.nextRunAt }}</span>
          </template>
        </el-table-column>
        <el-table-column label="创建时间" prop="createdAt" width="180">
          <template #default="{ row }">
            <span class="nowrap" :title="row.createdAt">{{ row.createdAt }}</span>
          </template>
        </el-table-column>
        <el-table-column label="上次失败原因" min-width="200" show-overflow-tooltip>
          <template #default="{ row }">
            <span v-if="row.lastError" class="exception-text">{{ row.lastError }}</span>
            <span v-else class="text-muted">--</span>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="190" fixed="right">
          <template #default="{ row }">
            <el-button
              v-if="row.enabled"
              link
              type="primary"
              size="small"
              :icon="VideoPlay"
              title="立即执行"
              @click="runNow(row)"
            />
            <el-button
              link
              type="primary"
              size="small"
              :icon="Document"
              title="执行日志"
              @click="openLog(row)"
            />
            <el-button
              link
              type="primary"
              size="small"
              :icon="CopyDocument"
              title="复制任务"
              @click="openCopy(row)"
            />
            <el-button
              link
              size="small"
              :icon="Edit"
              title="编辑配置"
              @click="openEdit(row)"
            />
            <el-button
              link
              type="danger"
              size="small"
              :icon="Delete"
              title="删除任务"
              @click="removeTask(row)"
            />
          </template>
        </el-table-column>
      </ProTable>
    </el-card>

    <!-- 配置编辑弹窗 -->
    <TaskEditDialog
      v-model:visible="editVisible"
      :task="editingTask"
      :mode="editingMode"
      @saved="onSaved"
    />

    <!-- 单任务执行日志抽屉（含该任务执行历史） -->
    <TaskLogDrawer
      v-model:visible="logDrawer.visible"
      :task-name="logDrawer.task?.displayName ?? ''"
      :task-id="logDrawer.task?.id ?? ''"
      :history="historyItems"
    />

    <!-- 执行统计弹框 -->
    <TaskStatsDialog
      v-model:visible="statsVisible"
      :history="historyItems"
      :tasks="tasks"
    />
  </PageContainer>
</template>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.stat-grid {
  display: grid;
  grid-template-columns: repeat(6, 1fr);
  gap: 12px;
  margin-bottom: var(--app-margin);

  @media (max-width: 1500px) {
    grid-template-columns: repeat(3, 1fr);
  }

  @media (max-width: 900px) {
    grid-template-columns: repeat(2, 1fr);
  }
}

.stat-card {
  display: flex;
  align-items: center;
  gap: 14px;
  padding: 16px 18px;
  background: var(--el-bg-color);
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 10px;
  transition: box-shadow 0.2s;

  &:hover {
    box-shadow: 0 4px 12px rgba(0, 0, 0, 0.06);
  }

  .stat-icon {
    width: 44px;
    height: 44px;
    border-radius: 10px;
    display: flex;
    align-items: center;
    justify-content: center;
    flex-shrink: 0;

    .el-icon {
      font-size: 22px;
    }

    &.is-primary {
      background: rgba(64, 158, 255, 0.12);
      color: var(--el-color-primary);
    }

    &.is-success {
      background: rgba(103, 194, 58, 0.12);
      color: var(--el-color-success);
    }

    &.is-warning {
      background: rgba(230, 162, 60, 0.12);
      color: var(--el-color-warning);
    }

    &.is-danger {
      background: rgba(245, 108, 108, 0.12);
      color: var(--el-color-danger);
    }

    &.is-info {
      background: rgba(144, 147, 153, 0.14);
      color: var(--el-text-color-secondary);
    }
  }

  .stat-body {
    .stat-num {
      font-size: 24px;
      font-weight: 700;
      line-height: 1.2;
      color: var(--el-text-color-primary);
    }

    .stat-label {
      margin-top: 4px;
      font-size: 12px;
      color: var(--el-text-color-secondary);
    }
  }
}

.search-card {
  margin-bottom: var(--app-margin);
}

.batch-bar {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-bottom: var(--app-margin);
  padding: 8px 12px;
  background: var(--el-fill-color-light);
  border-radius: 8px;

  .batch-tip {
    font-size: 13px;
    color: var(--el-text-color-primary);
  }
}

.table-card {
  border: none;
}

.task-name-cell {
  .task-title-row {
    display: flex;
    align-items: center;
    gap: 6px;
    min-width: 0;

    .name-text {
      flex: 1;
      min-width: 0;
      font-weight: 600;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }

    .el-tag {
      flex-shrink: 0;
    }
  }

  .task-id {
    margin-top: 5px;
    font-family: ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, monospace;
    font-size: 12px;
    color: var(--el-text-color-secondary);
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    max-width: 260px;
  }
}

.nowrap {
  white-space: nowrap;
}

/* 不再硬编码操作按钮大小：跟随主题字号（用户工具栏图标保持默认尺寸） */

.rate-text {
  font-size: 12px;
  color: var(--el-text-color-secondary);
}

.exception-text {
  color: var(--el-color-danger);
  font-size: 12px;
}

.run-tag {
  margin-left: 6px;
}

.text-muted {
  color: var(--el-text-color-secondary);
}
</style>
