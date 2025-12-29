<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '测评管理' }, { title: $t('testing.bank.title') }]"></location-bar>

    <toolbar-box style="margin-bottom: 0px;">
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input class="w-240" :placeholder="$t('testing.bank.placeholder.name')" v-model="datas.keyword"
              @clear="initData" @keyup.enter.native="initData" clearable />
            <el-select class="w-200" v-model="datas.searchCourseId" :placeholder="$t('testing.bank.placeholder.course')"
              clearable @change="initData">
              <el-option v-for="c in datas.courseOptions" :key="c.id" :label="c.name" :value="c.id" />
            </el-select>
            <el-select class="w-160" v-model="datas.searchActive" :placeholder="$t('testing.bank.placeholder.active')"
              clearable @change="initData">
              <el-option v-for="item in activeStatusOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
            <el-button type="primary" icon="Search" @click="initData">{{ $t('common.search') }}</el-button>
          </div>
          <div class="actions-row">
            <el-button type="primary" icon="Plus" @click="openAdd">{{ $t('common.add') }}</el-button>
            <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">{{ $t('common.delete') }}</el-button>
          </div>
        </div>
      </template>
    </toolbar-box>

    <div class="content-box">
      <el-card class="table-card">
        <el-table ref="tableRef" v-loading="datas.loading" :data="datas.listData" row-key="id" stripe class="table-list"
          @selection-change="handleSelectionChange" @sort-change="onSortChange">
          <el-table-column type="selection" width="45"></el-table-column>
          <el-table-column label="ID" prop="id" width="120">
            <template #default="scope">
              <span class="grey">{{ scope.row.id }}</span>
            </template>
          </el-table-column>
          <el-table-column :label="$t('testing.bank.name')" prop="name" min-width="200"></el-table-column>
          <el-table-column :label="$t('testing.bank.cover')" min-width="220">
            <template #default="scope">
              <el-image class="pic" fit="contain" :src="$api.loadFile(scope.row.cover)" :preview-teleported="true"
                :preview-src-list="[$api.loadFile(scope.row.cover)]">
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
              <el-switch :active-value="true" :inactive-value="false" v-model="scope.row.isActive"
                @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"></el-switch>
            </template>
          </el-table-column>
          <el-table-column :label="$t('testing.bank.sortOrder')" width="120" prop="sortOrder" :sortable="'custom'">
            <template #default="scope">
              <el-input-number size="small" v-model="scope.row.sortOrder"
                @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)" :min="0"
                :max="99999999"></el-input-number>
            </template>
          </el-table-column>
          <el-table-column prop="createdTime" :label="$t('testing.bank.createdTime')" width="160"
            :sortable="'custom'"></el-table-column>
          <el-table-column fixed="right" :label="$t('common.edit')" width="120">
            <template #default="scope">
              <el-button size="small" icon="Edit" :title="$t('common.edit')" @click="openEdit(scope.row.id)"></el-button>
              <el-button size="small" plain type="danger" icon="Delete" :title="$t('common.delete')" @click="deleteItem(scope.row.id)"></el-button>
            </template>
          </el-table-column>
        </el-table>

      </el-card>
      <!-- 统一使用通用 Pager 组件 -->
      <Pager :pageIndex="p.pageIndex" :pageSize="p.pageSize" :totalCount="p.totalCount"
        @update:pageSize="val => handleSizeChange(val)" @update:pageIndex="val => handleCurrentChange(val)" />
    </div>

    <!-- 编辑弹窗 -->
    <EditPage v-model="datas.dialogVisible" :asDialog="true" :id="datas.editId" @saved="handleSaved" />
  </div>
</template>

<script setup>
import { ref, reactive, getCurrentInstance } from 'vue'
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import EditPage from './edit.vue'
// 通用分页与删除封装
import Pager from '@/components/table/Pager.vue'
import { usePagination, useConfirmDelete, useListHelpers, buildOrderByFromSort } from '@/composables/useListHelpers'
import { useI18n } from 'vue-i18n'
import { useEnumStore } from '@/stores/enums'
import { TestingApi } from '@/api/testing'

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

const loadEnums = async () => {
  await enumStore.getEnums(['ActiveStatus'])
  activeStatusOptions.value = enumStore.dict['ActiveStatus'] || []
}

// 加载课程选项（改用轻量 options 接口）
const loadCourseOptions = async () => {
  await proxy.$api.request({
    url: `/api/learning/courses/options?limit=100`,
    success(res) {
      const items = (res.data && res.data.items) ? res.data.items : (res.data || [])
      // 兼容后端返回 {items, hasMore} 或直接数组
      datas.courseOptions = items.map(x => ({ id: x.id, name: x.name }))
    }
  })
}

const courseName = (id) => {
  const f = datas.courseOptions.find(x => x.id === id)
  return f ? f.name : '-'
}

// 初始化数据（带筛选；使用通用封装）
const initData = async () => {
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
      console.log('API Response:', items)
      datas.listData = items || []
      setFromHeaders(headers && headers['x-pagination'])
    },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false }
  })
}

// 表头排序（Element Plus 自定义排序）
const onSortChange = ({ prop, order }) => {
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: 'SortOrder,-Id',
      mapField: { sortOrder: 'SortOrder', createdTime: 'CreatedTime' },
    }
  )
  datas.orderBy = orderBy || 'SortOrder,-Id'
  p.pageIndex = 1
  initData()
}

// 修改部分字段（JSON Patch）
const updateField = async (id, path, val) => {
  try {
    datas.loading = true
    await TestingApi.patchBank(id, [{ op: 'replace', path, value: val }])
    // 提交成功后列表已本地更新，无需刷新，或可选择刷新
  } catch (e) {
    // error handled by request interceptor usually
  } finally {
    datas.loading = false
  }
}

// 多选
const handleSelectionChange = (val) => {
  datas.multipleSelection = val
}

// 统一删除（单个/批量）
const deleteByIds = async (ids) => {
  if (!ids?.length) {
    proxy.$message({ type: 'warning', message: t('common.tips') }) // Simplified message or need key
    return
  }
  
  proxy.$confirm(t('common.confirmDelete'), t('common.tips'), {
    confirmButtonText: t('common.confirm'),
    cancelButtonText: t('common.cancel'),
    type: 'warning'
  }).then(async () => {
    try {
      await TestingApi.deleteBanks(ids)
      proxy.$message.success(t('common.success'))
      tableRef.value?.clearSelection?.()
      initData()
    } catch (e) {
      // handled
    }
  }).catch(() => {})
}

const deleteItem = (id) => deleteByIds([id])
const deleteCheckAll = () => {
  const ids = (datas.multipleSelection || []).map(x => x.id)
  deleteByIds(ids)
}


// 打开新增弹框
const openAdd = () => {
  datas.editId = 0
  datas.dialogVisible = true
}

// 打开编辑弹框
const openEdit = (id) => {
  datas.editId = id
  datas.dialogVisible = true
}

// 保存后回调（刷新列表）
const handleSaved = () => {
  initData()
}

// 分页事件改用通用封装
const handleSizeChange = (val) => onSizeChange(val, initData)
const handleCurrentChange = (val) => onCurrentChange(val, initData)

  // 执行初始化
  ; (async () => {
    await loadEnums()
    await loadCourseOptions()
    await initData()
  })()
</script>
