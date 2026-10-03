<script setup>
import { getCurrentInstance, nextTick, reactive, ref, watch } from 'vue'
import ToolbarBox from '../../components/layout/ToolbarBox.vue'

// 接收props传值
const props = defineProps({
  config: {
    type: Object,
    default: {},
  },
  channelId: 0,
})
// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)

// 定义属性
const datas = reactive({
  loading: false,
  showImgList: false, // 显示图片列表
  iconImgList: 'iconfont icon-list-txt', // 切换按钮图标
  checkAll: false, // 是否已全选
  categoryId: 0,
  labelId: 0,
  wxAccountId: null,
  dateRange: [],
  categoryList: [],
  labelList: [],
  wxAccountList: [],
  keyword: '',
  totalCount: 0,
  pageSize: 10,
  pageIndex: 1,
  listData: [],
  multipleSelection: [],
})

// 初始化数据
async function initData() {
  let sendUrl = `/api/admin/article/articles/${props.channelId}?pageSize=${datas.pageSize}&pageIndex=${datas.pageIndex}`
  sendUrl += `&categoryId=${datas.categoryId}&labelId=${datas.labelId}`
  if (datas.dateRange && datas.dateRange.length > 0) {
    sendUrl += `&startDate=${datas.dateRange[0]}&endDate=${datas.dateRange[1]}`
  }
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
      datas.listData.forEach((row) => {
        row.checked = false // 默认不选中
      })
    },
    error(err) {
      datas.listData = []
    },
    complete() {
      datas.loading = false
    },
  })
}
// 初始化工具栏
function initLoad() {
  // 加载分类列表
  proxy.$api.request({
    url: `/api/admin/article/articles/category/${props.channelId}`,
    success(res) {
      datas.categoryList = res.data
    },
  })
  // 加载标签
  proxy.$api.request({
    url: `/api/admin/article/articles/label/view/${props.channelId}/100?status=0`,
    success(res) {
      datas.labelList = res.data
    },
  })
}
// 切换图文列表方式
function toggleImgList() {
  datas.showImgList = !datas.showImgList
  if (datas.showImgList) {
    datas.iconImgList = 'iconfont icon-list-txt'
  }
  else {
    datas.iconImgList = 'iconfont icon-list-img'
  }
}
// 全选切换
function toggleCheckAll() {
  if (datas.listData) {
    datas.listData.forEach((item, index) => {
      if (!datas.checkAll) {
        item.checked = true
      }
      else {
        item.checked = false
      }
    })
  }
  datas.checkAll = !datas.checkAll
}
// 批量审核
function auditCheckAll() {
  // 拿到选中的数据
  const listIds = [] // 创建一个数组
  if (datas.listData) {
    datas.listData.forEach((item, index) => {
      if (item.checked) {
        listIds.push(item.id)
      }
    })
  }
  // 检查是否有选中
  if (!listIds.length) {
    proxy.$message({ type: 'warning', message: '请选择要审核的记录' })
    return false
  }
  // 执行操作
  proxy.$confirm('确认批量审核记录吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(() => {
    proxy.$api.request({
      method: 'put',
      url: `/api/admin/article/articles/${props.channelId}?ids=${listIds.toString()}`,
      loading: true,
      successMsg: '批量审核完成',
      success(res) {
        initData() // 重新加载列表
      },
    })
  }).catch(() => { })
}
// 多选删除
function deleteCheckAll() {
  // 拿到选中的数据
  const listIds = [] // 创建一个数组
  if (datas.listData) {
    datas.listData.forEach((item, index) => {
      if (item.checked) {
        listIds.push(item.id)
      }
    })
  }
  // 检查是否有选中
  if (!listIds.length) {
    proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
    return false
  }
  // 执行删除操作
  proxy.$confirm('确认要删除该记录吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(() => {
    proxy.$api.request({
      method: 'delete',
      url: `/api/admin/article/articles/${props.channelId}?ids=${listIds.toString()}`,
      loading: true,
      successMsg: '已删除成功',
      success(res) {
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
      url: `/api/admin/article/articles/${props.channelId}/${val}`,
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
  datas.listData.forEach((item) => {
    item.checked = false
    val.forEach((x) => {
      if (item.id == x.id) {
        item.checked = true
      }
    })
  })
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
// 修改部分字段
function updateField(id, path, val) {
  proxy.$api.request({
    method: 'patch',
    url: `/api/admin/article/articles/${props.channelId}/${id}`,
    data: [{ op: 'replace', path, value: val }],
    success(res) { },
  })
}

// 监听页面切换初始化Table选中的复选框
watch(() => datas.showImgList, (newVal, oldVal) => {
  if (!newVal && datas.listData) {
    datas.listData.forEach((row) => {
      if (row.checked) {
        // 加上nextTick是为了等待组件加载完毕，否则出错
        nextTick(() => {
          tableRef.value.toggleRowSelection(row)
        })
      }
    })
  }
})

// 执行初始化方法
initData()
// 初始化工具栏
initLoad()
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '文章管理' }, { title: '内容列表' }]" />
    <ToolbarBox>
      <template #default>
        <div class="list-box">
          <div class="l-list">
            <el-button-group>
              <el-button icon="Plus" @click="$common.linkUrl(`/article/edit/${props.channelId}`)">
                新增
              </el-button>
              <el-button icon="Finished" @click="auditCheckAll">
                审核
              </el-button>
              <el-button v-if="datas.showImgList" icon="CircleCheck" @click="toggleCheckAll">
                <template v-if="!datas.checkAll">
                  全选
                </template>
                <template v-else>
                  取消
                </template>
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
            <div class="btn-box">
              <el-button-group>
                <el-button @click="toggleImgList">
                  <template #default>
                    <i :class="datas.iconImgList" />
                  </template>
                </el-button>
              </el-button-group>
            </div>
          </div>
        </div>
      </template>
      <template #more>
        <div class="more-box">
          <dl>
            <dt>筛选类别</dt>
            <dd>
              <el-select v-model="datas.categoryId" placeholder="请选择..." @change="initData">
                <el-option :key="0" label="所有类别" :value="0" />
                <el-option
                  v-for="item in datas.categoryList"
                  :key="item.id"
                  :label="item.title"
                  :value="item.id"
                />
              </el-select>
            </dd>
          </dl>
          <dl>
            <dt>标签筛选</dt>
            <dd>
              <el-select v-model="datas.labelId" placeholder="请选择..." @change="initData">
                <el-option key="0" label="不限标签" :value="0" />
                <el-option
                  v-for="item in datas.labelList"
                  :key="item.id"
                  :label="item.title"
                  :value="item.id"
                />
              </el-select>
            </dd>
          </dl>
          <dl>
            <dt>发布日期</dt>
            <dd>
              <el-date-picker
                v-model="datas.dateRange"
                style="width:280px"
                type="daterange"
                value-format="YYYY-MM-DD"
                range-separator="至"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                @change="initData"
              />
            </dd>
          </dl>
        </div>
      </template>
    </ToolbarBox>

    <div class="content-box">
      <!-- 图片列表 -->
      <div v-if="datas.showImgList" v-loading="datas.loading" class="img-list">
        <el-card v-if="datas.listData.length == 0" class="nodata">
          暂无数据...
        </el-card>
        <el-card v-for="(item, index) in datas.listData" :key="index">
          <div v-if="item.status == 1" class="lock">
            审核中
          </div>
          <div class="check">
            <el-checkbox v-model="item.checked" />
          </div>
          <el-image class="pic" fit="cover" :src="$api.loadFile(item.imgUrl)" :preview-src-list="[$api.loadFile(item.imgUrl)]">
            <template #error>
              <div class="image-slot">
                <el-icon><Picture /></el-icon>
              </div>
            </template>
          </el-image>
          <i class="absbg" />
          <h1>
            <span><a @click="$common.linkUrl(`/article/edit/${props.channelId}/${item.id}`)">{{ item.title }}</a></span>
          </h1>
          <div class="remark">
            <span>{{ item.zhaiyao }}</span>
          </div>
          <div class="tools">
            <el-tag v-for="(citem, i) in item.categoryTitle.split(',')" :key="i">
              {{ citem }}
            </el-tag>
          </div>
          <div class="foot">
            <p class="time">
              {{ item.addTime }}
            </p>
            <span>
              <el-link :underline="false" title="复制" icon="DocumentCopy" @click="$common.linkUrl(`/article/edit/${props.channelId}`, { copyId: item.id })" />
              <el-link :underline="false" title="编辑" icon="Edit" @click="$common.linkUrl(`/article/edit/${props.channelId}/${item.id}`)" />
              <el-link :underline="false" title="删除" icon="Delete" @click="deleteItem(item.id)" />
            </span>
          </div>
        </el-card>
      </div>
      <!-- 文字列表 -->
      <el-card v-else class="table-card">
        <el-table
          ref="tableRef"
          v-loading="datas.loading"
          :data="datas.listData"
          stripe
          class="table-list"
          @selection-change="handleSelectionChange"
        >
          <el-table-column type="selection" width="45" />
          <el-table-column label="标题" min-width="220">
            <template #default="scope">
              <el-image class="pic" fit="contain" :src="$api.loadFile(scope.row.imgUrl)" :preview-src-list="[$api.loadFile(scope.row.imgUrl)]">
                <template #error>
                  <div class="image-slot">
                    <el-icon><Picture /></el-icon>
                  </div>
                </template>
              </el-image>
              <h4>{{ scope.row.title }}</h4>
              <span class="date">
                <el-icon><Calendar /></el-icon>
                {{ scope.row.addTime }}
              </span>
            </template>
          </el-table-column>
          <el-table-column label="所属类别" min-width="160">
            <template #default="scope">
              <div class="nowrap">
                <el-tag
                  v-for="(item, index) in scope.row.categoryTitle.split(',')"
                  :key="index"
                  size="small"
                >
                  {{ item }}
                </el-tag>
              </div>
            </template>
          </el-table-column>
          <el-table-column prop="click" label="浏览量" width="90" />
          <el-table-column prop="status" label="状态" width="80" align="center">
            <template #default="scope">
              <el-tag v-if="scope.row.status == 0" size="small" type="success" effect="dark">
                正常
              </el-tag>
              <el-tag v-else-if="scope.row.status == 1" size="small" type="warning" effect="dark">
                待审
              </el-tag>
              <el-tag v-else-if="scope.row.status == 2" size="small" type="warning" effect="dark">
                已删
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="排序" width="120" align="center">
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
          <el-table-column fixed="right" label="操作" width="120">
            <template #default="scope">
              <el-button size="small" icon="DocumentCopy" @click="$common.linkUrl(`/article/edit/${props.channelId}`, { copyId: item.id })" />
              <el-button size="small" icon="Edit" @click="$common.linkUrl(`/article/edit/${props.channelId}/${scope.row.id}`)" />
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
