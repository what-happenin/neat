<script setup>
import { getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { MenuApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTreeTable from '@/components/table/ProTreeTable.vue'
import { useConfirmDelete, useListHelpers, usePatchField } from '@/composables/useListHelpers'
import EditPage from './edit.vue'

/*
  页面：后台菜单（树列表 · 轻量形态）
  规范：SearchForm（≤3 条件自动走 inline）+ 操作按钮同行靠右；表格用 ProTreeTable
*/
const { proxy } = getCurrentInstance()
const tableRef = ref(null)
const menuApi = createApi(MenuApi)

const { confirmDelete } = useConfirmDelete(proxy)
const { fetchApiList } = useListHelpers(proxy.$api)
const { patchField } = usePatchField((id, patch) => menuApi.apiAdminIdentityMenusNavIdPatch(id, patch), (val) => { datas.loading = val })

const datas = reactive({
  loading: false,
  searchParam: {
    keyword: '',
    parentId: null,
    status: null,
  },
  listData: [],
  parentList: [],
  dialogVisible: false,
  editId: 0,
  parentId: null,
  multipleSelection: [],
})

// 搜索栏配置：3 个条件 → 自动走 inline（轻量形态）
const searchColumns = [
  { prop: 'keyword', label: '关键字', placeholder: '菜单标题/标识' },
  { prop: 'parentId', label: '上级菜单', slot: 'parentId', placeholder: '上级菜单' },
  {
    prop: 'status',
    label: '状态',
    type: 'select',
    placeholder: '启用状态',
    options: [
      { label: '启用', value: 0 },
      { label: '禁用', value: 1 },
    ],
  },
]

// 选中项变化
function handleSelectionChange(val) {
  datas.multipleSelection = val
}

// 批量删除
function deleteCheckAll() {
  const ids = (datas.multipleSelection || []).map(x => x.id)
  if (!ids?.length) {
    proxy.$message.warning('请选择要删除的记录')
    return
  }
  confirmDelete({
    apiMethod: () => menuApi.apiAdminIdentityMenusDelete(ids.toString()),
    successMsg: '已批量删除成功',
    onSuccess: () => {
      tableRef.value?.clearSelection()
      initData()
      loadParentList()
    },
  })
}

// 单个删除
function deleteItem(id) {
  confirmDelete({
    apiMethod: () => menuApi.apiAdminIdentityMenusNavIdDelete(id),
    successMsg: '已删除成功',
    onSuccess: () => initData(),
  })
}

// 局部更新（排序/状态，JSON Patch 即时提交）
async function updateField(id, path, val) {
  await patchField(id, path, val)
}

// 加载上级菜单树（用于筛选下拉与编辑弹窗）
async function loadParentList() {
  const res = await menuApi.apiAdminIdentityMenusGet()
  datas.parentList = res.items || res.data || res || []
}

// 初始化数据
async function initData() {
  // DropdownSelect 可能返回数组
  let pId = datas.searchParam.parentId
  if (Array.isArray(pId))
    pId = pId.length > 0 ? pId.at(-1) : null
  if (pId === 0)
    pId = null

  await fetchApiList({
    apiMethod: params => menuApi.apiAdminIdentityMenusGet(params.parentId, params.isIncludeHidden, params.keyword, params.status, undefined, undefined, undefined),
    params: {
      keyword: datas.searchParam.keyword,
      parentId: pId,
      status: (datas.searchParam.status === '' || datas.searchParam.status === null) ? -1 : datas.searchParam.status,
      isIncludeHidden: false,
    },
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, data }) => {
      datas.listData = items || data || []
    },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

// 重置搜索
function resetSearch() {
  datas.searchParam = { keyword: '', parentId: null, status: null }
  initData()
}

function openEdit(id) {
  datas.editId = id
  datas.parentId = null
  datas.dialogVisible = true
}

function openAddChild(parentId) {
  datas.editId = 0
  datas.parentId = parentId
  datas.dialogVisible = true
}

function handleSaved() {
  initData()
  loadParentList()
}

onMounted(() => {
  loadParentList()
  initData()
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: '系统功能' }, { title: '后台菜单' }]">
    <!-- 搜索区域（轻量：搜索与操作同行） -->
    <el-card shadow="never" class="search-card">
      <SearchForm
        v-model="datas.searchParam"
        :columns="searchColumns"
        @search="initData"
        @reset="resetSearch"
      >
        <template #parentId>
          <DropdownSelect
            v-model="datas.searchParam.parentId"
            :data="datas.parentList"
            :props-options="{ label: 'name' }"
            placeholder="上级菜单"
            :clearable="true"
          />
        </template>
        <template #actions>
          <el-button type="primary" icon="Plus" @click="openAddChild(null)">
            新增
          </el-button>
          <el-button type="danger" plain icon="Delete" :disabled="!datas.multipleSelection.length" @click="deleteCheckAll">
            批量删除
          </el-button>
        </template>
      </SearchForm>
    </el-card>

    <!-- 表格区域 -->
    <el-card shadow="never" class="table-card">
      <ProTreeTable
        ref="tableRef"
        :data="datas.listData"
        :loading="datas.loading"
        :show-toolbar="false"
        :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }"
        @selection-change="handleSelectionChange"
      >
        <el-table-column type="selection" width="50" align="center" />
        <el-table-column label="菜单标题" min-width="200">
          <template #default="scope">
            <el-icon v-if="scope.row.icon" style="margin-right: 8px; vertical-align: middle;">
              <component :is="scope.row.icon" />
            </el-icon>
            <span>{{ scope.row.name }}</span>
            <el-tag v-if="scope.row.isSystem" type="danger" size="small" style="margin-left: 8px;" effect="plain">
              系统
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="标识 (Code)" min-width="150">
          <template #default="scope">
            <span class="grey">{{ scope.row.code }}</span>
          </template>
        </el-table-column>
        <el-table-column label="路由/组件" min-width="250">
          <template #default="scope">
            <div v-if="scope.row.routerPath" class="text-xs">
              路由: {{ scope.row.routerPath }}
            </div>
            <div v-if="scope.row.component" class="text-xs grey">
              组件: {{ scope.row.component }}
            </div>
          </template>
        </el-table-column>
        <el-table-column label="权限标识" min-width="180">
          <template #default="scope">
            <el-tag v-if="scope.row.permission" size="small" type="info">
              {{ scope.row.permission }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="排序" width="100" align="center">
          <template #default="scope">
            <el-input-number
              v-model="scope.row.sortOrder"
              size="small"
              :min="0"
              :max="99999999"
              controls-position="right"
              style="width: 90px"
              @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)"
            />
          </template>
        </el-table-column>
        <el-table-column label="状态" width="80" align="center">
          <template #default="scope">
            <el-switch
              v-model="scope.row.isActive"
              :active-value="true"
              :inactive-value="false"
              @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"
            />
          </template>
        </el-table-column>
        <el-table-column fixed="right" label="操作" width="160" align="center">
          <template #default="scope">
            <el-button size="small" icon="Edit" title="编辑" @click="openEdit(scope.row.id)" />
            <el-button size="small" icon="Plus" title="新增子级" @click="openAddChild(scope.row.id)" />
            <el-button
              size="small"
              type="danger"
              plain
              icon="Delete"
              title="删除"
              @click="deleteItem(scope.row.id)"
            />
          </template>
        </el-table-column>
      </ProTreeTable>
    </el-card>

    <!-- 编辑弹窗 -->
    <EditPage
      :id="datas.editId"
      v-model="datas.dialogVisible"
      :as-dialog="true"
      :parent-id="datas.parentId"
      @saved="handleSaved"
    />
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
