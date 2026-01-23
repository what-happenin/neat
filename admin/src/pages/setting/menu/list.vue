<script setup>
import { getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { SiteMenuApi } from '@/api/siteMenu.js'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import { useConfirmDelete, useListHelpers, usePatchField } from '@/composables/useListHelpers'
import EditPage from './edit.vue'

// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)

// 通用工具
const { confirmDelete } = useConfirmDelete(proxy)
const { fetchApiList } = useListHelpers(proxy.$api)
const { patchField } = usePatchField(SiteMenuApi.patch, (val) => { datas.loading = val })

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

// 加载筛选用的菜单树
async function loadParentList() {
  try {
    const res = await SiteMenuApi.getOptions({ isActive: true })
    datas.parentList = res.data.items || []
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
    apiMethod: SiteMenuApi.getTree,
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
    apiMethod: () => SiteMenuApi.delete(id),
    successMsg: '已删除成功',
    onSuccess: () => {
      initData()
      loadParentList() // 刷新父级列表
    },
  })
}

// 批量删除
function deleteCheckAll() {
  if (!datas.multipleSelection.length) {
    proxy.$message.warning('请选择要删除的记录')
    return
  }
  const ids = datas.multipleSelection.map(x => x.id)
  confirmDelete({
    apiMethod: () => SiteMenuApi.batchDelete(ids),
    successMsg: '批量删除成功',
    onSuccess: () => {
      tableRef.value.clearSelection()
      initData()
      loadParentList()
    },
  })
}

// 选中处理
function handleSelectionChange(val) {
  datas.multipleSelection = val
}

// 打开编辑
function openEdit(id) {
  datas.editId = id
  datas.parentId = null
  datas.dialogVisible = true
}

// 打开新增子级
function openAddChild(parentId) {
  datas.editId = 0
  datas.parentId = parentId
  datas.dialogVisible = true
}

// 保存回调
function handleSaved() {
  initData()
  loadParentList()
}
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '系统功能' }, { title: '前台菜单' }]" />
    <ToolbarBox style="margin-bottom: 0px;">
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input
              v-model="datas.keyword"
              class="w-240"
              placeholder="菜单名称"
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

          <el-table-column label="菜单名称" min-width="200">
            <template #default="scope">
              <span>{{ scope.row.name }}</span>
              <span v-if="scope.row.subTitle" class="grey ml-10">({{ scope.row.subTitle }})</span>
            </template>
          </el-table-column>

          <el-table-column label="图标" width="60" align="center">
            <template #default="scope">
              <img v-if="scope.row.iconUrl && scope.row.iconUrl.includes('.')" :src="scope.row.iconUrl" style="width: 20px; height: 20px; vertical-align: middle;">
              <i v-else-if="scope.row.iconUrl" :class="scope.row.iconUrl" />
            </template>
          </el-table-column>

          <el-table-column prop="linkUrl" label="链接地址" min-width="150" />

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

          <el-table-column label="显示" width="80" align="center">
            <template #default="scope">
              <el-switch
                v-model="scope.row.isActive"
                :active-value="true"
                :inactive-value="false"
                @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"
              />
            </template>
          </el-table-column>

          <el-table-column fixed="right" label="操作" width="140" align="center">
            <template #default="scope">
              <el-button link type="primary" icon="Edit" @click="openEdit(scope.row.id)" />
              <el-button link type="primary" icon="Plus" @click="openAddChild(scope.row.id)" />
              <el-button link type="danger" icon="Delete" @click="deleteItem(scope.row.id)" />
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
