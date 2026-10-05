<script setup>
import { ElMessage, ElMessageBox } from 'element-plus'
import { computed, getCurrentInstance, onMounted, onUnmounted, reactive, ref, watch } from 'vue'
import DateRangePicker from '@/components/control/DateRangePicker.vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import Pager from '@/components/table/Pager.vue'
import { useListHelpers, usePagination } from '@/composables/useListHelpers.js'
import realtime from '@/utils/realtime.js'
import { getJobItemStatusTagType, getJobItemStatusText, jobItemStatusOptions } from './data.js'
import QuestionForm from './item-edit.vue'

// 路由参数传入的 id
const props = defineProps({
  id: { type: [Number, String], default: 0 },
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
// const safeParseJson = (s) => {
//   if (!s || typeof s !== 'string') return null
//   try { const o = JSON.parse(s); return (o && typeof o === 'object') ? o : null } catch { return null }
// }
// const getQuestionFromRow = (row) => safeParseJson(row?.resultJson) || safeParseJson(row?.payloadJson) || null
// const toLetter = (i) => String.fromCharCode(65 + i)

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
    ElMessage.error(vr?.errors?.[0] || proxy.$t('jobs.item.messages.completeForm'))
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
    successMsg: proxy.$t('jobs.item.messages.saved'),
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
    await ElMessageBox.confirm(proxy.$t('jobs.item.messages.deleteConfirm'), proxy.$t('common.tips'), {
      type: 'warning',
      confirmButtonText: proxy.$t('common.confirm'),
      cancelButtonText: proxy.$t('common.cancel'),
    })
  }
  catch { return }

  // 本地移除
  const id = row?.id
  items.value = (items.value || []).filter(x => x.id !== id)
  if (p.totalCount && p.totalCount > 0)
    p.totalCount = p.totalCount - 1

  // 尝试调用占位接口（忽略失败）
  // try {
  //   await proxy.$api.request({
  //     method: 'post',
  //     url: `/testing/qo/items/${id}/delete`,
  //     data: { id },
  //     loading: false
  //   })
  // } catch { }

  ElMessage.success(proxy.$t('jobs.item.messages.deletedMock'))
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
    ElMessage.success(proxy.$t('jobs.item.messages.jobCompleted'))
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
    <location-bar :data="[{ title: $t('jobs.title') }, { title: $t('jobs.list') }, { title: `${$t('jobs.detail')} #${currentId}` }]" />

    <div class="content-box">
      <el-card class="mb-10">
        <el-descriptions :title="$t('jobs.detail')" :column="5" border size="small">
          <el-descriptions-item :label="$t('jobs.id')">
            {{ job.id }}
          </el-descriptions-item>
          <el-descriptions-item :label="$t('jobs.category')">
            {{ job.jobCategory }}
          </el-descriptions-item>
          <el-descriptions-item :label="$t('jobs.status')">
            <el-tag :type="getJobItemStatusTagType(job.status)">
              {{ $t(getJobItemStatusText(job.status)) }}
            </el-tag>
          </el-descriptions-item>
          <el-descriptions-item :label="$t('jobs.total')">
            {{ job.total }}
          </el-descriptions-item>
          <el-descriptions-item :label="$t('jobs.succeeded')">
            {{ job.succeeded }}
          </el-descriptions-item>
          <el-descriptions-item :label="$t('jobs.failed')">
            {{ job.failed }}
          </el-descriptions-item>
          <el-descriptions-item :label="`${$t('jobs.progress')}(%)`">
            <el-progress :percentage="job.progress" :status="job.status === 3 ? 'exception' : (job.progress === 100 ? 'success' : '')" />
          </el-descriptions-item>
          <el-descriptions-item :label="$t('jobs.startedAt')">
            {{ job.startedAt }}
          </el-descriptions-item>
          <el-descriptions-item :label="$t('jobs.finishedAt')">
            {{ job.finishedAt }}
          </el-descriptions-item>
          <el-descriptions-item :label="$t('jobs.createdTime')">
            {{ job.createdTime }}
          </el-descriptions-item>
        </el-descriptions>
      </el-card>

      <ToolbarBox style="margin: 0 0px 8px 0px;">
        <template #default>
          <div class="lc-toolbar">
            <div class="filters-row">
              <el-select v-model="filters.status" class="w-160" :placeholder="$t('jobs.item.statusPlaceholder')" clearable @change="onFiltersChanged">
                <el-option v-for="opt in jobItemStatusOptions" :key="opt.value" :label="$t(opt.label)" :value="opt.value" />
              </el-select>
              <div class="ctrl">
                <DateRangePicker
                  v-model="filters.finishedRange"
                  :start-placeholder="$t('jobs.startTime')"
                  :end-placeholder="$t('jobs.endTime')"
                  @change="onFiltersChanged"
                />
              </div>
              <el-button type="primary" icon="Search" @click="initItems">
                {{ $t('common.search') }}
              </el-button>
            </div>
            <div class="actions-row">
              <!-- <el-button type="primary" icon="MagicStick" @click="openImportDialog" :disabled="!currentId">{{ $t('jobs.item.import') }}</el-button> -->
              <!-- <el-button icon="Refresh" @click="initItems">刷新</el-button> -->
              <el-button plain icon="ArrowLeft" @click="$common.back()">
                {{ $t('jobs.item.back') }}
              </el-button>
            </div>
          </div>
        </template>
      </ToolbarBox>

      <el-card>
        <el-table v-loading="loadingItems" :data="items" row-key="id" stripe>
          <el-table-column :label="$t('jobs.item.id')" prop="id" width="80" />
          <el-table-column :label="$t('jobs.item.status')" prop="status" width="80">
            <template #default="scope">
              <el-tag :type="getJobItemStatusTagType(scope.row.status)">
                {{ $t(getJobItemStatusText(scope.row.status)) }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column :label="$t('jobs.item.payload')" min-width="260" :show-overflow-tooltip="true">
            <template #default="scope">
              <span class="mono">{{ truncate(scope.row.payloadJson) }}</span>
            </template>
          </el-table-column>
          <el-table-column :label="$t('jobs.item.result')" min-width="260" :show-overflow-tooltip="true">
            <template #default="scope">
              <span class="mono">{{ truncate(scope.row.resultJson) }}</span>
            </template>
          </el-table-column>
          <el-table-column :label="$t('jobs.item.issues')" min-width="140" :show-overflow-tooltip="true">
            <template #default="scope">
              <span class="mono">{{ truncate(scope.row.issuesJson) }}</span>
            </template>
          </el-table-column>
          <el-table-column :label="$t('jobs.item.finishedTime')" prop="finishedTime" width="170" />
          <el-table-column fixed="right" :label="$t('jobs.item.operation')" width="140">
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
      :title="$t('jobs.item.editTitle')"
      top="5vh"
      width="1380px"
      append-to-body
      destroy-on-close
    >
      <QuestionForm :key="editForm.itemId" ref="qfRef" v-model="questionModel" :payload="payloadModel" :issues="issuesArray" />
      <template #footer>
        <el-button @click="editItemVisible = false">
          {{ $t('jobs.item.cancel') }}
        </el-button>
        <el-button type="primary" :loading="saving" @click="saveItem">
          {{ $t('common.confirm') }}
        </el-button>
      </template>
    </el-dialog>

    <!-- 导入题库对话框（题库/分类下拉选择） -->
    <el-dialog v-model="importVisible" :title="$t('jobs.item.importTitle')" width="460px" append-to-body destroy-on-close>
      <!-- 新增：导入说明（轻提示） -->
      <el-alert
        class="mb-10"
        type="info"
        show-icon
        :closable="false"
        :description="$t('jobs.item.importTip')"
      />
      <!-- 紧凑表单：更舒适的观感 -->
      <el-form :model="importForm" label-width="88px" size="small" label-position="left">
        <el-form-item required prop="questionBankId" :label="$t('jobs.item.importBank')">
          <el-select
            v-model="importForm.questionBankId"
            :placeholder="$t('jobs.item.selectBank')"
            clearable
            filterable
            @change="onImportBankChanged"
          >
            <el-option v-for="b in importBankOptions" :key="b.id" :label="b.name" :value="b.id" />
          </el-select>
        </el-form-item>
        <el-form-item required prop="categoryId" :label="$t('jobs.item.importCategory')">
          <DropdownSelect
            v-model="importForm.categoryId"
            :data="importCategoryTree"
            :props-options="{ label: 'name' }"
            :placeholder="$t('common.placeholder.select')"
            :disabled="!importForm.questionBankId"
            :clearable="true"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="importVisible = false">
          {{ $t('jobs.item.cancel') }}
        </el-button>
        <el-button type="primary" :loading="importing" @click="confirmImport">
          {{ $t('common.confirm') }}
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
