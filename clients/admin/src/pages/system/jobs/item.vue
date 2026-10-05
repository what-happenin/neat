<script setup>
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
import realtime from '@/utils/realtime.js'
import { getJobItemStatusTagType, getJobItemStatusText, jobItemStatusOptions } from './data.js'
import QuestionForm from './item-edit.vue'

/*
  页面：任务明细
  规范：PageContainer + 详情卡 + SearchForm（Inline）+ ProTable
*/
// 路由参数传入的 id
const props = defineProps({
  id: { type: [Number, String], default: 0 },
})

const { proxy } = getCurrentInstance()
const { t } = useI18n()
const jobApi = createApi(JobApi)

const job = reactive({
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
const items = ref([])
const loadingItems = ref(false)

const filters = reactive({ status: null, finishedRange: [] })

const { fetchApiList } = useListHelpers(proxy.$api)

const currentId = computed(() => props.id || job.id || 0)

// 搜索栏配置（2 个条件 → Inline 单行）
const searchColumns = computed(() => [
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

function buildQuery() {
  const query = {}
  if (filters.status !== null && filters.status !== undefined && filters.status !== '') {
    query.status = filters.status
  }
  if (Array.isArray(filters.finishedRange) && filters.finishedRange.length === 2) {
    const [start, end] = filters.finishedRange || []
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
  const res = await jobApi.apiAdminSystemJobsIdGet(currentId.value)
  const body = (res && res.status && res.headers && res.config) ? res.data : res
  Object.assign(job, body || {})
}

async function initItems() {
  if (!currentId.value)
    return
  await fetchApiList({
    apiMethod: params => jobApi.apiAdminSystemJobsIdItemsGet(
      currentId.value,
      params.finishedTimeStart,
      params.finishedTimeEnd,
      undefined,
      params.status,
      undefined,
      undefined,
      undefined,
      params.pageIndex,
      params.pageSize,
    ),
    params: buildQuery(),
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { loadingItems.value = true },
    onSuccess: ({ items: list, headers }) => {
      items.value = list || []
      const metaHeader = headers && (headers['x-pagination'] || headers['X-Pagination'])
      setFromHeaders(metaHeader)
    },
    onError: () => { items.value = [] },
    onFinally: () => { loadingItems.value = false },
  })
}

function truncate(s, n = 120) {
  if (!s)
    return ''
  return s.length > n ? `${s.substring(0, n)}...` : s
}

// 编辑明细
const editItemVisible = ref(false)
const saving = ref(false)
const editForm = reactive({ itemId: 0, resultJson: '', issuesJson: '' })
const qfRef = ref(null)
const questionModel = ref({})
const payloadModel = ref({})
const issuesArray = ref([])

function openEditItem(row) {
  editForm.itemId = row.id
  // 解析题目 JSON
  let parsedQuestion = {}
  try {
    parsedQuestion = row.resultJson ? JSON.parse(row.resultJson) : {}
  }
  catch {
    parsedQuestion = {}
  }
  questionModel.value = parsedQuestion
  // 解析原始载荷 JSON（供弹窗只读展示）
  let parsedPayload = {}
  try {
    parsedPayload = row.payloadJson ? JSON.parse(row.payloadJson) : {}
  }
  catch {
    parsedPayload = {}
  }
  payloadModel.value = parsedPayload
  // 解析问题数组 JSON
  let parsedIssues = []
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
  const { question, issues } = qfRef.value.getData()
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
async function deleteItem(row) {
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

// 实时更新逻辑
function handleJobProgress(data) {
  if (data.jobId && data.jobId == currentId.value) {
    if (typeof data.progress === 'number')
      job.progress = data.progress
    // ... 更新其他字段
  }
}

function handleJobCompleted(data) {
  if (data.jobId && data.jobId == currentId.value) {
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
        v-model="filters"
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
          <el-button plain icon="ArrowLeft" @click="$common.back()">
            {{ $t('jobs.item.back') }}
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column :label="$t('jobs.item.id')" prop="id" width="80" />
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
            <el-button size="small" icon="Edit" @click="openEditItem(scope.row)" />
            <el-button size="small" plain type="danger" icon="Delete" @click="deleteItem(scope.row)" />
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
