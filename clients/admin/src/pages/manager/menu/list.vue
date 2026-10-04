<script setup>
import { getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { ManagerMenuApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import { useConfirmDelete, useListHelpers, usePatchField } from '@/composables/useListHelpers'
import EditPage from './edit.vue'

// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)
const managerMenuApi = createApi(ManagerMenuApi)

// 通用工具
const { confirmDelete } = useConfirmDelete(proxy)
const { fetchApiList } = useListHelpers(proxy.$api)
const { patchField } = usePatchField((id, patch) => managerMenuApi.apiAdminManagerManagerMenusNavIdPatch(id, patch), (val) => { datas.loading = val })

const datas = reactive({
  loading: false,
  keyword: '',
  searchParentId: null, // 父级ID筛选
  searchStatus: null, // 状态筛选
  listData: [],
  parentList: [], // 树形选项数据

  // 弹框
  dialogVisible: false,
  editId: 0,
  parentId: null,
  multipleSelection: [],
})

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
    apiMethod: () => managerMenuApi.apiAdminManagerManagerMenusDelete(ids.toString()),
    successMsg: '已批量删除成功',
    onSuccess: () => {
      initData()
      loadParentList() // 删除后刷新父级菜单树
    },
  })
}

// 加载上级菜单树 (用于筛选下拉)
async function loadParentList() {
  try {
    const res = await managerMenuApi.apiAdminManagerManagerMenusGet()
    datas.parentList = res.items || res.data || res || []
  }
  catch (e) {
    console.error(e)
  }
}

// 初始化数据
async function initData() {
  // 处理 DropdownSelect 可能返回数组的情况
  let pId = datas.searchParentId
  if (Array.isArray(pId))
    pId = pId.length > 0 ? pId[pId.length - 1] : null
  if (pId === 0)
    pId = null

  // 1. 获取列表数据
  await fetchApiList({
    apiMethod: params => managerMenuApi.apiAdminManagerManagerMenusGet(params.parentId, params.isIncludeHidden, params.keyword, params.status, undefined, undefined, undefined),
    params: {
      keyword: datas.keyword,
      parentId: pId, // 如果后端支持 parentId 过滤
      status: (datas.searchStatus === '' || datas.searchStatus === null) ? -1 : datas.searchStatus,
      isIncludeHidden: false,
    },
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, data }) => {
      // 兼容旧接口可能直接返回 data 数组或 { items: [] } 结构
      const list = items || data || []
      datas.listData = list
    },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

onMounted(() => {
  loadParentList()
  initData()
})

// 局部更新
async function updateField(id, path, val) {
  await patchField(id, path, val)
}

// 单个删除
function deleteItem(id) {
  confirmDelete({
    apiMethod: () => managerMenuApi.apiAdminManagerManagerMenusNavIdDelete(id),
    successMsg: '已删除成功',
    onSuccess: () => {
      initData()
    },
  })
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
}
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '系统功能' }, { title: '后台菜单' }]" />
    <ToolbarBox>
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input
              v-model="datas.keyword"
              class="w-240"
              placeholder="菜单标题/标识"
              clearable
              @clear="initData"
              @keyup.enter.native="initData"
            />

            <!-- 父级菜单筛选 -->
            <DropdownSelect
              v-model="datas.searchParentId"
              :data="datas.parentList"
              :props-options="{ label: 'name' }"
              placeholder="上级菜单"
              :clearable="true"
              @change="initData"
            />

            <!-- 状态筛选 -->
            <el-select v-model="datas.searchStatus" class="w-160" placeholder="启用状态" clearable @change="initData">
              <el-option label="启用" :value="0" />
              <el-option label="禁用" :value="1" />
            </el-select>

            <el-button type="primary" icon="Search" @click="initData">
              搜索
            </el-button>
          </div>
          <div class="actions-row">
            <el-button type="danger" icon="Delete" :disabled="!datas.multipleSelection.length" @click="deleteCheckAll">
              批量删除
            </el-button>
            <el-button type="primary" icon="Plus" @click="openAddChild(null)">
              新增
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
          :default-expand-all="false"
          stripe
          :tree-props="{ children: 'children', hasChildren: 'hasChildren' }"
          class="table-list"
          @selection-change="handleSelectionChange"
        >
          <el-table-column type="selection" width="50" align="center" />
          <el-table-column label="菜单标题" min-width="200">
            <template #default="scope">
              <i v-if="scope.row.icon && scope.row.icon.startsWith('el-icon-')" :class="scope.row.icon" style="margin-right: 8px;" />
              <i v-else-if="scope.row.icon" :class="scope.row.icon" style="margin-right: 8px;" />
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
        </el-table>
      </el-card>
    </div>

    <!-- 编辑弹框 -->
    <EditPage
      :id="datas.editId"
      v-model="datas.dialogVisible"
      :as-dialog="true"
      :parent-id="datas.parentId"
      @saved="handleSaved"
    />
  </div>
</template>

<style scoped>
.table-card {
  min-height: calc(100vh - 300px);
}
</style>
