<script setup>
import { ElMessage, ElMessageBox } from 'element-plus'
import { computed, getCurrentInstance, onMounted, onUnmounted, reactive, ref, watch } from 'vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import Pager from '@/components/table/Pager.vue'
import { useListHelpers, usePagination } from '@/composables/useListHelpers.js'
import realtime from '@/utils/realtime.js'
import { getJobItemStatusTagType, getJobItemStatusText, jobItemStatusOptions } from './data.js'
import QuestionForm from './item-edit.vue'

// 路由参数传入的 id
const props = defineProps({
  id: { type: Number, default: 0 },
})

const { proxy } = getCurrentInstance()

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

const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)
const items = ref([])
const loadingItems = ref(false)

const filters = reactive({ status: null, finishedRange: [] })

const { fetchPagedList } = useListHelpers(proxy.$api)

const currentId = computed(() => props.id || job.id || 0)

function onFiltersChanged() {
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
      query.FinishedTimeStart = new Date(start).toISOString()
    if (end)
      query.FinishedTimeEnd = new Date(end).toISOString()
  }
  return query
}

async function initJob() {
  if (!currentId.value)
    return
  await proxy.$api.request({
    url: `/api/admin/system/jobs/${currentId.value}`,
    loading: true,
    success(res) {
      Object.assign(job, res.data || {})
    },
  })
}

async function initItems() {
  if (!currentId.value)
    return
  const baseUrl = `/api/admin/system/jobs/${currentId.value}/items`
  await fetchPagedList({
    url: baseUrl,
    query: buildQuery(),
    makeBaseParams: () => attachParams([]),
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

// 从行数据中解析题目信息（优先 resultJson，回退 payloadJson）
function safeParseJson(s) {
  if (!s || typeof s !== 'string')
    return null
  try { const o = JSON.parse(s); return (o && typeof o === 'object') ? o : null }
  catch { return null }
}
const getQuestionFromRow = row => safeParseJson(row?.resultJson) || safeParseJson(row?.payloadJson) || null
const toLetter = i => String.fromCharCode(65 + i)

const questionType = row => getQuestionFromRow(row)?.type || ''
const questionStem = row => getQuestionFromRow(row)?.stem || ''
function questionOptionsText(row) {
  const q = getQuestionFromRow(row)
  if (!q || !Array.isArray(q.options))
    return ''
  return q.options.map((t, i) => `${toLetter(i)}.${t}`).join(' ； ')
}
const questionAnswer = row => getQuestionFromRow(row)?.answer || ''
const questionDifficulty = row => getQuestionFromRow(row)?.difficulty || ''
function questionScore(row) {
  const sc = getQuestionFromRow(row)?.score
  return typeof sc === 'number' ? sc : ''
}

const handleSizeChange = val => onSizeChange(val, initItems)
const handleCurrentChange = val => onCurrentChange(val, initItems)

// 编辑明细
const editItemVisible = ref(false)
const saving = ref(false)
const editForm = reactive({ itemId: 0, resultJson: '', issuesJson: '' })
const qfRef = ref(null)
const questionModel = ref({})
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
    url: `/api/admin/system/jobs/items/${editForm.itemId}`,
    data: { resultJson, issuesJson },
    successMsg: '已保存',
    success() {
      editItemVisible.value = false
      initItems()
    },
    complete() { saving.value = false },
  })
}

// 假删除：弹窗确认后，本地移除并尝试调用占位接口
async function deleteItem(row) {
  try {
    await ElMessageBox.confirm('确认要删除该明细吗？此为模拟删除，后续将接入真实接口。', '提示', {
      type: 'warning',
      confirmButtonText: '确定',
      cancelButtonText: '取消',
    })
  }
  catch { return }

  // 本地移除
  const id = row?.id
  items.value = (items.value || []).filter(x => x.id !== id)
  if (p.totalCount && p.totalCount > 0)
    p.totalCount = p.totalCount - 1

  // 尝试调用占位接口（忽略失败）
  try {
    await proxy.$api.request({
      method: 'post',
      url: `/testing/qo/items/${id}/delete`,
      data: { id },
      loading: false,
    })
  }
  catch { }

  ElMessage.success('已删除（模拟）')
}

// 一键入库（最简版）
const importVisible = ref(false)
const importing = ref(false)
const importForm = reactive({ questionBankId: null, categoryId: null })
const importBankOptions = ref([]) // 题库下拉
const importCategoryTree = ref([]) // 分类树下拉

// 加载题库 options（与题目编辑页相同接口）
async function loadImportBankOptions() {
  await proxy.$api.request({
    url: `/api/admin/testing/question-banks/options?limit=200`,
    success(res) {
      const items = (res.data && res.data.items) ? res.data.items : (res.data || [])
      importBankOptions.value = items.map(x => ({ id: x.id, name: x.name }))
    },
  })
}
// 加载分类 options（与题目编辑页一致：按题库过滤）
async function loadImportCategoryOptions() {
  if (!importForm.questionBankId) { importCategoryTree.value = []; return }
  await proxy.$api.request({
    url: `/api/admin/testing/question-categories/options?questionBankId=${importForm.questionBankId}&includeNone=false&limit=500`,
    success(res) {
      const items = res.data?.items || res.data || []
      importCategoryTree.value = items
    },
  })
}

// 题库切换联动分类
async function onImportBankChanged() {
  importForm.categoryId = null
  await loadImportCategoryOptions()
}

function openImportDialog() {
  importForm.questionBankId = null
  importForm.categoryId = null
  importVisible.value = true

  loadImportBankOptions()
}

async function confirmImport() {
  if (!currentId.value)
    return
  if (!importForm.questionBankId || !importForm.categoryId) {
    ElMessage.error('请先选择题库与分类')
    return
  }
  try {
    await ElMessageBox.confirm(`确认将任务 #${currentId.value} 的通过项批量入库到 题库ID=${importForm.questionBankId}，分类ID=${importForm.categoryId} 吗？`, '确认入库', {
      type: 'warning',
      confirmButtonText: '确定',
      cancelButtonText: '取消',
    })
  }
  catch { return }

  importing.value = true
  try {
    const res = await proxy.$api.request({
      method: 'post',
      url: `/api/admin/testing/qo/jobs/${currentId.value}/import`,
      data: { questionBankId: importForm.questionBankId, categoryId: importForm.categoryId },
      loading: true,
    })
    const data = res?.data || {}
    ElMessage.success(`导入完成：新增 ${data.imported || 0}，跳过 ${data.skipped || 0}，失败 ${data.failed || 0}`)
    importVisible.value = false
    // 可选：刷新任务明细或进度
    await initItems()
  }
  catch (e) {
    // 统一错误提示由拦截器处理
  }
  finally {
    importing.value = false
  }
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
    ElMessage.success('任务处理完成')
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
  <div class="mainbody">
    <location-bar :data="[{ title: '题库工具' }, { title: '题目整理' }, { title: `任务 #${currentId}` }]" />

    <div class="content-box">
      <el-card class="mb-10">
        <el-descriptions title="任务信息" :column="5" border size="small">
          <el-descriptions-item label="ID">
            {{ job.id }}
          </el-descriptions-item>
          <el-descriptions-item label="类别">
            {{ job.jobCategory }}
          </el-descriptions-item>
          <el-descriptions-item label="状态">
            <el-tag :type="getJobItemStatusTagType(job.status)">
              {{ getJobItemStatusText(job.status) }}
            </el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="总数">
            {{ job.total }}
          </el-descriptions-item>
          <el-descriptions-item label="成功">
            {{ job.succeeded }}
          </el-descriptions-item>
          <el-descriptions-item label="失败">
            {{ job.failed }}
          </el-descriptions-item>
          <el-descriptions-item label="进度(%)">
            <el-progress :percentage="job.progress" :status="job.status === 3 ? 'exception' : (job.progress === 100 ? 'success' : '')" />
          </el-descriptions-item>
          <el-descriptions-item label="开始时间">
            {{ job.startedAt }}
          </el-descriptions-item>
          <el-descriptions-item label="完成时间">
            {{ job.finishedAt }}
          </el-descriptions-item>
          <el-descriptions-item label="创建时间">
            {{ job.createdTime }}
          </el-descriptions-item>
        </el-descriptions>
      </el-card>

      <ToolbarBox style="margin: 0 0px 8px 0px;">
        <template #default>
          <div class="lc-toolbar">
            <div class="filters-row">
              <el-select v-model="filters.status" class="w-160" placeholder="明细状态" clearable @change="onFiltersChanged">
                <el-option v-for="opt in jobItemStatusOptions" :key="opt.value" :label="opt.label" :value="opt.value" />
              </el-select>
              <div class="ctrl">
                <el-date-picker
                  v-model="filters.finishedRange"
                  class="block"
                  type="datetimerange"
                  range-separator="~"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                  @change="onFiltersChanged"
                />
              </div>
              <el-button type="primary" icon="Search" @click="initItems">
                搜索
              </el-button>
            </div>
            <div class="actions-row">
              <el-button type="primary" icon="MagicStick" :disabled="!currentId" @click="openImportDialog">
                导入题库
              </el-button>
              <!-- <el-button icon="Refresh" @click="initItems">刷新</el-button> -->
              <el-button plain icon="ArrowLeft" @click="$common.back()">
                返回
              </el-button>
            </div>
          </div>
        </template>
      </ToolbarBox>

      <el-card>
        <el-table v-loading="loadingItems" :data="items" row-key="id" stripe>
          <el-table-column label="ID" prop="id" width="80" />
          <el-table-column label="状态" prop="status" width="80">
            <template #default="scope">
              <el-tag :type="getJobItemStatusTagType(scope.row.status)">
                {{ getJobItemStatusText(scope.row.status) }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="题型" width="80">
            <template #default="scope">
              {{ questionType(scope.row) || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="题干" min-width="260" :show-overflow-tooltip="true">
            <template #default="scope">
              {{ questionStem(scope.row) || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="选项" min-width="100" :show-overflow-tooltip="true">
            <template #default="scope">
              {{ questionOptionsText(scope.row) || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="答案" width="100" :show-overflow-tooltip="true">
            <template #default="scope">
              {{ questionAnswer(scope.row) || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="难度" width="90">
            <template #default="scope">
              {{ questionDifficulty(scope.row) || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="分值" width="80">
            <template #default="scope">
              {{ questionScore(scope.row) ?? '-' }}
            </template>
          </el-table-column>
          <el-table-column label="问题(Issues)" min-width="140" :show-overflow-tooltip="true">
            <template #default="scope">
              <span class="mono">{{ truncate(scope.row.issuesJson) }}</span>
            </template>
          </el-table-column>
          <el-table-column label="完成时间" prop="finishedTime" width="170" />
          <el-table-column fixed="right" label="操作" width="140">
            <template #default="scope">
              <el-button size="small" icon="Edit" @click="openEditItem(scope.row)" />
              <el-button size="small" plain type="danger" icon="Delete" @click="deleteItem(scope.row)" />
            </template>
          </el-table-column>
        </el-table>

        <div class="mt-10">
          <Pager
            :page-index="p.pageIndex"
            :page-size="p.pageSize"
            :total-count="p.totalCount"
            @update:page-size="val => handleSizeChange(val)"
            @update:page-index="val => handleCurrentChange(val)"
          />
        </div>
      </el-card>
    </div>

    <!-- <div class="footer-box">
      <div class="footer-btn">
        <el-button plain @click="$common.back()">返回上一页</el-button>
      </div>
    </div> -->

    <!-- 明细修正对话框：仅作为页面内弹窗，不再嵌套在详情弹窗里 -->
    <el-dialog
      v-model="editItemVisible"
      title="编辑明细"
      top="5vh"
      width="1380px"
      append-to-body
      destroy-on-close
    >
      <QuestionForm :key="editForm.itemId" ref="qfRef" v-model="questionModel" :issues="issuesArray" />
      <template #footer>
        <el-button @click="editItemVisible = false">
          取 消
        </el-button>
        <el-button type="primary" :loading="saving" @click="saveItem">
          保 存
        </el-button>
      </template>
    </el-dialog>

    <!-- 导入题库对话框（题库/分类下拉选择） -->
    <el-dialog v-model="importVisible" title="导入题库" width="460px" append-to-body destroy-on-close>
      <!-- 新增：导入说明（轻提示） -->
      <el-alert
        class="mb-10"
        type="info"
        show-icon
        :closable="false"
        description="说明：将当前任务中“状态为【已成功】”的明细，批量导入到所选题库的指定分类。重复题目会自动跳过，完成后会提示新增/跳过/失败数量。"
      />
      <!-- 紧凑表单：更舒适的观感 -->
      <el-form :model="importForm" label-width="88px" size="small" label-position="left">
        <el-form-item required prop="questionBankId" label="题库">
          <el-select
            v-model="importForm.questionBankId"
            placeholder="请选择题库"
            clearable
            filterable
            @change="onImportBankChanged"
          >
            <el-option v-for="b in importBankOptions" :key="b.id" :label="b.name" :value="b.id" />
          </el-select>
        </el-form-item>
        <el-form-item required prop="categoryId" label="题目分类">
          <DropdownSelect
            v-model="importForm.categoryId"
            :data="importCategoryTree"
            :props-options="{ label: 'name' }"
            placeholder="请选择"
            :disabled="!importForm.questionBankId"
            :clearable="true"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="importVisible = false">
          取 消
        </el-button>
        <el-button type="primary" :loading="importing" @click="confirmImport">
          确 定
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.mono {
  font-family: ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, "Liberation Mono", monospace;
}

.mt-10 { margin-top: 10px; }
.mb-10 { margin-bottom: 10px; }

.toolbar {
  display: flex;
  gap: 8px;
  align-items: center;
}

/* 覆盖全局样式 */
:deep(.toolbar-box){
  margin: 0 0px 8px 0px;
}
</style>
