<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { TestingApi } from '@/api/testing'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
// 通用分页与删除封装
import Pager from '@/components/table/Pager.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination, usePatchField } from '@/composables/useListHelpers'
import { useEnumStore } from '@/stores/enums'
import EditPage from './edit.vue'

const ENUM_ACTIVE_STATUS = 'ActiveStatus'
const COURSE_OPTIONS_URL = '/api/admin/learning/courses/options'
const DEFAULT_ORDER_BY = 'SortOrder,-Id'

const { t } = useI18n()

// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)
// 通用删除确认
const { confirmDelete } = useConfirmDelete(proxy)
// 通用分页
const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)
// 通用列表请求工具
const { fetchApiList } = useListHelpers(proxy.$api)
// 枚举 (Store)
const enumStore = useEnumStore()
const activeStatusOptions = ref([])

// 定义属性
const datas = reactive({
  loading: false,
  keyword: '',
  listData: [],
  multipleSelection: [],
  // 弹窗相关
  dialogVisible: false,
  editId: 0,
  // 筛选项
  searchCourseId: null,
  searchActive: null, // true/false
  // 课程下拉
  courseOptions: [],
  // 分页
  totalCount: 0,
  pageSize: 10,
  pageIndex: 1,
  // 排序
  orderBy: '-CreatedTime', // 默认按创建时间倒序
})

const { patchField } = usePatchField(TestingApi.patchBank, (val) => { datas.loading = val })

async function loadEnums() {
  await enumStore.getEnums([ENUM_ACTIVE_STATUS])
  activeStatusOptions.value = enumStore.dict[ENUM_ACTIVE_STATUS] || []
}

// 加载课程选项（改用轻量 options 接口）
async function loadCourseOptions() {
  await proxy.$api.request({
    url: `${COURSE_OPTIONS_URL}?limit=100`,
    success(res) {
      const items = (res.data && res.data.items) ? res.data.items : (res.data || [])
      // 兼容后端返回 {items, hasMore} 或直接数组
      datas.courseOptions = items.map(x => ({ id: x.id, name: x.name }))
    },
  })
}

function courseName(id) {
  const f = datas.courseOptions.find(x => x.id === id)
  return f ? f.name : '-'
}

// 初始化数据（带筛选；使用通用封装）
async function initData() {
  const query = {
    keyword: datas.keyword,
    courseId: datas.searchCourseId,
    // 将枚举值 (1/0) 转换为布尔值，或者直接传值如果后端支持
    isActive: datas.searchActive === null ? null : (datas.searchActive === 1),
    orderBy: datas.orderBy, // 关键：把前端排序传给后端
  }

  await fetchApiList({
    apiMethod: TestingApi.getBanks,
    params: query,
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items || []
      setFromHeaders(headers && headers['x-pagination'])
    },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

// 表头排序（Element Plus 自定义排序）
function onSortChange({ prop, order }) {
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: DEFAULT_ORDER_BY,
      mapField: { sortOrder: 'SortOrder', createdTime: 'CreatedTime' },
    },
  )
  datas.orderBy = orderBy || DEFAULT_ORDER_BY
  p.pageIndex = 1
  initData()
}

// 修改部分字段（JSON Patch）
async function updateField(id, path, val) {
  await patchField(id, path, val)
}

function handleSelectionChange(val) {
  datas.multipleSelection = val
}

async function deleteByIds(ids) {
  if (!ids?.length) {
    proxy.$message({ type: 'warning', message: t('common.tips') }) // Simplified message or need key
    return
  }

  const url = `/api/admin/testing/question-banks?ids=${ids.join(',')}`
  confirmDelete({
    url,
    method: 'delete',
    onSuccess: () => {
      tableRef.value?.clearSelection?.()
      initData()
    },
  })
}

const deleteItem = id => deleteByIds([id])
function deleteCheckAll() {
  const ids = (datas.multipleSelection || []).map(x => x.id)
  deleteByIds(ids)
}

// 打开新增弹框
function openAdd() {
  datas.editId = 0
  datas.dialogVisible = true
}

// 打开编辑弹框
function openEdit(id) {
  datas.editId = id
  datas.dialogVisible = true
}

// 保存后回调（刷新列表）
function handleSaved() {
  initData()
}

// 分页事件改用通用封装
const handleSizeChange = val => onSizeChange(val, initData)
const handleCurrentChange = val => onCurrentChange(val, initData)

  // 执行初始化
  ; (async () => {
  await loadEnums()
  await loadCourseOptions()
  await initData()
})()
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '测评管理' }, { title: $t('testing.bank.title') }]" />

    <ToolbarBox style="margin-bottom: 0px;">
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input
              v-model="datas.keyword"
              class="w-240"
              :placeholder="$t('testing.bank.placeholder.name')"
              clearable
              @clear="initData"
              @keyup.enter="initData"
            />
            <el-select
              v-model="datas.searchCourseId"
              class="w-200"
              :placeholder="$t('testing.bank.placeholder.course')"
              clearable
              @change="initData"
            >
              <el-option v-for="c in datas.courseOptions" :key="c.id" :label="c.name" :value="c.id" />
            </el-select>
            <el-select
              v-model="datas.searchActive"
              class="w-160"
              :placeholder="$t('testing.bank.placeholder.active')"
              clearable
              @change="initData"
            >
              <el-option
                v-for="item in activeStatusOptions"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              />
            </el-select>
            <el-button type="primary" icon="Search" @click="initData">
              {{ $t('common.search') }}
            </el-button>
          </div>
          <div class="actions-row">
            <el-button type="primary" icon="Plus" @click="openAdd">
              {{ $t('common.add') }}
            </el-button>
            <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">
              {{ $t('common.delete') }}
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
          @sort-change="onSortChange"
        >
          <el-table-column type="selection" width="45" />
          <el-table-column label="ID" prop="id" width="120">
            <template #default="scope">
              <span class="grey">{{ scope.row.id }}</span>
            </template>
          </el-table-column>
          <el-table-column :label="$t('testing.bank.name')" prop="name" min-width="200" />
          <el-table-column :label="$t('testing.bank.cover')" min-width="220">
            <template #default="scope">
              <el-image
                class="pic"
                fit="contain"
                :src="$api.loadFile(scope.row.cover)"
                :preview-teleported="true"
                :preview-src-list="[$api.loadFile(scope.row.cover)]"
              >
                <template #error>
                  <div class="image-slot">
                    <el-icon>
                      <Picture />
                    </el-icon>
                  </div>
                </template>
              </el-image>
            </template>
          </el-table-column>
          <el-table-column :label="$t('testing.bank.course')" min-width="200">
            <template #default="scope">
              {{ courseName(scope.row.courseId) }}
            </template>
          </el-table-column>
          <el-table-column :label="$t('testing.bank.isActive')" width="80" align="center">
            <template #default="scope">
              <el-switch
                v-model="scope.row.isActive"
                :active-value="true"
                :inactive-value="false"
                @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"
              />
            </template>
          </el-table-column>
          <el-table-column :label="$t('testing.bank.sortOrder')" width="120" prop="sortOrder" sortable="custom">
            <template #default="scope">
              <el-input-number
                v-model="scope.row.sortOrder"
                size="small"
                :min="0"
                :max="99999999"
                @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)"
              />
            </template>
          </el-table-column>
          <el-table-column
            prop="createdTime"
            :label="$t('testing.bank.createdTime')"
            width="160"
            sortable="custom"
          />
          <el-table-column fixed="right" :label="$t('common.edit')" width="120">
            <template #default="scope">
              <el-button
                size="small"
                icon="Edit"
                :title="$t('common.edit')"
                @click="openEdit(scope.row.id)"
              />
              <el-button
                size="small"
                plain
                type="danger"
                icon="Delete"
                :title="$t('common.delete')"
                @click="deleteItem(scope.row.id)"
              />
            </template>
          </el-table-column>
        </el-table>
      </el-card>
      <!-- 统一使用通用 Pager 组件 -->
      <Pager
        :page-index="p.pageIndex"
        :page-size="p.pageSize"
        :total-count="p.totalCount"
        @update:page-size="val => handleSizeChange(val)"
        @update:page-index="val => handleCurrentChange(val)"
      />
    </div>

    <!-- 编辑弹窗 -->
    <EditPage :id="datas.editId" v-model="datas.dialogVisible" :as-dialog="true" @saved="handleSaved" />
  </div>
</template>
