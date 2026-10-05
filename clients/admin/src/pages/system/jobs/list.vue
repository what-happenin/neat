<script setup lang="ts">
import type { Job } from '@/api/generated/system'
import type { DateRangeValue } from '@/components/control/DateRangePicker.vue'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import type { SortChange } from '@/composables/useListHelpers'
import { computed, getCurrentInstance, onMounted, onUnmounted, reactive } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { JobApi } from '@/api/generated/system'
import DateRangePicker from '@/components/control/DateRangePicker.vue'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { buildOrderByFromSort, useListHelpers, usePagination } from '@/composables/useListHelpers'
import realtime from '@/utils/realtime'
import { getJobCategoryText, getJobStatusTagType, getJobStatusText, jobStatusOptions } from './data'

/** 任务进度实时事件载荷 */
interface JobRealtimePayload {
  jobId?: number | string
  progress?: number
  total?: number
  succeeded?: number
  failed?: number
}

/*
  页面：任务列表（普通列表）
  规范：PageContainer + SearchForm（Inline）+ ProTable（工具栏靠右）
*/
const proxy = getCurrentInstance()!.proxy!
const { t } = useI18n()
const jobApi = createApi(JobApi)

const { p, setFromHeaders } = usePagination(10)
const { fetchApiList } = useListHelpers<Job>(proxy.$api)

const datas = reactive<{
  loading: boolean
  listData: Job[]
  searchParam: { keyword: string, category: string, status: number | string | null, startedRange: DateRangeValue }
  orderBy: string
}>({
  loading: false,
  listData: [],
  // 筛选项
  searchParam: {
    keyword: '',
    category: '',
    status: null,
    startedRange: [],
  },
  orderBy: '-CreatedTime',
})

/** SearchForm 的 modelValue 类型约束为标量，日期区间运行期为数组，此处做一次收窄包装（v-model 语义不变） */
const searchParamModel = computed<SearchFormModel>({
  get: () => datas.searchParam as unknown as SearchFormModel,
  set: (val) => { datas.searchParam = val as unknown as typeof datas.searchParam },
})

// 搜索栏配置（4 个条件 → Inline 单行）
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: t('jobs.keywords'), placeholder: t('jobs.keywords') },
  { prop: 'category', label: t('jobs.categoryPlaceholder'), placeholder: t('jobs.categoryPlaceholder') },
  {
    prop: 'status',
    label: t('jobs.statusPlaceholder'),
    type: 'select',
    placeholder: t('jobs.statusPlaceholder'),
    options: jobStatusOptions.map(opt => ({ label: t(opt.label), value: opt.value })),
  },
  { prop: 'startedRange', label: t('jobs.startTime'), slot: 'startedRange', width: 320 },
])

async function initData() {
  const sp = datas.searchParam
  const params: Record<string, unknown> = {
    keyword: sp.keyword,
    category: sp.category,
    status: sp.status === null || sp.status === '' ? undefined : sp.status,
    orderBy: datas.orderBy,
  }
  // 日期区间运行期为数组，此处按运行期形状收窄
  const startedRange = sp.startedRange as unknown as string[]
  if (Array.isArray(startedRange) && startedRange.length === 2) {
    const [start, end] = startedRange
    if (start)
      params.startedAtStart = start
    if (end)
      params.startedAtEnd = end
  }

  await fetchApiList({
    apiMethod: (raw) => {
      const q = raw as { category?: string, startedAtStart?: string, startedAtEnd?: string, keyword?: string, status?: number, orderBy?: string, pageIndex?: number, pageSize?: number }
      return jobApi.apiAdminSystemJobsGet(
        q.category,
        q.startedAtStart,
        q.startedAtEnd,
        q.keyword,
        q.status,
        q.orderBy,
        undefined,
        undefined,
        q.pageIndex,
        q.pageSize,
      )
    },
    params,
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items || []
      setFromHeaders((headers && headers['x-pagination']) as string | undefined)
    },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

// 筛选条件变化：回到第一页并重新查询
function onFiltersChanged() {
  p.pageIndex = 1
  initData()
}

// 重置搜索
function resetSearch() {
  datas.searchParam = { keyword: '', category: '', status: null, startedRange: [] }
  p.pageIndex = 1
  initData()
}

function onSortChange({ prop, order }: SortChange) {
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: '-CreatedTime',
      mapField: {
        id: 'Id',
        total: 'Total',
        succeeded: 'Succeeded',
        failed: 'Failed',
        progress: 'Progress',
        startedAt: 'StartedAt',
        finishedAt: 'FinishedAt',
        createdTime: 'CreatedTime',
      },
    },
  )
  datas.orderBy = orderBy || '-CreatedTime'
  p.pageIndex = 1
  initData()
}

function openDetail(id: number) {
  // Navigate to the generic task detail page
  proxy.$common.linkUrl(`/system/jobs/item/${id}`)
}

initData()

// 实时通知处理
function handleJobProgress(data: unknown) {
  const d = (data || {}) as JobRealtimePayload
  if (!d.jobId)
    return
  const job = datas.listData.find(j => j.id == d.jobId)
  if (job) {
    if (d.progress !== undefined)
      job.progress = d.progress
    if (d.total !== undefined)
      job.total = d.total
    if (d.succeeded !== undefined)
      job.succeeded = d.succeeded
    if (d.failed !== undefined)
      job.failed = d.failed
  }
}

function handleJobStatusChange(data: unknown) {
  // 任务完成或失败，刷新列表以获取最新状态和统计
  const d = (data || {}) as JobRealtimePayload
  if (d.jobId) {
    initData()
  }
}

onMounted(() => {
  realtime.connect()
  realtime.on('job.progress', handleJobProgress)
  realtime.on('job.completed', handleJobStatusChange)
  realtime.on('job.failed', handleJobStatusChange)
})

onUnmounted(() => {
  realtime.off('job.progress', handleJobProgress)
  realtime.off('job.completed', handleJobStatusChange)
  realtime.off('job.failed', handleJobStatusChange)
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: $t('jobs.system') }, { title: $t('jobs.title') }]">
    <!-- 搜索区域 -->
    <el-card shadow="never" class="search-card">
      <SearchForm
        v-model="searchParamModel"
        :columns="searchColumns"
        @search="onFiltersChanged"
        @reset="resetSearch"
      >
        <template #startedRange>
          <DateRangePicker
            v-model="datas.searchParam.startedRange"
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
        :data="datas.listData"
        :loading="datas.loading"
        :total="p.totalCount"
        :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }"
        @refresh="initData"
        @sort-change="onSortChange"
      >
        <!-- 工具栏（统一靠右） -->
        <template #toolbar-right>
          <el-button icon="Refresh" @click="initData">
            {{ $t('jobs.refresh') }}
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column :label="$t('jobs.id')" prop="id" width="100" sortable="custom" />
        <el-table-column label="显示名称" prop="jobCategory">
          <template #default="scope">
            {{ getJobCategoryText(scope.row.jobCategory) }}
          </template>
        </el-table-column>
        <el-table-column :label="$t('jobs.category')" prop="jobCategory">
          <template #default="scope" />
        </el-table-column>
        <el-table-column :label="$t('jobs.status')" prop="status" width="140">
          <template #default="scope">
            <el-tag :type="getJobStatusTagType(scope.row.status)">
              {{ $t(getJobStatusText(scope.row.status)) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column :label="$t('jobs.total')" prop="total" width="100" sortable="custom" />
        <el-table-column :label="$t('jobs.succeeded')" prop="succeeded" width="100" sortable="custom" />
        <el-table-column :label="$t('jobs.failed')" prop="failed" width="100" sortable="custom" />
        <el-table-column :label="$t('jobs.progress')" prop="progress" width="100" sortable="custom">
          <template #default="scope">
            <el-progress :percentage="scope.row.progress || 0" />
          </template>
        </el-table-column>
        <el-table-column :label="$t('jobs.startedAt')" prop="startedAt" width="180" sortable="custom" />
        <el-table-column :label="$t('jobs.finishedAt')" prop="finishedAt" width="180" sortable="custom" />
        <el-table-column :label="$t('jobs.createdTime')" prop="createdTime" width="180" sortable="custom" />
        <el-table-column :label="$t('jobs.operation')" width="100" fixed="right">
          <template #default="scope">
            <el-button link type="primary" @click="openDetail(scope.row.id)">
              {{ $t('jobs.detail') }}
            </el-button>
          </template>
        </el-table-column>
      </ProTable>
    </el-card>
  </PageContainer>
</template>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.search-card {
  margin-bottom: var(--app-margin);
}

.table-card {
  border: none;
}
</style>
