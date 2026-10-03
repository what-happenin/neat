<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import Pager from '@/components/table/Pager.vue'
import { useConfirmDelete, useListHelpers, usePagination } from '@/composables/useListHelpers'
import EditPage from './edit.vue'

const { proxy } = getCurrentInstance()
const tableRef = ref(null)
const { confirmDelete } = useConfirmDelete(proxy)
const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)
const { fetchPagedList } = useListHelpers(proxy.$api)

const indexMethod = index => (p.pageIndex - 1) * p.pageSize + index + 1

const datas = reactive({
  loading: false,
  keyword: '',
  listData: [],
  multipleSelection: [],
  dialogVisible: false,
  editId: 0,
  searchActive: null,
})

async function initData() {
  const baseUrl = `/api/admin/testing/test-papers`
  const query = { keyword: datas.keyword, isActive: datas.searchActive }
  await fetchPagedList({
    url: baseUrl,
    query,
    makeBaseParams: () => attachParams([]),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => { datas.listData = items || []; setFromHeaders(headers && headers['x-pagination']) },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

// 分页事件改用通用封装
const handleSizeChange = val => onSizeChange(val, initData)
const handleCurrentChange = val => onCurrentChange(val, initData)

function updateField(id, path, val) {
  proxy.$api.request({ method: 'patch', url: `/api/admin/testing/test-papers/${id}`, data: [{ op: 'replace', path, value: val }], loading: true })
}

function handleSelectionChange(val) { datas.multipleSelection = val }

async function deleteByIds(ids) {
  if (!ids?.length) { proxy.$message({ type: 'warning', message: '请选择要删除的记录' }); return }
  await confirmDelete({ url: `/api/admin/testing/test-papers?ids=${ids.join(',')}`, method: 'delete', successMsg: '已删除成功', onSuccess: () => { tableRef.value?.clearSelection?.(); initData() } })
}
const deleteItem = id => deleteByIds([id])
function deleteCheckAll() { const ids = (datas.multipleSelection || []).map(x => x.id); deleteByIds(ids) }

function openAdd() { datas.editId = 0; datas.dialogVisible = true }
function openEdit(id) { datas.editId = id; datas.dialogVisible = true }
function handleSaved() { initData() }

initData()
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '测评管理' }, { title: '试卷管理' }]" />

    <ToolbarBox style="margin-bottom: 0px;">
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input
              v-model="datas.keyword"
              class="w-240"
              placeholder="名称/编码/描述"
              clearable
              @clear="initData"
              @keyup.enter="initData"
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
        >
          <el-table-column type="selection" width="45" />
          <el-table-column label="序号" type="index" width="100" :index="indexMethod" />
          <el-table-column label="试卷名称" prop="name" min-width="220" />
          <el-table-column label="试卷编码" prop="code" width="200" :show-overflow-tooltip="true" />
          <el-table-column label="启用" width="80" align="center">
            <template #default="scope">
              <el-switch v-model="scope.row.isActive" :active-value="true" :inactive-value="false" @change="updateField(scope.row.id, '/isActive', scope.row.isActive)" />
            </template>
          </el-table-column>
          <el-table-column label="排序" width="120">
            <template #default="scope">
              <el-input-number v-model="scope.row.sortOrder" size="small" :min="0" :max="99999999" @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)" />
            </template>
          </el-table-column>
          <el-table-column prop="createdTime" label="创建时间" width="160" />
          <el-table-column fixed="right" label="操作" width="120">
            <template #default="scope">
              <el-button size="small" icon="Edit" @click="openEdit(scope.row.id)" />
              <el-button size="small" plain type="danger" icon="Delete" @click="deleteItem(scope.row.id)" />
            </template>
          </el-table-column>
        </el-table>
      </el-card>

      <Pager
        :page-index="p.pageIndex"
        :page-size="p.pageSize"
        :total-count="p.totalCount"
        @update:page-size="val => handleSizeChange(val)"
        @update:page-index="val => handleCurrentChange(val)"
      />
    </div>

    <EditPage :id="datas.editId" v-model="datas.dialogVisible" :as-dialog="true" @saved="handleSaved" />
  </div>
</template>
