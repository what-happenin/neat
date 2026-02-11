<script setup>
// 使用首页布局
definePageMeta({ layout: 'home' })

// 首页重定向到数据精炼
navigateTo('/data-org/import')

// 获取当前站点信息
const siteConfig = await useSite('site')

// SSR 数据预取 (SEO优化)
const [videoRes, photoRes, downRes] = await Promise.all([
  useApi(`/client/article/channel/video/view/8?siteId=${siteConfig.id}`),
  useApi(`/client/article/channel/photo/view/8?siteId=${siteConfig.id}`),
  useApi(`/client/article/channel/down/view/8?siteId=${siteConfig.id}`),
])

const videoList = computed(() => videoRes.data.value || [])
const photoList = computed(() => photoRes.data.value || [])
const downList = computed(() => downRes.data.value || [])

// 页面SEO设置
useSeoMeta({
  title: siteConfig.seoTitle,
  ogTitle: siteConfig.seoKeyword,
  description: siteConfig.seoDescription,
  ogDescription: siteConfig.seoDescription,
})
</script>

<template>
  <!-- 幻灯片 -->
  <section class="index-slide">
    <advert-home-slide :interval="5000" index="home" />
  </section>
  <!-- 资讯模块 -->
  <section class="index-news">
    <div class="wrapper">
      <div class="news-focus">
        <el-row :gutter="30" justify="space-between">
          <el-col :xs="24" :sm="24" :md="12" :lg="14">
            <channel-list-text-focus channel="news" :top="5" mode="4/3" img-width="25%" to="/news/show/{0}" />
          </el-col>
          <el-col :xs="24" :sm="24" :md="12" :lg="10" class="hidden-sm-and-down">
            <channel-list-banner channel="news" :label-id="1" :top="8" :interval="5000" to="/news/show/{0}" />
          </el-col>
        </el-row>
      </div>
    </div>
  </section>
  <!-- 视频中心 -->
  <section>
    <div class="wrapper">
      <div class="title-box">
        <h3>视频中心</h3>
        <p class="text">
          关注行业动态，跟进时代发展，不断创新
        </p>
      </div>
      <channel-list-img-top
        channel="video"
        :list-data="videoList"
        :top="8"
        mode="16/9"
        to="/video/show/{0}"
        :ske-row="4"
        :show="{ title: true, tag: true, like: true, msg: true }"
      />
    </div>
  </section>
  <!-- 图片分享 -->
  <section class="bg-white">
    <div class="wrapper">
      <div class="title-box">
        <h3>图片分享</h3>
        <p class="text">
          关注行业动态，跟进时代发展，不断创新
        </p>
      </div>
      <channel-list-img-top
        channel="photo"
        :list-data="photoList"
        :top="8"
        mode="4/3"
        to="/photo/show/{0}"
        :ske-row="4"
        :show="{ title: true, tag: true, like: true, msg: true }"
      />
    </div>
  </section>
  <!-- 资源下载 -->
  <section>
    <div class="wrapper">
      <div class="title-box">
        <h3>资源下载</h3>
        <p class="text">
          关注行业动态，跟进时代发展，不断创新
        </p>
      </div>
      <channel-list-img-top
        channel="down"
        :list-data="downList"
        :top="8"
        mode="4/3"
        to="/down/show/{0}"
        :ske-row="4"
        :show="{ title: true, info: true, date: true, click: true }"
      />
    </div>
  </section>
</template>

<style scoped lang="scss">
/*首页广告*/
.index-slide {
  position: relative;
  margin: 0;
  padding: 0;
}
/*焦点资讯*/
.index-news {
  margin: 0;
  padding: 0;
  height: calc(26.875rem - 10vw);
  .news-focus {
    position: absolute;
    top: calc(-10vw);
    left: 20px;
    right: 20px;
  }
}
.news-focus {
  padding: 30px;
  background: #fff;
  border: 1px solid #f3f3f3;
  border-radius: 24px;
  box-shadow: 0 4px 10px var(--main-shadow);
}
</style>
