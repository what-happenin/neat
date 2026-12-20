<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { PositionDto } from '@/api/generated/system'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import type { ConfirmDeleteProxy, PaginationMeta, SortChange } from '@/composables/useListHelpers'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { PositionApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination, usePatchField } from '@/composables/useListHelpers'
import { formatDateTime } from '@/utils/format'
import EditDialog from './edit.vue'

/** 补上 element-plus 的全局属性 $message/$confirm 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: ConfirmDeleteProxy['$confirm']
}

const proxy = getCurrentInstance()!.proxy as PageProxy
const { t } = useI18n()
const proTableRef = ref<{ clearSelection: () => void }>()
const positionApi = createApi(PositionApi)

// 通用工具
const { confirmDelete } = useConfirmDelete(proxy)
const { p, setFromHeaders } = usePagination()
const { fetchApiList } = useListHelpers<PositionDto>(proxy.$api)
const datas = reactive<{
  loading: boolean
  searchParam: { keyword: string, status: number | null }
  listData: PositionDto[]
  multipleSelection: PositionDto[]
  orderBy: string
  dialogVisible: boolean
  editId: number
}>({
  loading: false,
  searchParam: {
    keyword: '',
    status: null,
  },
  listData: [],
  multipleSelection: [],
  orderBy: '-Id',
  dialogVisible: false,
  editId: 0,
})
const { patchField } = usePatchField(
  (id, patch) => positionApi.apiAdminIdentityPositionsIdPatch(id as number, patch),
  (val) => { datas.loading = val },
)

// 搜索栏配置
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: t('common.keyword'), placeholder: t('common.placeholder.input') },
  {
    prop: 'status',
    label: t('identity.position.isActive'),
    type: 'select',
    options: [
      { label: t('common.status.enable'), value: 1 },
      { label: t('common.status.disable'), value: 0 },
    ],
    placeholder: t('common.placeholder.select'),
  },
])

// 行内快改（状态开关）
async function updateField(id: number, path: string, val: unknown) {
  await patchField(id, path, val, initData)
}

// 初始化数据
async function initData() {
  const params: { keyword: string, orderBy: string, status?: number } = {
    keyword: datas.searchParam.keyword,
    orderBy: datas.orderBy,
  }
  if (datas.searchParam.status !== null && datas.searchParam.status !== undefined) {
    params.status = datas.searchParam.status
  }

  await fetchApiList({
    apiMethod: searchParams => positionApi.apiAdminIdentityPositionsGet(
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      searchParams.keyword as string | undefined,
      searchParams.status as number | undefined,
      searchParams.orderBy as string | undefined,
      undefined,
      undefined,
      searchParams.pageIndex as number | undefined,
      searchParams.pageSize as number | undefined,
    ),
    params,
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items || []
      setFromHeaders(headers['x-pagination'] as string | PaginationMeta | null | undefined)
    },
    onFinally: () => { datas.loading = false },
  })
}

// 重置搜索
function resetSearch() {
  datas.searchParam = {
    keyword: '',
    status: null,
  }
  initData()
}

// 打开新增弹窗
function openAdd() {
  datas.editId = 0
  datas.dialogVisible = true
}

// 打开编辑弹窗
function openEdit(id: number) {
  datas.editId = id
  datas.dialogVisible = true
}

// 保存成功刷新
function handleSaved() {
  initData()
}

// 排序
function onSortChange({ prop, order }: SortChange) {
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: '-Id',
      mapField: {
        id: 'Id',
        sortOrder: 'SortOrder',
        createdTime: 'CreatedTime',
      },
    },
  )
  datas.orderBy = orderBy || '-Id'
  p.pageIndex = 1
  initData()
}

// 表格多选
function handleSelectionChange(val: PositionDto[]) {
  datas.multipleSelection = val
}

// 单个删除
function deleteItem(id: number) {
  confirmDelete({
    apiMethod: () => positionApi.apiAdminIdentityPositionsIdDelete(id),
    message: t('common.confirmDelete'),
    successMsg: t('identity.position.tips.deleteSuccess'),
    onSuccess: initData,
  })
}

// 批量删除（整批拒绝：任一岗位被用户引用则后端拒绝并提示）
function deleteCheckAll() {
  if (datas.multipleSelection.length === 0) {
    proxy.$message.error(t('identity.position.tips.selectDelete'))
    return
  }
  const ids = datas.multipleSelection.map(item => item.id).filter((id): id is number => id !== undefined)
  confirmDelete({
    apiMethod: () => positionApi.apiAdminIdentityPositionsBatchDelete(ids),
    message: t('common.confirmDelete'),
    successMsg: t('identity.position.tips.deleteSuccess'),
    onSuccess: () => {
      proTableRef.value?.clearSelection()
      initData()
    },
  })
}

onMounted(async () => {
  initData()
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: t('identity.moduleName') }, { title: t('identity.position.title') }]">
    <!-- 搜索区域 -->
    <el-card shadow="never" class="search-card">
      <SearchForm
        :model-value="datas.searchParam as unknown as SearchFormModel"
        :columns="searchColumns"
        @search="initData"
        @reset="resetSearch"
      />
    </el-card>

    <!-- 表格区域 -->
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
        <!-- 工具栏 -->
        <template #toolbar-right>
          <el-button v-permission="'identity:position:add'" type="primary" icon="Plus" @click="openAdd">
            {{ $t('common.add') }}
          </el-button>
          <el-button v-permission="'identity:position:delete'" type="danger" plain icon="Delete" @click="deleteCheckAll">
            {{ $t('common.delete') }}
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column type="selection" width="50" />
        <el-table-column type="index" :label="$t('common.index')" width="70" align="center" :index="(i: number) => (p.pageIndex - 1) * p.pageSize + i + 1" />
        <el-table-column prop="name" :label="$t('identity.position.name')" min-width="140" show-overflow-tooltip />
        <el-table-column prop="code" :label="$t('identity.position.code')" min-width="120" show-overflow-tooltip />
        <el-table-column prop="description" :label="$t('identity.position.description')" min-width="180" show-overflow-tooltip />
        <el-table-column prop="sortOrder" :label="$t('identity.position.sortOrder')" width="110" align="center" sortable="custom" />
        <el-table-column prop="isActive" :label="$t('identity.position.isActive')" width="100" align="center">
          <template #default="scope">
            <el-switch
              v-model="scope.row.isActive"
              :active-value="true"
              :inactive-value="false"
              @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"
            />
          </template>
        </el-table-column>
        <el-table-column prop="createdTime" :label="$t('identity.position.createdTime')" width="170" sortable="custom">
          <template #default="scope">
            {{ formatDateTime(scope.row.createdTime) }}
          </template>
        </el-table-column>
        <el-table-column prop="modifiedTime" :label="$t('identity.position.modifiedTime')" width="170" sortable="custom">
          <template #default="scope">
            {{ formatDateTime(scope.row.modifiedTime) }}
          </template>
        </el-table-column>

        <el-table-column fixed="right" :label="$t('common.operator')" width="120" align="center">
          <template #default="scope">
            <el-button v-permission="'identity:position:edit'" size="small" icon="Edit" :title="$t('common.edit')" @click="openEdit(scope.row.id)" />
            <el-button
              v-permission="'identity:position:delete'"
              size="small"
              type="danger"
              plain
              icon="Delete"
              :title="$t('common.delete')"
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
@use "@/assets/scss/utils/tokens" as *;

.search-card {
  margin-bottom: var(--app-margin);
}

.table-card {
  border: none;
}
</style>
