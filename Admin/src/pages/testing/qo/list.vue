<template>
    <div class="mainbody">
      <dt-location :data="[{ title: '题库工具' }, { title: '题目整理' }]"></dt-location>
  
      <dt-toolbar-box style="margin-bottom: 0px;">
        <template #default>
          <div class="lc-toolbar">
            <div class="filters-row">
              <!-- <el-input class="w-240" placeholder="关键字（类别/元数据）" v-model="datas.keyword" @clear="initData"
                        @keyup.enter.native="initData" clearable /> -->
              <el-select class="w-160" v-model="datas.searchStatus" placeholder="任务状态" clearable @change="initData">
                <el-option v-for="opt in jobStatusOptions" :key="opt.value" :label="opt.label" :value="opt.value" />
              </el-select>
              <el-button type="primary" icon="Search" @click="initData">搜索</el-button>
            </div>
            <div class="actions-row">
              <el-button type="primary" icon="MagicStick" @click="openCreateDialog">创建整理任务</el-button>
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
            <el-table-column label="类别" prop="jobCategory" >
              <template #default="scope">
                <el-tag >题目整理</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="状态" prop="status" width="140">
              <template #default="scope">
                <el-tag :type="getJobStatusTagType(scope.row.status)">{{ getJobStatusText(scope.row.status) }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="总数" prop="total" width="100" sortable="custom" />
            <el-table-column label="成功" prop="succeeded" width="100" sortable="custom" />
            <el-table-column label="失败" prop="failed" width="100" sortable="custom" />
            <el-table-column label="进度(%)" prop="progress" width="180" sortable="custom">
              <template #default="scope">
                <el-progress :percentage="scope.row.progress" :status="scope.row.status === 3 ? 'exception' : (scope.row.progress === 100 ? 'success' : '')"></el-progress>
              </template>
            </el-table-column>
            <el-table-column label="开始时间" prop="startedAt" width="170" sortable="custom" />
            <el-table-column label="完成时间" prop="finishedAt" width="170" sortable="custom" />
            <el-table-column fixed="right" label="操作" width="120">
              <template #default="scope">
                <el-button size="small" icon="View" @click="openDetail(scope.row.id)">任务明细</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-card>
  
        <Pager :pageIndex="p.pageIndex" :pageSize="p.pageSize" :totalCount="p.totalCount"
               @update:pageSize="val => handleSizeChange(val)"
               @update:pageIndex="val => handleCurrentChange(val)" />
      </div>
  
      <!-- 创建整理任务对话框 -->
      <el-dialog v-model="datas.createDialogVisible" title="创建整理任务" width="560px" append-to-body>
        <div class="create-job-tip">
          <p>帮您将word中排版混乱的题目整理成标准格式，支持单选、多选、判断、填空、问答等多种题型。</p>
        </div>
        <DtUploadAttach
          v-model="datas.uploadedFiles"
          :action="uploadAction"
          :limit="3"
          :size="51200"
          exts="docx"
          placeholder="选择 .docx 文件（最多 3 个）"
          :show-point-dialog="false"
          :default-point="0"
        />
        <template #footer>
          <el-button @click="datas.createDialogVisible=false">取消</el-button>
          <el-button type="primary" :loading="datas.creating" :disabled="!canCreate" @click="createQoJob">创建任务</el-button>
        </template>
      </el-dialog>
    </div>
  </template>
  
  <script setup>
  import { ref, reactive, getCurrentInstance, computed, onMounted, onUnmounted } from 'vue'
  import { ElMessage } from 'element-plus'
  import realtime from '@/utils/realtime.js'
  import DtToolbarBox from '@/components/layout/DtToolbarBox.vue'
  import Pager from '@/components/table/Pager.vue'
  import DtUploadAttach from '@/components/upload/DtUploadAttach.vue'
  import { usePagination, useListHelpers, buildOrderByFromSort } from '@/utils/useListHelpers'
  import { jobStatusOptions, getJobStatusText, getJobStatusTagType } from './data.js'
  
  const { proxy } = getCurrentInstance()
  const tableRef = ref(null)
  const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)
  const { fetchPagedList } = useListHelpers(proxy.$api)
  
  const uploadAction = '/upload'
  
  const datas = reactive({
    loading: false,
    listData: [],
    // 筛选项
    keyword: '',
    category: 'qo', // 固定题目整理列表。这个列表任务就给题目整理使用。
    searchStatus: null,
    orderBy: '-CreatedTime',
    // 创建任务相关
    createDialogVisible: false,
    uploadedFiles: [],
    creating: false,
  })
  
  // 是否可以创建任务（至少上传了一个文件）
  const canCreate = computed(() => datas.uploadedFiles.length > 0)
  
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
    proxy.$common.linkUrl(`/testing/tools/import/edit/${id}`)
  }
  
  const handleSizeChange = (val) => onSizeChange(val, initData)
  const handleCurrentChange = (val) => onCurrentChange(val, initData)
  
  initData()
  
  // 打开创建任务对话框
  const openCreateDialog = () => {
    datas.uploadedFiles = []
    datas.createDialogVisible = true
  }
  
  // 创建QO任务（已改为直接使用上传返回的 assetId 列表）
  const createQoJob = async () => {
    if (datas.uploadedFiles.length === 0) {
      ElMessage.warning('请至少上传一个文件')
      return
    }
    if (datas.uploadedFiles.length > 3) {
      ElMessage.warning('最多只能上传 3 个文件')
      return
    }

    // 从上传返回结果中直接提取 assetId
    const fileAssetIds = (datas.uploadedFiles || [])
      .map(f => f.assetId)
      .filter(id => !!id)

    if (fileAssetIds.length === 0) {
      ElMessage.error('未获取到上传文件的资产ID，请重新上传后重试')
      return
    }

    try {
      datas.creating = true
      // 直接创建任务
      const jobRes = await new Promise((resolve, reject) => {
        proxy.$api.request({
          method: 'post',
          url: '/testing/qo/jobs',
          data: { fileAssetIds },
          success(res) { resolve(res) },
          error(err) { reject(err) }
        })
      })

      if (jobRes && jobRes.data) {
        ElMessage.success(`任务创建成功！任务ID: ${jobRes.data.jobId}`)
        datas.createDialogVisible = false
        datas.uploadedFiles = []
        initData()
      }
    } catch (error) {
      console.error('创建任务失败:', error)
      ElMessage.error(error.message || '创建任务失败，请重试')
    } finally {
      datas.creating = false
    }
  }

  // 实时通知处理
  const handleJobProgress = (data) => {
    if (!data || !data.jobId) return
    const job = datas.listData.find(j => j.id == data.jobId)
    if (job) {
      console.log('job.progress, data',data)
      console.log('job.progress, connecting realtime...',data.progress)
      if (data.progress !== undefined) job.progress = data.progress
      if (data.total !== undefined) job.total = data.total
      if (data.succeeded !== undefined) job.succeeded = data.succeeded
      if (data.failed !== undefined) job.failed = data.failed
    }
  }

  const handleJobStatusChange = (data) => {
     // 任务完成或失败，刷新列表以获取最新状态和统计
     if (data && data.jobId) {
         // 简单优化：如果当前页有这个任务，先更新状态显示，再刷新
         const job = datas.listData.find(j => j.id == data.jobId)
         if (job) {
             // 状态码参考后端 JobStatus 枚举
             // Succeeded = 2, Failed = 3
             // 这里暂时不硬编码状态，直接刷新
         }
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
    console.log('job.progress, connecting realtime...',)
    realtime.off('job.progress', handleJobProgress)
    realtime.off('job.completed', handleJobStatusChange)
    realtime.off('job.failed', handleJobStatusChange)
  })
  </script>
  
  <style scoped>
  .w-240 { width: 240px; }
  .w-160 { width: 160px; }
  
  .create-job-tip {
    margin-bottom: 16px;
    padding: 12px;
    background-color: #f0f9ff;
    border-left: 4px solid #409eff;
    border-radius: 4px;
  }
  
  .create-job-tip p {
    margin: 0;
    color: #606266;
    font-size: 14px;
    line-height: 1.6;
  }
  </style>
