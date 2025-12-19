<template>
    <div class="dialog-box">
      <el-dialog :title="dialogTitle" top="5vh" width="1580px" v-model="dialogVisible" append-to-body destroy-on-close
                 @closed="handleClosed">
        <div class="detail-header">
          <el-descriptions title="任务信息" :column="5" border size="small">
            <el-descriptions-item label="ID">{{ job.id }}</el-descriptions-item>
            <el-descriptions-item label="类别">{{ job.jobCategory }}</el-descriptions-item>
            <el-descriptions-item label="状态">
              <el-tag :type="getJobStatusTagType(job.status)">{{ getJobStatusText(job.status) }}</el-tag>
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
          <el-table-column label="ID" prop="id" width="80" />
          <el-table-column label="状态" prop="status" width="80">
            <template #default="scope">
              <el-tag :type="getJobItemStatusTagType(scope.row.status)">{{ getJobItemStatusText(scope.row.status) }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="题型" width="80">
            <template #default="scope">{{ questionType(scope.row) || '-' }}</template>
          </el-table-column>
          <el-table-column label="题干" min-width="260" :show-overflow-tooltip="true">
            <template #default="scope">{{ questionStem(scope.row) || '-' }}</template>
          </el-table-column>
          <el-table-column label="选项" min-width="100" :show-overflow-tooltip="true">
            <template #default="scope">{{ questionOptionsText(scope.row) || '-' }}</template>
          </el-table-column>
          <el-table-column label="答案" width="100">
            <template #default="scope">{{ questionAnswer(scope.row) || '-' }}</template>
          </el-table-column>
          <el-table-column label="难度" width="90">
            <template #default="scope">{{ questionDifficulty(scope.row) || '-' }}</template>
          </el-table-column>
          <el-table-column label="分值" width="80">
            <template #default="scope">{{ questionScore(scope.row) ?? '-' }}</template>
          </el-table-column>
          <el-table-column label="问题(Issues)" min-width="140" :show-overflow-tooltip="true">
            <template #default="scope">
              <span class="mono">{{ truncate(scope.row.issuesJson) }}</span>
            </template>
          </el-table-column>
          <!-- <el-table-column label="负载(Payload)" min-width="220" :show-overflow-tooltip="true">
            <template #default="scope">
              <span class="mono">{{ truncate(scope.row.payloadJson) }}</span>
            </template>
          </el-table-column> -->
          <el-table-column label="完成时间" prop="finishedTime" width="170" />
          <el-table-column fixed="right" label="操作" width="140">
            <template #default="scope">
              <el-button size="small" icon="Edit" @click="openEditItem(scope.row)"></el-button>
              <el-button size="small" type="danger" icon="Delete" @click="deleteItem(scope.row)"></el-button>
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
      <el-dialog title="编辑明细" top="5vh" width="1380px" v-model="editItemVisible" append-to-body destroy-on-close>
        <QuestionForm v-model="questionModel" :issues="issuesArray" :key="editForm.itemId" ref="qfRef" />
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
  import { usePagination, useListHelpers } from '@/utils/useListHelpers'
  import { getJobStatusText, getJobStatusTagType, getJobItemStatusText, getJobItemStatusTagType } from './data.js'
  import QuestionForm from './components/QuestionForm.vue'
  import { ElMessage, ElMessageBox } from 'element-plus'
  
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
        const metaHeader = (headers && (headers['x-pagination'] || headers['X-Pagination']))
        setFromHeaders(metaHeader)
        if (!p.totalCount || isNaN(Number(p.totalCount))) {
          const totalHeader = headers && (headers['x-total-count'] || headers['X-Total-Count'])
          p.totalCount = totalHeader ? Number(totalHeader) : (Array.isArray(items.value) ? items.value.length : 0)
        }
      },
      complete() { loadingItems.value = false }
    })
  }
  
  const truncate = (s, n = 120) => {
    if (!s) return ''
    return s.length > n ? s.substring(0, n) + '...' : s
  }

  // 从行数据中解析题目信息（优先 resultJson，回退 payloadJson）
  const safeParseJson = (s) => {
    if (!s || typeof s !== 'string') return null
    try { const o = JSON.parse(s); return (o && typeof o === 'object') ? o : null } catch { return null }
  }
  const getQuestionFromRow = (row) => safeParseJson(row?.resultJson) || safeParseJson(row?.payloadJson) || null
  const toLetter = (i) => String.fromCharCode(65 + i)

  const questionType = (row) => getQuestionFromRow(row)?.type || ''
  const questionStem = (row) => getQuestionFromRow(row)?.stem || ''
  const questionOptionsText = (row) => {
    const q = getQuestionFromRow(row)
    if (!q || !Array.isArray(q.options)) return ''
    return q.options.map((t, i) => `${toLetter(i)}.${t}`).join(' ； ')
  }
  const questionAnswer = (row) => getQuestionFromRow(row)?.answer || ''
  const questionDifficulty = (row) => getQuestionFromRow(row)?.difficulty || ''
  const questionScore = (row) => {
    const sc = getQuestionFromRow(row)?.score
    return typeof sc === 'number' ? sc : ''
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
  
  // 任务状态和明细状态相关方法已从 data.js 导入
  // getJobStatusText, getJobStatusTagType, getJobItemStatusText, getJobItemStatusTagType
  
  // 编辑明细
  const editItemVisible = ref(false)
  const saving = ref(false)
  const editForm = reactive({ itemId: 0, resultJson: '', issuesJson: '' })
  const qfRef = ref(null)
  const questionModel = ref({})
  const issuesArray = ref([])
  
  const openEditItem = (row) => {
    editForm.itemId = row.id
    // 解析题目 JSON
    let parsedQuestion = {}
    try {
      parsedQuestion = row.resultJson ? JSON.parse(row.resultJson) : {}
    } catch {
      parsedQuestion = {}
    }
    questionModel.value = parsedQuestion
    // 解析问题数组 JSON
    let parsedIssues = []
    try {
      parsedIssues = row.issuesJson ? JSON.parse(row.issuesJson) : []
    } catch {
      parsedIssues = []
    }
    issuesArray.value = Array.isArray(parsedIssues) ? parsedIssues : []
    editItemVisible.value = true
  }
  
  const saveItem = async () => {
    saving.value = true
    // 表单校验
    const vr = await qfRef.value?.validate()
    if (!vr?.valid) {
      ElMessage.error(vr?.errors?.[0] || '请完善表单')
      saving.value = false
      return
    }
    // 获取结构化数据并序列化
    const { question, issues } = qfRef.value.getData()
    const resultJson = JSON.stringify(question)
    const issuesJson = JSON.stringify(issues)
    await proxy.$api.request({
      method: 'patch',
      url: `/system/jobs/items/${editForm.itemId}`,
      data: { resultJson, issuesJson },
      successMsg: '已保存',
      success() {
        editItemVisible.value = false
        initItems()
        emits('saved')
      },
      complete() { saving.value = false }
    })
  }

  // 假删除：弹窗确认后，本地移除并尝试调用占位接口
  const deleteItem = async (row) => {
    try {
      await ElMessageBox.confirm('确认要删除该明细吗？此为模拟删除，后续将接入真实接口。', '提示', {
        type: 'warning', confirmButtonText: '确定', cancelButtonText: '取消'
      })
    } catch { return }

    // 本地移除
    const id = row?.id
    items.value = (items.value || []).filter(x => x.id !== id)
    if (p.totalCount && p.totalCount > 0) p.totalCount = p.totalCount - 1

    // 尝试调用占位接口（忽略失败）
    try {
      await proxy.$api.request({
        method: 'post',
        url: `/testing/qo/items/${id}/delete`,
        data: { id },
        loading: false
      })
    } catch {}

    ElMessage.success('已删除（模拟）')
  }
  </script>
  
  <style scoped>
  .mono { font-family: ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, "Liberation Mono", monospace; }
  .mt-10 { margin-top: 10px; }
  </style>