<script setup>
// 接收props传值
const props = defineProps({
  // 显示方式(list和block)
  mode: {
    type: String,
    default: () => {
      return 'list'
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
  // 链接地址
  to: {
    type: String,
    default: () => {
      return null
    },
  },
})
// 获取当前站点信息
const siteConfig = await useSite('site')
// 声明变量
const datas = reactive({
  articleId: 0,
  loading: true,
  listData: [],
})

// 获取路由信息
const route = useRoute()
if (route.params.id) {
  datas.articleId = Number.parseInt(route.params.id)
}

// 构建URL
const buildUrl = () => {
  let url = `/client/article/view/${datas.articleId}/${props.top}?siteId=${siteConfig.id}`
  if (props.categoryId > 0) {
    url += `&categoryId=${props.categoryId}`
  }
  if (props.labelId > 0) {
    url += `&labelId=${props.labelId}`
  }
  if (props.orderBy) {
    url += `&orderby=${props.orderBy}`
  }
  return url
}

// 服务端获取数据 (SSR)
if (!props.listData) {
  const url = buildUrl()
  const { data: listRes } = await useApi(url)
  datas.listData = listRes.value || []
  datas.loading = false
}
</script>

<template>
  <div class="bar-list">
    <el-skeleton :loading="datas.loading" animated>
      <template #template>
        <div class="list-box">
          <div class="img-box">
            <div class="image">
              <el-skeleton-item variant="image" style="width:100%;height:100%;" />
            </div>
          </div>
          <div class="txt-box">
            <el-skeleton-item variant="p" style="width:50%;" />
            <el-skeleton-item variant="p" style="width:100%;" />
            <el-skeleton-item variant="p" style="width:80%;" />
          </div>
        </div>
        <div class="list-box">
          <div class="txt-box">
            <el-skeleton-item variant="p" style="margin-top:2rem;width:100%;" />
            <el-skeleton-item variant="p" style="margin:1.25rem 0;width:80%;" />
            <el-skeleton-item variant="p" style="width:100%;" />
          </div>
        </div>
      </template>
      <template #default>
        <template v-if="props.mode === 'block'">
          <template v-for="(item, index) in datas.listData" :key="index">
            <NuxtLink :to="common.formatString(props.to, item.id)" class="list-box">
              <div class="img-box">
                <div class="image">
                  <el-image :src="common.loadFile(item.imgUrl)" lazy>
                    <template #error>
                      <i class="iconfont icon-pic" />
                    </template>
                  </el-image>
                </div>
              </div>
              <div class="txt-box">
                <span class="title wrap">{{ item.title }}</span>
                <span class="date">{{ item.addTime }}</span>
              </div>
            </NuxtLink>
          </template>
        </template>
        <template v-else>
          <template v-for="(item, index) in datas.listData" :key="index">
            <NuxtLink v-if="index == 0" :to="common.formatString(props.to, item.id)" class="list-box">
              <div class="img-box">
                <div class="image">
                  <el-image :src="common.loadFile(item.imgUrl)" lazy>
                    <template #error>
                      <i class="iconfont icon-pic" />
                    </template>
                  </el-image>
                </div>
                <div class="label">
                  {{ index + 1 }}
                </div>
              </div>
              <div class="txt-box">
                <span class="title">{{ item.title }}</span>
                <span class="meta">{{ item.zhaiyao }}</span>
              </div>
            </NuxtLink>
            <NuxtLink v-else :to="common.formatString(props.to, item.id)" class="list-box">
              <div class="txt-box">
                <div class="title">
                  <span class="label">{{ index + 1 }}</span>
                  {{ item.title }}
                </div>
              </div>
              <span class="view">
                <i class="iconfont icon-view" />
                {{ item.click }}
              </span>
            </NuxtLink>
          </template>
        </template>
      </template>
    </el-skeleton>
  </div>
</template>
