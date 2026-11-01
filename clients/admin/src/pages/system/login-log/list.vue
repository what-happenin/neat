<script setup lang="ts">
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import { QuestionFilled, TrendCharts } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { LoginLogApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { useListHelpers, usePagination } from '@/composables/useListHelpers'
import LoginTrendDialog from './LoginTrendDialog.vue'

/** 登录日志行（后端 login-logs 返回，生成模型未提供 DTO） */
interface LoginLogRow {
  id: number
  userName?: string
  loginType?: number
  ip?: string
  userAgent?: string
  operatingSystem?: string
  browser?: string
  isSuccess?: boolean
  failReason?: string
  loginTime?: string
}

const proxy = getCurrentInstance()!.proxy!
const { t } = useI18n()
const proTableRef = ref<{ clearSelection: () => void }>()
const loginLogApi = createApi(LoginLogApi)

// 分页与列表助手
const { p, setFromHeaders } = usePagination(10)
const { fetchApiList } = useListHelpers<LoginLogRow>(proxy.$api)

// 登录方式枚举（与后端 LoginTypes 对应），值为 i18n key 后缀
const LOGIN_TYPE_LABELS: Record<number, string> = {
  1: 'password',
  2: 'sms',
  3: 'thirdParty',
  4: 'tokenRefresh',
}

const datas = reactive<{
  loading: boolean
  searchParam: SearchFormModel
  listData: LoginLogRow[]
}>({
  loading: false,
  searchParam: {
    userName: '',
    isSuccess: '',
    loginTimeRange: [], // 登录时间范围（daterange 运行期为数组）
  } as unknown as SearchFormModel,
  listData: [],
})

// 登录趋势弹框
const trendVisible = ref(false)

// 搜索栏配置
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'userName', label: t('common.keyword') || '关键字', placeholder: t('system.loginLog.placeholder.keyword') },
  {
    prop: 'isSuccess',
    label: t('system.loginLog.loginResult'),
    type: 'select',
    options: [
      { label: t('system.loginLog.result.success'), value: true },
      { label: t('system.loginLog.result.fail'), value: false },
    ],
    placeholder: t('common.placeholder.select'),
  },
  {
    prop: 'loginTimeRange',
    label: t('system.loginLog.loginTime'),
    type: 'date-picker',
    props: {
      type: 'daterange',
      startPlaceholder: t('system.loginLog.startTime'),
      endPlaceholder: t('system.loginLog.endTime'),
      valueFormat: 'YYYY-MM-DD HH:mm:ss',
      defaultTime: [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)],
      // 快捷项，与请求日志页统一筛选体验
      shortcuts: [
        {
          text: t('system.loginLog.lastWeek'),
          value: () => {
            const end = new Date()
            const start = new Date()
            start.setTime(start.getTime() - 3600 * 1000 * 24 * 7)
            return [start, end]
          },
        },
        {
          text: t('system.loginLog.lastMonth'),
          value: () => {
            const end = new Date()
            const start = new Date()
            start.setTime(start.getTime() - 3600 * 1000 * 24 * 30)
            return [start, end]
          },
        },
      ],
    },
  },
])

// 构建查询参数
function buildListParams(): Record<string, unknown> {
  const query: Record<string, unknown> = {
    userName: datas.searchParam.userName,
    isSuccess: datas.searchParam.isSuccess === '' ? undefined : datas.searchParam.isSuccess,
  }
  // 时间范围：daterange 运行期为数组（SearchForm 类型约束为标量，此处按运行期形状收窄）
  const loginTimeRange = datas.searchParam.loginTimeRange as unknown as string[]
  if (loginTimeRange && loginTimeRange.length === 2) {
    query.beginTime = loginTimeRange[0]
    query.endTime = loginTimeRange[1]
  }
  return query
}

function loginTypeLabel(val?: number) {
  const key = (val !== undefined ? LOGIN_TYPE_LABELS[val] : undefined) || ''
  return key ? t(`system.loginLog.loginType.${key}`) : '-'
}

// 初始化数据
async function initData() {
  await fetchApiList({
    apiMethod: (params) => {
      const q = params as { pageIndex?: number, pageSize?: number, userName?: string, isSuccess?: boolean, beginTime?: string, endTime?: string }
      return loginLogApi.apiAdminSystemLoginLogsGet(q.userName, q.isSuccess, q.beginTime, q.endTime, q.pageIndex, q.pageSize)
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
  datas.searchParam = {
    userName: '',
    isSuccess: '',
    loginTimeRange: [],
  } as unknown as SearchFormModel
  p.pageIndex = 1
  initData()
}

// 初始加载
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
        layout="inline"
        @search="initData"
        @reset="resetSearch"
      >
        <template #actions>
          <el-button type="primary" plain @click="trendVisible = true">
            <el-icon class="trend-btn-icon">
              <TrendCharts />
            </el-icon>
            {{ $t('system.loginLog.trendLabel') }}
          </el-button>
        </template>
      </SearchForm>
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
        <el-table-column
          type="index"
          :label="$t('system.loginLog.index')"
          width="60"
          align="center"
          fixed="left"
          :index="(i: number) => (p.pageIndex - 1) * p.pageSize + i + 1"
        />
        <el-table-column prop="userName" :label="$t('system.loginLog.loginName')" width="170" show-overflow-tooltip>
          <template #header>
            <span class="header-with-tip">
              {{ $t('system.loginLog.loginName') }}
              <el-tooltip :content="$t('system.loginLog.tips.loginName')" placement="top">
                <el-icon class="qtip"><QuestionFilled /></el-icon>
              </el-tooltip>
            </span>
          </template>
        </el-table-column>
        <el-table-column :label="$t('system.loginLog.loginTypeLabel')" width="110" align="center">
          <template #default="scope">
            <el-tag size="small" effect="plain">
              {{ loginTypeLabel(scope.row.loginType) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="ip" :label="$t('system.loginLog.loginIp')" width="150" />
        <el-table-column prop="operatingSystem" :label="$t('system.loginLog.os')" width="110" show-overflow-tooltip>
          <template #default="scope">
            {{ scope.row.operatingSystem || '-' }}
          </template>
        </el-table-column>
        <el-table-column prop="browser" :label="$t('system.loginLog.browser')" width="110" align="center">
          <template #default="scope">
            {{ scope.row.browser || '-' }}
          </template>
        </el-table-column>
        <el-table-column :label="$t('system.loginLog.resultLabel')" width="90" align="center">
          <template #default="scope">
            <!-- 单一 el-tag 动态 type：避免 v-if/v-else 双分支切换造成瞬时并存帧导致行高抖动 -->
            <el-tag
              :type="scope.row.isSuccess ? 'success' : 'danger'"
              size="small"
              effect="dark"
            >
              {{ scope.row.isSuccess ? $t('system.loginLog.result.success') : $t('system.loginLog.result.fail') }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="failReason" :label="$t('system.loginLog.failReason')" min-width="150" show-overflow-tooltip />
        <el-table-column prop="loginTime" :label="$t('system.loginLog.loginTime')" width="180" />
      </ProTable>
    </el-card>

    <!-- 登录趋势弹框（近一年每日成功登录）：v-if 保证打开时才挂载，
         使弹框内 ECharts 能在 useEcharts onMounted 时拿到容器（dialog 内部内容懒渲染，常驻组件会拿不到 ref） -->
    <LoginTrendDialog v-if="trendVisible" v-model="trendVisible" />
  </PageContainer>
</template>

<style scoped lang="scss">
.search-card {
  margin-bottom: var(--app-margin);
}

.table-card {
  border: none;
}

// 列头提示图标：与表单场景的 .qtip 同款样式，保持视觉一致
.header-with-tip {
  display: inline-flex;
  align-items: center;
  gap: 4px;

  .qtip {
    color: var(--el-text-color-secondary);
    cursor: help;
  }
}

// 「登录趋势」按钮图标与文字间距
.trend-btn-icon {
  margin-right: 4px;
}
</style>
