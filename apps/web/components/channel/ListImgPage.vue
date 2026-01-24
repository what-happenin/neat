<script setup>
// 接收props传值
const props = defineProps({
  // 频道名称
  channel: {
    type: String,
    default: () => {
      return null
    },
  },
  // 类别ID
  categoryId: {
    type: Number,
    default: () => {
      return 0
    },
  },
  // 标签ID
  labelId: {
    type: Number,
    default: () => {
      return 0
    },
  },
  // 排序
  orderBy: {
    type: String,
    default: () => {
      return null
    },
  },
  // 查询关健字
  keyword: {
    type: String,
    default: () => {
      return null
    },
  },
  // 缩略图宽高比
  mode: {
    type: String,
    default: () => {
      return '4/3'
    },
  },
  // 链接地址
  to: {
    type: String,
    default: () => {
      return null
    },
  },
  // 间隔距离
  gutter: {
    type: Number,
    default: () => {
      return 20
    },
  },
  // 每页数量
  pageSize: {
    type: Number,
    default: () => {
      return 10
    },
  },
  // 骨架数量
  skeRow: {
    type: Number,
    default: () => {
      return 2
    },
  },
  // 布局容器
  lays: {
    type: Object,
    default: () => {
      return {
        xs: 24,
        sm: 12,
        md: 8,
        lg: 6,
      }
    },
  },
  // 显示项
  show: {
    type: Object,
    default: () => {
      return {
        title: true,
        info: false,
        date: false,
        click: false,
        tag: false,
        like: false,
        msg: false,
      }
    },
  },
})
// Ref声明
const divRef = ref(null)
const route = useRoute()

// 获取当前站点信息
const siteConfig = await useSite('site')
// 声明变量
const datas = reactive({
  loading: true,
  totalCount: 0, // 总数量
  pageIndex: Number.parseInt(route.query.page) || 1, // 当前页码
  listData: [],
})

// 构建请求URL
function buildUrl() {
  let url = `/client/article/channel/${props.channel}?siteId=${siteConfig.id}&pageSize=${props.pageSize}&pageIndex=${datas.pageIndex}`
  if (props.categoryId > 0)
    url += `&categoryId=${props.categoryId}`
  if (props.labelId > 0)
    url += `&labelId=${props.labelId}`
  if (props.orderBy)
    url += `&orderby=${props.orderBy}`
  if (props.keyword)
    url += `&keyword=${props.keyword}`
  return url
}

// 服务端获取数据 (SSR)
// 使用 computed 包装 URL 以触发 watch
const urlRef = computed(() => buildUrl())

const { data: res, pending } = await useApi(urlRef, {
  watch: [urlRef], // 监听 URL 变化自动刷新
})

// 监听数据变化
watchEffect(() => {
  if (res.value?.code === 200) {
    datas.listData = res.value.data
    datas.totalCount = res.value.pagination.totalCount
    datas.pageIndex = res.value.pagination.pageIndex
  }
  datas.loading = pending.value
})

// 跳转到第几页
function handleCurrentChange(val) {
  if (datas.pageIndex != val) {
    datas.pageIndex = val
    // 滚动到顶部
    if (divRef.value) {
      divRef.value.scrollIntoView({ behavior: 'smooth' })
    }
  }
}
</script>

<template>
  <div ref="divRef" class="image-list">
    <el-skeleton :loading="datas.loading" animated>
      <template #template>
        <el-row :gutter="props.gutter" class="marb-30">
          <el-col
            v-for="index in props.skeRow"
            :key="index"
            :xs="props.lays.xs"
            :sm="props.lays.sm"
            :md="props.lays.md"
            :lg="props.lays.lg"
          >
            <div class="list-box">
              <div class="img-box" :style="`aspect-ratio:${props.mode}`">
                <el-skeleton-item variant="image" style="width:100%;height: 100%;" />
              </div>
              <div class="txt-box">
                <el-skeleton-item variant="h3" style="width:60%" />
                <el-skeleton-item variant="p" style="width:100%" />
              </div>
            </div>
          </el-col>
        </el-row>
      </template>
      <template #default>
        <el-row :gutter="props.gutter">
          <el-col
            v-for="(item, index) in datas.listData"
            :key="index"
            :xs="props.lays.xs"
            :sm="props.lays.sm"
            :md="props.lays.md"
            :lg="props.lays.lg"
          >
            <NuxtLink :to="common.formatString(props.to, item.id)" class="list-box">
              <div class="img-box" :style="`aspect-ratio:${props.mode}`">
                <el-image :src="common.loadFile(item.imgUrl)" lazy>
                  <template #error>
                    <i class="iconfont icon-pic" />
                  </template>
                </el-image>
              </div>
              <div class="txt-box">
                <div v-if="props.show.title" class="title">
                  <span>{{ item.title }}</span>
                </div>
                <div v-if="props.show.info" class="info">
                  {{ item.zhaiyao }}
                </div>
                <div v-if="props.show.date || props.show.click" class="meta">
                  <span v-if="props.show.date">
                    <i class="iconfont icon-date" />
                    {{ item.addTime }}
                  </span>
                  <span v-if="props.show.click">
                    <i class="iconfont icon-view" />
                    {{ item.click }}次
                  </span>
                </div>
                <div v-if="props.show.tag || props.show.like || props.show.msg" class="foot">
                  <div v-if="props.show.tag" class="tags">
                    <el-tag v-for="(text, idx) in item.categoryTitle.split(',')" :key="idx">
                      {{ text }}
                    </el-tag>
                  </div>
                  <div v-if="props.show.like || props.show.msg" class="icons">
                    <span v-if="props.show.like" class="icon">
                      <i class="iconfont icon-good" />
                      {{ item.likeCount }}
                    </span>
                    <span v-if="props.show.msg" class="icon">
                      <i class="iconfont icon-msg" />
                      {{ item.commentCount }}
                    </span>
                  </div>
                </div>
              </div>
            </NuxtLink>
          </el-col>
        </el-row>
      </template>
    </el-skeleton>
    <div v-if="!datas.loading && datas.listData.length == 0" class="nodata">
      暂无数据显示..
    </div>
  </div>
  <div v-if="datas.totalCount > 0" class="pager-box">
    <el-pagination
      background
      layout="prev, pager, next"
      :page-size="props.pageSize"
      :current-page="datas.pageIndex"
      :total="datas.totalCount"
      @current-change="handleCurrentChange"
    />
  </div>
</template>
