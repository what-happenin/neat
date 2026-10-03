<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
// ... 其它 import 保持不变 ...
import Pager from '@/components/table/Pager.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination } from '@/composables/useListHelpers'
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

// 计算序号：与分页联动（当前页内 index 从 0 开始）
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
  searchStatus: null, // 0草稿 1发布 2归档 3暂停
  searchActive: null, // true/false

  // 分页
  totalCount: 0,
  pageSize: 10,
  pageIndex: 1,
  orderBy: '-CreatedTime', // 默认按创建时间倒序
})

// 初始化数据（带筛选；使用通用封装）
async function initData() {
  const baseUrl = `/api/admin/learning/courses`
  const query = {
    keyword: datas.keyword,
    status: datas.searchStatus,
    isActive: datas.searchActive,
    orderBy: datas.orderBy, // 关键：把前端排序传给后端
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

// 修改部分字段（JSON Patch）
function updateField(id, path, val) {
  proxy.$api.request({
    method: 'patch',
    url: `/api/admin/learning/courses/${id}`,
    data: [{ op: 'replace', path, value: val }],
    loading: true,
    success() { /* 提交成功后列表已本地更新，无需刷新 */ },
  })
}

// 多选
function handleSelectionChange(val) {
  datas.multipleSelection = val
}

// 重构：统一单个/批量删除
async function deleteByIds(ids) {
  if (!ids?.length) {
    proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
    return
  }
  await confirmDelete({
    url: `/api/admin/learning/courses?ids=${ids.join(',')}`,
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

// 分页事件改用通用封装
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

// 状态显示
function statusText(val) {
  switch (val) {
    case 0: return '草稿'
    case 1: return '已发布'
    case 2: return '已归档'
    case 3: return '已暂停'
    default: return '-'
  }
}
function statusTagType(val) {
  switch (val) {
    case 0: return 'info'
    case 1: return 'success'
    case 2: return 'warning'
    case 3: return 'danger'
    default: return ''
  }
}

// 执行初始化
initData()
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '教学管理' }, { title: '课程管理' }]" />

    <ToolbarBox style="margin-bottom: 0px;">
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input
              v-model="datas.keyword"
              class="w-240"
              placeholder="名称/编码/描述/简介"
              clearable
              @clear="initData"
              @keyup.enter.native="initData"
            />
            <el-select v-model="datas.searchStatus" class="w-160" placeholder="课程状态" clearable @change="initData">
              <el-option label="草稿" :value="0" />
              <el-option label="已发布" :value="1" />
              <el-option label="已归档" :value="2" />
              <el-option label="已暂停" :value="3" />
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
          <el-table-column label="课程名称" prop="name" min-width="220">
            <template #default="scope" />
          </el-table-column>
          <el-table-column label="课程封面" min-width="220">
            <template #default="scope">
              <el-image
                class="pic"
                fit="contain"
                :src="$api.loadFile(scope.row.cover)"
                :preview-teleported="true"
                :preview-src-list="[$api.loadFile(scope.row.cover)]"
              >
                <template #error>
                  <div class="image-slot">
                    <el-icon>
                      <Picture />
                    </el-icon>
                  </div>
                </template>
              </el-image>
            </template>
          </el-table-column>
          <el-table-column label="课程编码" prop="code" width="220" :show-overflow-tooltip="true" />
          <el-table-column label="状态" prop="status" width="100">
            <template #default="scope">
              <el-tag :type="statusTagType(scope.row.status)">
                {{ statusText(scope.row.status) }}
              </el-tag>
            </template>
          </el-table-column>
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
              <el-button size="small" plain type="danger" icon="Delete" @click="deleteItem(scope.row.id)" />
            </template>
          </el-table-column>
        </el-table>
      </el-card>

      <!-- 替换 el-pagination 为通用 Pager 组件 -->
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
/* 课程名称单元格容器：水平居中对齐并允许内容省略 */
.name-cell {
  display: flex;
  align-items: center;
  min-width: 0;
  /* 允许子元素省略 */
}

/* 名称文本单行省略 */
.name-ellipsis {
  flex: 0 1 auto;
  min-width: 0;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

/* 推荐与热门图标样式：颜色与间距 */
.icon-recommend {
  color: #f39c12;
  margin-left: 6px;
}

.icon-hot {
  color: #e74c3c;
  margin-left: 6px;
}
</style>
