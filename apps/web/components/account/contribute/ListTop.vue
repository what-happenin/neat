<script setup>
// 接收props传值
const props = defineProps({
  // 显示条数
  top: {
    type: Number,
    default: () => {
      return 10
    },
  },
  // 状态
  status: {
    type: Number,
    default: () => {
      return 0
    },
  },
  // 链接地址
  to: {
    type: String,
    default: null,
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
      return '1rem'
    },
  },
  // 摘要字休大小
  infoFont: {
    type: String,
    default: () => {
      return '0.875rem'
    },
  },
})
// 获取当前站点信息
const siteConfig = await useSite('site')
// Ref声明
const divRef = ref(null)
// 声明变量
const datas = reactive({
  loading: true,
  listData: [],
})

// 初始化数据
function initData() {
  useHttp({
    url: `/account/article/contribute/view/${props.top}?status=${props.status}&siteId=${siteConfig?.id || 1}`,
    beforeSend() {
      datas.loading = true
    },
    success(res) {
      datas.listData = res.data
    },
    error(err) {
      console.error('ListTop fetch failed:', err)
      datas.listData = []
    },
    complete() {
      datas.loading = false
    },
  })
}

// 页面完成后执行
onMounted(() => {
  initData()
})
</script>

<template>
  <div class="text-list">
    <el-skeleton :loading="datas.loading" animated>
      <template #template>
        <div class="list-box radius-box mart-20 pad-20">
          <div class="img-box marr-20" :style="`width:${props.imgWidth};`">
            <div class="image">
              <el-skeleton-item variant="image" style="width:100%;height:100%;" />
            </div>
          </div>
          <div class="txt-box">
            <el-skeleton-item variant="h3" style="margin-top:1rem;width:60%;" />
            <el-skeleton-item variant="h3" style="width:80%;" />
            <el-skeleton-item variant="p" style="margin-bottom:1rem;width:100%;" />
          </div>
        </div>
      </template>
      <template #default>
        <div v-if="datas.listData.length === 0" class="nodata">
          <span class="text">暂无投稿内容</span>
        </div>
        <NuxtLink
          v-for="(item, index) in datas.listData"
          :key="index"
          :to="common.formatString(props.to, item.id)"
          class="list-box radius-box mart-20 pad-20 mobile-list-top-item"
        >
          <div class="img-box marr-20" :style="`width:${props.imgWidth};`">
            <div class="image">
              <img :src="common.loadFile(item.imgUrl)">
            </div>
          </div>
          <div class="txt-box">
            <div>
              <h3 class="title" :style="`font-size:${props.titleFont};`">
                {{ item.title }}
              </h3>
              <p class="text" :style="`font-size:${props.infoFont};`">
                {{ item.zhaiyao }}
              </p>
            </div>
            <div>
              <div class="mate">
                <div class="left">
                  <i class="iconfont icon-date" />
                  {{ item.addTime }}
                </div>
                <div class="right">
                  <span v-if="item.status == 0" class="icon">待审</span>
                  <span v-else-if="item.status == 1" class="icon">通过</span>
                  <span v-else-if="item.status == 2" class="icon">驳回</span>
                </div>
              </div>
            </div>
          </div>
        </NuxtLink>
      </template>
    </el-skeleton>
  </div>
</template>

<style scoped lang="scss">
.mobile-list-top-item {
    display: flex;
    text-decoration: none;
    color: inherit;

    .txt-box {
        flex: 1;
        display: flex;
        flex-direction: column;
        justify-content: space-between;

        .title {
            color: #303133;
            margin-bottom: 0.5rem;
            line-height: 1.4;
        }

        .text {
            color: #909399;
            line-height: 1.5;
            margin-bottom: 0.5rem;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
            overflow: hidden;
        }

        .mate {
            display: flex;
            justify-content: space-between;
            align-items: center;
            font-size: 0.8rem;
            color: #909399;

            .left {
                display: flex;
                align-items: center;
                gap: 5px;
            }
        }
    }

    .img-box {
        flex-shrink: 0;
        .image {
            width: 100%;
            height: 100%;
            border-radius: 4px;
            overflow: hidden;
            img {
                width: 100%;
                height: 100%;
                object-fit: cover;
            }
        }
    }
}

@media (max-width: 768px) {
    .mobile-list-top-item {
        flex-direction: column;

        .img-box {
            width: 100% !important;
            height: 160px; // 固定高度或按比例
            margin-right: 0 !important;
            margin-bottom: 12px;
        }
    }
}
</style>
