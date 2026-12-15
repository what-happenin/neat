<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { NotifyTemplateType } from '@/api/generated/system'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import type { ConfirmDeleteProxy, PaginationMeta, SortChange } from '@/composables/useListHelpers'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { NotifyTemplateApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination } from '@/composables/useListHelpers'
import EditPage from './edit.vue'

/** 补上 element-plus 的全局属性 $message/$confirm 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: ConfirmDeleteProxy['$confirm']
}

/** 模板列表行数据（与后端 NotifyTemplateDto 契约对齐） */
interface TemplateRow {
  id: number
  type?: number
  callIndex?: string
  title?: string
  content?: string
  isSystem?: number
  remark?: string
  updateTime?: string
}

const proxy = getCurrentInstance()!.proxy as PageProxy
const { t } = useI18n()
const notifyTemplateApi = createApi(NotifyTemplateApi)
const proTableRef = ref<{ clearSelection: () => void }>()

// 通用工具
const { confirmDelete } = useConfirmDelete(proxy)
const { p, setFromHeaders } = usePagination()
const { fetchApiList } = useListHelpers<TemplateRow>(proxy.$api)

const datas = reactive<{
  loading: boolean
  searchParam: { type: number | null, keyword: string }
  listData: TemplateRow[]
  multipleSelection: TemplateRow[]
  orderBy: string
  dialogVisible: boolean
  editId: number
}>({
  loading: false,
  searchParam: {
    type: null,
    keyword: '',
  },
  listData: [],
  multipleSelection: [],
  orderBy: '-Id',
  dialogVisible: false,
  editId: 0,
})

// 搜索栏配置
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: t('common.keyword'), placeholder: t('common.placeholder.input') },
  {
    prop: 'type',
    label: t('notification.template.type'),
    type: 'select',
    options: [
      { label: t('notification.template.typeEmail'), value: 1 },
      { label: t('notification.template.typeSms'), value: 2 },
      { label: t('notification.template.typeWeChat'), value: 3 },
    ],
    placeholder: t('common.placeholder.select'),
  },
])

// 类型 tag 类型：1 邮件(primary)、2 短信(success)、3 微信(primary)
function templateTypeLabel(val?: number) {
  if (val === 2)
    return t('notification.template.typeSms')
  if (val === 3)
    return t('notification.template.typeWeChat')
  return t('notification.template.typeEmail')
}

// 初始化数据
async function initData() {
  const params: { keyword: string, orderBy: string, type?: number } = {
    keyword: datas.searchParam.keyword,
    orderBy: datas.orderBy,
  }
  if (datas.searchParam.type !== null)
    params.type = datas.searchParam.type

  await fetchApiList({
    apiMethod: _p => notifyTemplateApi.apiAdminNotificationTemplatesGet(
      _p.type as NotifyTemplateType | undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      _p.keyword as string | undefined,
      undefined,
      _p.orderBy as string | undefined,
      undefined,
      undefined,
      _p.pageIndex as number | undefined,
      _p.pageSize as number | undefined,
    ),
    params,
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items
      // x-pagination 头运行期既可能是 JSON 字符串也可能是对象，断言交由 setFromHeaders 内部解析
      setFromHeaders(headers['x-pagination'] as string | PaginationMeta | null | undefined)
    },
    onFinally: () => { datas.loading = false },
  })
}

// 重置搜索
function resetSearch() {
  datas.searchParam = {
    type: null,
    keyword: '',
  }
  initData()
}

// 打开新增弹窗
function openAdd() {
  datas.editId = 0
  datas.dialogVisible = true
}

// 打开编辑弹窗
function openEdit(id: number) {
  datas.editId = id
  datas.dialogVisible = true
}

// 处理保存成功事件
function handleSaved() {
  initData()
}

// 排序
function onSortChange({ prop, order }: SortChange) {
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: '-Id',
      mapField: {
        id: 'Id',
        updateTime: 'UpdateTime',
      },
    },
  )
  datas.orderBy = orderBy || '-Id'
  p.pageIndex = 1
  initData()
}

// 表格多选
function handleSelectionChange(val: TemplateRow[]) {
  datas.multipleSelection = val
}

// 单个删除
function deleteItem(id: number) {
  confirmDelete({
    apiMethod: () => notifyTemplateApi.apiAdminNotificationTemplatesIdDelete(id),
    message: t('common.confirmDelete'),
    onSuccess: initData,
  })
}

// 批量删除（生成接口 ids 为逗号分隔字符串）
function deleteCheckAll() {
  if (datas.multipleSelection.length === 0) {
    proxy.$message.error(t('common.tips'))
    return
  }
  const ids = datas.multipleSelection.map(item => item.id).join(',')
  confirmDelete({
    apiMethod: () => notifyTemplateApi.apiAdminNotificationTemplatesDelete(ids),
    message: t('common.confirmDelete'),
    onSuccess: () => {
      proTableRef.value?.clearSelection()
      initData()
    },
  })
}

onMounted(() => {
  initData()
})
</script>

<template>
  <PageContainer>
    <!-- 搜索区域 -->
    <el-card shadow="never" class="search-card">
      <!-- SearchForm 仅在内部就地修改 modelValue 且不会 emit update:modelValue，
           这里用单向绑定 + 断言兼容含 number 的搜索模型（运行期行为与 v-model 一致） -->
      <SearchForm
        :model-value="datas.searchParam as unknown as SearchFormModel"
        :columns="searchColumns"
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
        <!-- 工具栏 -->
        <template #toolbar-right>
          <el-button v-permission="'notification:notify_template:add'" type="primary" icon="Plus" @click="openAdd">
            {{ $t('common.add') }}
          </el-button>
          <el-button v-permission="'notification:notify_template:delete'" type="danger" plain icon="Delete" @click="deleteCheckAll">
            {{ $t('common.delete') }}
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column type="selection" width="50" />
        <el-table-column type="index" :label="$t('common.index')" width="70" align="center" :index="(i: number) => (p.pageIndex - 1) * p.pageSize + i + 1" />
        <el-table-column prop="title" :label="$t('notification.template.titleLabel')" min-width="160" show-overflow-tooltip />
        <el-table-column prop="content" :label="$t('notification.template.content')" min-width="200" show-overflow-tooltip />
        <el-table-column prop="type" :label="$t('notification.template.type')" width="90" align="center">
          <template #default="scope">
            <el-tag effect="plain">
              {{ templateTypeLabel(scope.row.type) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="callIndex" :label="$t('notification.template.callIndex')" min-width="140" show-overflow-tooltip />
        <el-table-column prop="isSystem" :label="$t('notification.template.isSystem')" width="100" align="center">
          <template #default="scope">
            <!-- 单一 el-tag 动态 type：避免 v-if/v-else 双分支切换造成瞬时并存帧导致行高抖动 -->
            <el-tag :type="scope.row.isSystem === 1 ? 'warning' : 'info'" effect="plain">
              {{ scope.row.isSystem === 1 ? $t('notification.template.systemYes') : $t('notification.template.systemNo') }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="updateTime" :label="$t('common.createdTime')" width="170" align="center" sortable="custom" />

        <el-table-column fixed="right" :label="$t('common.operator')" width="120" align="center">
          <template #default="scope">
            <el-button v-permission="'notification:notify_template:edit'" size="small" icon="Edit" :title="$t('common.edit')" @click="openEdit(scope.row.id)" />
            <el-button
              v-permission="'notification:notify_template:delete'"
              size="small"
              type="danger"
              plain
              icon="Delete"
              :title="$t('common.delete')"
              @click="deleteItem(scope.row.id)"
            />
          </template>
        </el-table-column>
      </ProTable>
    </el-card>

    <EditPage :id="datas.editId" v-model="datas.dialogVisible" @saved="handleSaved" />
  </PageContainer>
</template>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.search-card {
  margin-bottom: var(--app-margin);
}

.table-card {
  border: none;
}
</style>
