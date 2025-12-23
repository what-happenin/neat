<template>
  <div class="mainbody">
    <dt-location :data="[{ title: '测评管理' }, { title: '题目管理' }]"></dt-location>

    <dt-toolbar-box style="margin-bottom: 0px;">
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input class="w-240" placeholder="题目内容/标签" v-model="datas.keyword" @clear="initData"
              @keyup.enter.native="initData" clearable />

            <!-- 题库筛选（轻量 options） -->
            <el-select class="w-200" v-model="datas.searchBankId" placeholder="所属题库" clearable filterable @change="onBankChanged">
              <el-option v-for="b in datas.bankOptions" :key="b.id" :label="b.name" :value="b.id" />
            </el-select>

            <!-- 题库分类筛选（依赖题库） -->
            <dt-dropdown-select
              v-model="datas.searchCategoryId"
              :data="datas.categoryTree"
              :props-options="{ label: 'name' }"
              placeholder="题目分类"
              :disabled="!datas.searchBankId"
              :clearable="true"
              @change="initData"
            />

            <!-- 题目类型（与后端枚举保持一致） -->
            <el-select class="w-160" v-model="datas.searchType" placeholder="题目类型" clearable @change="initData">
              <el-option label="判断题" :value="1" />
              <el-option label="单选题" :value="2" />
              <el-option label="多选题" :value="3" />
              <el-option label="填空题" :value="4" />
              <el-option label="计算题" :value="5" />
              <el-option label="问答题" :value="6" />
              <el-option label="B型题" :value="7" />
              <el-option label="实操题" :value="8" />
            </el-select>

            <!-- 难度（与后端枚举保持一致） -->
            <el-select class="w-160" v-model="datas.searchDifficulty" placeholder="难度" clearable @change="initData">
              <el-option label="简单" :value="1" />
              <el-option label="中等" :value="2" />
              <el-option label="困难" :value="3" />
            </el-select>

            <!-- 状态筛选 -->
            <el-select class="w-160" v-model="datas.searchActive" placeholder="启用状态" clearable @change="initData">
              <el-option label="启用" :value="true" />
              <el-option label="禁用" :value="false" />
            </el-select>
            <el-select class="w-160" v-model="datas.searchVisible" placeholder="显示状态" clearable @change="initData">
              <el-option label="显示" :value="true" />
              <el-option label="隐藏" :value="false" />
            </el-select>

            <el-button type="primary" icon="Search" @click="initData">搜索</el-button>
          </div>
          <div class="actions-row">
            <el-button type="primary" icon="Plus" @click="openAdd">新增</el-button>
            <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">删除</el-button>
            <el-button type="warning" icon="Upload" @click="openImport">导入</el-button>
            
            <!-- 导出按钮组 -->
            <el-button-group>
              <el-button type="success" @click="handleExport('xlsx')" :loading="datas.exportLoading">
                <el-icon class="el-icon--left"><Download /></el-icon>导出
              </el-button>
              <el-dropdown v-if="exportOptions.length > 0" @command="(format) => handleExport(format)" type="success">
                <el-button type="success" class="el-dropdown__caret-button">
                  <el-icon class="el-icon--right"><arrow-down /></el-icon>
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
    </dt-toolbar-box>

    <div class="content-box">
      <el-card class="table-card">
        <el-table ref="tableRef" v-loading="datas.loading" :data="datas.listData" row-key="id" stripe class="table-list"
          @selection-change="handleSelectionChange" @sort-change="onSortChange">
          <el-table-column type="selection" width="45"></el-table-column>
          <el-table-column label="序号" type="index" width="90" :index="indexMethod" />
          <el-table-column label="题目内容" min-width="260">
            <template #default="scope">
              <div class="name-cell">
                <span class="name-ellipsis">{{ toPlain(scope.row.content) }}</span>
              </div>
            </template>
          </el-table-column>
          <el-table-column prop="answer" label="正确答案" width="120" show-overflow-tooltip/>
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
              <el-switch :active-value="true" :inactive-value="false" v-model="scope.row.isActive"
                @change="updateField(scope.row.id, '/isActive', scope.row.isActive)" />
            </template>
          </el-table-column>
          <el-table-column label="显示" width="90" align="center">
            <template #default="scope">
              <el-switch :active-value="true" :inactive-value="false" v-model="scope.row.isVisible"
                @change="updateField(scope.row.id, '/isVisible', scope.row.isVisible)" />
            </template>
          </el-table-column>
          <el-table-column label="排序" width="120" align="center" prop="sortOrder" :sortable="'custom'">
            <template #default="scope">
              <el-input-number size="small" v-model="scope.row.sortOrder"
                @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)"
                :min="-99999999" :max="99999999" />
            </template>
          </el-table-column>
          <el-table-column prop="score" label="分值" width="80" align="center"/>
          <el-table-column prop="createdTime" label="创建时间" width="160" :sortable="'custom'"></el-table-column>
          <el-table-column fixed="right" label="操作" width="120">
            <template #default="scope">
              <el-button size="small" icon="Edit" @click="openEdit(scope.row.id)" />
              <el-button size="small"  type="danger" plain icon="Delete" @click="deleteItem(scope.row.id)" />
            </template>
          </el-table-column>
        </el-table>
      </el-card>

      <Pager :pageIndex="p.pageIndex" :pageSize="p.pageSize" :totalCount="p.totalCount"
        @update:pageSize="val => handleSizeChange(val)" @update:pageIndex="val => handleCurrentChange(val)" />
    </div>

    <!-- 编辑弹窗 -->
    <EditPage v-model="datas.dialogVisible" :asDialog="true" :id="datas.editId" @saved="handleSaved" />

    <!-- 导入对话框 -->
    <ImportDialog
      v-model="datas.importDialogVisible"
      title="导入题目"
      import-url="/testing/question/import"
      template-url="/testing/question/import/template"
      @success="handleImportSuccess"
    />
  </div>
</template>

<script setup>
import { ref, reactive, getCurrentInstance } from 'vue'
import DtToolbarBox from '@/components/layout/DtToolbarBox.vue'
import DtDropdownSelect from '@/components/control/DtDropdownSelect.vue'
import EditPage from './edit.vue'
import Pager from '@/components/table/Pager.vue'
import ImportDialog from '@/components/import/ImportDialog.vue'
import { usePagination, useConfirmDelete, useListHelpers, buildOrderByFromSort } from '@/utils/useListHelpers'
import { toPlain } from '@/utils/stringUtils'
import { exportFile } from '@/utils/fileUtils'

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

// 题目类型与难度枚举标签（仅本页面使用）
const questionTypeMeta = {
  1: { label: '判断题', tag: 'info' },
  2: { label: '单选题', tag: '' },
  3: { label: '多选题', tag: 'success' },
  4: { label: '填空题', tag: 'warning' },
  5: { label: '计算题', tag: 'danger' },
  6: { label: '问答题', tag: '' },
  7: { label: 'B型题', tag: 'info' },
  8: { label: '实操题', tag: 'danger' },
}
const getQuestionTypeMeta = (v) => questionTypeMeta[v] || { label: '-', tag: '' }

const questionDifficultyMeta = {
  1: { label: '简单', tag: 'success' },
  2: { label: '中等', tag: 'warning' },
  3: { label: '困难', tag: 'danger' },
}
const getQuestionDifficultyMeta = (v) => questionDifficultyMeta[v] || { label: '-', tag: '' }


// 计算序号
const indexMethod = (index) => (p.pageIndex - 1) * p.pageSize + index + 1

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
const loadBankOptions = async () => {
  await proxy.$api.request({
    url: `/testing/question-bank/options?limit=200`,
    success(res) {
      const items = (res.data && res.data.items) ? res.data.items : (res.data || [])
      datas.bankOptions = items.map(x => ({ id: x.id, name: x.name }))
    }
  })
}

// 根据题库加载分类树（轻量 options tree）
const loadCategoryOptions = async () => {
  if (!datas.searchBankId) { datas.categoryTree = []; return }
  await proxy.$api.request({
    url: `/testing/question-category/options?questionBankId=${datas.searchBankId}&includeNone=false&limit=500`,
    success(res) {
      const items = res.data?.items || []
      datas.categoryTree = items
    }
  })
}

const onBankChanged = async () => {
  datas.searchCategoryId = null
  await loadCategoryOptions()
  await initData()
}

// 构建查询参数（列表和导出复用）
const buildQueryParams = () => ({
  keyword: datas.keyword,
  questionBankId: datas.searchBankId,
  categoryId: Array.isArray(datas.searchCategoryId) 
    ? datas.searchCategoryId[datas.searchCategoryId.length - 1] 
    : datas.searchCategoryId,
  type: datas.searchType,
  difficulty: datas.searchDifficulty,
  isActive: datas.searchActive,
  isVisible: datas.searchVisible,
  orderBy: datas.orderBy,
})

// 初始化数据（带筛选；使用通用封装）
const initData = async () => {
  const baseUrl = `/testing/question`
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
    onFinally: () => { datas.loading = false }
  })
}

// 表头排序（Element Plus 自定义排序）
const onSortChange = ({ prop, order }) => {
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: 'SortOrder,-Id',
      mapField: { sortOrder: 'SortOrder', createdTime: 'CreatedTime' },
    }
  )
  datas.orderBy = orderBy || 'SortOrder,-Id'
  p.pageIndex = 1
  initData()
}

// 局部更新字段（JSON Patch）
const updateField = (id, path, val) => {
  proxy.$api.request({
    method: 'patch',
    url: `/testing/question/${id}`,
    data: [{ op: 'replace', path, value: val }],
    loading: true,
    success () { /* 本地已更新，无需刷新 */ }
  })
}

// 多选
const handleSelectionChange = (val) => { datas.multipleSelection = val }

// 删除
const deleteByIds = async (ids) => {
  if (!ids?.length) {
    proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
    return
  }
  await confirmDelete({
    url: `/testing/question?ids=${ids.join(',')}`,
    method: 'delete',
    successMsg: '已删除成功',
    onSuccess: () => {
      tableRef.value?.clearSelection?.()
      initData()
    }
  })
}
const deleteItem = (id) => deleteByIds([id])
const deleteCheckAll = () => {
  const ids = (datas.multipleSelection || []).map(x => x.id)
  deleteByIds(ids)
}

// 分页事件
const handleSizeChange = (val) => onSizeChange(val, initData)
const handleCurrentChange = (val) => onCurrentChange(val, initData)

// 打开新增/编辑
const openAdd = () => { datas.editId = 0; datas.dialogVisible = true }
const openEdit = (id) => { datas.editId = id; datas.dialogVisible = true }
const handleSaved = () => initData()

// 导出功能（复用查询参数构建函数）
const handleExport = async (format = 'xlsx') => {
  await exportFile({
    url: '/testing/question/export',
    params: { ...buildQueryParams(), Format: format }, // 参数名大写 F，匹配后端模型
    onBefore: () => { datas.exportLoading = true },
    onSuccess: (fileName) => {
      proxy.$message.success(`导出成功：${fileName}`)
    },
    onFinally: () => { datas.exportLoading = false },
    api: proxy.$api
  })
}

// 打开导入对话框
const openImport = () => {
  datas.importDialogVisible = true
}

// 导入成功回调
const handleImportSuccess = (result) => {
  // 如果有成功导入的数据，刷新列表
  if (result.successCount > 0) {
    initData()
  }
}

;(async () => {
  await loadBankOptions()
  await loadCategoryOptions()
  await initData()
})()
</script>

<style scoped>
.name-cell { display: flex; align-items: center; min-width: 0; }
.name-ellipsis { flex: 0 1 auto; min-width: 0; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
</style>
