<template>
    <div class="mainbody">
      <dt-location :data="[{ title: '系统管理' }, { title: '任务管理' }]"></dt-location>
  
      <dt-toolbar-box style="margin-bottom: 0px;">
        <template #default>
          <div class="lc-toolbar">
            <div class="filters-row">
              <el-input class="w-240" placeholder="关键字（类别/元数据）" v-model="datas.keyword" @clear="initData"
                        @keyup.enter.native="initData" clearable />
              <el-input class="w-160" placeholder="任务类别（如 QO）" v-model="datas.category" @keyup.enter.native="initData" clearable />
              <el-select class="w-160" v-model="datas.searchStatus" placeholder="任务状态" clearable @change="initData">
                <el-option label="Pending" :value="0" />
                <el-option label="Running" :value="1" />
                <el-option label="Succeeded" :value="2" />
                <el-option label="Failed" :value="3" />
                <el-option label="PartiallySucceeded" :value="4" />
                <el-option label="Canceled" :value="5" />
              </el-select>
              <el-button type="primary" icon="Search" @click="initData">搜索</el-button>
            </div>
            <div class="actions-row">
              <!-- 任务为后台创建/触发，这里仅提供刷新 -->
              <el-button icon="Refresh" @click="initData">刷新</el-button>
            </div>
          </div>
        </template>
      </dt-toolbar-box>
  
      <div class="content-box">
        <el-card class="table-card">
          <el-table ref="tableRef" v-loading="datas.loading" :data="datas.listData" row-key="id" stripe class="table-list"
                    @sort-change="onSortChange">
            <el-table-column label="ID" prop="id" width="100" sortable="custom" />
            <el-table-column label="类别" prop="jobCategory" />
            <el-table-column label="状态" prop="status" width="140">
              <template #default="scope">
                <el-tag :type="statusTagType(scope.row.status)">{{ statusText(scope.row.status) }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="总数" prop="total" width="100" sortable="custom" />
            <el-table-column label="成功" prop="succeeded" width="100" sortable="custom" />
            <el-table-column label="失败" prop="failed" width="100" sortable="custom" />
            <el-table-column label="进度(%)" prop="progress" width="120" sortable="custom" />
            <el-table-column label="开始时间" prop="startedAt" width="170" sortable="custom" />
            <el-table-column label="完成时间" prop="finishedAt" width="170" sortable="custom" />
            <el-table-column prop="createdTime" label="创建时间" width="170" sortable="custom" />
            <el-table-column fixed="right" label="操作" width="120">
              <template #default="scope">
                <el-button size="small" icon="View" @click="openDetail(scope.row.id)">详情</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-card>
  
        <Pager :pageIndex="p.pageIndex" :pageSize="p.pageSize" :totalCount="p.totalCount"
               @update:pageSize="val => handleSizeChange(val)"
               @update:pageIndex="val => handleCurrentChange(val)" />
      </div>
  
      <EditPage v-model="datas.dialogVisible" :asDialog="true" :id="datas.editId" @saved="handleSaved" />
    </div>
  </template>
  
  <script setup>
  import { ref, reactive, getCurrentInstance } from 'vue'
  import DtToolbarBox from '@/components/layout/DtToolbarBox.vue'
  import EditPage from './edit.vue'
  import Pager from '@/components/table/Pager.vue'
  import { usePagination, useListHelpers, buildOrderByFromSort } from '@/utils/useListHelpers'
  
  const { proxy } = getCurrentInstance()
  const tableRef = ref(null)
  const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)
  const { fetchPagedList } = useListHelpers(proxy.$api)
  
  const datas = reactive({
    loading: false,
    listData: [],
    dialogVisible: false,
    editId: 0,
    // 筛选项
    keyword: '',
    category: '',
    searchStatus: null,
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
    datas.editId = id
    datas.dialogVisible = true
  }
  
  const handleSaved = () => {
    initData()
  }
  
  const handleSizeChange = (val) => onSizeChange(val, initData)
  const handleCurrentChange = (val) => onCurrentChange(val, initData)
  
  initData()
  
  const statusText = (val) => {
    switch (val) {
      case 0: return 'Pending'
      case 1: return 'Running'
      case 2: return 'Succeeded'
      case 3: return 'Failed'
      case 4: return 'PartiallySucceeded'
      case 5: return 'Canceled'
      default: return '-'
    }
  }
  const statusTagType = (val) => {
    switch (val) {
      case 0: return 'info'
      case 1: return 'warning'
      case 2: return 'success'
      case 3: return 'danger'
      case 4: return 'warning'
      case 5: return 'info'
      default: return ''
    }
  }
  </script>
  
  <style scoped>
  .w-240 { width: 240px; }
  .w-160 { width: 160px; }
  </style>