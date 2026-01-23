<script setup>
import { getCurrentInstance, onMounted, onUnmounted, reactive, ref } from 'vue'
import DateRangePicker from '@/components/control/DateRangePicker.vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import Pager from '@/components/table/Pager.vue'
import { buildOrderByFromSort, useListHelpers, usePagination } from '@/composables/useListHelpers.js'
import realtime from '@/utils/realtime.js'
import { getJobCategoryText, getJobStatusTagType, getJobStatusText, jobStatusOptions } from './data.js'

const { proxy } = getCurrentInstance()
const tableRef = ref(null)
const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)
const { fetchPagedList } = useListHelpers(proxy.$api)

const datas = reactive({
  loading: false,
  listData: [],
  // 筛选项
  keyword: '',
  category: '', // Removed 'qo' restriction
  searchStatus: null,
  startedRange: [],
  orderBy: '-CreatedTime',
})

async function initData() {
  const baseUrl = `/system/jobs`
  const query = {
    keyword: datas.keyword,
    category: datas.category,
    status: datas.searchStatus,
    orderBy: datas.orderBy,
  }
  if (Array.isArray(datas.startedRange) && datas.startedRange.length === 2) {
    const [start, end] = datas.startedRange || []
    if (start)
      query.StartedAtStart = start
    if (end)
      query.StartedAtEnd = end
  }
  await fetchPagedList({
    url: baseUrl,
    query,
    makeBaseParams: () => attachParams([]),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items || []
      setFromHeaders(headers && headers['x-pagination'])
    },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

function onFiltersChanged() {
  p.pageIndex = 1
  initItems()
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
  proxy.$common.linkUrl(`/setting/jobs/item/${id}`)
}

const handleSizeChange = val => onSizeChange(val, initData)
const handleCurrentChange = val => onCurrentChange(val, initData)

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
  <div class="mainbody">
    <location-bar :data="[{ title: $t('jobs.system') }, { title: $t('jobs.title') }]" />

    <ToolbarBox>
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input
              v-model="datas.keyword"
              class="w-240"
              :placeholder="$t('jobs.keywords')"
              clearable
              @clear="initData"
              @keyup.enter.native="initData"
            />
            <el-input v-model="datas.category" class="w-160" :placeholder="$t('jobs.categoryPlaceholder')" clearable @keyup.enter.native="initData" />
            <el-select v-model="datas.searchStatus" class="w-160" :placeholder="$t('jobs.statusPlaceholder')" clearable @change="initData">
              <el-option v-for="opt in jobStatusOptions" :key="opt.value" :label="$t(opt.label)" :value="opt.value" />
            </el-select>
            <div class="ctrl">
              <DateRangePicker
                v-model="datas.startedRange"
                :start-placeholder="$t('jobs.startTime')"
                :end-placeholder="$t('jobs.endTime')"
                @change="onFiltersChanged"
              />
            </div>
            <el-button type="primary" icon="Search" @click="initData">
              {{ $t('jobs.search') }}
            </el-button>
          </div>
          <div class="actions-row">
            <el-button icon="Refresh" @click="initData">
              {{ $t('jobs.refresh') }}
            </el-button>
          </div>
        </div>
      </template>
    </ToolbarBox>

    <div class="content-box">
      <el-card class="table-card">
        <el-table
          ref="tableRef"
          v-loading="datas.loading"
          :data="datas.listData"
          row-key="id"
          stripe
          class="table-list"
          @sort-change="onSortChange"
        >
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
          <el-table-column :label="$t('jobs.progress')" prop="progress" width="180" sortable="custom">
            <template #default="scope">
              <el-progress :percentage="scope.row.progress" :status="scope.row.status === 3 ? 'exception' : (scope.row.progress === 100 ? 'success' : '')" />
            </template>
          </el-table-column>
          <el-table-column :label="$t('jobs.startedAt')" prop="startedAt" width="170" sortable="custom" />
          <el-table-column :label="$t('jobs.finishedAt')" prop="finishedAt" width="170" sortable="custom" />
          <el-table-column :label="$t('jobs.createdTime')" prop="createdTime" width="170" sortable="custom" />
          <el-table-column fixed="right" :label="$t('jobs.operation')" width="120">
            <template #default="scope">
              <el-button size="small" icon="View" @click="openDetail(scope.row.id)">
                {{ $t('jobs.viewDetail') }}
              </el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-card>

      <Pager
        :page-index="p.pageIndex"
        :page-size="p.pageSize"
        :total-count="p.totalCount"
        @update:page-size="val => handleSizeChange(val)"
        @update:page-index="val => handleCurrentChange(val)"
      />
    </div>
  </div>
</template>

  <style scoped>
  .w-320 { width: 320px; }
  .w-240 { width: 240px; }
  .w-160 { width: 160px; }
  </style>
