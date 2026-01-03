<template>
    <div class="mainbody">
      <location-bar :data="[{ title: $t('jobs.system') }, { title: $t('jobs.title') }]"></location-bar>
  
      <toolbar-box style="margin-bottom: 0px;">
        <template #default>
          <div class="lc-toolbar">
            <div class="filters-row">
              <el-input class="w-240" :placeholder="$t('jobs.keywords')" v-model="datas.keyword" @clear="initData"
                        @keyup.enter.native="initData" clearable />
              <el-input class="w-160" :placeholder="$t('jobs.categoryPlaceholder')" v-model="datas.category" @keyup.enter.native="initData" clearable />
              <el-select class="w-160" v-model="datas.searchStatus" :placeholder="$t('jobs.statusPlaceholder')" clearable @change="initData">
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
            <el-button type="primary" icon="Search" @click="initData">{{ $t('jobs.search') }}</el-button>
            </div>
            <div class="actions-row">
              <el-button icon="Refresh" @click="initData">{{ $t('jobs.refresh') }}</el-button>
            </div>
          </div>
        </template>
      </toolbar-box>
  
      <div class="content-box">
        <el-card class="table-card">
          <el-table ref="tableRef" v-loading="datas.loading" :data="datas.listData" row-key="id" stripe class="table-list"
                    @sort-change="onSortChange">
          <el-table-column :label="$t('jobs.id')" prop="id" width="100" sortable="custom" />
          <el-table-column label="显示名称" prop="jobCategory">
            <template #default="scope">
              {{ getJobCategoryText(scope.row.jobCategory) }}
            </template>
          </el-table-column>
          <el-table-column :label="$t('jobs.category')" prop="jobCategory">
            <template #default="scope">
            </template>
          </el-table-column>
          <el-table-column :label="$t('jobs.status')" prop="status" width="140">
              <template #default="scope">
                <el-tag :type="getJobStatusTagType(scope.row.status)">{{ $t(getJobStatusText(scope.row.status)) }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column :label="$t('jobs.total')" prop="total" width="100" sortable="custom" />
            <el-table-column :label="$t('jobs.succeeded')" prop="succeeded" width="100" sortable="custom" />
            <el-table-column :label="$t('jobs.failed')" prop="failed" width="100" sortable="custom" />
            <el-table-column :label="$t('jobs.progress')" prop="progress" width="180" sortable="custom">
              <template #default="scope">
                <el-progress :percentage="scope.row.progress" :status="scope.row.status === 3 ? 'exception' : (scope.row.progress === 100 ? 'success' : '')"></el-progress>
              </template>
            </el-table-column>
            <el-table-column :label="$t('jobs.startedAt')" prop="startedAt" width="170" sortable="custom" />
            <el-table-column :label="$t('jobs.finishedAt')" prop="finishedAt" width="170" sortable="custom" />
            <el-table-column :label="$t('jobs.createdTime')" prop="createdTime" width="170" sortable="custom" />
            <el-table-column fixed="right" :label="$t('jobs.operation')" width="120">
              <template #default="scope">
                <el-button size="small" icon="View" @click="openDetail(scope.row.id)">{{ $t('jobs.viewDetail') }}</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-card>
  
        <Pager :pageIndex="p.pageIndex" :pageSize="p.pageSize" :totalCount="p.totalCount"
               @update:pageSize="val => handleSizeChange(val)"
               @update:pageIndex="val => handleCurrentChange(val)" />
      </div>
    </div>
  </template>
  
  <script setup>
  import { ref, reactive, getCurrentInstance, onMounted, onUnmounted } from 'vue'
  import realtime from '@/utils/realtime.js'
  import ToolbarBox from '@/components/layout/ToolbarBox.vue'
  import Pager from '@/components/table/Pager.vue'
  import DateRangePicker from '@/components/control/DateRangePicker.vue'
  import { usePagination, useListHelpers, buildOrderByFromSort } from '@/composables/useListHelpers.js'
  import { jobStatusOptions, getJobStatusText, getJobStatusTagType, getJobCategoryText } from './data.js'
  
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
  
  const initData = async () => {
    const baseUrl = `/system/jobs`
    const query = {
      keyword: datas.keyword,
      category: datas.category,
      status: datas.searchStatus,
      orderBy: datas.orderBy,
    }
    if (Array.isArray(datas.startedRange) && datas.startedRange.length === 2) {
      const [start, end] = datas.startedRange || []
      if (start) query.StartedAtStart = start
      if (end) query.StartedAtEnd = end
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
      onFinally: () => { datas.loading = false }
    })
  }

  const onFiltersChanged = () => {
    p.pageIndex = 1
    initItems()
  }
  
  const onSortChange = ({ prop, order }) => {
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
          createdTime: 'CreatedTime'
        },
      }
    )
    datas.orderBy = orderBy || '-CreatedTime'
    p.pageIndex = 1
    initData()
  }
  
  const openDetail = (id) => {
    // Navigate to the generic task detail page
    proxy.$common.linkUrl(`/setting/jobs/item/${id}`)
  }
  
  const handleSizeChange = (val) => onSizeChange(val, initData)
  const handleCurrentChange = (val) => onCurrentChange(val, initData)
  
  initData()
  
  // 实时通知处理
  const handleJobProgress = (data) => {
    if (!data || !data.jobId) return
    const job = datas.listData.find(j => j.id == data.jobId)
    if (job) {
      if (data.progress !== undefined) job.progress = data.progress
      if (data.total !== undefined) job.total = data.total
      if (data.succeeded !== undefined) job.succeeded = data.succeeded
      if (data.failed !== undefined) job.failed = data.failed
    }
  }
  
  const handleJobStatusChange = (data) => {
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
  
  <style scoped>
  .w-320 { width: 320px; }
  .w-240 { width: 240px; }
  .w-160 { width: 160px; }
  </style>
