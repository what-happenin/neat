<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { Job } from '@/api/generated/system'
import type { DateRangeValue } from '@/components/control/DateRangePicker.vue'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { computed, getCurrentInstance, onMounted, onUnmounted, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { JobApi } from '@/api/generated/system'
import DateRangePicker from '@/components/control/DateRangePicker.vue'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { useListHelpers, usePagination } from '@/composables/useListHelpers'
import service from '@/request/http'
import realtime from '@/utils/realtime'
import { getJobItemStatusTagType, getJobItemStatusText, jobItemStatusOptions } from './data'
import QuestionForm from './item-edit.vue'

/** 补上 vue-i18n 注入的全局属性 $t 类型 */
type ProxyWithT = ComponentPublicInstance & { $t: (key: string) => string }

/** 任务明细行（后端 jobs/{id}/items 返回，生成模型未提供 DTO） */
interface JobItemRow {
  id: number
  status?: number
  payloadJson?: string
  resultJson?: string
  issuesJson?: string
  finishedTime?: string
}

/** 任务详情：取 Job DTO 中页面实际使用的字段（均为必填） */
type JobDetail = Required<Pick<Job, 'id' | 'jobCategory' | 'status' | 'total' | 'succeeded' | 'failed' | 'progress' | 'startedAt' | 'finishedAt' | 'createdTime'>>

/** QuestionForm 暴露的方法 */
interface QuestionFormExposed {
  validate: () => Promise<{ valid: boolean, errors: string[] }>
  getData: () => { question: Record<string, unknown>, issues: unknown[] }
}

/** 任务进度实时事件载荷 */
interface JobRealtimePayload {
  jobId?: number | string
  progress?: number
}

/*
  页面：任务明细
  规范：PageContainer + 详情卡 + SearchForm（Inline）+ ProTable
*/
// 路由参数传入的 id
const props = withDefaults(defineProps<{
  id?: number | string
}>(), {
  id: 0,
})

const proxy = getCurrentInstance()!.proxy! as ProxyWithT
const { t } = useI18n()
const jobApi = createApi(JobApi)

const job = reactive<JobDetail>({
  id: 0,
  jobCategory: '',
  status: 0,
  total: 0,
  succeeded: 0,
  failed: 0,
  progress: 0,
  startedAt: '',
  finishedAt: '',
  createdTime: '',
})

const { p, setFromHeaders } = usePagination(10)
const items = ref<JobItemRow[]>([])
const loadingItems = ref(false)

const filters = reactive<{ status: number | string | null, finishedRange: DateRangeValue }>({ status: null, finishedRange: [] })

/** SearchForm 的 modelValue 约束为标量，日期区间运行期为数组，收窄包装（v-model 语义不变） */
const filtersModel = computed<SearchFormModel>({
  get: () => filters as unknown as SearchFormModel,
  set: (val) => { Object.assign(filters, val) },
})

const { fetchApiList } = useListHelpers<JobItemRow>(proxy.$api)

const currentId = computed(() => props.id || job.id || 0)

// 搜索栏配置（2 个条件 → Inline 单行）
const searchColumns = computed<SearchFormColumn[]>(() => [
  {
    prop: 'status',
    label: t('jobs.item.statusPlaceholder'),
    type: 'select',
    placeholder: t('jobs.item.statusPlaceholder'),
    options: jobItemStatusOptions.map(opt => ({ label: t(opt.label), value: opt.value })),
  },
  { prop: 'finishedRange', label: t('jobs.startTime'), slot: 'finishedRange', width: 320 },
])

// 筛选条件变化：回到第一页并重新查询
function onFiltersChanged() {
  p.pageIndex = 1
  initItems()
}

// 重置搜索
function resetSearch() {
  filters.status = null
  filters.finishedRange = []
  p.pageIndex = 1
  initItems()
}

function buildQuery(): Record<string, unknown> {
  const query: Record<string, unknown> = {}
  if (filters.status !== null && filters.status !== undefined && filters.status !== '') {
    query.status = filters.status
  }
  // 日期区间运行期为数组，此处按运行期形状收窄
  const finishedRange = filters.finishedRange as unknown as string[]
  if (Array.isArray(finishedRange) && finishedRange.length === 2) {
    const [start, end] = finishedRange || []
    if (start)
      query.finishedTimeStart = new Date(start).toISOString()
    if (end)
      query.finishedTimeEnd = new Date(end).toISOString()
  }
  return query
}

async function initJob() {
  if (!currentId.value)
    return
  // 生成客户端 returnRaw 模式返回原始 AxiosResponse，这里按运行期形状判定（运行期不变）
  const res: unknown = await jobApi.apiAdminSystemJobsIdGet(currentId.value as number)
  const r = res as { status?: unknown, headers?: unknown, config?: unknown, data?: unknown } | null
  const body = (r && r.status && r.headers && r.config) ? r.data : res
  Object.assign(job, body || {})
}

async function initItems() {
  if (!currentId.value)
    return
  await fetchApiList({
    apiMethod: (raw) => {
      const q = raw as { finishedTimeStart?: string, finishedTimeEnd?: string, status?: number, pageIndex?: number, pageSize?: number }
      return jobApi.apiAdminSystemJobsIdItemsGet(
        currentId.value as number,
        q.finishedTimeStart,
        q.finishedTimeEnd,
        undefined,
        q.status,
        undefined,
        undefined,
        undefined,
        q.pageIndex,
        q.pageSize,
      )
    },
    params: buildQuery(),
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { loadingItems.value = true },
    onSuccess: ({ items: list, headers }) => {
      items.value = list || []
      const metaHeader = headers && (headers['x-pagination'] || headers['X-Pagination'])
      setFromHeaders(metaHeader as string | undefined)
    },
    onError: () => { items.value = [] },
    onFinally: () => { loadingItems.value = false },
  })
}

function truncate(s?: string | null, n = 120) {
  if (!s)
    return ''
  return s.length > n ? `${s.substring(0, n)}...` : s
}

// 编辑明细
const editItemVisible = ref(false)
const saving = ref(false)
const editForm = reactive({ itemId: 0, resultJson: '', issuesJson: '' })
const qfRef = ref<QuestionFormExposed>()
const questionModel = ref<Record<string, unknown>>({})
const payloadModel = ref<Record<string, unknown>>({})
const issuesArray = ref<unknown[]>([])

function openEditItem(row: JobItemRow) {
  editForm.itemId = row.id
  // 解析题目 JSON
  let parsedQuestion: Record<string, unknown> = {}
  try {
    parsedQuestion = row.resultJson ? JSON.parse(row.resultJson) : {}
  }
  catch {
    parsedQuestion = {}
  }
  questionModel.value = parsedQuestion
  // 解析原始载荷 JSON（供弹窗只读展示）
  let parsedPayload: Record<string, unknown> = {}
  try {
    parsedPayload = row.payloadJson ? JSON.parse(row.payloadJson) : {}
  }
  catch {
    parsedPayload = {}
  }
  payloadModel.value = parsedPayload
  // 解析问题数组 JSON
  let parsedIssues: unknown[] = []
  try {
    parsedIssues = row.issuesJson ? JSON.parse(row.issuesJson) : []
  }
  catch {
    parsedIssues = []
  }
  issuesArray.value = Array.isArray(parsedIssues) ? parsedIssues : []
  editItemVisible.value = true
}

async function saveItem() {
  saving.value = true
  // 表单校验
  const vr = await qfRef.value?.validate()
  if (!vr?.valid) {
    ElMessage.error(vr?.errors?.[0] || proxy.$t('jobs.item.messages.completeForm'))
    saving.value = false
    return
  }
  // 获取结构化数据并序列化
  const { question, issues } = qfRef.value!.getData()
  const resultJson = JSON.stringify(question)
  const issuesJson = JSON.stringify(issues)
  try {
    await service({
      method: 'patch',
      url: `/api/admin/system/jobs/items/${editForm.itemId}`,
      data: { resultJson, issuesJson },
    })
    ElMessage.success(proxy.$t('jobs.item.messages.saved'))
    editItemVisible.value = false
    initItems()
  }
  catch {
    // 错误提示由 http.js 拦截器统一处理
  }
  finally {
    saving.value = false
  }
}

// 假删除：弹窗确认后，本地移除并尝试调用占位接口
async function deleteItem(row: JobItemRow) {
  try {
    await ElMessageBox.confirm(proxy.$t('jobs.item.messages.deleteConfirm'), proxy.$t('common.tips'), {
      type: 'warning',
      confirmButtonText: proxy.$t('common.confirm'),
      cancelButtonText: proxy.$t('common.cancel'),
    })
  }
  catch { return }

  // 本地移除
  const id = row?.id
  items.value = (items.value || []).filter(x => x.id !== id)
  if (p.totalCount && p.totalCount > 0)
    p.totalCount = p.totalCount - 1

  ElMessage.success(proxy.$t('jobs.item.messages.deletedMock'))
}

// 实时更新逻辑：jobId 可能是 number 或 string（实时通道），统一转数字后严格比较
function handleJobProgress(data: unknown) {
  const d = (data || {}) as JobRealtimePayload
  if (d.jobId && Number(d.jobId) === currentId.value) {
    if (typeof d.progress === 'number')
      job.progress = d.progress
    // ... 更新其他字段
  }
}

function handleJobCompleted(data: unknown) {
  const d = (data || {}) as JobRealtimePayload
  if (d.jobId && Number(d.jobId) === currentId.value) {
    handleJobProgress(data)
    initItems() // 刷新列表
    initJob() // 刷新状态
    ElMessage.success(proxy.$t('jobs.item.messages.jobCompleted'))
  }
}

onMounted(async () => {
  p.pageIndex = 1
  await initJob()
  await initItems()

  // 注册实时监听
  realtime.on('job.progress', handleJobProgress)
  realtime.on('job.completed', handleJobCompleted)
  realtime.on('job.failed', handleJobCompleted)
  realtime.connect()
})

onUnmounted(() => {
  realtime.off('job.progress', handleJobProgress)
  realtime.off('job.completed', handleJobCompleted)
  realtime.off('job.failed', handleJobCompleted)
})

watch(() => props.id, async () => {
  p.pageIndex = 1
  await initJob()
  await initItems()
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: $t('jobs.title') }, { title: $t('jobs.list') }, { title: `${$t('jobs.detail')} #${currentId}` }]">
    <!-- 详情卡 -->
    <el-card class="detail-card">
      <el-descriptions :title="$t('jobs.detail')" :column="5" border size="small">
        <el-descriptions-item :label="$t('jobs.id')">
          {{ job.id }}
        </el-descriptions-item>
        <el-descriptions-item :label="$t('jobs.category')">
          {{ job.jobCategory }}
        </el-descriptions-item>
        <el-descriptions-item :label="$t('jobs.status')">
          <el-tag :type="getJobItemStatusTagType(job.status)">
            {{ $t(getJobItemStatusText(job.status)) }}
          </el-tag>
        </el-descriptions-item>
        <el-descriptions-item :label="$t('jobs.total')">
          {{ job.total }}
        </el-descriptions-item>
        <el-descriptions-item :label="$t('jobs.succeeded')">
          {{ job.succeeded }}
        </el-descriptions-item>
        <el-descriptions-item :label="$t('jobs.failed')">
          {{ job.failed }}
        </el-descriptions-item>
        <el-descriptions-item :label="`${$t('jobs.progress')}(%)`">
          <el-progress :percentage="job.progress" :status="job.status === 3 ? 'exception' : (job.progress === 100 ? 'success' : '')" />
        </el-descriptions-item>
        <el-descriptions-item :label="$t('jobs.startedAt')">
          {{ job.startedAt }}
        </el-descriptions-item>
        <el-descriptions-item :label="$t('jobs.finishedAt')">
          {{ job.finishedAt }}
        </el-descriptions-item>
        <el-descriptions-item :label="$t('jobs.createdTime')">
          {{ job.createdTime }}
        </el-descriptions-item>
      </el-descriptions>
    </el-card>

    <!-- 搜索区域 -->
    <el-card shadow="never" class="search-card">
      <SearchForm
        v-model="filtersModel"
        :columns="searchColumns"
        @search="onFiltersChanged"
        @reset="resetSearch"
      >
        <template #finishedRange>
          <DateRangePicker
            v-model="filters.finishedRange"
            :start-placeholder="$t('jobs.startTime')"
            :end-placeholder="$t('jobs.endTime')"
            @change="onFiltersChanged"
          />
        </template>
      </SearchForm>
    </el-card>

    <!-- 表格区域 -->
    <el-card shadow="never" class="table-card">
      <ProTable
        v-model:page="p.pageIndex"
        v-model:page-size="p.pageSize"
        :data="items"
        :loading="loadingItems"
        :total="p.totalCount"
        :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }"
        @refresh="initItems"
      >
        <!-- 工具栏（统一靠右） -->
        <template #toolbar-right>
          <el-button icon="Refresh" @click="initItems">
            {{ $t('jobs.refresh') }}
          </el-button>
          <el-button plain icon="ArrowLeft" @click="$nav.back()">
            {{ $t('jobs.item.back') }}
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column type="index" :label="$t('common.index')" width="70" align="center" :index="(i: number) => (p.pageIndex - 1) * p.pageSize + i + 1" />
        <el-table-column :label="$t('jobs.item.status')" prop="status" width="80">
          <template #default="scope">
            <el-tag :type="getJobItemStatusTagType(scope.row.status)">
              {{ $t(getJobItemStatusText(scope.row.status)) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column :label="$t('jobs.item.payload')" min-width="260" :show-overflow-tooltip="true">
          <template #default="scope">
            <span class="mono">{{ truncate(scope.row.payloadJson) }}</span>
          </template>
        </el-table-column>
        <el-table-column :label="$t('jobs.item.result')" min-width="260" :show-overflow-tooltip="true">
          <template #default="scope">
            <span class="mono">{{ truncate(scope.row.resultJson) }}</span>
          </template>
        </el-table-column>
        <el-table-column :label="$t('jobs.item.issues')" min-width="140" :show-overflow-tooltip="true">
          <template #default="scope">
            <span class="mono">{{ truncate(scope.row.issuesJson) }}</span>
          </template>
        </el-table-column>
        <el-table-column :label="$t('jobs.item.finishedTime')" prop="finishedTime" width="170" />
        <el-table-column fixed="right" :label="$t('jobs.item.operation')" width="140">
          <template #default="scope">
            <el-button v-permission="'system:job:edit'" size="small" icon="Edit" @click="openEditItem(scope.row)" />
            <el-button
              v-permission="'system:job:delete'"
              size="small"
              plain
              type="danger"
              icon="Delete"
              @click="deleteItem(scope.row)"
            />
          </template>
        </el-table-column>
      </ProTable>
    </el-card>

    <!-- 明细修正对话框：仅作为页面内弹窗，不再嵌套在详情弹窗里 -->
    <el-dialog
      v-model="editItemVisible"
      :title="$t('jobs.item.editTitle')"
      top="5vh"
      width="1380px"
      append-to-body
      destroy-on-close
    >
      <QuestionForm :key="editForm.itemId" ref="qfRef" v-model="questionModel" :payload="payloadModel" :issues="issuesArray" />
      <template #footer>
        <el-button @click="editItemVisible = false">
          {{ $t('jobs.item.cancel') }}
        </el-button>
        <el-button type="primary" :loading="saving" @click="saveItem">
          {{ $t('common.confirm') }}
        </el-button>
      </template>
    </el-dialog>
  </PageContainer>
</template>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.detail-card {
  margin-bottom: var(--app-margin);
}

.search-card {
  margin-bottom: var(--app-margin);
}

.table-card {
  border: none;
}

.mono {
  font-family: ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, "Liberation Mono", monospace;
}
</style>
