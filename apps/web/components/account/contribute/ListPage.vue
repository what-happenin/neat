<script setup>
import ListSearchPanel from '@/components/common/ListSearchPanel.vue'

// 获取当前站点信息
const siteConfig = await useSite('site')
// 页面SEO设置
useSeoMeta({
  title: `投稿管理 - ${siteConfig.seoKeyword}`,
  ogTitle: siteConfig.seoKeyword,
  description: siteConfig.seoDescription,
  ogDescription: siteConfig.seoDescription,
})

// 定义Ref变量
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
  let sendUrl = `/account/article/contribute?pageSize=${datas.pageSize}&pageIndex=${datas.pageIndex}`
  if (datas.keyword.length > 0) {
    sendUrl += `&keyword=${encodeURI(datas.keyword)}`
  }
  // 获取分页列表
  useHttp({
    url: sendUrl,
    beforeSend() {
      datas.loading = true
    },
    success(res) {
      datas.listData = res.data
      datas.totalCount = res.pagination.totalCount
      datas.pageIndex = res.pagination.pageIndex
      datas.pageSize = res.pagination.pageSize
    },
    error(_err) {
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
    ElMessage.warning('请选择要删除的记录')
    return false
  }
  // 执行删除操作
  ElMessageBox.confirm('确认要删除该记录吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(() => {
    const ids = list.map(obj => obj.id)
    useHttp({
      method: 'delete',
      url: `/account/article/contribute?ids=${ids.toString()}`,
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
  ElMessageBox.confirm('确认要删除该记录吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(() => {
    useHttp({
      method: 'delete',
      url: `/account/article/contribute/${val}`,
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
// 跳转到第几页
function handleCurrentChange(val) {
  if (datas.pageIndex != val) {
    datas.pageIndex = val
    initData()
  }
}

// 页面完成后执行
onMounted(() => {
  initData()
})
</script>

<template>
  <ListSearchPanel>
    <el-input
      v-model="datas.keyword"
      placeholder="请输入关健字"
      style="width: 300px;"
      clearable
      @clear="initData"
      @keyup.enter="initData"
    >
      <template #append>
        <el-button :icon="ElIconSearch" @click="initData" />
      </template>
    </el-input>
    <template #actions>
      <el-button type="primary" :icon="ElIconPlus" @click="common.linkUrl('/account/contribute/edit')">
        添加
      </el-button>
      <el-button type="danger" :icon="ElIconDelete" @click="deleteCheckAll">
        删除
      </el-button>
    </template>
  </ListSearchPanel>

  <div class="radius-box hidden">
    <el-skeleton :loading="datas.loading" animated>
      <template #template>
        <div class="pad-20">
          <el-skeleton-item variant="h1" style="width:30%" />
          <el-skeleton-item variant="p" />
          <el-skeleton-item variant="p" />
          <el-skeleton-item variant="p" />
          <el-skeleton-item variant="p" style="width:80%" />
        </div>
      </template>

      <!-- PC端表格视图 -->
      <div class="table-responsive-wrapper hidden-xs-only">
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
              <el-image class="pic" fit="contain" :src="common.loadFile(scope.row.imgUrl)" :preview-src-list="[common.loadFile(scope.row.imgUrl)]" preview-teleported>
                <template #error>
                  <div class="image-slot">
                    <el-icon><ElIconPicture /></el-icon>
                  </div>
                </template>
              </el-image>
              <h4>{{ scope.row.title }}</h4>
              <p>{{ scope.row.zhaiyao }}</p>
              <span class="date">
                <el-icon><ElIconCalendar /></el-icon>
                {{ scope.row.addTime }}
              </span>
            </template>
          </el-table-column>
          <el-table-column label="状态" width="90" align="center">
            <template #default="scope">
              <el-tag v-if="scope.row.status == 0" effect="dark" type="warning">
                待审
              </el-tag>
              <el-tag v-else-if="scope.row.status == 1" effect="dark" type="success">
                通过
              </el-tag>
              <el-tag v-else-if="scope.row.status == 2" effect="dark" type="danger">
                驳回
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" width="98">
            <template #default="scope">
              <el-button size="small" :icon="ElIconEdit" @click="common.linkUrl(`/account/contribute/edit/${scope.row.id}`)" />
              <el-button size="small" type="danger" :icon="ElIconDelete" @click="deleteItem(scope.row.id)" />
            </template>
          </el-table-column>
        </el-table>
      </div>

      <!-- 移动端卡片视图 -->
      <div class="mobile-data-list hidden-sm-and-up">
        <account-mobile-data-card v-for="(item, index) in datas.listData" :key="index">
          <template #header>
            <span class="no" style="font-weight: bold; color: #303133; max-width: 70%; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;">{{ item.title }}</span>
          </template>
          <template #header-right>
            <el-tag v-if="item.status == 0" effect="dark" type="warning" size="small">
              待审
            </el-tag>
            <el-tag v-else-if="item.status == 1" effect="dark" type="success" size="small">
              通过
            </el-tag>
            <el-tag v-else-if="item.status == 2" effect="dark" type="danger" size="small">
              驳回
            </el-tag>
          </template>

          <div style="display: flex; gap: 10px; margin-bottom: 10px;">
            <el-image
              style="width: 80px; height: 60px; border-radius: 4px; flex-shrink: 0;"
              fit="cover"
              :src="common.loadFile(item.imgUrl)"
              :preview-src-list="[common.loadFile(item.imgUrl)]"
              preview-teleported
            >
              <template #error>
                <div class="image-slot" style="width: 100%; height: 100%; background: #f5f7fa; display: flex; align-items: center; justify-content: center; color: #909399;">
                  <el-icon><ElIconPicture /></el-icon>
                </div>
              </template>
            </el-image>
            <div style="flex: 1; overflow: hidden;">
              <p style="font-size: 13px; color: #606266; margin: 0; line-height: 1.4; display: -webkit-box; -webkit-line-clamp: 2; -webkit-box-orient: vertical; overflow: hidden;">
                {{ item.zhaiyao || '暂无摘要' }}
              </p>
            </div>
          </div>

          <div class="info-row">
            <span class="label">提交时间</span>
            <span class="value">{{ item.addTime }}</span>
          </div>

          <template #footer>
            <el-button size="small" :icon="ElIconEdit" @click="common.linkUrl(`/account/contribute/edit/${item.id}`)">
              编辑
            </el-button>
            <el-button size="small" type="danger" :icon="ElIconDelete" @click="deleteItem(item.id)">
              删除
            </el-button>
          </template>
        </account-mobile-data-card>
        <el-empty v-if="datas.listData.length === 0" description="暂无数据" />
      </div>
    </el-skeleton>
  </div>
  <div class="pager-box">
    <el-pagination
      background
      :page-size="datas.pageSize"
      :current-page="datas.pageIndex"
      :total="datas.totalCount"
      layout="prev,pager,next"
      @current-change="handleCurrentChange"
    />
  </div>
</template>
