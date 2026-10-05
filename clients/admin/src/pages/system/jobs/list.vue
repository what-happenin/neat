<script setup>
import { computed, getCurrentInstance, onMounted, onUnmounted, reactive } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { JobApi } from '@/api/generated/system'
import DateRangePicker from '@/components/control/DateRangePicker.vue'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { buildOrderByFromSort, useListHelpers, usePagination } from '@/composables/useListHelpers'
import realtime from '@/utils/realtime.js'
import { getJobCategoryText, getJobStatusTagType, getJobStatusText, jobStatusOptions } from './data.js'

/*
  页面：任务列表（普通列表）
  规范：PageContainer + SearchForm（Inline）+ ProTable（工具栏靠右）
*/
const { proxy } = getCurrentInstance()
const { t } = useI18n()
const jobApi = createApi(JobApi)

const { p, setFromHeaders } = usePagination(10)
const { fetchApiList } = useListHelpers(proxy.$api)

const datas = reactive({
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

// 搜索栏配置（4 个条件 → Inline 单行）
const searchColumns = computed(() => [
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
  const params = {
    keyword: sp.keyword,
    category: sp.category,
    status: sp.status === null || sp.status === '' ? undefined : sp.status,
    orderBy: datas.orderBy,
  }
  if (Array.isArray(sp.startedRange) && sp.startedRange.length === 2) {
    const [start, end] = sp.startedRange
    if (start)
      params.startedAtStart = start
    if (end)
      params.startedAtEnd = end
  }

  await fetchApiList({
    apiMethod: q => jobApi.apiAdminSystemJobsGet(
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
    ),
    params,
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items || []
      setFromHeaders(headers && headers['x-pagination'])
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

function onSortChange({ prop, order }) {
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

function openDetail(id) {
  // Navigate to the generic task detail page
  proxy.$common.linkUrl(`/system/jobs/item/${id}`)
}

initData()

// 实时通知处理
function handleJobProgress(data) {
  if (!data || !data.jobId)
    return
  const job = datas.listData.find(j => j.id == data.jobId)
  if (job) {
    if (data.progress !== undefined)
      job.progress = data.progress
    if (data.total !== undefined)
      job.total = data.total
    if (data.succeeded !== undefined)
      job.succeeded = data.succeeded
    if (data.failed !== undefined)
      job.failed = data.failed
  }
}

function handleJobStatusChange(data) {
  // 任务完成或失败，刷新列表以获取最新状态和统计
  if (data && data.jobId) {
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
        v-model="datas.searchParam"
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
