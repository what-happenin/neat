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

// 登录方式枚举（与后端 LoginTypes 对应）
const LOGIN_TYPE_LABELS: Record<number, string> = {
  1: '密码',
  2: '短信',
  3: '三方授权',
  4: '令牌刷新',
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
  {
    prop: 'loginTimeRange',
    label: '登录时间',
    type: 'date-picker',
    props: {
      type: 'daterange',
      startPlaceholder: '开始时间',
      endPlaceholder: '结束时间',
      valueFormat: 'YYYY-MM-DD HH:mm:ss',
      defaultTime: [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)],
      // 快捷项，与请求日志页统一筛选体验
      shortcuts: [
        {
          text: '最近一周',
          value: () => {
            const end = new Date()
            const start = new Date()
            start.setTime(start.getTime() - 3600 * 1000 * 24 * 7)
            return [start, end]
          },
        },
        {
          text: '最近一个月',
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
  return (val !== undefined ? LOGIN_TYPE_LABELS[val] : undefined) || '-'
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
            登录趋势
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
          label="序号"
          width="60"
          align="center"
          fixed="left"
          :index="(i: number) => (p.pageIndex - 1) * p.pageSize + i + 1"
        />
        <el-table-column prop="userName" label="登录标识" width="170" show-overflow-tooltip>
          <template #header>
            <span class="header-with-tip">
              登录标识
              <el-tooltip content="用户登录时输入的标识，可能是用户名、手机号或邮箱" placement="top">
                <el-icon class="qtip"><QuestionFilled /></el-icon>
              </el-tooltip>
            </span>
          </template>
        </el-table-column>
        <el-table-column label="登录方式" width="110" align="center">
          <template #default="scope">
            <el-tag size="small" effect="plain">
              {{ loginTypeLabel(scope.row.loginType) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="ip" label="IP" width="150" />
        <el-table-column prop="operatingSystem" label="操作系统" width="110" show-overflow-tooltip>
          <template #default="scope">
            {{ scope.row.operatingSystem || '-' }}
          </template>
        </el-table-column>
        <el-table-column prop="browser" label="浏览器" width="110" align="center">
          <template #default="scope">
            {{ scope.row.browser || '-' }}
          </template>
        </el-table-column>
        <el-table-column label="结果" width="90" align="center">
          <template #default="scope">
            <!-- 单一 el-tag 动态 type：避免 v-if/v-else 双分支切换造成瞬时并存帧导致行高抖动 -->
            <el-tag
              :type="scope.row.isSuccess ? 'success' : 'danger'"
              size="small"
              effect="dark"
            >
              {{ scope.row.isSuccess ? '成功' : '失败' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="failReason" label="失败原因" min-width="150" show-overflow-tooltip />
        <el-table-column prop="loginTime" label="登录时间" width="180" />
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
