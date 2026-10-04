<script setup>
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { ManagerLogApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { buildOrderByFromSort, useListHelpers, usePagination } from '@/composables/useListHelpers'
import Detail from './detail.vue'

// 获取全局属性
const { proxy } = getCurrentInstance()
const { t } = useI18n()
const proTableRef = ref(null)
const managerLogApi = createApi(ManagerLogApi)

// 分页与列表助手
const { p, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)
const { fetchApiList } = useListHelpers(proxy.$api)

// 定义属性
const datas = reactive({
  loading: false,
  searchParam: {
    keyword: '',
    timeRange: [], // 时间范围
    status: '', // 状态
    method: '', // 请求方式
  },
  listData: [],
  orderBy: '-CreatedTime',
  detailVisible: false,
  detailId: 0,
})

// 搜索栏配置
const searchColumns = computed(() => [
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
function formatTime(time) {
  return time || '-'
}

// 构建查询参数
function buildListParams() {
  const query = {
    keyword: datas.searchParam.keyword,
    logStatus: datas.searchParam.status,
    method: datas.searchParam.method,
    orderBy: datas.orderBy,
  }
  // 处理时间范围
  if (datas.searchParam.timeRange && datas.searchParam.timeRange.length === 2) {
    query.startTime = datas.searchParam.timeRange[0]
    query.endTime = datas.searchParam.timeRange[1]
  }
  return query
}

// 初始化数据
async function initData() {
  await fetchApiList({
    apiMethod: params => managerLogApi.apiAdminManagerManagerLogsGet(params.startTime, params.endTime, params.logStatus, undefined, undefined, undefined, params.method, undefined, params.keyword, undefined, params.orderBy, undefined, undefined, params.pageIndex, params.pageSize),
    params: buildListParams(),
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items || []
      setFromHeaders(headers && headers['x-pagination'])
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
  }
  initData()
}

// 表头排序
function onSortChange({ prop, order }) {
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
    managerLogApi.apiAdminManagerManagerLogsDelete({ params: { daysAgo: 30 } }).then(() => {
      proxy.$message.success('清理成功')
      initData() // 重新加载列表
    })
  }).catch(() => { })
}

// 打开详情
function openDetail(id) {
  datas.detailId = id
  datas.detailVisible = true
}

// 初始加载
onMounted(() => {
  initData()
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: '系统用户' }, { title: '管理日志' }]">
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
        <el-table-column prop="path" label="请求路径" min-width="160">
          <template #default="scope">
            <span class="text-ellipsis" :title="scope.row.path">{{ scope.row.path }}</span>
            <span v-if="scope.row.query" class="sub-info text-ellipsis" :title="scope.row.query">{{ scope.row.query }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="browserInfo" label="浏览器信息" width="160" show-overflow-tooltip />
        <el-table-column prop="osInfo" label="操作系统" width="120" show-overflow-tooltip />
        <el-table-column prop="duration" label="耗时" width="90" sortable="custom">
          <template #default="scope">
            <span :style="{ color: scope.row.duration > 1000 ? 'orange' : 'inherit' }">{{ scope.row.duration }}ms</span>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="80" align="center">
          <template #default="scope">
            <el-tag v-if="scope.row.statusCode && scope.row.statusCode.toString().startsWith('2')" size="small" type="success" effect="dark">
              成功
            </el-tag>
            <el-tag v-else size="small" type="danger" effect="dark">
              失败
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

.sub-info {
  color: #999;
  font-size: 12px;
  display: block;
}
.text-ellipsis {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
</style>
