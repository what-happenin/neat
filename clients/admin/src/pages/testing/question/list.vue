<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import ImportDialog from '@/components/import/ImportDialog.vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import Pager from '@/components/table/Pager.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination } from '@/composables/useListHelpers'
import { useEnumStore } from '@/stores/enums'
import { exportFile } from '@/utils/file'
import { toPlain } from '@/utils/string'
import EditPage from './edit.vue'

const { proxy } = getCurrentInstance()
const tableRef = ref(null)
const { confirmDelete } = useConfirmDelete(proxy)
const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)
const { fetchPagedList } = useListHelpers(proxy.$api)

// 可配置的导出选项（下拉部分）
const exportOptions = reactive([
  { command: 'csv', label: '导出为 (.csv)' },
  // { command: 'pdf', label: '导出为 PDF (.pdf)' }, // 未来可扩展
])

// 题目类型与难度枚举 (Store)
const enumStore = useEnumStore()
const questionTypeOptions = ref([])
const questionDifficultyOptions = ref([])
const activeStatusOptions = ref([])
const visibleStatusOptions = ref([])

// 题目类型标签颜色映射 (可选：前端覆盖后端配置)
// 如果后端配置了 Color，优先使用后端；如果此处有定义，则覆盖后端。
const questionTypeTags = {
  // 示例：覆盖 ID=1 的颜色
  // 1: 'danger',
}
function getQuestionTypeMeta(v) {
  const item = questionTypeOptions.value.find(x => x.value === v)
  const label = item ? item.label : '-'
  // 优先取前端映射，其次取后端 tag/color，最后为空
  const tag = questionTypeTags[v] || (item ? (item.tag || item.color) : '')
  return { label, tag }
}

// 难度标签颜色映射 (可选：前端覆盖)
const questionDifficultyTags = {
  // 1: 'success',
}
function getQuestionDifficultyMeta(v) {
  const item = questionDifficultyOptions.value.find(x => x.value === v)
  const label = item ? item.label : '-'
  const tag = questionDifficultyTags[v] || (item ? (item.tag || item.color) : '')
  return { label, tag }
}

// 计算序号
const indexMethod = index => (p.pageIndex - 1) * p.pageSize + index + 1

const datas = reactive({
  loading: false,
  keyword: '',
  listData: [],
  multipleSelection: [],
  dialogVisible: false,
  editId: 0,
  // 筛选项
  searchBankId: null,
  searchCategoryId: null,
  searchType: null,
  searchDifficulty: null,
  searchActive: null,
  searchVisible: null,
  // 下拉数据
  bankOptions: [],
  categoryTree: [],
  // 排序
  orderBy: '-CreatedTime', // 默认按创建时间倒序
  // 导出状态
  exportLoading: false,
  // 导入状态
  importDialogVisible: false,
})

// 加载题库选项（轻量 options）
async function loadBankOptions() {
  await proxy.$api.request({
    url: `/api/admin/testing/question-banks/options?limit=200`,
    success(res) {
      const items = (res.data && res.data.items) ? res.data.items : (res.data || [])
      datas.bankOptions = items.map(x => ({ id: x.id, name: x.name }))
    },
  })
}

// 根据题库加载分类树（轻量 options tree）
async function loadCategoryOptions() {
  if (!datas.searchBankId) { datas.categoryTree = []; return }
  await proxy.$api.request({
    url: `/api/admin/testing/question-categories/options?questionBankId=${datas.searchBankId}&includeNone=false&limit=500`,
    success(res) {
      const items = res.data?.items || []
      datas.categoryTree = items
    },
  })
}

async function onBankChanged() {
  datas.searchCategoryId = null
  await loadCategoryOptions()
  await initData()
}

// 构建查询参数（列表和导出复用）
function buildQueryParams() {
  return {
    keyword: datas.keyword,
    questionBankId: datas.searchBankId,
    categoryId: Array.isArray(datas.searchCategoryId)
      ? datas.searchCategoryId[datas.searchCategoryId.length - 1]
      : datas.searchCategoryId,
    type: datas.searchType,
    difficulty: datas.searchDifficulty,
    // 将枚举值 (1/0) 转换为布尔值，或者直接传值如果后端支持
    isActive: datas.searchActive === null ? null : (datas.searchActive === 1),
    isVisible: datas.searchVisible === null ? null : (datas.searchVisible === 1),
    orderBy: datas.orderBy,
  }
}

// 初始化数据（带筛选；使用通用封装）
async function initData() {
  const baseUrl = `/api/admin/testing/questions`
  const query = buildQueryParams()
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

// 表头排序（Element Plus 自定义排序）
function onSortChange({ prop, order }) {
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: 'SortOrder,-Id',
      mapField: { sortOrder: 'SortOrder', createdTime: 'CreatedTime' },
    },
  )
  datas.orderBy = orderBy || 'SortOrder,-Id'
  p.pageIndex = 1
  initData()
}

// 局部更新字段（JSON Patch）
function updateField(id, path, val) {
  proxy.$api.request({
    method: 'patch',
    url: `/api/admin/testing/questions/${id}`,
    data: [{ op: 'replace', path, value: val }],
    loading: true,
    success() { /* 本地已更新，无需刷新 */ },
  })
}

// 多选
function handleSelectionChange(val) { datas.multipleSelection = val }

// 删除
async function deleteByIds(ids) {
  if (!ids?.length) {
    proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
    return
  }
  await confirmDelete({
    url: `/api/admin/testing/questions?ids=${ids.join(',')}`,
    method: 'delete',
    successMsg: '已删除成功',
    onSuccess: () => {
      tableRef.value?.clearSelection?.()
      initData()
    },
  })
}
const deleteItem = id => deleteByIds([id])
function deleteCheckAll() {
  const ids = (datas.multipleSelection || []).map(x => x.id)
  deleteByIds(ids)
}

// 分页事件
const handleSizeChange = val => onSizeChange(val, initData)
const handleCurrentChange = val => onCurrentChange(val, initData)

// 打开新增/编辑
function openAdd() { datas.editId = 0; datas.dialogVisible = true }
function openEdit(id) { datas.editId = id; datas.dialogVisible = true }
const handleSaved = () => initData()

// 导出功能（复用查询参数构建函数）
async function handleExport(format = 'xlsx') {
  await exportFile({
    url: '/testing/question/export',
    params: { ...buildQueryParams(), Format: format }, // 参数名大写 F，匹配后端模型
    onBefore: () => { datas.exportLoading = true },
    onSuccess: (fileName) => {
      proxy.$message.success(`导出成功：${fileName}`)
    },
    onFinally: () => { datas.exportLoading = false },
    api: proxy.$api,
  })
}

async function loadEnums() {
  await enumStore.getEnums(['QuestionType', 'QuestionDifficulty', 'ActiveStatus', 'VisibleStatus'])
  questionTypeOptions.value = enumStore.dict.QuestionType || []
  questionDifficultyOptions.value = enumStore.dict.QuestionDifficulty || []
  activeStatusOptions.value = enumStore.dict.ActiveStatus || []
  visibleStatusOptions.value = enumStore.dict.VisibleStatus || []
}

// 打开导入对话框
function openImport() {
  datas.importDialogVisible = true
}

// 导入成功回调
function handleImportSuccess(result) {
  // 如果有成功导入的数据，刷新列表
  if (result.successCount > 0) {
    initData()
  }
}(async () => {
  await loadBankOptions()
  await loadCategoryOptions()
  await loadEnums()
  await initData()
})()
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '测评管理' }, { title: '题目管理' }]" />

    <ToolbarBox style="margin-bottom: 0px;">
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input
              v-model="datas.keyword"
              class="w-240"
              placeholder="题目内容/标签"
              clearable
              @clear="initData"
              @keyup.enter="initData"
            />

            <!-- 题库筛选（轻量 options） -->
            <el-select
              v-model="datas.searchBankId"
              class="w-200"
              placeholder="所属题库"
              clearable
              filterable
              @change="onBankChanged"
            >
              <el-option v-for="b in datas.bankOptions" :key="b.id" :label="b.name" :value="b.id" />
            </el-select>

            <!-- 题库分类筛选（依赖题库） -->
            <DropdownSelect
              v-model="datas.searchCategoryId"
              :data="datas.categoryTree"
              :props-options="{ label: 'name' }"
              placeholder="题目分类"
              :disabled="!datas.searchBankId"
              :clearable="true"
              @change="initData"
            />

            <!-- 题目类型（与后端枚举保持一致） -->
            <el-select v-model="datas.searchType" class="w-160" placeholder="题目类型" clearable @change="initData">
              <el-option v-for="item in questionTypeOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>

            <!-- 难度（与后端枚举保持一致） -->
            <el-select v-model="datas.searchDifficulty" class="w-160" placeholder="难度" clearable @change="initData">
              <el-option v-for="item in questionDifficultyOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>

            <!-- 状态筛选 -->
            <el-select v-model="datas.searchActive" class="w-160" placeholder="启用状态" clearable @change="initData">
              <el-option v-for="item in activeStatusOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
            <el-select v-model="datas.searchVisible" class="w-160" placeholder="显示状态" clearable @change="initData">
              <el-option v-for="item in visibleStatusOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>

            <el-button type="primary" icon="Search" @click="initData">
              搜索
            </el-button>
          </div>
          <div class="actions-row">
            <el-button type="primary" icon="Plus" @click="openAdd">
              新增
            </el-button>
            <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">
              删除
            </el-button>
            <el-button type="warning" icon="Upload" @click="openImport">
              导入
            </el-button>

            <!-- 导出按钮组 -->
            <el-button-group>
              <el-button type="success" :loading="datas.exportLoading" @click="handleExport('xlsx')">
                <el-icon class="el-icon--left">
                  <Download />
                </el-icon>导出
              </el-button>
              <el-dropdown v-if="exportOptions.length > 0" type="success" @command="(format) => handleExport(format)">
                <el-button type="success" class="el-dropdown__caret-button">
                  <el-icon class="el-icon--right">
                    <arrow-down />
                  </el-icon>
                </el-button>
                <template #dropdown>
                  <el-dropdown-menu>
                    <el-dropdown-item v-for="opt in exportOptions" :key="opt.command" :command="opt.command">
                      {{ opt.label }}
                    </el-dropdown-item>
                  </el-dropdown-menu>
                </template>
              </el-dropdown>
            </el-button-group>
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
          @selection-change="handleSelectionChange"
          @sort-change="onSortChange"
        >
          <el-table-column type="selection" width="45" />
          <el-table-column label="序号" type="index" width="90" :index="indexMethod" />
          <el-table-column label="题目内容" min-width="260">
            <template #default="scope">
              <div class="name-cell">
                <span class="name-ellipsis">{{ toPlain(scope.row.content) }}</span>
              </div>
            </template>
          </el-table-column>
          <el-table-column prop="answer" label="正确答案" width="120" show-overflow-tooltip />
          <!-- 修改：类型列使用标签 -->
          <el-table-column label="类型" width="110" align="center">
            <template #default="scope">
              <el-tag :type="getQuestionTypeMeta(scope.row.type).tag">
                {{ getQuestionTypeMeta(scope.row.type).label }}
              </el-tag>
            </template>
          </el-table-column>
          <!-- 修改：难度列使用标签 -->
          <el-table-column label="难度" width="110" align="center">
            <template #default="scope">
              <el-tag :type="getQuestionDifficultyMeta(scope.row.difficulty).tag">
                {{ getQuestionDifficultyMeta(scope.row.difficulty).label }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="启用" width="90" align="center">
            <template #default="scope">
              <el-switch
                v-model="scope.row.isActive"
                :active-value="true"
                :inactive-value="false"
                @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"
              />
            </template>
          </el-table-column>
          <el-table-column label="显示" width="90" align="center">
            <template #default="scope">
              <el-switch
                v-model="scope.row.isVisible"
                :active-value="true"
                :inactive-value="false"
                @change="updateField(scope.row.id, '/isVisible', scope.row.isVisible)"
              />
            </template>
          </el-table-column>
          <el-table-column label="排序" width="120" align="center" prop="sortOrder" sortable="custom">
            <template #default="scope">
              <el-input-number
                v-model="scope.row.sortOrder"
                size="small"
                :min="-99999999"
                :max="99999999"
                @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)"
              />
            </template>
          </el-table-column>
          <el-table-column prop="score" label="分值" width="80" align="center" />
          <el-table-column prop="createdTime" label="创建时间" width="160" sortable="custom" />
          <el-table-column fixed="right" label="操作" width="120">
            <template #default="scope">
              <el-button size="small" icon="Edit" @click="openEdit(scope.row.id)" />
              <el-button size="small" type="danger" plain icon="Delete" @click="deleteItem(scope.row.id)" />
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

    <!-- 编辑弹窗 -->
    <EditPage :id="datas.editId" v-model="datas.dialogVisible" :as-dialog="true" @saved="handleSaved" />

    <!-- 导入对话框 -->
    <ImportDialog
      v-model="datas.importDialogVisible"
      title="导入题目"
      import-url="/api/admin/testing/questions/import"
      template-url="/api/admin/testing/questions/import/template"
      @success="handleImportSuccess"
    />
  </div>
</template>

<style scoped>
.name-cell { display: flex; align-items: center; min-width: 0; }
.name-ellipsis { flex: 0 1 auto; min-width: 0; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
</style>
