<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '系统设置' }, { title: $t('setting.app.title') }]"></location-bar>

    <!-- 搜索与操作区域 (模拟旧版 Toolbar 布局) -->
    <div class="lc-toolbar-container">
      <!-- 搜索区：无卡片背景 -->
      <div class="filters-row">
        <SearchForm
          v-model="datas.searchParam"
          :columns="searchColumns"
          class="compact-search-form"
          @search="initData"
          @reset="resetSearch"
        />
      </div>

      <!-- 操作区：独立卡片背景，与表格分离 -->
      <div class="actions-row">
        <el-button type="primary" icon="Plus" @click="openAdd">{{ $t('common.add') }}</el-button>
        <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">{{ $t('common.delete') }}</el-button>
      </div>
    </div>

    <!-- 表格区域：独立内容块 -->
    <div class="content-box auto-height">
      <el-card shadow="never" class="table-card">
        <ProTable
          ref="proTableRef"
          :data="datas.listData"
          :loading="datas.loading"
          :total="p.totalCount"
          v-model:page="p.pageIndex"
          v-model:size="p.pageSize"
          @refresh="initData"
          @selection-change="handleSelectionChange"
          @sort-change="onSortChange"
        >
          <!-- 表格列定义 -->
          <el-table-column type="selection" width="50" />
          <el-table-column label="ID" prop="id" width="80">
            <template #default="scope">
              <span class="grey">{{ scope.row.id }}</span>
            </template>
          </el-table-column>
          <el-table-column :label="$t('setting.app.name')" prop="name" min-width="180" />
          <el-table-column :label="$t('setting.app.appKey')" prop="appKey" min-width="180" />
          <el-table-column :label="$t('setting.app.permissions')" min-width="200" show-overflow-tooltip>
            <template #default="scope">
              <span class="grey">{{ scope.row.permissions }}</span>
            </template>
          </el-table-column>
          <el-table-column :label="$t('setting.app.rateLimit')" width="160" prop="rateLimitPerMinute">
            <template #default="scope">
              <el-input-number size="small" v-model="scope.row.rateLimitPerMinute" :min="0" :max="99999999"
                @change="updateField(scope.row.id, '/rateLimitPerMinute', scope.row.rateLimitPerMinute)" />
            </template>
          </el-table-column>
          <el-table-column :label="$t('setting.app.isActive')" width="100" align="center">
            <template #default="scope">
              <el-switch :active-value="true" :inactive-value="false" v-model="scope.row.isActive"
                @change="updateField(scope.row.id, '/isActive', scope.row.isActive)" />
            </template>
          </el-table-column>
          <el-table-column :label="$t('setting.app.sortOrder')" width="160" prop="sortOrder" :sortable="'custom'">
            <template #default="scope">
              <el-input-number size="small" v-model="scope.row.sortOrder" :min="0" :max="99999999"
                @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)" />
            </template>
          </el-table-column>
          <el-table-column prop="createdTime" :label="$t('setting.app.createdTime')" width="180" :sortable="'custom'" />
          <el-table-column fixed="right" :label="$t('common.operator')" width="120">
            <template #default="scope">
              <el-button size="small" icon="Edit" :title="$t('common.edit')" @click="openEdit(scope.row.id)" />
              <el-button size="small" plain type="danger" icon="Delete" :title="$t('common.delete')"
                @click="deleteItem(scope.row.id)" />
            </template>
          </el-table-column>
        </ProTable>
      </el-card>
    </div>

    <EditPage v-model="datas.dialogVisible" :asDialog="true" :id="datas.editId" @saved="handleSaved" />
  </div>
</template>

<script setup>
import { ref, reactive, getCurrentInstance, computed, onMounted } from 'vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import EditPage from './edit.vue'
import { usePagination, useConfirmDelete, useListHelpers, buildOrderByFromSort, usePatchField } from '@/composables/useListHelpers'
import { useI18n } from 'vue-i18n'
import { useEnumStore } from '@/stores/enums'
import { SettingAppApi } from '@/api/setting/app.js'

/*
  页面：应用管理列表 (App List)
  功能：
  1. 展示系统应用列表，支持分页、排序、搜索。
  2. 提供新增、编辑、删除、批量删除功能。
  3. 支持列表内直接修改状态 (isActive) 和 排序 (sortOrder)。
  4. 使用 ProTable 和 SearchForm 组件构建标准化布局。
*/

// 常量定义
const ENUM_ACTIVE_STATUS = 'ActiveStatus' // 激活状态枚举 Key
const DEFAULT_ORDER_BY = 'SortOrder,-Id'  // 默认排序：按排序号升序，ID降序

const { t } = useI18n()
const { proxy } = getCurrentInstance()
const proTableRef = ref(null) // 表格组件引用

// 组合式 API (Composables)
const { confirmDelete } = useConfirmDelete(proxy) // 删除确认逻辑
const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10) // 分页逻辑
const { fetchApiList } = useListHelpers(proxy.$api) // 列表获取逻辑

const enumStore = useEnumStore() // 枚举仓库
const activeStatusOptions = ref([]) // 激活状态下拉选项

// 页面响应式数据
const datas = reactive({
  loading: false,       // 表格加载状态
  searchParam: {        // 搜索条件
    keyword: '',
    isActive: null
  },
  listData: [],         // 表格数据列表
  multipleSelection: [], // 当前选中的行
  dialogVisible: false, // 编辑弹窗显示状态
  editId: 0,            // 当前编辑的 ID (0表示新增)
  orderBy: DEFAULT_ORDER_BY // 当前排序规则
})

// 快速编辑字段 (用于列表中的 Switch 和 InputNumber 直接更新)
const { patchField } = usePatchField(SettingAppApi.patchApp, val => { datas.loading = val })

// 更新字段
const updateField = (id, field, value) => {
    patchField(id, field, value, initData)
}

// 搜索栏配置 (计算属性，支持多语言切换)
const searchColumns = computed(() => [
  { prop: 'keyword', label: '', placeholder: t('setting.app.placeholder.name') }, // 关键词搜索
  { prop: 'isActive', label: '', type: 'select', options: activeStatusOptions.value, placeholder: t('setting.app.placeholder.active') }, // 状态筛选
  // 临时测试：测试搜索栏换行效果
  { prop: 'test1', label: '', placeholder: '测试字段1' },
  { prop: 'test2', label: '', placeholder: '测试字段2' },
  { prop: 'test3', label: '', placeholder: '测试字段3' },
  { prop: 'test4', label: '', placeholder: '测试字段4' },
  { prop: 'test5', label: '', placeholder: '测试字段5' },
  { prop: 'test6', label: '', placeholder: '测试字段6' },
  { prop: 'test7', label: '', placeholder: '测试字段7' },
  { prop: 'test8', label: '', placeholder: '测试字段6' },
  { prop: 'test9', label: '', placeholder: '测试字段7' }
])

// 加载枚举数据 (ActiveStatus)
const loadEnums = async () => {
  await enumStore.getEnums([ENUM_ACTIVE_STATUS])
  activeStatusOptions.value = enumStore.dict[ENUM_ACTIVE_STATUS] || []
}

// 初始化/刷新列表数据
const initData = async () => {
  // 构建查询参数
  const query = {
    keyword: datas.searchParam.keyword,
    // 处理 isActive: select 返回可能是字符串或数字，需转换为布尔或 null
    isActive: (datas.searchParam.isActive === null || datas.searchParam.isActive === '') ? null : (datas.searchParam.isActive === 1),
    orderBy: datas.orderBy
  }

  // 调用通用列表获取方法
  await fetchApiList({
    apiMethod: SettingAppApi.getApps, // API 方法
    params: query,
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }), // 分页参数
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items || []
      setFromHeaders(headers && headers['x-pagination']) // 更新分页信息
    },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false }
  })
}

// 重置搜索条件
const resetSearch = () => {
  datas.searchParam = {
    keyword: '',
    isActive: null
  }
  initData()
}

// 处理表格排序变化
const onSortChange = ({ prop, order }) => {
  // 将 Element Plus 的 prop/order 转换为后端所需的 OrderBy 字符串
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: DEFAULT_ORDER_BY,
      mapField: {
        sortOrder: 'SortOrder',
        createdTime: 'CreatedTime',
        id: 'Id'
      }
    }
  )
  datas.orderBy = orderBy
  initData()
}

// 表格多选变化
const handleSelectionChange = (val) => {
    datas.multipleSelection = val
}

// 删除单个
const deleteItem = (id) => {
    confirmDelete({
        apiMethod: () => SettingAppApi.deleteApp(id),
        onSuccess: () => initData()
    })
}

// 批量删除
const deleteCheckAll = () => {
    const ids = datas.multipleSelection.map(x => x.id)
    if (!ids.length) {
        proxy.$message.warning(t('common.msg.selectFirst'))
        return
    }
    confirmDelete({
        apiMethod: () => SettingAppApi.deleteApps(ids),
        onSuccess: () => {
             proTableRef.value?.clearSelection()
             initData()
        }
    })
}

// 打开新增
const openAdd = () => {
  datas.editId = 0
  datas.dialogVisible = true
}

// 打开编辑弹窗
const openEdit = (id) => {
  datas.editId = id
  datas.dialogVisible = true
}

// 保存成功回调
const handleSaved = () => {
  initData()
}

// 组件挂载时初始化
onMounted(() => {
  loadEnums()
  initData()
})
</script>

