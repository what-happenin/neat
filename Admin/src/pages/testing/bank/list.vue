<template>
  <div class="mainbody">
    <dt-location :data="[{title:'测评管理'},{title:'题库管理'}]"></dt-location>

    <dt-toolbar-box style="margin-bottom: 0px;">
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input
              class="w-240"
              placeholder="名称/描述/标签"
              v-model="datas.keyword"
              @clear="initData"
              @keyup.enter.native="initData"
              clearable
            />
            <el-select class="w-200" v-model="datas.searchCourseId" placeholder="所属课程" clearable @change="initData">
              <el-option v-for="c in datas.courseOptions" :key="c.id" :label="c.name" :value="c.id" />
            </el-select>
            <el-select class="w-160" v-model="datas.searchActive" placeholder="启用状态" clearable @change="initData">
              <el-option label="启用" :value="true" />
              <el-option label="禁用" :value="false" />
            </el-select>
            <el-button type="primary" icon="Search" @click="initData">搜索</el-button>
          </div>
          <div class="actions-row">
            <el-button type="primary" icon="Plus" @click="openAdd">新增</el-button>
            <el-button type="danger" icon="Delete" @click="deleteCheckAll">删除</el-button>
          </div>
        </div>
      </template>
    </dt-toolbar-box>

    <div class="content-box">
      <el-card class="table-card">
        <el-table
          ref="tableRef"
          v-loading="datas.loading"
          :data="datas.listData"
          row-key="id"
          stripe
          class="table-list"
          @selection-change="handleSelectionChange"
        >
          <el-table-column type="selection" width="45"></el-table-column>
          <el-table-column label="题库ID" prop="id" width="120">
            <template #default="scope">
              <span class="grey">{{ scope.row.id }}</span>
            </template>
          </el-table-column>
          <el-table-column label="题库名称" prop="name" min-width="200"></el-table-column>
          <el-table-column label="封面" min-width="220">
            <template #default="scope">
              <el-image class="pic" fit="contain" :src="$api.loadFile(scope.row.cover)" :preview-teleported="true" :preview-src-list="[$api.loadFile(scope.row.cover)]">
                <template #error>
                  <div class="image-slot">
                    <el-icon><Picture /></el-icon>
                  </div>
                </template>
              </el-image>
            </template>
          </el-table-column>
          <el-table-column label="所属课程" min-width="200">
            <template #default="scope">
              {{ courseName(scope.row.courseId) }}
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
          <el-table-column label="排序" width="120">
            <template #default="scope">
              <el-input-number
                size="small"
                v-model="scope.row.sortOrder"
                @change="updateField(scope.row.id, '/sortOrder', scope.row.sortOrder)"
                :min="0"
                :max="99999999"
              ></el-input-number>
            </template>
          </el-table-column>
          <el-table-column prop="createdTime" label="创建时间" width="160"></el-table-column>
          <el-table-column fixed="right" label="操作" width="120">
            <template #default="scope">
              <el-button size="small" icon="Edit" @click="openEdit(scope.row.id)"></el-button>
              <el-button size="small" type="danger" icon="Delete" @click="deleteItem(scope.row.id)"></el-button>
            </template>
          </el-table-column>
        </el-table>
        
      </el-card>
      <div class="pager-box" style="margin-top:12px;">
        <el-pagination background
          @size-change="handleSizeChange"
          @current-change="handleCurrentChange"
          :current-page="datas.pageIndex"
          :page-sizes="[10,20,50,100]"
          :page-size="datas.pageSize"
          layout="total, sizes, prev, pager, next, jumper"
          :total="datas.totalCount">
        </el-pagination>
      </div>
    </div>

    <!-- 编辑弹窗 -->
    <EditPage
      v-model="datas.dialogVisible"
      :asDialog="true"
      :id="datas.editId"
      @saved="handleSaved"
    />
  </div>
</template>

<script setup>
import { ref, reactive, getCurrentInstance } from 'vue'
import DtToolbarBox from '@/components/layout/DtToolbarBox.vue'
import EditPage from './edit.vue'

// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)

// 定义属性
const datas = reactive({
  loading: false,
  keyword: '',
  listData: [],
  multipleSelection: [],
  // 弹窗相关
  dialogVisible: false,
  editId: 0,
  // 筛选项
  searchCourseId: null,
  searchActive: null, // true/false
  // 课程下拉
  courseOptions: [],
  // 分页
  totalCount: 0,
  pageSize: 10,
  pageIndex: 1,
})

// 加载课程选项
const loadCourseOptions = async () => {
  await proxy.$api.request({
    url: `/admin/learning/course`,
    success(res) {
      const list = res.data || []
      datas.courseOptions = list.map(x => ({ id: x.id, name: x.name }))
    }
  })
}

const courseName = (id) => {
  const f = datas.courseOptions.find(x => x.id === id)
  return f ? f.name : '-'
}

// 初始化数据（带筛选）
const initData = async () => {
  let baseUrl = `/admin/testing/question-bank`
  const params = []
  // 分页参数
  params.push(`pageSize=${encodeURIComponent(datas.pageSize)}`)
  params.push(`pageIndex=${encodeURIComponent(datas.pageIndex)}`)
  // 查询参数
  if (datas.keyword && datas.keyword.length > 0) {
    params.push(`keyword=${encodeURIComponent(datas.keyword)}`)
  }
  if (datas.searchCourseId) {
    params.push(`courseId=${encodeURIComponent(datas.searchCourseId)}`)
  }
  if (datas.searchActive === true || datas.searchActive === false) {
    params.push(`isActive=${encodeURIComponent(datas.searchActive)}`)
  }
  const sendUrl = `${baseUrl}?${params.join('&')}`

  await proxy.$api.request({
    url: sendUrl,
    beforeSend() {
      datas.loading = true
    },
    success(res) {
      datas.listData = res.data || []
      // 读取分页头
      try {
        const pageInfo = JSON.parse(res.headers["x-pagination"]) || {}
        datas.totalCount = pageInfo.totalCount || 0
        datas.pageSize = pageInfo.pageSize || datas.pageSize
        datas.pageIndex = pageInfo.pageIndex || datas.pageIndex
      } catch(e) { /* 忽略解析错误 */ }
    },
    error() {
      datas.listData = []
    },
    complete() {
      datas.loading = false
    }
  })
}

// 修改部分字段（JSON Patch）
const updateField = (id, path, val) => {
  proxy.$api.request({
    method: 'patch',
    url: `/admin/testing/question-bank/${id}`,
    data: [{ op: 'replace', path, value: val }],
    loading: true,
    success() { /* 提交成功后列表已本地更新，无需刷新 */ }
  })
}

// 多选
const handleSelectionChange = (val) => {
  datas.multipleSelection = val
}

// 删除单项（硬删）
const deleteItem = (val) => {
  proxy.$confirm('确认要删除该题库吗？此操作不可撤销', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(() => {
    proxy.$api.request({
      method: 'delete',
      url: `/admin/testing/question-bank/${val}`,
      loading: true,
      successMsg: '已删除成功',
      success() {
        initData()
      }
    })
  }).catch(() => {})
}

// 批量删除（硬删）
const deleteCheckAll = () => {
  const list = datas.multipleSelection
  if (!list.length) {
    proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
    return
  }
  proxy.$confirm('确认要删除选中的题库吗？此操作不可撤销', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(() => {
    const ids = list.map(obj => obj.id)
    proxy.$api.request({
      method: 'delete',
      url: `/admin/testing/question-bank?ids=${ids.toString()}`,
      success() {
        tableRef.value.clearSelection()
        initData()
      }
    })
  }).catch(() => {})
}

// 打开新增弹框
const openAdd = () => {
  datas.editId = 0
  datas.dialogVisible = true
}

// 打开编辑弹框
const openEdit = (id) => {
  datas.editId = id
  datas.dialogVisible = true
}

// 保存后回调（刷新列表）
const handleSaved = () => {
  initData()
}

// 分页：每页数量变化
const handleSizeChange = (val) => {
  if (datas.pageSize !== val) {
    datas.pageSize = val
    datas.pageIndex = 1
    initData()
  }
}

// 分页：页码变化
const handleCurrentChange = (val) => {
  if (datas.pageIndex !== val) {
    datas.pageIndex = val
    initData()
  }
}

// 执行初始化
;(async () => {
  await loadCourseOptions()
  await initData()
})()
</script>

