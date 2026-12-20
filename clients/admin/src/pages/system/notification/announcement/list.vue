<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { AnnouncementScope } from '@/api/generated/system'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import type { ConfirmDeleteProxy, PaginationMeta, SortChange } from '@/composables/useListHelpers'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { AnnouncementApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination } from '@/composables/useListHelpers'
import service from '@/request/http'
import EditPage from './edit.vue'

/** 补上 element-plus 的全局属性 $message/$confirm 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: ConfirmDeleteProxy['$confirm']
}

/** 公告列表行数据（与后端 AnnouncementDto 契约对齐） */
interface AnnouncementRow {
  id: number
  title?: string
  scope?: number
  scopeValue?: string | null
  status?: number
  pubTime?: string | null
  expireTime?: string | null
  createdTime?: string
}

const proxy = getCurrentInstance()!.proxy as PageProxy
const { t } = useI18n()
const announcementApi = createApi(AnnouncementApi)
const proTableRef = ref<{ clearSelection: () => void }>()

// 通用工具
const { confirmDelete } = useConfirmDelete(proxy)
const { p, setFromHeaders } = usePagination()
const { fetchApiList } = useListHelpers<AnnouncementRow>(proxy.$api)

const datas = reactive<{
  loading: boolean
  searchParam: { title: string, scope: number | null, status: number | null }
  listData: AnnouncementRow[]
  multipleSelection: AnnouncementRow[]
  orderBy: string
  dialogVisible: boolean
  editId: number
}>({
  loading: false,
  searchParam: {
    title: '',
    scope: null,
    status: null,
  },
  listData: [],
  multipleSelection: [],
  orderBy: '-Id',
  dialogVisible: false,
  editId: 0,
})

// 搜索栏配置
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'title', label: t('notification.announcement.titleLabel'), placeholder: t('common.placeholder.input') },
  {
    prop: 'scope',
    label: t('notification.announcement.scope'),
    type: 'select',
    options: [
      { label: t('notification.announcement.scopeAll'), value: 0 },
      { label: t('notification.announcement.scopeDepartment'), value: 1 },
      { label: t('notification.announcement.scopeRole'), value: 2 },
    ],
    placeholder: t('common.placeholder.select'),
  },
  {
    prop: 'status',
    label: t('notification.announcement.status'),
    type: 'select',
    options: [
      { label: t('notification.announcement.statusDraft'), value: 0 },
      { label: t('notification.announcement.statusPublished'), value: 1 },
      { label: t('notification.announcement.statusWithdrawn'), value: 2 },
    ],
    placeholder: t('common.placeholder.select'),
  },
])

// 发布范围格式化
function formatScope(val: unknown) {
  if (val === 1)
    return t('notification.announcement.scopeDepartment')
  if (val === 2)
    return t('notification.announcement.scopeRole')
  return t('notification.announcement.scopeAll')
}

// 状态格式化
function formatStatus(val: unknown) {
  if (val === 1)
    return t('notification.announcement.statusPublished')
  if (val === 2)
    return t('notification.announcement.statusWithdrawn')
  return t('notification.announcement.statusDraft')
}

// 状态 tag 类型：0 草稿(info)、1 已发布(success)、2 已撤回(warning)
function statusType(val: unknown) {
  if (val === 1)
    return 'success'
  if (val === 2)
    return 'warning'
  return 'info'
}

// 初始化数据
async function initData() {
  const params: { title: string, orderBy: string, scope?: number, status?: number } = {
    title: datas.searchParam.title,
    orderBy: datas.orderBy,
  }
  if (datas.searchParam.scope !== null)
    params.scope = datas.searchParam.scope
  if (datas.searchParam.status !== null)
    params.status = datas.searchParam.status

  await fetchApiList({
    apiMethod: _p => announcementApi.apiAdminNotificationAnnouncementsGet(
      undefined,
      _p.scope as AnnouncementScope | undefined,
      _p.title as string | undefined,
      undefined,
      undefined,
      _p.status as number | undefined,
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
    title: '',
    scope: null,
    status: null,
  }
  initData()
}

// 变更公告状态（发布/撤回接口未在生成客户端中，直连 service）
async function changeStatus(row: AnnouncementRow, status: number) {
  const isPublish = status === 1
  try {
    await proxy.$confirm(
      isPublish ? t('notification.announcement.confirmPublish') : t('notification.announcement.confirmWithdraw'),
      t('common.tips'),
      {
        confirmButtonText: t('common.confirm'),
        cancelButtonText: t('common.cancel'),
        type: 'warning',
      },
    )
  }
  catch {
    // 用户取消
    return
  }
  await service({
    url: `/api/admin/notification/announcements/${row.id}/status`,
    method: 'put',
    params: { status },
  })
  proxy.$message.success(isPublish ? t('notification.announcement.publishSuccess') : t('notification.announcement.withdrawSuccess'))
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
        createdTime: 'CreatedTime',
        pubTime: 'PubTime',
        expireTime: 'ExpireTime',
      },
    },
  )
  datas.orderBy = orderBy || '-Id'
  p.pageIndex = 1
  initData()
}

// 表格多选
function handleSelectionChange(val: AnnouncementRow[]) {
  datas.multipleSelection = val
}

// 单个删除
function deleteItem(id: number) {
  confirmDelete({
    apiMethod: () => announcementApi.apiAdminNotificationAnnouncementsIdDelete(id),
    message: t('common.confirmDelete'),
    onSuccess: initData,
  })
}

// 批量删除
function deleteCheckAll() {
  if (datas.multipleSelection.length === 0) {
    proxy.$message.error(t('common.tips'))
    return
  }
  const ids = datas.multipleSelection.map(item => item.id)
  confirmDelete({
    apiMethod: () => announcementApi.apiAdminNotificationAnnouncementsBatchDelete(ids),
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
          <el-button v-permission="'notification:announcement:add'" type="primary" icon="Plus" @click="openAdd">
            {{ $t('common.add') }}
          </el-button>
          <el-button v-permission="'notification:announcement:delete'" type="danger" plain icon="Delete" @click="deleteCheckAll">
            {{ $t('common.delete') }}
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column type="selection" width="50" />
        <el-table-column type="index" :label="$t('common.index')" width="70" align="center" :index="(i: number) => (p.pageIndex - 1) * p.pageSize + i + 1" />
        <el-table-column prop="title" :label="$t('notification.announcement.titleLabel')" min-width="180" show-overflow-tooltip />
        <el-table-column prop="scope" :label="$t('notification.announcement.scope')" width="110" align="center">
          <template #default="scope">
            <el-tag effect="plain">
              {{ formatScope(scope.row.scope) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="status" :label="$t('notification.announcement.status')" width="100" align="center">
          <template #default="scope">
            <el-tag :type="statusType(scope.row.status)">
              {{ formatStatus(scope.row.status) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="pubTime" :label="$t('notification.announcement.pubTime')" width="170" align="center" sortable="custom" />
        <el-table-column prop="expireTime" :label="$t('notification.announcement.expireTime')" width="170" align="center" sortable="custom" />
        <el-table-column prop="createdTime" :label="$t('common.createdTime')" width="170" align="center" sortable="custom" />

        <el-table-column fixed="right" :label="$t('common.operator')" width="200" align="center">
          <template #default="scope">
            <el-tooltip v-if="scope.row.status !== 1" :content="$t('notification.announcement.tips.publishTip')" placement="top">
              <el-button
                v-permission="'notification:announcement:add'"
                size="small"
                type="primary"
                plain
                icon="Promotion"
                @click="changeStatus(scope.row, 1)"
              >
                {{ $t('notification.announcement.publish') }}
              </el-button>
            </el-tooltip>
            <el-tooltip v-else :content="$t('notification.announcement.tips.withdrawTip')" placement="top">
              <el-button
                v-permission="'notification:announcement:edit'"
                size="small"
                type="warning"
                plain
                icon="RefreshLeft"
                @click="changeStatus(scope.row, 2)"
              >
                {{ $t('notification.announcement.withdraw') }}
              </el-button>
            </el-tooltip>
            <el-button v-permission="'notification:announcement:edit'" size="small" icon="Edit" :title="$t('common.edit')" @click="openEdit(scope.row.id)" />
            <el-button
              v-permission="'notification:announcement:delete'"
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
