<script setup>
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { ManagerRoleApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination, usePatchField } from '@/composables/useListHelpers'
import { useEnumStore } from '@/stores/enums'
import EditPage from './edit.vue'

// 获取全局属性
const { proxy } = getCurrentInstance()
const { t } = useI18n()
const enumStore = useEnumStore()
const proTableRef = ref(null)
const managerRoleApi = createApi(ManagerRoleApi)

// 通用工具
const { confirmDelete } = useConfirmDelete(proxy)
const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination()
const { fetchApiList } = useListHelpers(proxy.$api)
const { patchField } = usePatchField((id, patch) => managerRoleApi.apiAdminManagerManagerRolesIdPatch(id, patch), (val) => { datas.loading = val })

// 定义属性
const datas = reactive({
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

// 搜索栏配置
const searchColumns = computed(() => [
  { prop: 'keyword', label: t('common.keyword'), placeholder: t('common.placeholder.input') },
  {
    prop: 'isActive',
    label: t('manager.role.isActive'),
    type: 'select',
    options: [
      { label: t('common.status.enable'), value: true },
      { label: t('common.status.disable'), value: false },
    ],
    placeholder: t('common.placeholder.select'),
  },
])

// 数据范围格式化
function formatDataScope(val) {
  const list = enumStore.dict.DataScopeMode || []
  const found = list.find(x => x.value === val)
  return found ? (found.label || found.name) : '-'
}

// 修改部分字段（JSON Patch）
async function updateField(id, path, val) {
  await patchField(id, path, val, initData)
}

// 初始化数据
async function initData() {
  const params = {
    keyword: datas.searchParam.keyword,
    orderBy: datas.orderBy,
  }
  if (datas.searchParam.isActive !== null && datas.searchParam.isActive !== '') {
    params.isActive = datas.searchParam.isActive
  }

  await fetchApiList({
    apiMethod: params => managerRoleApi.apiAdminManagerManagerRolesGet(params.isActive, undefined, params.keyword, undefined, params.orderBy, undefined, undefined, params.pageIndex, params.pageSize),
    params,
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items
      setFromHeaders(headers['x-pagination'])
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
function openEdit(id) {
  datas.editId = id
  datas.dialogVisible = true
}

// 处理保存成功事件
function handleSaved() {
  initData()
}

// 排序
function onSortChange({ prop, order }) {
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
function handleSelectionChange(val) {
  datas.multipleSelection = val
}

// 表格行是否可选
function selectableRow(row, index) {
  return row.isSystem != 1
}

// 单个删除
function deleteItem(id) {
  confirmDelete({
    apiMethod: () => managerRoleApi.apiAdminManagerManagerRolesBatchDelete([id]),
    message: t('common.confirmDelete'),
    onSuccess: initData,
  })
}

// 批量删除
function deleteCheckAll() {
  if (datas.multipleSelection.length == 0) {
    proxy.$message.error(t('manager.role.tips.selectDelete'))
    return
  }
  const ids = datas.multipleSelection.map(item => item.id)
  confirmDelete({
    apiMethod: () => managerRoleApi.apiAdminManagerManagerRolesBatchDelete(ids),
    message: t('common.confirmDelete'),
    onSuccess: () => {
      proTableRef.value?.clearSelection()
      initData()
    },
  })
}

onMounted(async () => {
  await enumStore.getEnum('DataScopeMode')
  initData()
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: $t('manager.moduleName') }, { title: $t('manager.role.title') }]">
    <!-- 搜索区域 -->
    <el-card shadow="never" class="search-card">
      <SearchForm
        v-model="datas.searchParam"
        :columns="searchColumns"
        layout="inline"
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
          <el-button type="primary" icon="Plus" @click="openAdd">
            {{ $t('common.add') }}
          </el-button>
          <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">
            {{ $t('common.delete') }}
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column type="selection" width="50" :selectable="selectableRow" />
        <el-table-column prop="id" label="ID" width="80" align="center" sortable="custom" />
        <el-table-column prop="name" :label="$t('manager.role.name')" min-width="120" />
        <el-table-column prop="title" :label="$t('manager.role.displayName')" min-width="150" />
        <el-table-column prop="dataScope" :label="$t('manager.role.dataScope')" min-width="150">
          <template #default="scope">
            <el-tag type="info">
              {{ formatDataScope(scope.row.dataScope) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="sortOrder" :label="$t('manager.role.sortOrder')" width="120" align="center" sortable="custom" />
        <el-table-column prop="createdTime" :label="$t('common.createdTime')" width="160" sortable="custom" />
        <el-table-column prop="isActive" :label="$t('manager.role.isActive')" width="100" align="center">
          <template #default="scope">
            <el-switch
              v-model="scope.row.isActive"
              :active-value="true"
              :inactive-value="false"
              @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"
            />
          </template>
        </el-table-column>
        <el-table-column prop="isSystem" :label="$t('manager.role.isSystem')" width="100" align="center">
          <template #default="scope">
            <el-tag v-if="scope.row.isSystem == 1" type="warning" effect="plain">
              {{ $t('manager.role.isSystemTrue') }}
            </el-tag>
            <el-tag v-else effect="plain">
              {{ $t('manager.role.isSystemFalse') }}
            </el-tag>
          </template>
        </el-table-column>

        <el-table-column fixed="right" :label="$t('common.operator')" width="160" align="center">
          <template #default="scope">
            <el-button size="small" icon="Key" :title="$t('manager.role.authorize')" :disabled="scope.row.name == 'SuperAdmin'" @click="$router.push(`/manager/role/authorize/${scope.row.id}`)" />
            <el-button size="small" icon="Edit" :title="$t('common.edit')" @click="openEdit(scope.row.id)" />
            <el-button
              size="small"
              type="danger"
              plain
              icon="Delete"
              :title="$t('manager.role.tips.systemRoleDelete')"
              :disabled="scope.row.isSystem == 1"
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
