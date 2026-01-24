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
  // 显示条数
  top: {
    type: Number,
    default: () => {
      return 10
    },
  },
  // 缩略图宽高比
  mode: {
    type: String,
    default: () => {
      return '4/3'
    },
  },
  // 图片宽度
  imgWidth: {
    type: String,
    default: () => {
      return '30%'
    },
  },
  // 标题字体大小
  titleFont: {
    type: String,
    default: () => {
      return '1.125rem'
    },
  },
  // 摘要字休大小
  infoFont: {
    type: String,
    default: () => {
      return '0.875rem'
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
  // 骨架数量
  skeRow: {
    type: Number,
    default: () => {
      return 1
    },
  },
  // 布局容器
  lays: {
    type: Object,
    default: () => {
      return {
        xs: 24,
        sm: 12,
        md: 12,
        lg: 12,
      }
    },
  },
  // 显示项
  show: {
    type: Object,
    default: () => {
      return {
        title: true,
        info: true,
        click: true,
        msg: true,
        like: true,
        date: true,
      }
    },
  },
  // 外部数据 (SSR支持)
  listData: {
    type: Array,
    default: null,
  },
})
// Ref声明
const divRef = ref(null)
// 获取当前站点信息
const siteConfig = await useSite('site')
// 声明变量
const datas = reactive({
  loading: !props.listData,
  listData: props.listData || [],
})

// 构建请求URL
function buildUrl() {
  let url = `/client/article/channel/${props.channel}/view/${props.top}?siteId=${siteConfig.id}`
  if (props.categoryId > 0) 
url += `&categoryId=${props.categoryId}`
  if (props.labelId > 0) 
url += `&labelId=${props.labelId}`
  if (props.orderBy) 
url += `&orderby=${props.orderBy}`
  return url
}

// 服务端获取数据 (SSR)
if (!props.listData) {
  const sendUrl = buildUrl()
  const { data: listRes } = await useAsyncData(sendUrl, () => useHttp({ url: sendUrl }))
  datas.listData = listRes.value?.data || []
  datas.loading = false
}
</script>

<template>
  <div ref="divRef" class="text-list" :style="`margin-top:-${props.gutter}px;`">
    <el-skeleton :loading="datas.loading" animated>
      <template #template>
        <el-row :gutter="props.gutter">
          <el-col
            v-for="index in props.skeRow"
            :key="index"
            :xs="props.lays.xs"
            :sm="props.lays.sm"
            :md="props.lays.md"
            :lg="props.lays.lg"
            :style="`margin-top:${props.gutter}px;`"
          >
            <div class="list-box radius-box mart-20 pad-20">
              <div class="txt-box">
                <el-skeleton-item variant="h3" style="margin-top:1rem;width:60%;" />
                <el-skeleton-item variant="h3" style="margin:1rem 0;width:100%;" />
                <el-skeleton-item variant="p" style="margin-bottom:1rem;width:80%;" />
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
            :style="`margin-top:${props.gutter}px;`"
          >
            <NuxtLink :to="common.formatString(props.to, item.id)" class="list-box radius-box pad-20">
              <div v-if="item.imgUrl" class="img-box marr-20" :style="`width:${props.imgWidth};`">
                <div class="image" :style="`aspect-ratio:${props.mode};`">
                  <el-image :src="common.loadFile(item.imgUrl)" lazy>
                    <template #error>
                      <i class="iconfont icon-pic" />
                    </template>
                  </el-image>
                </div>
              </div>
              <div class="txt-box">
                <div>
                  <h3 v-if="props.show.title" class="title" :style="`font-size:${props.titleFont};`">
                    {{ item.title }}
                  </h3>
                  <p v-if="props.show.info" class="text" :style="`font-size:${props.infoFont};`">
                    {{ item.zhaiyao }}
                  </p>
                </div>
                <div>
                  <div v-if="props.show.tag" class="tags">
                    <el-tag v-for="(text, idx) in item.labelTitle.split(',')" :key="idx">
                      {{ text }}
                    </el-tag>
                  </div>
                  <div v-if="props.show.date || props.show.msg || props.show.click || props.show.like" class="mate">
                    <div v-if="props.show.date" class="left">
                      <i class="iconfont icon-date" />
                      {{ item.addTime }}
                    </div>
                    <div class="right">
                      <span v-if="props.show.msg" class="icon">
                        <i class="iconfont icon-message" />
                        {{ item.commentCount }}
                      </span>
                      <span v-if="props.show.click" class="icon">
                        <i class="iconfont icon-view" />
                        {{ item.click }}
                      </span>
                      <span v-if="props.show.like" class="icon">
                        <i class="iconfont icon-good" />
                        {{ item.likeCount }}
                      </span>
                    </div>
                  </div>
                </div>
              </div>
            </NuxtLink>
          </el-col>
        </el-row>
      </template>
    </el-skeleton>
  </div>
</template>
