<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import ToolbarBox from '../../../components/layout/ToolbarBox.vue'

// 接收props传值
const props = defineProps({
  channelId: 0,
})
// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)

// 定义属性
const datas = reactive({
  loading: false,
  keyword: '',
  listData: [],
  multipleSelection: [],
})

// 初始化数据
async function initData() {
  let sendUrl = `/api/admin/article/articles/category/${props.channelId}`
  if (datas.keyword.length > 0) {
    sendUrl += `?keyword=${encodeURI(datas.keyword)}`
  }
  // 获取列表
  await proxy.$api.request({
    url: sendUrl,
    beforeSend() {
      datas.loading = true
    },
    success(res) {
      datas.listData = res.data
    },
    error(err) {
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
      url: `/api/admin/article/articles/category/${props.channelId}?ids=${ids.toString()}`,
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
      url: `/api/admin/article/articles/category/${props.channelId}/${val}`,
      loading: true,
      successMsg: '已删除成功',
      success(res) {
        initData() // 重新加载列表
      },
    })
  }).catch(() => { })
}
// 修改部分字段
function updateField(id, path, val) {
  proxy.$api.request({
    method: 'patch',
    url: `/api/admin/article/articles/category/${props.channelId}/${id}`,
    data: [{ op: 'replace', path, value: val }],
    success(res) { },
  })
}
// 选中第几行
function handleSelectionChange(val) {
  datas.multipleSelection = val
}

// 执行初始化方法
initData()
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '文章管理' }, { title: '类别列表' }]" />
    <ToolbarBox>
      <template #default>
        <div class="list-box">
          <div class="l-list">
            <el-button-group>
              <el-button icon="Plus" @click="$common.linkUrl(`/article/category/edit/${props.channelId}`)">
                新增
              </el-button>
              <el-button icon="Delete" @click="deleteCheckAll">
                删除
              </el-button>
            </el-button-group>
          </div>
          <div class="r-list">
            <div class="search-box">
              <el-input v-model="datas.keyword" placeholder="输入关健字" clearable @clear="initData" @keyup.enter.native="initData">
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
          row-key="id"
          default-expand-all
          stripe
          :tree-props="{ children: 'children', hasChildren: 'hasChildren' }"
          class="table-list"
          @selection-change="handleSelectionChange"
        >
          <el-table-column type="selection" width="45" />
          <el-table-column label="标题" min-width="160">
            <template #default="scope">
              <span class="grey">{{ scope.row.id }}.</span>
              <span>{{ scope.row.title }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="addTime" label="创建时间" width="160" />
          <el-table-column label="排序" width="120">
            <template #default="scope">
              <el-input-number
                v-model="scope.row.sortId"
                size="small"
                :min="-99999999"
                :max="99999999"
                @change="updateField(scope.row.id, '/sortId', scope.row.sortId)"
              />
            </template>
          </el-table-column>
          <el-table-column label="启用" width="80" align="center">
            <template #default="scope">
              <el-switch
                v-model="scope.row.status"
                :active-value="0"
                :inactive-value="1"
                @change="updateField(scope.row.id, '/status', scope.row.status)"
              />
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" width="120">
            <template #default="scope">
              <el-button size="small" icon="Edit" @click="$common.linkUrl(`/article/category/edit/${props.channelId}/${scope.row.id}`)" />
              <el-button size="small" icon="Plus" @click="$common.linkUrl(`/article/category/edit/${props.channelId}`, { parentId: scope.row.id })" />
              <el-button size="small" type="danger" icon="Delete" @click="deleteItem(scope.row.id)" />
            </template>
          </el-table-column>
        </el-table>
      </el-card>
    </div>
  </div>
</template>
