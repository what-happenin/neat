<template>
  <div class="mainbody">
    <location-bar :data="[{title:'系统管理'},{title:'组织架构'}]"></location-bar>
    <toolbar-box>
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input class="w-240" placeholder="组织名称/编码" v-model="datas.keyword" @clear="initData" @keyup.enter.native="initData" clearable />
            
            <!-- 父级组织筛选 -->
            <dropdown-select
                v-model="datas.searchParentId"
                :data="datas.parentList"
                :props-options="{label:'name'}"
                placeholder="上级组织"
                :clearable="true"
                @change="initData"
            />

            <el-select class="w-160" v-model="datas.searchActive" placeholder="启用状态" clearable @change="initData">
              <el-option label="启用" :value="true" />
              <el-option label="禁用" :value="false" />
            </el-select>

            <el-button type="primary" icon="Search" @click="initData">搜索</el-button>
          </div>
          <div class="actions-row">
            <el-button type="primary" icon="Plus" @click="openAddChild(null)">新增</el-button>
            <!-- <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">删除</el-button> -->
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
              <el-tag v-else-if="scope.row.type === 200" type="">部门</el-tag>
              <el-tag v-else-if="scope.row.type === 300" type="warning">班级</el-tag>
              <el-tag v-else type="info">其他</el-tag>
            </template>
          </el-table-column>

          <el-table-column prop="leader" label="负责人" width="120"></el-table-column>
          <el-table-column prop="phone" label="电话" width="120"></el-table-column>

          <el-table-column label="排序" width="160" align="center">
            <template #default="scope">
              <el-input-number 
                size="small" 
                v-model="scope.row.sortOrder"
                @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)" 
                :min="0" 
                :max="99999999"
                controls-position="right"
                style="width: 120px"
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

          <el-table-column fixed="right" label="操作" width="160" align="center">
            <template #default="scope">
              <el-button size="small" icon="Edit" @click="openEdit(scope.row.id)" title="编辑"></el-button>
              <el-button size="small" icon="Plus" @click="openAddChild(scope.row.id)" title="新增子级"></el-button>
              <el-button size="small" type="danger" plain icon="Delete" @click="deleteItem(scope.row.id)" title="删除"></el-button>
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
import { ref, reactive, getCurrentInstance, onMounted } from "vue"
import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import EditPage from './edit.vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import { useConfirmDelete, useListHelpers, usePatchField } from '@/composables/useListHelpers'
import { ManagerOrgApi } from '@/api/manager/org.js'

// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)

// 通用工具
const { confirmDelete } = useConfirmDelete(proxy)
const { fetchApiList } = useListHelpers(proxy.$api)
const { patchField } = usePatchField(ManagerOrgApi.patchOrg, val => { datas.loading = val })

const datas = reactive({
  loading: false,
  keyword: '',
  listData: [],
  multipleSelection: [],
  searchActive: null,
  searchParentId: null,
  parentList: [], // 用于筛选下拉
  
  // 弹框
  dialogVisible: false,
  editId: 0,
  parentId: null
})

// 加载筛选用的组织树
const loadParentList = async () => {
  try {
    const res = await ManagerOrgApi.getOrgOptions({ isActive: true }) 
    datas.parentList = res.items || []
  } catch (e) {
    console.error(e)
  }
}

// 初始化数据
const initData = async () => {
  // 处理 DropdownSelect 可能返回数组的情况
  let pId = datas.searchParentId
  if (Array.isArray(pId)) pId = pId.length > 0 ? pId[pId.length - 1] : null
  if (pId === 0) pId = null

  await fetchApiList({
    apiMethod: ManagerOrgApi.getOrgTree,
    params: {
      keyword: datas.keyword,
      isActive: datas.searchActive,
      parentId: pId
    },
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items }) => { datas.listData = items || [] },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false }
  })
}

onMounted(() => {
    loadParentList()
    initData()
})

// 局部更新
const updateField = async (id, path, val) => {
  await patchField(id, path, val)
  // 如果是排序变更，可能影响树结构，建议刷新
  if (path === '/sortOrder') {
    initData()
  }
}

// 单个删除
const deleteItem = (id) => {
  confirmDelete({
    apiMethod: () => ManagerOrgApi.deleteOrg(id),
    successMsg: '已删除成功',
    onSuccess: () => {
      initData()
      loadParentList() // 删除后刷新下拉列表
    }
  })
}

// 批量删除
const deleteCheckAll = () => {
  const ids = (datas.multipleSelection || []).map(x => x.id)
  if (!ids?.length) {
    proxy.$message.warning('请选择要删除的记录')
    return
  }
  
  if (ids.length > 1) {
    proxy.$message.warning('暂不支持批量删除，请逐个删除')
    return
  }
  
  // 目前接口只支持单个删除，若支持批量可改用 ids
  deleteItem(ids[0])
}

const handleSelectionChange = (val) => {
  datas.multipleSelection = val
}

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
    loadParentList() // 保存后刷新下拉列表
}
</script>

<style scoped>
.table-card {
  min-height: calc(100vh - 200px);
}
</style>