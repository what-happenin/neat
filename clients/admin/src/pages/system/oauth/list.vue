<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { SearchFormColumn } from '@/components/search/SearchForm.vue'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute } from 'vue-router'
import { createApi } from '@/api/client-factory'
import { OAuthProviderApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { useConfirmDelete, useListHelpers, usePagination, usePatchField } from '@/composables/useListHelpers'
import { useListPageReturn } from '@/composables/useListReturn'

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
const { t } = useI18n()
const proTableRef = ref<{ clearSelection: () => void }>()
const oauthApi = createApi(OAuthProviderApi)

const { confirmDelete } = useConfirmDelete(proxy)
const { p, setFromHeaders } = usePagination()
// 编辑页跳转页码保持：跳转携带页、返回时恢复（见 useListReturn）
const route = useRoute()
const { restorePageFromQuery, editPageQuery } = useListPageReturn(route, p)
const { fetchApiList } = useListHelpers<OAuthProviderRow>(proxy.$api)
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
const { patchField } = usePatchField((id, patch) => oauthApi.apiAdminOauthProvidersIdPatch(id as number, patch), (val) => { datas.loading = val })

// 搜索栏配置（1 个条件 → Inline 单行）
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: t('system.oauth.searchKeywordLabel'), placeholder: t('system.oauth.searchKeywordPlaceholder') },
])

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
    message: t('system.oauth.tips.deleteConfirm'),
    onSuccess: initData,
  })
}

// 批量删除
function deleteCheckAll() {
  if (!datas.multipleSelection.length) {
    proxy.$message.warning(t('system.oauth.tips.selectDelete'))
    return
  }
  const ids = datas.multipleSelection.map(item => item.id)
  confirmDelete({
    apiMethod: () => oauthApi.apiAdminOauthProvidersDelete(ids.join(',')),
    message: t('system.oauth.tips.deleteConfirm'),
    onSuccess: () => {
      proTableRef.value?.clearSelection()
      initData()
    },
  })
}

onMounted(() => {
  // 编辑保存返回时恢复原页码（见 useListReturn）
  restorePageFromQuery()
  initData()
})
</script>

<template>
  <PageContainer>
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
          <el-button v-permission="'oauth:provider:add'" type="primary" icon="Plus" @click="$nav.linkUrl('/system/oauth/edit')">
            {{ $t('common.add') }}
          </el-button>
          <el-button v-permission="'oauth:provider:delete'" type="danger" plain icon="Delete" @click="deleteCheckAll">
            {{ $t('common.delete') }}
          </el-button>
          <el-button icon="User" @click="$nav.linkUrl('/system/oauth/login')">
            {{ $t('system.oauth.viewRecords') }}
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column type="selection" width="50" />
        <el-table-column type="index" :label="$t('common.index')" width="70" align="center" :index="(i: number) => (p.pageIndex - 1) * p.pageSize + i + 1" />
        <el-table-column prop="title" :label="$t('system.oauth.colTitle')" min-width="120" />
        <el-table-column :label="$t('system.oauth.colType')" width="120" align="center">
          <template #default="scope">
            <el-tag v-if="scope.row.type === 'web'" size="small" effect="dark">
              {{ $t('system.oauth.typeWeb') }}
            </el-tag>
            <el-tag v-else size="small" type="info" effect="dark">
              {{ $t('system.oauth.typeUnknown') }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column :label="$t('system.oauth.colSite')" width="150">
          <template #default="scope">
            <span>{{ scope.row.site?.title }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="createdTime" :label="$t('system.oauth.colCreatedTime')" width="160" />
        <el-table-column :label="$t('system.oauth.colSort')" width="140" align="center">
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
        <el-table-column :label="$t('system.oauth.colStatus')" width="90" align="center">
          <template #default="scope">
            <el-switch
              v-model="scope.row.status"
              :active-value="0"
              :inactive-value="1"
              @change="updateField(scope.row.id, '/status', scope.row.status)"
            />
          </template>
        </el-table-column>
        <el-table-column fixed="right" :label="$t('common.operator')" width="120" align="center">
          <template #default="scope">
            <el-button v-permission="'oauth:provider:edit'" size="small" icon="Edit" :title="$t('common.edit')" @click="$nav.linkUrl(`/system/oauth/edit/${scope.row.id}`, editPageQuery())" />
            <el-button
              v-permission="'oauth:provider:delete'"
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
