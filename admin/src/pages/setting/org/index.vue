<template>
  <div class="mainbody">
    <location-bar :data="[{title:'系统管理'},{title:'组织架构'}]"></location-bar>
    <toolbar-box style="margin-bottom: 0px;">
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input class="w-240" placeholder="组织名称/编码" v-model="datas.keyword" @clear="initData" @keyup.enter.native="initData" clearable />
            
            <el-select class="w-160" v-model="datas.searchActive" placeholder="启用状态" clearable @change="initData">
              <el-option label="启用" :value="true" />
              <el-option label="禁用" :value="false" />
            </el-select>

            <el-button type="primary" icon="Search" @click="initData">搜索</el-button>
          </div>
          <div class="actions-row">
            <el-button type="primary" icon="Plus" @click="openAddChild(null)">新增</el-button>
            <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">删除</el-button>
          </div>
        </div>
      </template>
    </toolbar-box>
    
    <div class="content-box">
      <el-card class="table-card">
        <el-table 
          ref="tableRef" 
          v-loading="datas.loading" 
          :data="datas.listData" 
          row-key="id" 
          :default-expand-all="true" 
          stripe
          :tree-props="{children: 'children', hasChildren: 'hasChildren'}" 
          class="table-list" 
          @selection-change="handleSelectionChange"
        >
          <el-table-column type="selection" width="45"></el-table-column>
          
          <el-table-column label="组织名称" min-width="200">
            <template #default="scope">
              <span>{{scope.row.name}}</span>
              <span v-if="scope.row.code" class="grey ml-10">({{scope.row.code}})</span>
            </template>
          </el-table-column>

          <el-table-column label="类型" width="100" align="center">
            <template #default="scope">
              <el-tag v-if="scope.row.type === 10" type="danger">公司</el-tag>
              <el-tag v-else-if="scope.row.type === 100" type="success">学校</el-tag>
              <el-tag v-else-if="scope.row.type === 200" type="primary">部门</el-tag>
              <el-tag v-else-if="scope.row.type === 300" type="warning">班级</el-tag>
              <el-tag v-else type="info">其他</el-tag>
            </template>
          </el-table-column>

          <el-table-column prop="leader" label="负责人" width="120"></el-table-column>
          <el-table-column prop="phone" label="电话" width="120"></el-table-column>

          <el-table-column label="排序" width="100" align="center">
            <template #default="scope">
              <el-input-number 
                size="small" 
                v-model="scope.row.sortOrder"
                @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)" 
                :min="0" 
                :max="99999999"
                controls-position="right"
                style="width: 80px"
              ></el-input-number>
            </template>
          </el-table-column>

          <el-table-column label="启用" width="80" align="center">
            <template #default="scope">
              <el-switch 
                :active-value="true" 
                :inactive-value="false" 
                v-model="scope.row.isActive"
                @change="updateField(scope.row.id, '/isActive', scope.row.isActive)"
              ></el-switch>
            </template>
          </el-table-column>

          <el-table-column fixed="right" label="操作" width="140" align="center">
            <template #default="scope">
              <el-button link type="primary" icon="Edit" @click="openEdit(scope.row.id)">编辑</el-button>
              <el-button link type="primary" icon="Plus" @click="openAddChild(scope.row.id)">新增</el-button>
              <el-button link type="danger" icon="Delete" @click="deleteItem(scope.row.id)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-card>
    </div>

    <!-- 编辑弹框 -->
    <EditPage
      v-model="datas.dialogVisible"
      :asDialog="true"
      :id="datas.editId"
      :parentId="datas.parentId"
      @saved="handleSaved"
    />
  </div>
</template>

<script setup>
import { ref, reactive, getCurrentInstance } from "vue"
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import EditPage from './edit.vue'
import { useConfirmDelete, useListHelpers } from '@/composables/useListHelpers'
import orgApi from '@/api/system/org.js'

// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)

// 通用工具
const { confirmDelete } = useConfirmDelete(proxy)
const { fetchApiList } = useListHelpers(proxy.$api)

const datas = reactive({
  loading: false,
  keyword: '',
  listData: [],
  multipleSelection: [],
  searchActive: null,
  
  // 弹框
  dialogVisible: false,
  editId: 0,
  parentId: null
})

// 初始化数据
const initData = async () => {
  await fetchApiList({
    apiMethod: orgApi.getTree,
    params: {
      keyword: datas.keyword,
      isActive: datas.searchActive
    },
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items }) => { datas.listData = items || [] },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false }
  })
}

// 局部更新
const updateField = (id, path, val) => {
  orgApi.patch(id, [{ "op": "replace", "path": path, "value": val }])
    .then(() => {
      // 可选：proxy.$message.success('更新成功')
      // initData() // 树形结构刷新会导致折叠，通常不建议全量刷新，除非必要
    })
}

// 删除
const deleteByIds = async (ids) => {
  if (!ids?.length) {
    proxy.$message.warning('请选择要删除的记录')
    return
  }
  // 构造删除提示
  const msg = ids.length === 1 ? '确认删除该组织及其所有子组织吗？' : '确认删除选中组织吗？'
  
  // 这里 confirmDelete 工具比较通用，但 Delete 接口通常只接受单个 ID 如果是RESTful
  // 我们的后端 DeleteAsync 是单个 ID。
  // 如果是批量删除，需要循环调用或后端支持批量。
  // 暂时只支持单个删除的逻辑，或者在前端循环。
  // 查看 useConfirmDelete 实现，它发送 delete 请求。
  // 如果后端支持 ids=1,2,3...
  // 我们 orgApi.delete(id) 是单个。
  
  if (ids.length > 1) {
    proxy.$message.warning('暂不支持批量删除，请逐个删除')
    return
  }

  await confirmDelete({
    url: `/system/sysorg/${ids[0]}`, // 使用 url 方式传给 confirmDelete
    method: 'delete',
    successMsg: '已删除成功',
    onSuccess: () => {
      tableRef.value?.clearSelection?.()
      initData()
    }
  })
}

const deleteItem = (id) => deleteByIds([id])
const deleteCheckAll = () => {
  const ids = (datas.multipleSelection || []).map(x => x.id)
  deleteByIds(ids)
}

const handleSelectionChange = (val) => {
  datas.multipleSelection = val
}

// 编辑/新增
const openEdit = (id) => {
  datas.editId = id
  datas.parentId = null
  datas.dialogVisible = true
}

const openAddChild = (parentId) => {
  datas.editId = 0
  datas.parentId = parentId
  datas.dialogVisible = true
}

const handleSaved = () => {
  initData()
}

// 初始加载
initData()

</script>

<style scoped>
.ml-10 { margin-left: 10px; }
.grey { color: #909399; }
</style>
