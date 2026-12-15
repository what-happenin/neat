<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { SearchFormColumn } from '@/components/search/SearchForm.vue'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { OAuthLoginRecordApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { useConfirmDelete, useListHelpers, usePagination } from '@/composables/useListHelpers'

/** 补上 element-plus 的全局属性 $message / $confirm 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: typeof import('element-plus')['ElMessageBox']['confirm']
}

/** 授权绑定记录行（后端 oauth/login-records 返回，生成模型未提供 DTO） */
interface OAuthLoginRecordRow {
  id: number
  oAuthTitle?: string
  userName?: string
  openId?: string
  createdTime?: string
}

/*
  页面：授权绑定记录（普通列表）
  规范：PageContainer + SearchForm（Inline）+ ProTable（工具栏靠右）
*/
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const { t } = useI18n()
const proTableRef = ref<{ clearSelection: () => void }>()
const loginRecordApi = createApi(OAuthLoginRecordApi)

const { confirmDelete } = useConfirmDelete(proxy)
const { p, setFromHeaders } = usePagination()
const { fetchApiList } = useListHelpers<OAuthLoginRecordRow>(proxy.$api)

const datas = reactive<{
  loading: boolean
  searchParam: { keyword: string }
  listData: OAuthLoginRecordRow[]
  multipleSelection: OAuthLoginRecordRow[]
}>({
  loading: false,
  searchParam: {
    keyword: '',
  },
  listData: [],
  multipleSelection: [],
})

// 搜索栏配置（1 个条件 → Inline 单行）
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: t('common.keyword'), placeholder: t('system.oauth.keywordPlaceholder') },
])

// 初始化数据
async function initData() {
  await fetchApiList({
    apiMethod: (raw) => {
      const q = raw as { keyword?: string, pageIndex?: number, pageSize?: number }
      return loginRecordApi.apiAdminOauthLoginRecordsGet(q.keyword, undefined, undefined, undefined, undefined, q.pageIndex, q.pageSize)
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

function handleSelectionChange(val: OAuthLoginRecordRow[]) {
  datas.multipleSelection = val
}

// 单个删除
function deleteItem(id: number) {
  confirmDelete({
    apiMethod: () => loginRecordApi.apiAdminOauthLoginRecordsIdDelete(id),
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
    apiMethod: () => loginRecordApi.apiAdminOauthLoginRecordsDelete(ids.join(',')),
    message: t('system.oauth.tips.deleteConfirm'),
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
          <el-button icon="Back" @click="$nav.linkUrl('/system/oauth/list')">
            {{ $t('common.back') }}
          </el-button>
          <el-button v-permission="'oauth:record:delete'" type="danger" plain icon="Delete" @click="deleteCheckAll">
            {{ $t('common.delete') }}
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column type="selection" width="50" />
        <el-table-column type="index" :label="$t('common.index')" width="70" align="center" :index="(i: number) => (p.pageIndex - 1) * p.pageSize + i + 1" />
        <el-table-column prop="oAuthTitle" :label="$t('system.oauth.colProvider')" width="150" />
        <el-table-column prop="userName" :label="$t('system.oauth.colUserName')" width="150" />
        <el-table-column prop="openId" :label="$t('system.oauth.colOpenId')" min-width="120" show-overflow-tooltip />
        <el-table-column prop="createdTime" :label="$t('system.oauth.colBindTime')" width="160" />
        <el-table-column fixed="right" :label="$t('common.operator')" width="110" align="center">
          <template #default="scope">
            <el-button
              v-permission="'oauth:record:delete'"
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
