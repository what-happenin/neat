<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import { useConfirmDelete, useListHelpers } from '@/composables/useListHelpers'
import EditPage from './edit.vue'

// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)

const { confirmDelete } = useConfirmDelete(proxy)
const { fetchPagedList } = useListHelpers(proxy.$api)

// 定义属性
const datas = reactive({
  loading: false,
  keyword: '',
  listData: [],
  multipleSelection: [],
  // 弹框相关
  dialogVisible: false,
  editId: 0,
  parentId: null,
  dialogCourseId: null, // 弹窗使用的课程ID（行内新增时透传父节点的课程ID）
  // 筛选项
  courseOptions: [],
  searchCourseId: null,
  searchParentId: null,
  searchIsActive: null,
  parentList: [],
})

// 加载课程选项
async function loadCourseOptions() {
  await proxy.$api.request({
    url: `/api/admin/learning/courses/options?limit=200`,
    success(res) {
      const items = res.data?.items || []
      datas.courseOptions = items.map(x => ({ id: x.id, name: x.name }))
    },
  })
}

// 加载父级章节（受课程筛选约束）
async function loadParentList() {
  if (!datas.searchCourseId) { datas.parentList = []; datas.searchParentId = null; return }
  await proxy.$api.request({
    url: `/api/admin/learning/chapters`,
    data: { courseId: datas.searchCourseId, includeNone: false },
    success(res) { datas.parentList = res.data || [] },
  })
}

// 初始化数据（树结构）
async function initData() {
  const baseUrl = `/api/admin/learning/chapters`
  let parentId = datas.searchParentId
  if (Array.isArray(parentId))
    parentId = parentId[parentId.length - 1]
  const query = {
    keyword: datas.keyword,
    courseId: datas.searchCourseId,
    parentId,
    isActive: datas.searchIsActive,
    includeNone: false,
  }
  await fetchPagedList({
    url: baseUrl,
    query,
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items }) => { datas.listData = items || [] },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

// 课程变化时，刷新父级列表与数据
async function onCourseChanged() {
  await loadParentList()
  await initData()
}

// 统一删除（单个/批量）
async function deleteByIds(ids) {
  if (!ids?.length) {
    proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
    return
  }
  await confirmDelete({
    url: `/api/admin/learning/chapters?ids=${ids.join(',')}`,
    method: 'delete',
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

// 修改部分字段（JSON Patch）
function updateField(id, path, val) {
  proxy.$api.request({
    method: 'patch',
    url: `/api/admin/learning/chapters/${id}`,
    data: [{ op: 'replace', path, value: val }],
    loading: true,
    success() { initData()/* 成功后本地已更新 */ },
  })
}

function handleSelectionChange(val) { datas.multipleSelection = val }

// 打开编辑弹框
function openEdit(id) {
  // 编辑模式不透传课程，保持以记录自身为准
  datas.editId = id
  datas.parentId = null
  datas.dialogCourseId = null
  datas.dialogVisible = true
}
// 打开添加子章节弹框（支持行对象或父ID）
function openAddChild(rowOrId) {
  const isObj = rowOrId && typeof rowOrId === 'object'
  const parentId = isObj ? rowOrId.id : rowOrId
  // 优先使用当前行的课程ID；若无，则退化到筛选课程ID；再退化到 null（需用户选择）
  const inferredCourseId = isObj ? (rowOrId.courseId ?? datas.searchCourseId ?? null) : (datas.searchCourseId ?? null)

  datas.editId = 0
  datas.parentId = parentId ?? null
  datas.dialogCourseId = inferredCourseId
  datas.dialogVisible = true
}

// 保存回调（刷新列表）
function handleSaved() { initData() }

// 初始化
loadCourseOptions()
initData()
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '教学管理' }, { title: '章节管理' }]" />

    <ToolbarBox style="margin-bottom: 0px;">
      <template #default>
        <!-- 章节管理工具栏：上方筛选，下方操作按钮 -->
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input
              v-model="datas.keyword"
              class="w-240"
              placeholder="章节名/编码/描述"
              clearable
              @clear="initData"
              @keyup.enter.native="initData"
            />

            <!-- 课程筛选（限定章节范围） -->
            <el-select
              v-model="datas.searchCourseId"
              class="w-220"
              placeholder="所属课程"
              clearable
              filterable
              @change="onCourseChanged"
            >
              <el-option v-for="c in datas.courseOptions" :key="c.id" :label="c.name" :value="c.id" />
            </el-select>

            <!-- 父级章节筛选（仅当选择了课程后可选） -->
            <DropdownSelect
              v-model="datas.searchParentId"
              :data="datas.parentList"
              :props-options="{ label: 'name' }"
              placeholder="所属章节"
              :disabled="!datas.searchCourseId"
              :clearable="true"
              @change="initData"
            />

            <!-- 业务启用（章节IsActive） -->
            <el-select
              v-model="datas.searchIsActive"
              class="w-160"
              placeholder="启用状态"
              clearable
              @change="initData"
            >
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
      <!-- 未选择课程：展示引导占位 -->
      <el-card v-if="!datas.searchCourseId" class="table-card" shadow="never">
        <el-empty description="请选择上方课程后加载该课程的章节数据">
          <template #extra>
            <el-text type="info">
              选择“所属课程”将自动加载对应的章节树数据
            </el-text>
          </template>
        </el-empty>
      </el-card>

      <!-- 已选择课程：展示章节树 -->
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

          <el-table-column label="章节ID" width="220">
            <template #default="scope">
              <span class="grey">{{ scope.row.id }}</span>
            </template>
          </el-table-column>

          <el-table-column label="章节名称" min-width="200">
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

          <el-table-column label="启用" width="100" align="center">
            <template #default="scope">
              <el-switch
                v-model="scope.row.isActive"
                :active-value="true"
                :inactive-value="false"
                @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"
              />
            </template>
          </el-table-column>

          <el-table-column fixed="right" label="操作" width="160">
            <template #default="scope">
              <el-button size="small" icon="Edit" @click="openEdit(scope.row.id)" />
              <el-button size="small" icon="Plus" @click="openAddChild(scope.row)" />
              <el-button
                size="small"
                plain
                type="danger"
                icon="Delete"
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
      :course-id="datas.dialogCourseId || datas.searchCourseId"
      @saved="handleSaved"
    />
  </div>
</template>

<style scoped></style>
