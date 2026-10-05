<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { SysAppDto } from '@/api/generated/system'
import type { SearchFormColumn } from '@/components/search/SearchForm.vue'
import type { SortChange } from '@/composables/useListHelpers'
import type { EnumItem } from '@/stores/enums'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { SysAppApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination, usePatchField } from '@/composables/useListHelpers'
import { useEnumStore } from '@/stores/enums'
import EditPage from './edit.vue'

/** 补上 element-plus 的全局属性 $message / $confirm 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: typeof import('element-plus')['ElMessageBox']['confirm']
}

/** 表格组件 ref 暴露的最小方法集 */
interface ProTableExposed {
  clearSelection: () => void
}

const sysAppApi = createApi(SysAppApi)

/*
  页面：应用管理列表 (App List)
  重构：使用新版布局组件 (PageContainer, Toolbar) 并采用自动生成的 API 契约
*/

// 常量定义
const ENUM_ACTIVE_STATUS = 'ActiveStatus' // 激活状态枚举 Key
const DEFAULT_ORDER_BY = 'SortOrder,-Id' // 默认排序：按排序号升序，ID降序

const { t } = useI18n()
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const proTableRef = ref<ProTableExposed>() // 表格组件引用

// 组合式 API (Composables)
const { confirmDelete } = useConfirmDelete(proxy) // 删除确认逻辑
const { p, setFromHeaders } = usePagination(10) // 分页逻辑
const { fetchApiList } = useListHelpers<SysAppDto>(proxy.$api) // 列表获取逻辑

const enumStore = useEnumStore() // 枚举仓库
const activeStatusOptions = ref<EnumItem[]>([]) // 激活状态下拉选项

// 页面响应式数据
const datas = reactive<{
  loading: boolean
  searchParam: { keyword: string, isActive: number | string | null }
  listData: SysAppDto[]
  multipleSelection: SysAppDto[]
  dialogVisible: boolean
  editId: number
  orderBy: string
}>({
  loading: false, // 表格加载状态
  searchParam: { // 搜索条件
    keyword: '',
    isActive: null,
  },
  listData: [], // 表格数据列表
  multipleSelection: [], // 当前选中的行
  dialogVisible: false, // 编辑弹窗显示状态
  editId: 0, // 当前编辑的 ID (0表示新增)
  orderBy: DEFAULT_ORDER_BY, // 当前排序规则
})

// 快速编辑字段 (用于列表中的 Switch 和 InputNumber 直接更新)
const { patchField } = usePatchField(
  (id, patch) => sysAppApi.apiAdminSystemSysAppsIdPatch(id as number, patch),
  (val) => { datas.loading = val },
)

// 更新字段
function updateField(id: number, field: string, value: unknown) {
  patchField(id, field, value, initData)
}

// 搜索栏配置 (计算属性，支持多语言切换)
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: t('system.app.name'), placeholder: t('common.placeholder.input') }, // 关键词搜索
  { prop: 'isActive', label: t('system.app.isActive'), type: 'select', options: activeStatusOptions.value, placeholder: t('common.placeholder.select') }, // 状态筛选
  // {
  //   prop: 'createTimeRange',
  //   label: t('system.app.createdTime'),
  //   type: 'date-picker',
  //   props: { type: 'daterange', startPlaceholder: '开始日期', endPlaceholder: '结束日期' }
  // },
  // 临时测试：验证搜索栏收起/展开功能
  // { prop: 'test1', label: '测试字段1', placeholder: t('common.placeholder.input') },
  // { prop: 'test2', label: '测试字段2', placeholder: t('common.placeholder.input') },
  // { prop: 'test3', label: '测试字段3', placeholder: t('common.placeholder.input') },

])

// 加载枚举数据 (ActiveStatus)
async function loadEnums() {
  await enumStore.getEnums([ENUM_ACTIVE_STATUS])
  activeStatusOptions.value = enumStore.dict[ENUM_ACTIVE_STATUS] || []
}

// 初始化/刷新列表数据
async function initData() {
  // 构建查询参数
  const query = {
    keyword: datas.searchParam.keyword,
    // 处理 isActive: select 返回可能是字符串或数字，需转换为布尔或 null
    isActive: (datas.searchParam.isActive === null || datas.searchParam.isActive === '') ? null : (datas.searchParam.isActive === 1),
    orderBy: datas.orderBy,
  }

  // 调用通用列表获取方法
  await fetchApiList({
    apiMethod: (params) => {
      const q = params as { isActive?: boolean | null, keyword?: string, orderBy?: string, pageIndex?: number, pageSize?: number }
      // 注意：生成客户端仅在参数 !== undefined 时才拼查询串。若传 null，会被序列化成 `IsActive=`（空串），
      // 后端 bool? 绑定空串即报 "The value '' is invalid."，故这里把 null 归一为 undefined。
      // 本调用保留既有实参顺序与数量不变（时点：生成签名与调用存在错位，已在回报中说明）。
      return (sysAppApi.apiAdminSystemSysAppsGet as unknown as (...args: unknown[]) => Promise<unknown>)(
        q.isActive ?? undefined, // isActive
        undefined, // ownerUserId
        undefined, // limit
        undefined, // siteId
        q.keyword, // keyword
        undefined, // status
        q.orderBy, // orderBy
        undefined, // fields
        undefined, // format
        q.pageIndex, // pageIndex
        q.pageSize, // pageSize
      )
    },
    params: query,
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }), // 分页参数
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items || []
      setFromHeaders((headers && headers['x-pagination']) as string | undefined) // 更新分页信息
    },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

// 重置搜索条件
function resetSearch() {
  datas.searchParam = {
    keyword: '',
    isActive: null,
  }
  initData()
}

// 处理表格排序变化
function onSortChange({ prop, order }: SortChange) {
  // 将 Element Plus 的 prop/order 转换为后端所需的 OrderBy 字符串
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: DEFAULT_ORDER_BY,
      mapField: {
        sortOrder: 'SortOrder',
        createdTime: 'CreatedTime',
        id: 'Id',
      },
    },
  )
  datas.orderBy = orderBy
  initData()
}

// 表格多选变化
function handleSelectionChange(val: SysAppDto[]) {
  datas.multipleSelection = val
}

// 删除单个
function deleteItem(id: number) {
  confirmDelete({
    apiMethod: () => sysAppApi.apiAdminSystemSysAppsIdDelete(id),
    onSuccess: () => initData(),
  })
}

// 批量删除
function deleteCheckAll() {
  const ids = datas.multipleSelection.map(x => x.id)
  if (!ids.length) {
    proxy.$message.warning(t('common.msg.selectFirst'))
    return
  }
  confirmDelete({
    apiMethod: () => sysAppApi.apiAdminSystemSysAppsDelete(ids.join(',')),
    onSuccess: () => {
      proTableRef.value?.clearSelection()
      initData()
    },
  })
}

// 打开新增
function openAdd() {
  datas.editId = 0
  datas.dialogVisible = true
}

// 打开编辑弹窗
function openEdit(id: number) {
  datas.editId = id
  datas.dialogVisible = true
}

// 保存成功回调
function handleSaved() {
  initData()
}

// 组件挂载时初始化
onMounted(() => {
  loadEnums()
  initData()
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: '系统设置' }, { title: $t('system.app.title') }]">
    <!-- 搜索区域 -->
    <el-card shadow="never" class="search-card">
      <SearchForm
        v-model="datas.searchParam"
        :columns="searchColumns"
        layout="inline"
        @search="initData"
        @reset="resetSearch"
      />
    </el-card>

    <!-- 表格区域 -->
    <el-card shadow="never" class="table-card">
      <ProTable
        ref="proTableRef"
        v-model:page="p.pageIndex"
        v-model:page-size="p.pageSize"
        :data="datas.listData"
        :loading="datas.loading"
        :total="p.totalCount"
        :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }"
        @refresh="initData"
        @selection-change="handleSelectionChange"
        @sort-change="onSortChange"
      >
        <!-- 表格工具栏 -->
        <template #toolbar-right>
          <el-button type="primary" icon="Plus" @click="openAdd">
            {{ $t('common.add') }}
          </el-button>
          <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">
            {{ $t('common.delete') }}
          </el-button>
        </template>

        <!-- 表格列定义 -->
        <el-table-column type="selection" width="50" />
        <el-table-column label="ID" prop="id" width="80">
          <template #default="scope">
            <span class="grey">{{ scope.row.id }}</span>
          </template>
        </el-table-column>
        <el-table-column :label="$t('system.app.name')" prop="name" min-width="180" />
        <el-table-column :label="$t('system.app.appKey')" prop="appKey" min-width="180" />
        <el-table-column :label="$t('system.app.permissions')" min-width="200" show-overflow-tooltip>
          <template #default="scope">
            <span class="grey">{{ scope.row.permissions }}</span>
          </template>
        </el-table-column>
        <el-table-column :label="$t('system.app.rateLimit')" width="160" prop="rateLimitPerMinute">
          <template #default="scope">
            <el-input-number
              v-model="scope.row.rateLimitPerMinute"
              size="small"
              :min="0"
              :max="99999999"
              @change="updateField(scope.row.id, '/rateLimitPerMinute', scope.row.rateLimitPerMinute)"
            />
          </template>
        </el-table-column>
        <el-table-column :label="$t('system.app.isActive')" width="100" align="center">
          <template #default="scope">
            <el-switch
              v-model="scope.row.isActive"
              :active-value="true"
              :inactive-value="false"
              @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"
            />
          </template>
        </el-table-column>
        <el-table-column :label="$t('system.app.sortOrder')" width="160" prop="sortOrder" sortable="custom">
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
        <el-table-column prop="createdTime" :label="$t('system.app.createdTime')" width="180" sortable="custom" />
        <el-table-column fixed="right" :label="$t('common.operator')" width="120">
          <template #default="scope">
            <el-button size="small" icon="Edit" :title="$t('common.edit')" @click="openEdit(scope.row.id)" />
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
      </ProTable>
    </el-card>

    <EditPage :id="datas.editId" v-model="datas.dialogVisible" :as-dialog="true" @saved="handleSaved" />
  </PageContainer>
</template>

<style scoped lang="scss">
/*
  新版布局组件开发规范 (Layout Component Standard)
  ------------------------------------------------
  1. 严禁引用 @/assets/scss/layout/ 下的旧样式文件 (如 _content.scss, _toolbar.scss)。
  2. 严禁使用 .mainbody, .content-box, .toolbar-box 等旧类名。
  3. 仅允许引用 @/assets/scss/utils/tokens (变量)。
*/
@use "@/assets/scss/utils/tokens" as *;

.search-card {
  margin-bottom: var(--app-margin);
}

.table-card {
  border: none;
}
</style>
