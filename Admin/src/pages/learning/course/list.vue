<template>
    <div class="mainbody">
      <dt-location :data="[{title:'教学管理'},{title:'课程管理'}]"></dt-location>
  
      <dt-toolbar-box style="margin-bottom: 0px;">
        <template #default>
          <div class="lc-toolbar">
            <div class="filters-row">
              <el-input
                class="w-240"
                placeholder="名称/编码/描述/简介"
                v-model="datas.keyword"
                @clear="initData"
                @keyup.enter.native="initData"
                clearable
              />
              <el-select class="w-160" v-model="datas.searchStatus" placeholder="课程状态" clearable @change="initData">
                <el-option label="草稿" :value="0" />
                <el-option label="已发布" :value="1" />
                <el-option label="已归档" :value="2" />
                <el-option label="已暂停" :value="3" />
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
            <el-table-column label="课程ID" prop="id" width="120">
              <template #default="scope">
                <span class="grey">{{ scope.row.id }}</span>
              </template>
            </el-table-column>
            <el-table-column label="课程名称" prop="name" min-width="220">
              <template #default="scope">
                <!-- 将内联样式替换为类名 -->
                <div class="name-cell">
                  <span class="name-ellipsis">{{ scope.row.name }}</span>
                  <el-tooltip v-if="scope.row.isRecommended" content="推荐课程" placement="top">
                    <el-icon class="icon-recommend"><Select /></el-icon>
                  </el-tooltip>
                  <el-tooltip v-if="scope.row.isHot" content="热门课程" placement="top">
                    <el-icon class="icon-hot"><Promotion /></el-icon>
                  </el-tooltip>
                </div>
              </template>
            </el-table-column>
            <el-table-column label="课程封面" min-width="220">
              <template #default="scope">
                <el-image class="pic" fit="contain" :src="$api.loadFile(scope.row.cover)" :preview-src-list="[$api.loadFile(scope.row.cover)]">
                  <template #error>
                    <div class="image-slot">
                      <el-icon><Picture /></el-icon>
                    </div>
                  </template>
                </el-image>
              </template>
            </el-table-column>
            <el-table-column label="课程编码" prop="code" width="160"></el-table-column>
            <el-table-column label="状态" prop="status" width="100">
              <template #default="scope">
                <el-tag :type="statusTagType(scope.row.status)">{{ statusText(scope.row.status) }}</el-tag>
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

        <!-- 替换 el-pagination 为通用 Pager 组件 -->
        <Pager
          :pageIndex="p.pageIndex"
          :pageSize="p.pageSize"
          :totalCount="p.totalCount"
          @update:pageSize="val => handleSizeChange(val)"
          @update:pageIndex="val => handleCurrentChange(val)"
        />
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
  // ... 其它 import 保持不变 ...
  import Pager from '@/components/table/Pager.vue'
  import { usePagination } from '@/utils/usePagination'
  
  // 获取全局属性
  const { proxy } = getCurrentInstance()
  const tableRef = ref(null)

  // 使用通用分页
  const { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange } = usePagination(10)
  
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
    searchStatus: null, // 0草稿 1发布 2归档 3暂停
    searchActive: null, // true/false

    // 分页
    totalCount: 0,
    pageSize: 10,
    pageIndex: 1,
  })
  
  // 初始化数据（带筛选）
  const initData = async () => {
    let baseUrl = `/admin/learning/course`
    const params = attachParams([]) // ← 使用通用分页追加参数
    // 查询
    if (datas.keyword && datas.keyword.length > 0) {
      params.push(`keyword=${encodeURIComponent(datas.keyword)}`)
    }
    if (datas.searchStatus !== null && datas.searchStatus !== undefined) {
      params.push(`status=${encodeURIComponent(datas.searchStatus)}`)
    }
    if (datas.searchActive === true || datas.searchActive === false) {
      params.push(`isActive=${encodeURIComponent(datas.searchActive)}`)
    }
    const sendUrl = params.length ? `${baseUrl}?${params.join('&')}` : baseUrl
  
    await proxy.$api.request({
      url: sendUrl,
      beforeSend() {
        datas.loading = true
      },
      success(res) {
        datas.listData = res.data || []
        setFromHeaders(res.headers && res.headers['x-pagination']) // ← 统一解析分页头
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
      url: `/admin/learning/course/${id}`,
      data: [{ op: 'replace', path, value: val }],
      loading: true,
      success() { /* 提交成功后列表已本地更新，无需刷新 */ }
    })
  }
  
  // 多选
  const handleSelectionChange = (val) => {
    datas.multipleSelection = val
  }
  
  // 删除单项
  const deleteItem = (val) => {
    proxy.$confirm('确认要删除该课程吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    }).then(() => {
      proxy.$api.request({
        method: 'delete',
        url: `/admin/learning/course/${val}`,
        loading: true,
        successMsg: '已删除成功',
        success() {
          initData()
        }
      })
    }).catch(() => {})
  }
  
  // 批量删除
  const deleteCheckAll = () => {
    const list = datas.multipleSelection
    if (!list.length) {
      proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
      return
    }
    proxy.$confirm('确认要删除选中的课程吗？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    }).then(() => {
      const ids = list.map(obj => obj.id)
      proxy.$api.request({
        method: 'delete',
        url: `/admin/learning/course?ids=${ids.toString()}`,
        success() {
          tableRef.value.clearSelection()
          initData()
        }
      })
    }).catch(() => {})
  }

// 分页事件改用通用封装
const handleSizeChange = (val) => onSizeChange(val, initData)
const handleCurrentChange = (val) => onCurrentChange(val, initData)
  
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
  
  // 状态显示
  const statusText = (val) => {
    switch (val) {
      case 0: return '草稿'
      case 1: return '已发布'
      case 2: return '已归档'
      case 3: return '已暂停'
      default: return '-'
    }
  }
  const statusTagType = (val) => {
    switch (val) {
      case 0: return 'info'
      case 1: return 'success'
      case 2: return 'warning'
      case 3: return 'danger'
      default: return ''
    }
  }
  
  // 执行初始化
  initData()
  </script>

<style scoped>
  /* 课程名称单元格容器：水平居中对齐并允许内容省略 */
  .name-cell {
    display: flex;
    align-items: center;
    min-width: 0; /* 允许子元素省略 */
  }
  
  /* 名称文本单行省略 */
  .name-ellipsis {
    flex: 0 1 auto;
    min-width: 0;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
  
  /* 推荐与热门图标样式：颜色与间距 */
  .icon-recommend {
    color: #f39c12;
    margin-left: 6px;
  }
  .icon-hot {
    color: #e74c3c;
    margin-left: 6px;
  }
  </style>