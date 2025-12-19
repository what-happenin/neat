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
            <el-table-column label="类别" prop="jobCategory" />
            <el-table-column label="状态" prop="status" width="140">
              <template #default="scope">
                <el-tag :type="getJobStatusTagType(scope.row.status)">{{ getJobStatusText(scope.row.status) }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="总数" prop="total" width="100" sortable="custom" />
            <el-table-column label="成功" prop="succeeded" width="100" sortable="custom" />
            <el-table-column label="失败" prop="failed" width="100" sortable="custom" />
            <el-table-column label="进度(%)" prop="progress" width="120" sortable="custom" />
            <el-table-column label="开始时间" prop="startedAt" width="170" sortable="custom" />
            <el-table-column label="完成时间" prop="finishedAt" width="170" sortable="custom" />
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
  import { ref, reactive, getCurrentInstance, computed } from 'vue'
  import { ElMessage } from 'element-plus'
  import DtToolbarBox from '@/components/layout/DtToolbarBox.vue'
  import EditPage from './edit.vue'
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
    dialogVisible: false,
    editId: 0,
    // 筛选项
    keyword: '',
    category: '',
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
    datas.editId = id
    datas.dialogVisible = true
  }
  
  const handleSaved = () => {
    initData()
  }
  
  const handleSizeChange = (val) => onSizeChange(val, initData)
  const handleCurrentChange = (val) => onCurrentChange(val, initData)
  
  initData()
  
  // 任务状态相关方法已从 data.js 导入
  // getJobStatusText, getJobStatusTagType, jobStatusOptions
  
  // 打开创建任务对话框
  const openCreateDialog = () => {
    datas.uploadedFiles = []
    datas.createDialogVisible = true
  }
  
  // 创建QO任务
  const createQoJob = async () => {
    if (datas.uploadedFiles.length === 0) {
      ElMessage.warning('请至少上传一个文件')
      return
    }
    
    if (datas.uploadedFiles.length > 3) {
      ElMessage.warning('最多只能上传 3 个文件')
      return
    }
    
    try {
      datas.creating = true
      
      // 步骤1: 将上传的文件注册为 FileAsset
      // 注意：这里需要后端提供一个接口来创建 FileAsset 记录
      // 接口示例: POST /system/file-assets
      // 请求体: { filePath, fileName, fileSize, contentType, sha256 }
      // 返回: { id, ... }
      const fileAssetIds = []
      
      for (const file of datas.uploadedFiles) {
        try {
          const newId = await new Promise((resolve, reject) => {
            proxy.$api.request({
              method: 'post',
              url: '/system/file-assets',
              data: {
                path: file.filePath,
                fileName: file.fileName,
                size: file.fileSize,
                contentType: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
                storageProvider: 'Local'
              },
              success(res) {
                console.log('文件资产创建结果:', res)
                resolve(res && res.data && res.data.id)
              },
              error(err) { reject(err) }
            })
          })
          if (newId) {
            fileAssetIds.push(newId)
          } else {
            ElMessage.error(`文件 ${file.fileName} 注册失败`)
            return
          }
        } catch (err) {
          console.error('创建文件资产失败:', err)
          ElMessage.error(`文件 ${file.fileName} 注册失败`)
          return
        }
      }
      
      if (fileAssetIds.length === 0) {
        ElMessage.error('文件资产注册失败，请重试')
        return
      }
      
      // 步骤2: 调用创建任务接口
      const jobRes = await new Promise((resolve, reject) => {
        proxy.$api.request({
          method: 'post',
          url: '/testing/qo/jobs',
          data: {
            fileAssetIds: fileAssetIds
          },
          success (res) {
            console.log('调用创建任务接口结果:', res)
            resolve(res)
          },
          error(err) { reject(err) }
        })
      })
      
      if (jobRes && jobRes.data) {
        ElMessage.success(`任务创建成功！任务ID: ${jobRes.data.jobId}`)
        datas.createDialogVisible = false
        datas.uploadedFiles = []
        // 刷新列表
        initData()
      }
    } catch (error) {
      console.error('创建任务失败:', error)
      ElMessage.error(error.message || '创建任务失败，请重试')
    } finally {
      datas.creating = false
    }
  }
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