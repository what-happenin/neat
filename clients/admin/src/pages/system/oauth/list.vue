<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { SearchFormColumn } from '@/components/search/SearchForm.vue'
import { getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { OAuthProviderApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { useConfirmDelete, useListHelpers, usePagination, usePatchField } from '@/composables/useListHelpers'

/** 补上 element-plus 的全局属性 $message / $confirm 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: typeof import('element-plus')['ElMessageBox']['confirm']
}

/** 授权平台行（后端 oauth/providers 返回，生成模型未提供 DTO） */
interface OAuthProviderRow {
  id: number
  title?: string
  type?: string
  site?: { title?: string }
  createdTime?: string
  sortOrder?: number
  status?: number
}

/*
  页面：授权平台（普通列表）
  规范：PageContainer + SearchForm（Inline）+ ProTable（工具栏靠右）
*/
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const proTableRef = ref<{ clearSelection: () => void }>()
const oauthApi = createApi(OAuthProviderApi)

const { confirmDelete } = useConfirmDelete(proxy)
const { p, setFromHeaders } = usePagination()
const { fetchApiList } = useListHelpers<OAuthProviderRow>(proxy.$api)
const { patchField } = usePatchField((id, patch) => oauthApi.apiAdminOauthProvidersIdPatch(id as number, patch), (val) => { datas.loading = val })

const datas = reactive<{
  loading: boolean
  searchParam: { keyword: string }
  listData: OAuthProviderRow[]
  multipleSelection: OAuthProviderRow[]
}>({
  loading: false,
  searchParam: {
    keyword: '',
  },
  listData: [],
  multipleSelection: [],
})

// 搜索栏配置（1 个条件 → Inline 单行）
const searchColumns: SearchFormColumn[] = [
  { prop: 'keyword', label: '关键字', placeholder: '应用标题' },
]

// 初始化数据
async function initData() {
  await fetchApiList({
    apiMethod: (raw) => {
      const q = raw as { keyword?: string, pageIndex?: number, pageSize?: number }
      return oauthApi.apiAdminOauthProvidersGet(q.keyword, undefined, undefined, undefined, undefined, q.pageIndex, q.pageSize)
    },
    params: { keyword: datas.searchParam.keyword },
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items
      setFromHeaders(headers['x-pagination'] as string | undefined)
    },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

// 重置搜索
function resetSearch() {
  datas.searchParam = { keyword: '' }
  initData()
}

// 修改部分字段（JSON Patch）
async function updateField(id: number, path: string, val: unknown) {
  await patchField(id, path, val)
}

function handleSelectionChange(val: OAuthProviderRow[]) {
  datas.multipleSelection = val
}

// 单个删除
function deleteItem(id: number) {
  confirmDelete({
    apiMethod: () => oauthApi.apiAdminOauthProvidersIdDelete(id),
    message: '确认要删除该记录吗？',
    onSuccess: initData,
  })
}

// 批量删除
function deleteCheckAll() {
  if (!datas.multipleSelection.length) {
    proxy.$message.warning('请选择要删除的记录')
    return
  }
  const ids = datas.multipleSelection.map(item => item.id)
  confirmDelete({
    apiMethod: () => oauthApi.apiAdminOauthProvidersDelete(ids.join(',')),
    message: '确认要删除该记录吗？',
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
  <PageContainer :breadcrumbs="[{ title: '系统功能' }, { title: '授权平台' }]">
    <!-- 搜索区域 -->
    <el-card shadow="never" class="search-card">
      <SearchForm
        v-model="datas.searchParam"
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
      >
        <!-- 工具栏（统一靠右） -->
        <template #toolbar-right>
          <el-button type="primary" icon="Plus" @click="$common.linkUrl('/system/oauth/edit')">
            新增
          </el-button>
          <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">
            删除
          </el-button>
          <el-button icon="User" @click="$common.linkUrl('/system/oauth/login')">
            授权记录
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column type="selection" width="50" />
        <el-table-column prop="id" label="ID" width="80" align="center" />
        <el-table-column prop="title" label="应用标题" min-width="120" />
        <el-table-column label="应用类型" width="120" align="center">
          <template #default="scope">
            <el-tag v-if="scope.row.type == 'web'" size="small" effect="dark">
              网页
            </el-tag>
            <el-tag v-else size="small" type="info" effect="dark">
              未知
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="所属站点" width="150">
          <template #default="scope">
            <span>{{ scope.row.site?.title }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="createdTime" label="创建时间" width="160" />
        <el-table-column label="排序" width="140" align="center">
          <template #default="scope">
            <el-input-number
              v-model="scope.row.sortOrder"
              size="small"
              :min="-99999999"
              :max="99999999"
              controls-position="right"
              style="width: 120px"
              @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)"
            />
          </template>
        </el-table-column>
        <el-table-column label="启用" width="90" align="center">
          <template #default="scope">
            <el-switch
              v-model="scope.row.status"
              :active-value="0"
              :inactive-value="1"
              @change="updateField(scope.row.id, '/status', scope.row.status)"
            />
          </template>
        </el-table-column>
        <el-table-column fixed="right" label="操作" width="120" align="center">
          <template #default="scope">
            <el-button size="small" icon="Edit" title="编辑" @click="$common.linkUrl(`/system/oauth/edit/${scope.row.id}`)" />
            <el-button
              size="small"
              type="danger"
              plain
              icon="Delete"
              title="删除"
              @click="deleteItem(scope.row.id)"
            />
          </template>
        </el-table-column>
      </ProTable>
    </el-card>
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
