<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { PositionDto } from '@/api/generated/system'
import type { SearchFormColumn } from '@/components/search/SearchForm.vue'
import type { SortChange } from '@/composables/useListHelpers'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { PositionApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination } from '@/composables/useListHelpers'
import EditDialog from './edit.vue'

/** 补上 element-plus 全局属性类型（项目未引入 element-plus/global） */
type ProxyWithMessage = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: typeof import('element-plus')['ElMessageBox']['confirm']
}

/** 表格组件 ref 暴露的最小方法集 */
interface ProTableExposed {
  clearSelection: () => void
}

const positionApi = createApi(PositionApi)

// ---------------------------------------------------------------------------
// ⚠️ 生成产物警告（必读）：
// 1. 本文件由 CodeGen 生成，属 CRUD 脚手架，复杂业务请手动补齐。
// 2. 下方所有 positionApi.xxx 调用均为【占位方法名】，需先运行
//    `pnpm gen:system`（刷新 generated 契约）后，对照实际方法名修正，否则编译报错/运行时报错。
// 3. 表格列、搜索栏、面包屑按需调整。
// ---------------------------------------------------------------------------
// 岗位 列表页（CodeGen 生成，内联中文）
// 替换规则：方法名形如 apiAdminIdentityPositionsGet / ...IdPatch / ... 等。
// ---------------------------------------------------------------------------

const DEFAULT_ORDER_BY = 'Id' // 默认排序

const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const proTableRef = ref<ProTableExposed>()

const { confirmDelete } = useConfirmDelete(proxy)
const { p, setFromHeaders } = usePagination(10)
const { fetchApiList } = useListHelpers<PositionDto>(proxy.$api)

// 页面响应式数据
const datas = reactive<{
  loading: boolean
  searchParam: { keyword: string, isActive: number | string | null }
  listData: PositionDto[]
  multipleSelection: PositionDto[]
  dialogVisible: boolean
  editId: number
  orderBy: string
}>({
  loading: false,
  searchParam: { keyword: '', isActive: null },
  listData: [],
  multipleSelection: [],
  dialogVisible: false,
  editId: 0,
  orderBy: DEFAULT_ORDER_BY,
})

// 搜索栏配置
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: '岗位名称', placeholder: '请输入关键字' },
  { prop: 'isActive', label: '状态', type: 'select', options: [{ label: '启用', value: 1 }, { label: '禁用', value: 0 }], placeholder: '请选择' },
])

// 初始化/刷新列表
async function initData() {
  const query = {
    keyword: datas.searchParam.keyword,
    orderBy: datas.orderBy,
  }
  await fetchApiList({
    // 生成说明 >>> 方法与参数对齐 generated 契约后，将占位改为真实调用，例如：
    apiMethod: (params) => {
      const q = params as { keyword?: string, orderBy?: string, pageIndex?: number, pageSize?: number }
      return positionApi.apiAdminIdentityPositionsGet(
        undefined, // limit（Options 接口专用，列表查询无需传）
        undefined, // 岗位名称（如需精确查询请传 q.name）
        undefined, // 岗位编码（如需精确查询请传 q.code）
        undefined, // 岗位描述（如需精确查询请传 q.description）
        undefined, // 显示排序（如需精确查询请传 q.sortOrder）
        q.keyword, // keyword
        undefined, // status
        q.orderBy, // orderBy
        undefined, // fields
        undefined, // format
        q.pageIndex, // pageIndex
        q.pageSize, // pageSize
      )
    },
    params: query,
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items || []
      setFromHeaders(headers && headers['x-pagination'] as string | undefined)
    },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

function resetSearch() {
  datas.searchParam = { keyword: '', isActive: null }
  initData()
}

// 表格排序
function onSortChange({ prop, order }: SortChange) {
  datas.orderBy = buildOrderByFromSort(
    { prop, order },
    { defaultOrderBy: DEFAULT_ORDER_BY, mapField: { id: 'Id', createdTime: 'CreatedTime' } },
  )
  initData()
}

// 多选
function handleSelectionChange(val: PositionDto[]) {
  datas.multipleSelection = val
}

// 删除单个
function deleteItem(id: number) {
  confirmDelete({
    apiMethod: () => positionApi.apiAdminIdentityPositionsIdDelete(id),
    onSuccess: () => initData(),
  })
}

// 批量删除
function deleteCheckAll() {
  // 选中行 id 可能为 undefined，过滤后再提交（接口参数为 number[]）
  const ids = datas.multipleSelection.map(x => x.id).filter((id): id is number => id != null)
  if (!ids.length) {
    proxy.$message.warning('请先选择要删除的记录')
    return
  }
  confirmDelete({
    apiMethod: () => positionApi.apiAdminIdentityPositionsBatchDelete(ids),
    onSuccess: () => {
      proTableRef.value?.clearSelection()
      initData()
    },
  })
}

// 打开新增/编辑弹窗
function openAdd() {
  datas.editId = 0
  datas.dialogVisible = true
}

function openEdit(id: number) {
  datas.editId = id
  datas.dialogVisible = true
}

function handleSaved() {
  initData()
}

onMounted(() => initData())
</script>

<template>
  <PageContainer>
    <el-card shadow="never" class="search-card">
      <SearchForm
        v-model="datas.searchParam"
        :columns="searchColumns"
        layout="inline"
        @search="initData"
        @reset="resetSearch"
      />
    </el-card>

    <el-card shadow="never" class="table-card">
      <ProTable
        ref="proTableRef"
        v-model:page="p.pageIndex"
        v-model:page-size="p.pageSize"
        :data="datas.listData"
        :loading="datas.loading"
        :total="p.totalCount"
        :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }"
        @refresh="initData"
        @selection-change="handleSelectionChange"
        @sort-change="onSortChange"
      >
        <!-- 生成说明 >>> 以下表格列按需微调（展示字段 / 宽度 / 行内快改控件） -->
        <template #toolbar-right>
          <el-button type="primary" icon="Plus" @click="openAdd">
            新增
          </el-button>
          <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">
            删除
          </el-button>
        </template>

        <el-table-column type="selection" width="50" />
        <el-table-column label="ID" prop="id" width="80" sortable="custom">
          <template #default="scope">
            <span class="grey" v-text="scope.row.id" />
          </template>
        </el-table-column>
        <el-table-column label="岗位名称" prop="name" min-width="140" />
        <el-table-column label="岗位编码" prop="code" min-width="140" />
        <el-table-column label="岗位描述" prop="description" min-width="140" />
        <el-table-column label="显示排序" prop="sortOrder" min-width="140" />
        <el-table-column label="状态" prop="isActive" min-width="140" />
        <el-table-column prop="createdTime" label="创建时间" width="180" sortable="custom" />
        <el-table-column fixed="right" label="操作" width="120">
          <template #default="scope">
            <el-button size="small" icon="Edit" title="编辑" @click="openEdit(scope.row.id)" />
            <el-button
              size="small"
              plain
              type="danger"
              icon="Delete"
              title="删除"
              @click="deleteItem(scope.row.id)"
            />
          </template>
        </el-table-column>
      </ProTable>
    </el-card>

    <EditDialog :id="datas.editId" v-model="datas.dialogVisible" :as-dialog="true" @saved="handleSaved" />
  </PageContainer>
</template>

<style scoped lang="scss">
.search-card {
  margin-bottom: var(--app-margin);
}
.table-card {
  border: none;
}
</style>
