<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import { TestingApi } from '@/api/testing.js'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import { useConfirmDelete, useListHelpers, usePatchField } from '@/composables/useListHelpers'
import EditPage from './edit.vue'

const { proxy } = getCurrentInstance()
const tableRef = ref(null)
const { confirmDelete } = useConfirmDelete(proxy)
const { fetchApiList } = useListHelpers(proxy.$api)
const { patchField } = usePatchField(TestingApi.patchCategory, (val) => { datas.loading = val })

const datas = reactive({
  loading: false,
  keyword: '',
  listData: [],
  multipleSelection: [],
  dialogVisible: false,
  editId: 0,
  parentId: null,
  searchBankId: null,
  searchParentId: null,
  searchActive: null,
  bankOptions: [],
  parentList: [],
})

async function loadBankOptions() {
  const res = await TestingApi.getBankOptions({ limit: 500 })
  const items = res.data?.items || res.data || []
  datas.bankOptions = items.map(x => ({ id: x.id, name: x.name }))
}

async function loadParentList() {
  if (!datas.searchBankId) {
    datas.parentList = []
    return
  }
  const res = await TestingApi.getCategoryOptions({
    questionBankId: datas.searchBankId,
    includeNone: false,
  })
  datas.parentList = res.data.items || []
}

async function onBankChanged() {
  datas.searchParentId = null
  await loadParentList()
  await initData()
}

async function initData() {
  if (!datas.searchBankId) {
    datas.listData = []
    return
  }

  let parentId = datas.searchParentId
  if (Array.isArray(parentId))
    parentId = parentId[parentId.length - 1]

  await fetchApiList({
    apiMethod: TestingApi.getCategories,
    params: {
      questionBankId: datas.searchBankId,
      keyword: datas.keyword,
      parentId,
      isactive: datas.searchActive,
      includeNone: false,
    },
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items }) => { datas.listData = items || [] },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

async function deleteByIds(ids) {
  if (!ids?.length) {
    proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
    return
  }
  await confirmDelete({
    apiMethod: () => TestingApi.deleteCategories(ids),
    successMsg: '已删除成功',
    onSuccess: () => {
      tableRef.value?.clearSelection?.()
      initData()
    },
  })
}
const deleteItem = val => deleteByIds([val])
function deleteCheckAll() {
  const ids = (datas.multipleSelection || []).map(x => x.id)
  deleteByIds(ids)
}

async function updateField(id, path, val) {
  await patchField(id, path, val)
  // 树状结构局部更新可能影响子节点或排序，建议刷新，或者直接更新本地数据
  // 此处保持原逻辑刷新
  // initData() // patchField 不会自动刷新，如果需要刷新可以解开注释，或者只修改本地值
}

function handleSelectionChange(val) { datas.multipleSelection = val }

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
function handleSaved() { initData() }

loadBankOptions()
loadParentList()
initData()
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '测评管理' }, { title: '题目分类' }]" />
    <ToolbarBox style="margin-bottom: 0px;">
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input
              v-model="datas.keyword"
              class="w-240"
              placeholder="输入关键字"
              clearable
              @clear="initData"
              @keyup.enter.native="initData"
            />
            <!-- 题库筛选 -->
            <el-select
              v-model="datas.searchBankId"
              class="w-220"
              placeholder="所属题库"
              clearable
              filterable
              @change="onBankChanged"
            >
              <el-option v-for="b in datas.bankOptions" :key="b.id" :label="b.name" :value="b.id" />
            </el-select>
            <!-- 父级分类筛选（仅当选择了题库后可选） -->
            <DropdownSelect
              v-model="datas.searchParentId"
              :data="datas.parentList"
              :props-options="{ label: 'name' }"
              placeholder="所属分类"
              :disabled="!datas.searchBankId"
              :clearable="true"
              @change="initData"
            />
            <!-- 启用状态筛选 -->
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
            <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">
              删除
            </el-button>
          </div>
        </div>
      </template>
    </ToolbarBox>

    <div class="content-box">
      <!-- 未选择题库：展示引导占位 -->
      <el-card v-if="!datas.searchBankId" class="table-card" shadow="never">
        <el-empty description="请选择上方题库后加载该题库的分类数据">
          <template #extra>
            <el-text type="info">
              选择"所属题库"将自动加载对应的分类树数据
            </el-text>
          </template>
        </el-empty>
      </el-card>

      <!-- 已选择题库：展示分类树 -->
      <el-card v-else class="table-card">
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
          <el-table-column label="分类序号" width="220">
            <template #default="scope">
              <span class="grey">{{ scope.row.id }}</span>
            </template>
          </el-table-column>
          <el-table-column label="分类名称" min-width="160">
            <template #default="scope">
              <span>{{ scope.row.name }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="createdTime" label="创建时间" width="160" />
          <el-table-column label="排序" width="120">
            <template #default="scope">
              <el-input-number
                v-model="scope.row.sortOrder"
                size="small"
                :min="-99999999"
                :max="99999999"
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
          <el-table-column fixed="right" label="操作" width="120">
            <template #default="scope">
              <el-button size="small" icon="Edit" @click="openEdit(scope.row.id)" />
              <el-button size="small" icon="Plus" @click="openAddChild(scope.row.id)" />
              <el-button size="small" plain type="danger" icon="Delete" @click="deleteItem(scope.row.id)" />
            </template>
          </el-table-column>
        </el-table>
      </el-card>
    </div>

    <!-- 分类编辑弹框（复用 edit.vue 页面） -->
    <EditPage
      :id="datas.editId"
      v-model="datas.dialogVisible"
      :as-dialog="true"
      :parent-id="datas.parentId"
      @saved="handleSaved"
    />
  </div>
</template>
