<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import type { ConfirmDeleteProxy, PaginationMeta, SortChange } from '@/composables/useListHelpers'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { RoleApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination, usePatchField } from '@/composables/useListHelpers'
import { DATA_SCOPE_META, findEnumI18nKey } from '@/constants/enum-i18n'
import EditPage from './edit.vue'

/** 补上 element-plus 的全局属性 $message/$confirm 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: ConfirmDeleteProxy['$confirm']
}

/** 角色列表行数据 */
interface RoleRow {
  id: number
  name?: string
  title?: string
  dataScope?: number
  sortOrder?: number
  createdTime?: string
  isActive?: boolean
  isSystem?: number
}

// 获取全局属性
const proxy = getCurrentInstance()!.proxy as PageProxy
const { t } = useI18n()
const proTableRef = ref<{ clearSelection: () => void }>()
const roleApi = createApi(RoleApi)

// 通用工具
const { confirmDelete } = useConfirmDelete(proxy)
const { p, setFromHeaders } = usePagination()
const { fetchApiList } = useListHelpers<RoleRow>(proxy.$api)
const datas = reactive<{
  loading: boolean
  searchParam: { keyword: string, isActive: boolean | null | string }
  listData: RoleRow[]
  multipleSelection: RoleRow[]
  orderBy: string
  dialogVisible: boolean
  editId: number
}>({
  loading: false,
  searchParam: {
    keyword: '',
    isActive: null,
  },
  listData: [],
  multipleSelection: [],
  orderBy: '-Id',
  dialogVisible: false,
  editId: 0,
})
const { patchField } = usePatchField(
  // PatchApiMethod 的 id 为 number | string，角色接口要求 number；运行期始终为 number
  (id, patch) => roleApi.apiAdminIdentityRolesIdPatch(id as number, patch),
  (val) => { datas.loading = val },
)

// 搜索栏配置
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: t('common.keyword'), placeholder: t('common.placeholder.input') },
  {
    prop: 'isActive',
    label: t('identity.role.isActive'),
    type: 'select',
    options: [
      { label: t('common.status.enable'), value: true },
      { label: t('common.status.disable'), value: false },
    ],
    placeholder: t('common.placeholder.select'),
  },
])

// 数据范围格式化（P0-2：后端枚举 label 为中文，改用 i18n key 渲染，对齐登录日志标杆）
function formatDataScope(val: unknown) {
  const key = findEnumI18nKey(DATA_SCOPE_META, val)
  return key ? t(`identity.role.dataScopes.${key}`) : '-'
}

// 修改部分字段（JSON Patch）
async function updateField(id: number, path: string, val: unknown) {
  await patchField(id, path, val, initData)
}

// 初始化数据
async function initData() {
  const params: { keyword: string, orderBy: string, isActive?: boolean | null | string } = {
    keyword: datas.searchParam.keyword,
    orderBy: datas.orderBy,
  }
  if (datas.searchParam.isActive !== null && datas.searchParam.isActive !== '') {
    params.isActive = datas.searchParam.isActive
  }

  await fetchApiList({
    apiMethod: params => roleApi.apiAdminIdentityRolesGet(
      params.isActive as boolean | undefined,
      undefined,
      params.keyword as string | undefined,
      undefined,
      params.orderBy as string | undefined,
      undefined,
      undefined,
      params.pageIndex as number | undefined,
      params.pageSize as number | undefined,
    ),
    params,
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items
      // x-pagination 头运行期既可能是 JSON 字符串也可能是对象，断言交由 setFromHeaders 内部解析
      setFromHeaders(headers['x-pagination'] as string | PaginationMeta | null | undefined)
    },
    onFinally: () => { datas.loading = false },
  })
}

// 重置搜索
function resetSearch() {
  datas.searchParam = {
    keyword: '',
    isActive: null,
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

// 处理保存成功事件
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
function handleSelectionChange(val: RoleRow[]) {
  datas.multipleSelection = val
}

// 表格行是否可选
function selectableRow(row: RoleRow, _index: number) {
  return row.isSystem !== 1
}

// 单个删除
function deleteItem(id: number) {
  confirmDelete({
    apiMethod: () => roleApi.apiAdminIdentityRolesBatchDelete([id]),
    message: t('common.confirmDelete'),
    onSuccess: initData,
  })
}

// 批量删除
function deleteCheckAll() {
  if (datas.multipleSelection.length === 0) {
    proxy.$message.error(t('identity.role.tips.selectDelete'))
    return
  }
  const ids = datas.multipleSelection.map(item => item.id)
  confirmDelete({
    apiMethod: () => roleApi.apiAdminIdentityRolesBatchDelete(ids),
    message: t('common.confirmDelete'),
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
  <PageContainer>
    <!-- 搜索区域 -->
    <el-card shadow="never" class="search-card">
      <!-- SearchForm 仅在内部就地修改 modelValue 且不会 emit update:modelValue，
           这里用单向绑定 + 断言兼容含 boolean 的搜索模型（运行期行为与 v-model 一致） -->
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
          <el-button v-permission="'identity:role:add'" type="primary" icon="Plus" @click="openAdd">
            {{ $t('common.add') }}
          </el-button>
          <el-button v-permission="'identity:role:delete'" type="danger" plain icon="Delete" @click="deleteCheckAll">
            {{ $t('common.delete') }}
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column type="selection" width="50" :selectable="selectableRow" />
        <el-table-column type="index" :label="$t('common.index')" width="70" align="center" :index="(i: number) => (p.pageIndex - 1) * p.pageSize + i + 1" />
        <el-table-column prop="name" :label="$t('identity.role.name')" min-width="120" />
        <el-table-column prop="title" :label="$t('identity.role.displayName')" min-width="150" />
        <el-table-column prop="dataScope" :label="$t('identity.role.dataScope')" min-width="150">
          <template #default="scope">
            <el-tag type="info">
              {{ formatDataScope(scope.row.dataScope) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="sortOrder" :label="$t('identity.role.sortOrder')" width="120" align="center" sortable="custom" />
        <el-table-column prop="createdTime" :label="$t('common.createdTime')" width="160" sortable="custom" />
        <el-table-column prop="isActive" :label="$t('identity.role.isActive')" width="100" align="center">
          <template #default="scope">
            <el-switch
              v-model="scope.row.isActive"
              :active-value="true"
              :inactive-value="false"
              @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"
            />
          </template>
        </el-table-column>
        <el-table-column prop="isSystem" :label="$t('identity.role.isSystem')" width="100" align="center">
          <template #default="scope">
            <el-tag v-if="scope.row.isSystem === 1" type="warning" effect="plain">
              {{ $t('identity.role.isSystemTrue') }}
            </el-tag>
            <el-tag v-else effect="plain">
              {{ $t('identity.role.isSystemFalse') }}
            </el-tag>
          </template>
        </el-table-column>

        <el-table-column fixed="right" :label="$t('common.operator')" width="160" align="center">
          <template #default="scope">
            <el-button
              v-permission="'identity:role:auth'"
              size="small"
              icon="Key"
              :title="$t('identity.role.authorize')"
              :disabled="scope.row.name === 'SuperAdmin'"
              @click="$router.push(`/identity/role/authorize/${scope.row.id}`)"
            />
            <el-button v-permission="'identity:role:edit'" size="small" icon="Edit" :title="$t('common.edit')" @click="openEdit(scope.row.id)" />
            <el-button
              v-permission="'identity:role:delete'"
              size="small"
              type="danger"
              plain
              icon="Delete"
              :title="scope.row.isSystem === 1 ? $t('identity.role.tips.systemRoleDelete') : $t('common.delete')"
              :disabled="scope.row.isSystem === 1"
              @click="deleteItem(scope.row.id)"
            />
          </template>
        </el-table-column>
      </ProTable>
    </el-card>

    <EditPage :id="datas.editId" v-model="datas.dialogVisible" @saved="handleSaved" />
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
