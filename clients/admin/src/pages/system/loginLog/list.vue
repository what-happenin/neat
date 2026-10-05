<script setup lang="ts">
import type { SearchFormColumn } from '@/components/search/SearchForm.vue'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { LoginLogApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { useListHelpers, usePagination } from '@/composables/useListHelpers'

/** 登录日志行（后端 login-logs 返回，生成模型未提供 DTO） */
interface LoginLogRow {
  id: number
  userName?: string
  loginType?: number
  ip?: string
  userAgent?: string
  isSuccess?: boolean
  failReason?: string
  loginTime?: string
}

const proxy = getCurrentInstance()!.proxy!
const { t } = useI18n()
const proTableRef = ref<{ clearSelection: () => void }>()
const loginLogApi = createApi(LoginLogApi)

// 分页与列表助手
const { p, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)
const { fetchApiList } = useListHelpers<LoginLogRow>(proxy.$api)

// 登录方式枚举（与后端 LoginTypes 对应）
const LOGIN_TYPE_LABELS: Record<number, string> = {
  1: '密码',
  2: '短信',
  3: '三方授权',
  4: '令牌刷新',
}

const datas = reactive<{
  loading: boolean
  searchParam: { userName: string, isSuccess: string | number | null }
  listData: LoginLogRow[]
}>({
  loading: false,
  searchParam: {
    userName: '',
    isSuccess: '',
  },
  listData: [],
})

// 搜索栏配置
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'userName', label: t('common.keyword') || '关键字', placeholder: '登录标识（用户名/手机号/邮箱）' },
  {
    prop: 'isSuccess',
    label: '登录结果',
    type: 'select',
    options: [
      { label: '成功', value: true },
      { label: '失败', value: false },
    ],
    placeholder: '请选择',
  },
])

// 构建查询参数
function buildListParams() {
  return {
    userName: datas.searchParam.userName,
    isSuccess: datas.searchParam.isSuccess === '' ? undefined : datas.searchParam.isSuccess,
  }
}

function loginTypeLabel(val?: number) {
  return (val !== undefined ? LOGIN_TYPE_LABELS[val] : undefined) || '-'
}

// 初始化数据
async function initData() {
  await fetchApiList({
    apiMethod: (params) => {
      const q = params as { pageIndex?: number, pageSize?: number, userName?: string, isSuccess?: boolean }
      return loginLogApi.apiAdminSystemLoginLogsGet(q.pageIndex, q.pageSize, q.userName, q.isSuccess)
    },
    params: buildListParams(),
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items || []
      setFromHeaders((headers && headers['x-pagination']) as string | undefined)
    },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
}

// 重置搜索
function resetSearch() {
  datas.searchParam = { userName: '', isSuccess: '' }
  p.pageIndex = 1
  initData()
}

// 初始加载
onMounted(() => {
  initData()
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: '系统管理' }, { title: '登录日志' }]">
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
      >
        <el-table-column prop="userName" label="登录标识" width="150" show-overflow-tooltip />
        <el-table-column label="登录方式" width="110" align="center">
          <template #default="scope">
            <el-tag size="small" effect="plain">
              {{ loginTypeLabel(scope.row.loginType) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="ip" label="IP" width="150" />
        <el-table-column prop="userAgent" label="设备信息" min-width="200" show-overflow-tooltip />
        <el-table-column label="结果" width="90" align="center">
          <template #default="scope">
            <el-tag v-if="scope.row.isSuccess" size="small" type="success" effect="dark">
              成功
            </el-tag>
            <el-tag v-else size="small" type="danger" effect="dark">
              失败
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="failReason" label="失败原因" min-width="150" show-overflow-tooltip />
        <el-table-column prop="loginTime" label="登录时间" width="180" />
      </ProTable>
    </el-card>
  </PageContainer>
</template>

<style scoped lang="scss">
.search-card {
  margin-bottom: var(--app-margin);
}

.table-card {
  border: none;
}
</style>
