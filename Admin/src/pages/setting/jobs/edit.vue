<template>
    <div class="dialog-box">
      <el-dialog :title="dialogTitle" top="5vh" width="1280px" v-model="dialogVisible" append-to-body destroy-on-close
                 @closed="handleClosed">
        <div class="detail-header">
          <el-descriptions title="任务信息" :column="3" border size="small">
            <el-descriptions-item label="ID">{{ job.id }}</el-descriptions-item>
            <el-descriptions-item label="类别">{{ job.jobCategory }}</el-descriptions-item>
            <el-descriptions-item label="状态">
              <el-tag :type="statusTagType(job.status)">{{ statusText(job.status) }}</el-tag>
            </el-descriptions-item>
            <el-descriptions-item label="总数">{{ job.total }}</el-descriptions-item>
            <el-descriptions-item label="成功">{{ job.succeeded }}</el-descriptions-item>
            <el-descriptions-item label="失败">{{ job.failed }}</el-descriptions-item>
            <el-descriptions-item label="进度(%)">{{ job.progress }}</el-descriptions-item>
            <el-descriptions-item label="开始时间">{{ job.startedAt }}</el-descriptions-item>
            <el-descriptions-item label="完成时间">{{ job.finishedAt }}</el-descriptions-item>
            <el-descriptions-item label="创建时间">{{ job.createdTime }}</el-descriptions-item>
          </el-descriptions>
        </div>
  
        <el-divider>任务明细</el-divider>
  
        <el-table v-loading="loadingItems" :data="items" row-key="id" stripe>
          <el-table-column label="ID" prop="id" width="90" />
          <el-table-column label="状态" prop="status" width="140">
            <template #default="scope">
              <el-tag :type="itemStatusTagType(scope.row.status)">{{ itemStatusText(scope.row.status) }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="负载(Payload)" min-width="260" :show-overflow-tooltip="true">
            <template #default="scope">
              <span class="mono">{{ truncate(scope.row.payloadJson) }}</span>
            </template>
          </el-table-column>
          <el-table-column label="问题(Issues)" min-width="260" :show-overflow-tooltip="true">
            <template #default="scope">
              <span class="mono">{{ truncate(scope.row.issuesJson) }}</span>
            </template>
          </el-table-column>
          <el-table-column label="完成时间" prop="finishedTime" width="170" />
          <el-table-column fixed="right" label="操作" width="140">
            <template #default="scope">
              <el-button size="small" icon="Edit" @click="openEditItem(scope.row)">修正</el-button>
            </template>
          </el-table-column>
        </el-table>
  
        <div class="mt-10">
          <Pager :pageIndex="p.pageIndex" :pageSize="p.pageSize" :totalCount="p.totalCount"
                 @update:pageSize="val => handleSizeChange(val)" @update:pageIndex="val => handleCurrentChange(val)" />
        </div>
  
        <template #footer>
          <div class="dialog-footer">
            <el-button @click="closeDialog">关 闭</el-button>
          </div>
        </template>
      </el-dialog>
  
      <!-- 明细修正对话框 -->
      <el-dialog title="编辑明细" width="800px" v-model="editItemVisible" append-to-body destroy-on-close>
        <el-form label-width="120px">
          <el-form-item label="ResultJson">
            <el-input type="textarea" v-model="editForm.resultJson" :rows="10" placeholder="请输入 JSON"></el-input>
          </el-form-item>
          <el-form-item label="IssuesJson">
            <el-input type="textarea" v-model="editForm.issuesJson" :rows="6" placeholder="请输入 JSON/数组"></el-input>
          </el-form-item>
        </el-form>
        <template #footer>
          <el-button @click="editItemVisible=false">取 消</el-button>
          <el-button type="primary" :loading="saving" @click="saveItem">保 存</el-button>
        </template>
      </el-dialog>
    </div>
  </template>
  
  <script setup>
  import { ref, reactive, getCurrentInstance, computed, watch } from 'vue'
  import Pager from '@/components/table/Pager.vue'
  import { usePagination, useListHelpers } from '@/composables/useListHelpers'
  
  const { proxy } = getCurrentInstance()
  
  const props = defineProps({
    modelValue: { type: Boolean, default: false },
    asDialog: { type: Boolean, default: true },
    id: { type: Number, default: 0 }
  })
  const emits = defineEmits(['update:modelValue', 'saved', 'closed'])
  
  const dialogVisible = computed({
    get: () => props.modelValue,
    set: (val) => emits('update:modelValue', val),
  })
  const dialogTitle = computed(() => `任务详情 #${props.id}`)
  
  const job = reactive({
    id: 0, jobCategory: '', status: 0, total: 0, succeeded: 0, failed: 0, progress: 0,
    startedAt: '', finishedAt: '', createdTime: ''
  })
  
  const { p, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)
  const items = ref([])
  const loadingItems = ref(false)
  
  const currentId = computed(() => props.id || job.id || 0)
  
  const initJob = async () => {
    if (!currentId.value) return
    await proxy.$api.request({
      url: `/system/jobs/${currentId.value}`,
      loading: true,
      success(res) {
        Object.assign(job, res.data || {})
      }
    })
  }
  
  const initItems = async () => {
    if (!currentId.value) return
    loadingItems.value = true
    await proxy.$api.request({
      url: `/system/jobs/${currentId.value}/items`,
      params: { pageIndex: p.pageIndex, pageSize: p.pageSize },
      success(res, headers) {
        items.value = res.data || []
        setFromHeaders(headers && headers['x-pagination'])
      },
      complete() { loadingItems.value = false }
    })
  }
  
  const truncate = (s, n = 120) => {
    if (!s) return ''
    return s.length > n ? s.substring(0, n) + '...' : s
  }
  
  const closeDialog = () => {
    emits('update:modelValue', false)
  }
  const handleClosed = () => emits('closed')
  
  watch(() => [props.id, props.modelValue], async ([nid, vis]) => {
    if (props.asDialog && vis) {
      p.pageIndex = 1
      await initJob()
      await initItems()
    }
  })
  
  const handleSizeChange = (val) => onSizeChange(val, initItems)
  const handleCurrentChange = (val) => onCurrentChange(val, initItems)
  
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
  const itemStatusText = statusText
  const itemStatusTagType = statusTagType
  
  // 编辑明细
  const editItemVisible = ref(false)
  const saving = ref(false)
  const editForm = reactive({ itemId: 0, resultJson: '', issuesJson: '' })
  
  const openEditItem = (row) => {
    editForm.itemId = row.id
    editForm.resultJson = row.resultJson || ''
    editForm.issuesJson = row.issuesJson || ''
    editItemVisible.value = true
  }
  
  const saveItem = async () => {
    saving.value = true
    await proxy.$api.request({
      method: 'patch',
      url: `/system/jobs/items/${editForm.itemId}`,
      data: { resultJson: editForm.resultJson, issuesJson: editForm.issuesJson },
      successMsg: '已保存',
      success() {
        editItemVisible.value = false
        initItems()
        emits('saved')
      },
      complete() { saving.value = false }
    })
  }
  </script>
  
  <style scoped>
  .mono { font-family: ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, "Liberation Mono", monospace; }
  .mt-10 { margin-top: 10px; }
  </style>