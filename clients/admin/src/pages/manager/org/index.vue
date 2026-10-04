<script setup>
import { getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { SysOrgApi } from '@/api/generated/system'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import { useConfirmDelete, useListHelpers, usePatchField } from '@/composables/useListHelpers'
import EditPage from './edit.vue'

// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)
const sysOrgApi = createApi(SysOrgApi)

// 通用工具
const { confirmDelete } = useConfirmDelete(proxy)
const { fetchApiList } = useListHelpers(proxy.$api)

const datas = reactive({
  loading: false,
  keyword: '',
  listData: [],
  multipleSelection: [],
  searchActive: null,
  searchParentId: null,
  parentList: [], // 用于筛选下拉

  // 弹框
  dialogVisible: false,
  editId: 0,
  parentId: null,
})

const { patchField } = usePatchField((id, patch) => sysOrgApi.apiAdminSystemSysOrgIdPatch(id, patch), (val) => { datas.loading = val })

// 加载筛选用的组织树
async function loadParentList() {
  try {
    const res = await sysOrgApi.apiAdminSystemSysOrgOptionsGet(undefined, undefined, true).then(res => res.data)
    datas.parentList = res.items || []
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

  await fetchApiList({
    apiMethod: params => sysOrgApi.apiAdminSystemSysOrgTreeGet(params.keyword, params.isActive, params.parentId),
    params: {
      keyword: datas.keyword,
      isActive: datas.searchActive,
      parentId: pId,
    },
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items }) => { datas.listData = items || [] },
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
  // 如果是排序变更，可能影响树结构，建议刷新
  if (path === '/sortOrder') {
    initData()
  }
}

// 单个删除
function deleteItem(id) {
  confirmDelete({
    apiMethod: () => sysOrgApi.apiAdminSystemSysOrgIdDelete(id),
    successMsg: '已删除成功',
    onSuccess: () => {
      initData()
      loadParentList() // 删除后刷新下拉列表
    },
  })
}

// 批量删除
function deleteCheckAll() {
  const ids = (datas.multipleSelection || []).map(x => x.id)
  if (!ids?.length) {
    proxy.$message.warning('请选择要删除的记录')
    return
  }

  if (ids.length > 1) {
    proxy.$message.warning('暂不支持批量删除，请逐个删除')
    return
  }

  // 目前接口只支持单个删除，若支持批量可改用 ids
  deleteItem(ids[0])
}

function handleSelectionChange(val) {
  datas.multipleSelection = val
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
  loadParentList() // 保存后刷新下拉列表
}
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '系统管理' }, { title: '组织架构' }]" />
    <ToolbarBox>
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input
              v-model="datas.keyword"
              class="w-240"
              placeholder="组织名称/编码"
              clearable
              @clear="initData"
              @keyup.enter="initData"
            />

            <!-- 父级组织筛选 -->
            <DropdownSelect
              v-model="datas.searchParentId"
              :data="datas.parentList"
              :props-options="{ label: 'name' }"
              placeholder="上级组织"
              :clearable="true"
              @change="initData"
            />

            <el-select v-model="datas.searchActive" class="w-160" placeholder="启用状态" clearable @change="initData">
              <el-option label="启用" :value="true" />
              <el-option label="禁用" :value="false" />
            </el-select>

            <el-button type="primary" icon="Search" @click="initData">
              搜索
            </el-button>
          </div>
          <div class="actions-row">
            <el-button type="primary" icon="Plus" @click="openAddChild(null)">
              新增
            </el-button>
            <!-- <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">删除</el-button> -->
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
          :default-expand-all="true"
          stripe
          :tree-props="{ children: 'children', hasChildren: 'hasChildren' }"
          class="table-list"
          @selection-change="handleSelectionChange"
        >
          <el-table-column type="selection" width="45" />

          <el-table-column label="组织名称" min-width="200">
            <template #default="scope">
              <span>{{ scope.row.name }}</span>
              <span v-if="scope.row.code" class="grey ml-10">({{ scope.row.code }})</span>
            </template>
          </el-table-column>

          <el-table-column label="类型" width="100" align="center">
            <template #default="scope">
              <el-tag v-if="scope.row.type === 10" type="danger">
                公司
              </el-tag>
              <el-tag v-else-if="scope.row.type === 100" type="success">
                学校
              </el-tag>
              <el-tag v-else-if="scope.row.type === 200" type="">
                部门
              </el-tag>
              <el-tag v-else-if="scope.row.type === 300" type="warning">
                班级
              </el-tag>
              <el-tag v-else type="info">
                其他
              </el-tag>
            </template>
          </el-table-column>

          <el-table-column prop="leader" label="负责人" width="120" />
          <el-table-column prop="phone" label="电话" width="120" />

          <el-table-column label="排序" width="160" align="center">
            <template #default="scope">
              <el-input-number
                v-model="scope.row.sortOrder"
                size="small"
                :min="0"
                :max="99999999"
                controls-position="right"
                style="width: 120px"
                @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)"
              />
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
