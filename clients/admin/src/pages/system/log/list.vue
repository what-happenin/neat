<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import type { SortChange } from '@/composables/useListHelpers'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { AuditLogApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { buildOrderByFromSort, useListHelpers, usePagination } from '@/composables/useListHelpers'
import Detail from './detail.vue'

/** 补上 element-plus 的全局属性 $message / $confirm 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: typeof import('element-plus')['ElMessageBox']['confirm']
}

/** 请求日志行（后端 audit-logs 返回，生成模型未提供 DTO） */
interface AuditLogRow {
  id: number
  userName?: string
  ip?: string
  controllerName?: string
  actionName?: string
  method?: string
  path?: string
  browserInfo?: string
  osInfo?: string
  duration?: number
  statusCode?: number
  createdTime?: string
}

// 获取全局属性
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const { t } = useI18n()
const proTableRef = ref<{ clearSelection: () => void }>()
const auditLogApi = createApi(AuditLogApi)

// 分页与列表助手
const { p, setFromHeaders } = usePagination(10)
const { fetchApiList } = useListHelpers<AuditLogRow>(proxy.$api)

// 定义属性
const datas = reactive<{
  loading: boolean
  searchParam: SearchFormModel
  listData: AuditLogRow[]
  orderBy: string
  detailVisible: boolean
  detailId: number
}>({
  loading: false,
  searchParam: {
    keyword: '',
    timeRange: [], // 时间范围
    status: '', // 状态
    method: '', // 请求方式
  } as unknown as SearchFormModel,
  listData: [],
  orderBy: '-CreatedTime',
  detailVisible: false,
  detailId: 0,
})

// 搜索栏配置
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: t('common.keyword') || '关键字', placeholder: '用户名/IP/控制器/动作' },
  {
    prop: 'timeRange',
    label: '时间范围',
    type: 'date-picker',
    props: {
      type: 'daterange',
      startPlaceholder: '开始时间',
      endPlaceholder: '结束时间',
      valueFormat: 'YYYY-MM-DD HH:mm:ss',
      defaultTime: [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)],
      // 快捷项：最近一周 / 最近一个月（problem #11，统一日期筛选体验）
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
  {
    prop: 'status',
    label: '状态',
    type: 'select',
    options: [
      { label: '成功', value: 'Success' },
      { label: '失败', value: 'Fail' },
    ],
    placeholder: '请选择',
  },
  {
    prop: 'method',
    label: '请求方式',
    type: 'select',
    options: [
      { label: 'GET', value: 'GET' },
      { label: 'POST', value: 'POST' },
      { label: 'PUT', value: 'PUT' },
      { label: 'DELETE', value: 'DELETE' },
      { label: 'PATCH', value: 'PATCH' },
    ],
    placeholder: '请选择',
  },
])

// 格式化时间
function formatTime(time?: string | null) {
  return time || '-'
}

// 状态码着色：2xx 绿 / 3xx 蓝 / 4xx 橙 / 5xx 红（Element Plus tag 类型）
function statusCodeType(code?: number): string {
  const value = code ?? 0
  if (value >= 500)
    return 'danger'
  if (value >= 400)
    return 'warning'
  if (value >= 300)
    return 'primary'
  return 'success'
}

// 构建查询参数
function buildListParams(): Record<string, unknown> {
  const query: Record<string, unknown> = {
    keyword: datas.searchParam.keyword,
    logStatus: datas.searchParam.status,
    method: datas.searchParam.method,
    orderBy: datas.orderBy,
  }
  // 处理时间范围（日期区间运行期为数组，SearchForm 的类型约束为标量，此处按运行期形状收窄）
  const timeRange = datas.searchParam.timeRange as unknown as string[]
  if (timeRange && timeRange.length === 2) {
    query.startTime = timeRange[0]
    query.endTime = timeRange[1]
  }
  return query
}

// 初始化数据
async function initData() {
  await fetchApiList({
    apiMethod: (params) => {
      const q = params as { startTime?: string, endTime?: string, logStatus?: string, method?: string, keyword?: string, orderBy?: string, pageIndex?: number, pageSize?: number }
      return auditLogApi.apiAdminSystemAuditLogsGet(undefined, q.startTime, q.endTime, q.logStatus, undefined, undefined, undefined, q.method, undefined, q.keyword, undefined, q.orderBy, undefined, undefined, q.pageIndex, q.pageSize)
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
    keyword: '',
    timeRange: [],
    status: '',
    method: '',
  } as unknown as SearchFormModel
  initData()
}

// 表头排序
function onSortChange({ prop, order }: SortChange) {
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: '-CreatedTime',
      mapField: {
        createdTime: 'CreatedTime',
        duration: 'Duration',
      },
    },
  )
  datas.orderBy = orderBy
  p.pageIndex = 1
  initData()
}

// 清理日志
function deleteCheckAll() {
  proxy.$confirm('确认要清理30天前的日志吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(() => {
    // 调用清理接口
    auditLogApi.apiAdminSystemAuditLogsDelete().then(() => {
      proxy.$message.success('清理成功')
      initData() // 重新加载列表
    })
  }).catch(() => { })
}

// 打开详情
function openDetail(id: number) {
  datas.detailId = id
  datas.detailVisible = true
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
        @sort-change="onSortChange"
      >
        <!-- 工具栏 -->
        <template #toolbar-right>
          <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">
            清理日志
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column
          type="index"
          label="序号"
          width="60"
          align="center"
          fixed="left"
          :index="(i: number) => (p.pageIndex - 1) * p.pageSize + i + 1"
        />
        <el-table-column prop="userName" label="用户名" width="110" show-overflow-tooltip />
        <el-table-column prop="ip" label="IP" width="130" />
        <el-table-column prop="controllerName" label="控制器" width="160" show-overflow-tooltip />
        <el-table-column prop="actionName" label="动作" width="160" show-overflow-tooltip />
        <el-table-column prop="method" label="请求方式" width="100">
          <template #default="scope">
            <el-tag size="small" effect="dark">
              {{ scope.row.method }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="状态码" width="90" align="center">
          <template #default="scope">
            <el-tag
              size="small"
              :type="statusCodeType(scope.row.statusCode)"
              effect="plain"
            >
              {{ scope.row.statusCode }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="path" label="请求路径" min-width="220" show-overflow-tooltip />
        <!-- <el-table-column prop="browserInfo" label="浏览器信息" width="160" show-overflow-tooltip /> -->
        <el-table-column prop="osInfo" label="操作系统" width="120" show-overflow-tooltip />
        <el-table-column prop="duration" label="耗时" width="90" sortable="custom">
          <template #default="scope">
            <span :style="{ color: scope.row.duration > 1000 ? 'orange' : 'inherit' }">{{ scope.row.duration }}ms</span>
          </template>
        </el-table-column>
        <el-table-column label="结果" width="80" align="center">
          <template #default="scope">
            <!-- 单一 el-tag 动态 type：避免 v-if/v-else 双分支切换造成瞬时并存帧导致行高抖动 -->
            <el-tag
              size="small"
              :type="String(scope.row.statusCode ?? 0).startsWith('2') ? 'success' : 'danger'"
              effect="dark"
            >
              {{ String(scope.row.statusCode ?? 0).startsWith('2') ? '成功' : '失败' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="createdTime" label="操作时间" width="160" sortable="custom">
          <template #default="scope">
            {{ formatTime(scope.row.createdTime) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" width="70" fixed="right" align="center">
          <template #default="scope">
            <el-button link type="primary" icon="View" title="查看详情" @click="openDetail(scope.row.id)" />
          </template>
        </el-table-column>
      </ProTable>
    </el-card>

    <!-- 详情弹窗组件 -->
    <Detail :id="datas.detailId" v-model="datas.detailVisible" />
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
