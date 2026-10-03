<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import ToolbarBox from '../../../components/layout/ToolbarBox.vue'

// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)

// 定义属性
const datas = reactive({
  loading: false,
  keyword: '',
  totalCount: 0,
  pageSize: 10,
  pageIndex: 1,
  listData: [],
  multipleSelection: [],
})

// 初始化数据
async function initData() {
  let sendUrl = `/api/admin/member/members/message?pageSize=${datas.pageSize}&pageIndex=${datas.pageIndex}`
  if (datas.keyword.length > 0) {
    sendUrl += `&keyword=${encodeURI(datas.keyword)}`
  }
  // 获取分页列表
  await proxy.$api.request({
    url: sendUrl,
    beforeSend() {
      datas.loading = true
    },
    success(res) {
      datas.listData = res.data
      const pageInfo = JSON.parse(res.headers['x-pagination'])
      datas.totalCount = pageInfo.totalCount
      datas.pageSize = pageInfo.pageSize
      datas.pageIndex = pageInfo.pageIndex
    },
    error() {
      datas.listData = []
    },
    complete() {
      datas.loading = false
    },
  })
}
// 多选删除
function deleteCheckAll() {
  // 拿到选中的数据
  const list = datas.multipleSelection
  // 检查是否有选中
  if (!list.length) {
    proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
    return false
  }
  // 执行删除操作
  proxy.$confirm('确认要删除该记录吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(() => {
    const ids = list.map(obj => obj.id)
    proxy.$api.request({
      method: 'delete',
      url: `/api/admin/member/members/message?ids=${ids.toString()}`,
      loading: true,
      successMsg: '已删除成功',
      success(res) {
        tableRef.value.clearSelection() // 清除选中状态
        initData() // 重新加载列表
      },
    })
  }).catch(() => { })
}
// 单项删除
function deleteItem(val) {
  // 执行删除操作
  proxy.$confirm('确认要删除该记录吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(() => {
    proxy.$api.request({
      method: 'delete',
      url: `/api/admin/member/members/message/${val}`,
      loading: true,
      successMsg: '已删除成功',
      success(res) {
        initData() // 重新加载列表
      },
    })
  }).catch(() => { })
}
// 选中第几行
function handleSelectionChange(val) {
  datas.multipleSelection = val
}
// 每页显示数量
function handleSizeChange(val) {
  if (datas.pageSize != val) {
    datas.pageSize = val
    initData()
  }
}
// 跳转到第几页
function handleCurrentChange(val) {
  if (datas.pageIndex != val) {
    datas.pageIndex = val
    initData()
  }
}

// 执行初始化方法
initData()
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '会员日志' }, { title: '消息列表' }]" />
    <ToolbarBox>
      <template #default>
        <div class="list-box">
          <div class="l-list">
            <el-button-group>
              <el-button icon="Plus" @click="$common.linkUrl('/member/message/edit')">
                新增
              </el-button>
              <el-button icon="Delete" @click="deleteCheckAll">
                删除
              </el-button>
            </el-button-group>
          </div>
          <div class="r-list">
            <div class="search-box">
              <el-input v-model="datas.keyword" placeholder="输入关健字" clearable @clear="initData" @keyup.enter="initData">
                <template #append>
                  <el-button icon="Search" @click="initData" />
                </template>
              </el-input>
            </div>
          </div>
        </div>
      </template>
    </ToolbarBox>

    <div class="content-box">
      <el-card class="table-card">
        <el-table
          ref="tableRef"
          v-loading="datas.loading"
          :data="datas.listData"
          stripe
          class="table-list"
          @selection-change="handleSelectionChange"
        >
          <el-table-column type="selection" width="45" />
          <el-table-column prop="userName" label="用户名" width="120" />
          <el-table-column prop="title" label="消息标题" min-width="150" />
          <el-table-column prop="isRead" label="状态" width="100">
            <template #default="scope">
              <el-tag v-if="scope.row.isRead == 0" size="small" type="warning" effect="dark">
                未读
              </el-tag>
              <el-tag v-else size="small" type="info" effect="dark">
                已读
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="addTime" label="发送时间" width="160" />
          <el-table-column fixed="right" label="操作" width="90">
            <template #default="scope">
              <el-button size="small" icon="Edit" @click="$common.linkUrl(`/member/message/edit/${scope.row.id}`)" />
              <el-button size="small" type="danger" icon="Delete" @click="deleteItem(scope.row.id)" />
            </template>
          </el-table-column>
        </el-table>
      </el-card>

      <div class="pager-box">
        <el-pagination
          background
          :current-page="datas.pageIndex"
          :page-sizes="[10, 20, 50, 100]"
          :page-size="datas.pageSize"
          layout="total, sizes, prev, pager, next, jumper"
          :total="datas.totalCount"
          @size-change="handleSizeChange"
          @current-change="handleCurrentChange"
        />
      </div>
    </div>
  </div>
</template>
