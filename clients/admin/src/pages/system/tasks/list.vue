<script setup lang="ts">
/**
 * 定时任务管理页。
 * 数据来源：后端任务管理 API（api/admin/system/tasks）。
 * 功能：任务列表 + 搜索筛选 + 富配置编辑 + 启停 + 单任务执行日志（含执行历史）+ 删除 + 执行统计弹框。
 */
import type { RecurringTask, TaskHistoryItem, TaskStats } from './data'
import type { RecurringJobHistoryDto, RecurringJobSaveDto, RecurringJobViewDto } from '@/api/generated/system'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import { Calendar, CircleCheck, CircleClose, Clock, CopyDocument, Delete, Document, Edit, Plus, Refresh, SwitchButton, Timer, TrendCharts, VideoPause, VideoPlay } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { computed, getCurrentInstance, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { RecurringJobApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { useListHelpers, usePagination } from '@/composables/useListHelpers'
import TaskEditDialog from './components/TaskEditDialog.vue'
import TaskLogDrawer from './components/TaskLogDrawer.vue'
import TaskStatsDialog from './components/TaskStatsDialog.vue'
import { collectTags, formatDuration, taskTag, toHistoryItem, toTask } from './data'

const proxy = getCurrentInstance()!.proxy!
const taskApi = createApi(RecurringJobApi)

const { p, setFromHeaders } = usePagination(10)
const { fetchApiList } = useListHelpers<RecurringJobViewDto>(proxy.$api)
const { fetchApiList: fetchHistoryList } = useListHelpers<RecurringJobHistoryDto>(proxy.$api)

/* ---------------- 列表数据 ---------------- */

const tasks = ref<RecurringTask[]>([])
const loading = ref(false)

const datas = reactive<{
  searchParam: {
    keyword: string
    tag: string
    taskId: string
    enabled: '' | 'true' | 'false'
    createdRange: unknown
  }
}>({
  searchParam: {
    keyword: '',
    tag: '',
    taskId: '',
    enabled: '',
    createdRange: [],
  },
})

const searchParamModel = computed<SearchFormModel>({
  get: () => datas.searchParam as unknown as SearchFormModel,
  set: (v) => { Object.assign(datas.searchParam, v) },
})

/** 分组标签选项（由任务数据动态收集） */
const tagOptions = computed(() => collectTags(tasks.value).map(t => ({ label: t, value: t })))

const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: '任务名称' },
  { prop: 'tag', type: 'select', placeholder: '分组', options: tagOptions.value },
  { prop: 'taskId', label: '任务 ID' },
  { prop: 'enabled', type: 'select', placeholder: '状态', options: [{ label: '已启用', value: 'true' }, { label: '已停用', value: 'false' }] },
  { prop: 'createdRange', type: 'date-picker', props: { type: 'datetimerange', startPlaceholder: '创建开始', endPlaceholder: '创建结束' } },
])

/* ---------------- 顶部统计 ---------------- */

const stats = ref<TaskStats>({
  total: 0,
  enabled: 0,
  totalRuns: 0,
  todayRuns: 0,
  failed7d: 0,
  avgDurationMs: 0,
})

async function loadStats() {
  try {
    const res = await taskApi.apiAdminSystemTasksStatsGet()
    const body = res.data as unknown as TaskStats
    if (body)
      stats.value = { ...stats.value, ...body }
  }
  catch {
    // 统计失败不阻断列表
  }
}

/* ---------------- 列表加载 ---------------- */

async function initData() {
  const sp = datas.searchParam
  const createdRange = sp.createdRange as unknown as Array<unknown> | string
  const arr = Array.isArray(createdRange) ? createdRange : createdRange ? String(createdRange).split(',') : []

  const params: Record<string, unknown> = {
    keyword: sp.keyword,
    tag: sp.tag || undefined,
    jobId: sp.taskId,
    enabled: sp.enabled === '' ? undefined : sp.enabled === 'true',
  }
  if (arr.length === 2) {
    if (arr[0])
      params.createdStart = arr[0] as string
    if (arr[1])
      params.createdEnd = arr[1] as string
  }

  await fetchApiList({
    apiMethod: (raw) => {
      const q = raw as Record<string, unknown>
      return taskApi.apiAdminSystemTasksGet(
        q.tag as string | undefined,
        q.jobId as string | undefined,
        q.enabled as boolean | undefined,
        q.createdStart as string | undefined,
        q.createdEnd as string | undefined,
        q.keyword as string | undefined,
        undefined,
        undefined,
        undefined,
        undefined,
        undefined,
        undefined,
      )
    },
    params,
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { loading.value = true },
    onSuccess: ({ items, headers }) => {
      tasks.value = items.map(toTask)
      setFromHeaders((headers && headers['x-pagination']) as string | undefined)
    },
    onError: () => { tasks.value = [] },
    onFinally: () => { loading.value = false },
  })

  loadStats()
}

function onFiltersChanged() {
  p.pageIndex = 1
  initData()
}

function resetSearch() {
  Object.assign(datas.searchParam, { keyword: '', tag: '', taskId: '', enabled: '', createdRange: [] })
  p.pageIndex = 1
  initData()
}

/* ---------------- 行内操作 ---------------- */

// 编辑弹窗（支持新增/复制：task 为空时表示新建）
const editVisible = ref(false)
const editingTask = ref<RecurringTask | null>(null)
const editingMode = ref<'create' | 'edit' | 'copy'>('edit')

function openCreate() {
  editingMode.value = 'create'
  editingTask.value = null
  editVisible.value = true
}

function openCopy(task: RecurringTask) {
  editingMode.value = 'copy'
  editingTask.value = {
    ...task,
    dbId: 0,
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

async function onSaved() {
  editVisible.value = false
  ElMessage.success('任务配置已保存')
  onFiltersChanged()
}

// 立即执行
async function runNow(task: RecurringTask) {
  try {
    await taskApi.apiAdminSystemTasksIdTriggerPost(task.dbId)
    ElMessage.success(`已触发「${task.displayName}」立即执行`)
  }
  catch {
    ElMessage.error('触发执行失败')
  }
}

// 启停（单个切换）
async function toggleEnabled(task: RecurringTask, enabled: boolean) {
  const payload: RecurringJobSaveDto = {
    displayName: task.displayName,
    cron: task.cron,
    enabled,
  }
  try {
    await taskApi.apiAdminSystemTasksIdPut(task.dbId, payload)
    task.enabled = enabled
    ElMessage.success(enabled ? `已启用「${task.displayName}」` : `已停用「${task.displayName}」`)
  }
  catch {
    ElMessage.error(`${enabled ? '启用' : '停用'}失败`)
  }
}

// 单任务日志抽屉
const logDrawer = reactive<{ visible: boolean, task: RecurringTask | null, history: TaskHistoryItem[] }>({ visible: false, task: null, history: [] })

async function openLog(task: RecurringTask) {
  logDrawer.task = task
  logDrawer.history = []
  logDrawer.visible = true
  await loadHistory(task.id)
}

async function loadHistory(taskId: string) {
  try {
    await fetchHistoryList({
      apiMethod: (raw) => {
        const q = raw as Record<string, unknown>
        return taskApi.apiAdminSystemTasksHistoryGet(
          taskId,
          undefined,
          undefined,
          undefined,
          undefined,
          undefined,
          undefined,
          undefined,
          undefined,
          undefined,
          undefined,
          undefined,
        )
      },
      params: {},
      makeBaseParams: () => ({ pageIndex: 1, pageSize: 15 }),
      onSuccess: ({ items }) => {
        logDrawer.history = items.map(h => toHistoryItem(h))
      },
      onError: () => { logDrawer.history = [] },
    })
  }
  catch {
    logDrawer.history = []
  }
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
  try {
    await taskApi.apiAdminSystemTasksIdDelete(task.dbId)
    ElMessage.success(`已删除「${task.displayName}」`)
    onFiltersChanged()
  }
  catch {
    ElMessage.error('删除失败')
  }
}

/* ---------------- 执行统计 ---------------- */
const statsVisible = ref(false)
const globalHistory = ref<TaskHistoryItem[]>([])

async function loadGlobalHistory() {
  try {
    await fetchHistoryList({
      apiMethod: (raw) => {
        const q = raw as Record<string, unknown>
        return taskApi.apiAdminSystemTasksHistoryGet(
          undefined,
          undefined,
          undefined,
          undefined,
          q.keyword as string | undefined,
          undefined,
          undefined,
          undefined,
          undefined,
          undefined,
          undefined,
          undefined,
        )
      },
      params: {},
      makeBaseParams: () => ({ pageIndex: 1, pageSize: 100 }),
      onSuccess: ({ items }) => {
        globalHistory.value = items.map(h => toHistoryItem(h))
      },
      onError: () => { globalHistory.value = [] },
    })
  }
  catch {
    globalHistory.value = []
  }
}

initData()
loadGlobalHistory()
</script>

<script lang="ts">
/** 页面组件名（与菜单组件路径对应） */
export default { name: 'RecurringJobList' }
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
        @search="onFiltersChanged"
        @reset="resetSearch"
      />
    </el-card>

    <!-- 表格区域 -->
    <el-card shadow="never" class="table-card">
      <ProTable
        v-model:page="p.pageIndex"
        v-model:page-size="p.pageSize"
        :data="tasks"
        :total="p.totalCount"
        :loading="loading"
        :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }"
        row-key="id"
        @refresh="initData"
      >
        <template #toolbar-right>
          <el-button type="primary" plain :icon="Plus" title="新增任务" @click="openCreate" />
          <el-button plain :icon="TrendCharts" title="执行统计" @click="statsVisible = true" />
          <el-button :icon="Refresh" title="刷新" @click="initData" />
        </template>

        <el-table-column type="selection" width="44" align="center" />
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
        <el-table-column label="下次执行" prop="nextRunAt" min-width="160">
          <template #default="{ row }">
            <span :class="{ 'text-muted': !row.nextRunAt }" class="nowrap">{{ row.nextRunAt || '--' }}</span>
          </template>
        </el-table-column>
        <el-table-column label="上次执行" prop="lastRunAt" min-width="160">
          <template #default="{ row }">
            <span class="nowrap">{{ row.lastRunAt || '--' }}</span>
          </template>
        </el-table-column>
        <el-table-column label="上次结果" width="110" align="center">
          <template #default="{ row }">
            <el-tag v-if="row.lastRunResult === 'success'" type="success" size="small">
              成功
            </el-tag>
            <el-tag v-else-if="row.lastRunResult === 'failed'" type="danger" size="small">
              失败
            </el-tag>
            <span v-else class="text-muted">--</span>
          </template>
        </el-table-column>
        <el-table-column label="创建时间" prop="createdAt" width="180">
          <template #default="{ row }">
            <span class="nowrap" :title="row.createdAt">{{ row.createdAt || '--' }}</span>
          </template>
        </el-table-column>
        <el-table-column label="上次失败原因" min-width="200" show-overflow-tooltip>
          <template #default="{ row }">
            <span v-if="row.lastError" class="exception-text">{{ row.lastError }}</span>
            <span v-else class="text-muted">--</span>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="216" fixed="right">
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
              size="small"
              :icon="row.enabled ? VideoPause : SwitchButton"
              :type="row.enabled ? 'warning' : 'success'"
              :title="row.enabled ? '停用' : '启用'"
              @click="toggleEnabled(row, !row.enabled)"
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

    <!-- 单任务执行日志抽屉 -->
    <TaskLogDrawer
      v-model:visible="logDrawer.visible"
      :task-name="logDrawer.task?.displayName ?? ''"
      :task-id="logDrawer.task?.id ?? ''"
      :history="logDrawer.history"
    />

    <!-- 执行统计弹框 -->
    <TaskStatsDialog
      v-model:visible="statsVisible"
      :history="globalHistory"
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

.exception-text {
  color: var(--el-color-danger);
  font-size: 12px;
}

.text-muted {
  color: var(--el-text-color-secondary);
}
</style>
