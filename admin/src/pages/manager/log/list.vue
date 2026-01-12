<template>
  <div class="mainbody">
    <location-bar :data="[{title:'系统用户'},{title:'管理日志'}]"></location-bar>
    <toolbar-box>
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input class="w-240" placeholder="关键字(用户名/IP/控制器/动作)" v-model="datas.keyword" @clear="initData" @keyup.enter.native="initData" clearable />
            <div class="ctrl">
                <el-date-picker
                    class="block"
                    v-model="datas.timeRange"
                    type="datetimerange"
                    range-separator="~"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    @change="initData"
                />
            </div>
            <el-select class="w-160" v-model="datas.status" placeholder="状态" clearable @change="initData">
                <el-option label="成功" value="Success" />
                <el-option label="失败" value="Fail" />
            </el-select>
            <el-select class="w-160" v-model="datas.method" placeholder="请求方式" clearable @change="initData">
                <el-option label="GET" value="GET" />
                <el-option label="POST" value="POST" />
                <el-option label="PUT" value="PUT" />
                <el-option label="DELETE" value="DELETE" />
                <el-option label="PATCH" value="PATCH" />
            </el-select>
            <el-button type="primary" icon="Search" @click="initData">搜索</el-button>
          </div>
          <div class="actions-row">
            <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">清理日志</el-button>
          </div>
        </div>
      </template>
    </toolbar-box>
    
    <div class="content-box">
      <el-card class="table-card">
        <el-table ref="tableRef" v-loading="datas.loading" :data="datas.listData" stripe class="table-list" @sort-change="onSortChange">
          <el-table-column prop="userName" label="用户名" width="110"></el-table-column>
          <el-table-column prop="ip" label="IP" width="130"></el-table-column>
          <el-table-column prop="controllerName" label="控制器" width="160"></el-table-column>
          <el-table-column prop="actionName" label="动作" width="160"></el-table-column>
          <el-table-column prop="method" label="请求方式" width="100">
            <template #default="scope">
              <el-tag size="small" effect="dark">{{scope.row.method}}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="path" label="请求路径" min-width="160">
            <template #default="scope">
              <span>{{scope.row.path}}</span>
              <span v-if="scope.row.query" style="color: #999; font-size: 12px; display: block; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;">{{scope.row.query}}</span>
            </template>
          </el-table-column>
          <el-table-column prop="browserInfo" label="浏览器信息" width="160" show-overflow-tooltip></el-table-column>
          <el-table-column prop="osInfo" label="操作系统" width="160"></el-table-column>
          <el-table-column prop="duration" label="耗时" width="90">
            <template #default="scope">
                <span :style="{color: scope.row.duration > 1000 ? 'orange' : 'inherit'}">{{ scope.row.duration }}ms</span>
            </template>
          </el-table-column>
          <el-table-column label="状态" width="100">
            <template #default="scope">
              <el-tag size="small" type="success" effect="dark" v-if="scope.row.statusCode && scope.row.statusCode.startsWith('2')">成功</el-tag>
              <el-tag size="small" type="danger" effect="dark" v-else>失败</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="createdTime" label="操作时间" width="160" sortable="custom"></el-table-column>
          <el-table-column label="操作" width="70" fixed="right">
            <template #default="scope">
              <el-button link type="primary" icon="View" title="查看详情" @click="openDetail(scope.row.id)"></el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-card>
      
      <!-- 通用 Pager 组件 -->
      <Pager :pageIndex="p.pageIndex" :pageSize="p.pageSize" :totalCount="p.totalCount"
        @update:pageSize="val => handleSizeChange(val)" @update:pageIndex="val => handleCurrentChange(val)" />
    </div>

    <!-- 详情弹窗组件 -->
    <Detail ref="detailRef" />
  </div>
</template>

<script setup>
  import { ref, reactive, getCurrentInstance } from "vue"
  import ToolbarBox from '@/components/layout/ToolbarBox.vue'
  import Pager from '@/components/table/Pager.vue'
  import { usePagination, useListHelpers, buildOrderByFromSort } from '@/composables/useListHelpers'
  import Detail from './detail.vue'
  
  //获取全局属性
  const { proxy } = getCurrentInstance()
  const tableRef = ref(null)
  const detailRef = ref(null)

  // 使用通用分页
  const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)
  // 通用列表请求工具
  const { fetchPagedList } = useListHelpers(proxy.$api)
  
  //定义属性
  const datas = reactive({
    loading: false,
    keyword: '',
    timeRange: [], // 时间范围
    status: '',    // 状态
    method: '',    // 请求方式
    listData: [],
    orderBy: '-CreatedTime'
  })
  
  //初始化数据
  const initData = async() => {
    const baseUrl = '/admin/manager/log'
    const query = {
      keyword: datas.keyword,
      logStatus: datas.status,
      method: datas.method,
      orderBy: datas.orderBy
    }
    // 处理时间范围
    if (datas.timeRange && datas.timeRange.length === 2) {
      query.startTime = datas.timeRange[0]
      query.endTime = datas.timeRange[1]
    }

    await fetchPagedList({
      url: baseUrl,
      query,
      makeBaseParams: () => attachParams([]),
      onBefore: () => { datas.loading = true },
      onSuccess: ({ items, headers }) => {
        datas.listData = items || []
        setFromHeaders(headers && headers['x-pagination'])
      },
      onError: () => { datas.listData = [] },
      onFinally: () => { datas.loading = false }
    })
  }

  // 表头排序
  const onSortChange = ({ prop, order }) => {
    const orderBy = buildOrderByFromSort(
        { prop, order },
        {
            defaultOrderBy: '-CreatedTime',
            mapField: { createdTime: 'CreatedTime' },
        }
    )
    datas.orderBy = orderBy || '-CreatedTime'
    p.pageIndex = 1
    initData()
  }

  //删除
  const deleteCheckAll = () => {
    //执行删除操作
    proxy.$confirm('确认要清理30天前的日志吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    }).then(() => {
      proxy.$api.request({
        method: 'delete',
        url: `/admin/manager/log`,
        loading: true,
        successMsg: '清理成功',
        success(res) {
          initData() //重新加载列表
        }
      })
    }).catch(() => { })
  }

  //分页事件
  const handleSizeChange = (val) => onSizeChange(val, initData)
  const handleCurrentChange = (val) => onCurrentChange(val, initData)

  // 打开详情
  const openDetail = (id) => {
    if (detailRef.value) {
        detailRef.value.open(id)
    }
  }
  
  //执行初始化方法
  initData()
</script>

<style scoped>
.w-240 { width: 240px; }
.w-160 { width: 160px; }
</style>