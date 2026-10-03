<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import Pager from '@/components/table/Pager.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination } from '@/composables/useListHelpers'
// 内容模块内的枚举封装（仅本模块使用）
import { contentTypeOptions, getContentTypeMeta } from './data.js'
// 全局注册的 LocationBar 直接使用，无需本地导入
import EditPage from './edit.vue'

// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)

// 通用删除确认
const { confirmDelete } = useConfirmDelete(proxy)

// 使用通用分页
const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)

// 通用列表请求工具
const { fetchPagedList } = useListHelpers(proxy.$api)

// 加载课程选项
async function loadCourseOptions() {
  await proxy.$api.request({
    url: `/api/admin/learning/courses/options?limit=200`,
    success(res) {
      const items = res.data?.items || []
      datas.courseOptions = items.map(x => ({ id: x.id, name: x.name }))
    },
  })
}

// 章节选项加载（供筛选使用，单选）
async function loadChapterOptions() {
  if (!datas.searchCourseId) { datas.parentList = []; datas.searchParentId = null; return }
  await proxy.$api.request({
    // 使用 options 接口，并开启 includeNone，提供“无父级”虚拟节点，便于清空为顶级
    // 注意：GET 请求不要使用 data 传参，浏览器将忽略 body；改用查询字符串或 params。
    url: `/api/admin/learning/chapters/options?courseId=${encodeURIComponent(datas.searchCourseId)}&includeNone=false`,
    method: 'get',
    success(res) { datas.chapterOptions = (res.data?.items) || [] },
  })
}

// 计算序号：与分页联动
function indexMethod(index) {
  return (p.pageIndex - 1) * p.pageSize + index + 1
}

// 定义属性
const datas = reactive({
  loading: false,
  keyword: '',
  listData: [],
  multipleSelection: [],
  // 弹窗相关
  dialogVisible: false,
  editId: 0,
  // 筛选项
  courseOptions: [],
  searchCourseId: null,
  chapterOptions: [],
  searchChapterId: null, // 单选章节筛选
  searchContentType: null, // 2=文档 11=实训任务
  searchActive: null, // true=启用 false=禁用
  // 排序
  orderBy: 'SortOrder,-Id',
})

// 初始化数据（带筛选）
async function initData() {
  const baseUrl = `/api/admin/learning/contents`
  const query = {
    keyword: datas.keyword,
    courseId: datas.searchCourseId,
    chapterId: datas.searchChapterId,
    includeChildren: true, // 父章节筛选可包含子孙
    contentType: datas.searchContentType,
    isActive: datas.searchActive,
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
    onFinally: () => { datas.loading = false },
  })
}

// 修改部分字段（JSON Patch）
function updateField(id, path, val) {
  proxy.$api.request({
    method: 'patch',
    url: `/api/admin/learning/contents/${id}`,
    data: [{ op: 'replace', path, value: val }],
    loading: true,
    success() { /* 提交成功后列表已本地更新，无需刷新 */ },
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

// 多选
function handleSelectionChange(val) {
  datas.multipleSelection = val
}

// 课程变化时，刷新父级列表与数据
async function onCourseChanged() {
  await loadChapterOptions()
  await initData()
}

// 统一单个/批量删除
async function deleteByIds(ids) {
  if (!ids?.length) {
    proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
    return
  }
  await confirmDelete({
    url: `/api/admin/learning/contents?ids=${ids.join(',')}`,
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

// 打开新增弹框
function openAdd() {
  datas.editId = 0
  datas.dialogVisible = true
}

// 打开编辑弹框
function openEdit(id) {
  datas.editId = id
  datas.dialogVisible = true
}

// 保存后回调（刷新列表）
function handleSaved() {
  initData()
}

// 执行初始化
loadCourseOptions()
// loadChapterOptions()
initData()
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '教学管理' }, { title: '章节内容管理' }]" />

    <ToolbarBox style="margin-bottom: 0px;">
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input
              v-model="datas.keyword"
              class="w-240"
              placeholder="标题"
              clearable
              @clear="initData"
              @keyup.enter.native="initData"
            />

            <!-- 课程筛选（必须先选课程） -->
            <el-select
              v-model="datas.searchCourseId"
              class="w-200"
              placeholder="所属课程"
              clearable
              filterable
              @change="onCourseChanged"
            >
              <el-option v-for="c in datas.courseOptions" :key="c.id" :label="c.name" :value="c.id" />
            </el-select>

            <!-- 章节筛选（树，受课程约束） -->
            <DropdownSelect
              v-model="datas.searchChapterId"
              :data="datas.chapterOptions"
              :props-options="{ label: 'name' }"
              :disabled="!datas.searchCourseId"
              :clearable="true"
              placeholder="所属章节"
              @change="initData"
            />

            <!-- 内容类型（仅文档/实训任务） -->
            <el-select v-model="datas.searchContentType" class="w-160" placeholder="内容类型" clearable @change="initData">
              <el-option v-for="opt in contentTypeOptions" :key="opt.value" :label="opt.label" :value="opt.value" />
            </el-select>

            <el-select v-model="datas.searchActive" class="w-160" placeholder="启用状态" clearable @change="initData">
              <el-option label="启用" :value="true" />
              <el-option label="禁用" :value="false" />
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
          <el-table-column label="序号" type="index" width="100" :index="indexMethod" />
          <el-table-column
            label="标题"
            prop="title"
            min-width="220"
            :show-overflow-tooltip="true"
          />
          <el-table-column label="所属章节" prop="chapterName" width="180" :show-overflow-tooltip="true">
            <template #default="scope">
              <el-tag v-if="scope.row.chapterName" type="info" size="small" effect="light">
                {{ scope.row.chapterName }}
              </el-tag>
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column label="内容类型" prop="contentType" width="120">
            <template #default="scope">
              <el-tag :type="getContentTypeMeta(scope.row.contentType).tag">
                {{ getContentTypeMeta(scope.row.contentType).label }}
              </el-tag>
            </template>
          </el-table-column>

          <el-table-column label="预计时长(分)" prop="estimatedMinutes" width="120" align="center" />

          <el-table-column label="启用" width="80" align="center">
            <template #default="scope">
              <el-switch
                v-model="scope.row.isActive"
                :active-value="true"
                :inactive-value="false"
                @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"
              />
            </template>
          </el-table-column>

          <el-table-column label="排序" width="120" prop="sortOrder" sortable="custom">
            <template #default="scope">
              <el-input-number
                v-model="scope.row.sortOrder"
                size="small"
                :min="0"
                :max="99999999"
                @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)"
              />
            </template>
          </el-table-column>

          <el-table-column prop="createdTime" label="创建时间" width="160" sortable="custom" />

          <el-table-column fixed="right" label="操作" width="120">
            <template #default="scope">
              <el-button size="small" icon="Edit" @click="openEdit(scope.row.id)" />
              <el-button
                size="small"
                plain
                type="danger"
                icon="Delete"
                @click="deleteItem(scope.row.id)"
              />
            </template>
          </el-table-column>
        </el-table>
      </el-card>

      <!-- 分页组件 -->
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
  </div>
</template>

<style scoped>

</style>
