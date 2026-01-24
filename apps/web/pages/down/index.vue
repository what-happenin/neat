<script setup>
// 获取当前站点信息
const siteConfig = await useSite('site')
// 页面SEO设置
useSeoMeta({
  title: `资源下载 - ${siteConfig?.seoTitle || 'DataOrg'}`,
  ogTitle: siteConfig?.seoKeyword || 'DataOrg',
  description: siteConfig?.seoDescription || '',
  ogDescription: siteConfig?.seoDescription || '',
})
</script>

<template>
  <div class="wrapper">
    <el-row :gutter="30" justify="space-between">
      <el-col :xs="24" :sm="24" :md="12" class="hidden-sm-and-down">
        <channel-list-banner channel="down" :label-id="1" :top="8" to="/down/show/{0}" />
      </el-col>
      <el-col :xs="24" :sm="24" :md="12">
        <channel-list-img-top
          channel="down"
          mode="4/3"
          :top="2"
          to="/down/show/{0}"
          :lays="{ xs: 24, sm: 12 }"
          :show="{ title: true, tag: true, like: true, msg: true }"
        />
      </el-col>
    </el-row>
    <div class="mart-30 marb-30">
      <!-- 分类列表 -->
      <channel-list-category-top channel="down" :parent-id="0" :top="8">
        <template #default="data">
          <!-- 标题 -->
          <div class="tabs-nav-item">
            <div class="title">
              {{ data.item.title }}
            </div>
            <NuxtLink :to="`/down/list/${data.item.id}`" class="more">
              更多
              <i class="iconfont icon-right-arrow" />
            </NuxtLink>
          </div>
          <!-- 列表 -->
          <channel-list-img-top
            channel="down"
            :category-id="data.item.id"
            :top="8"
            mode="4/3"
            img-width="30%"
            to="/down/show/{0}"
            :ske-row="4"
            :show="{ title: true, info: true, date: true, click: true }"
          />
        </template>
      </channel-list-category-top>
    </div>
  </div>
</template>
