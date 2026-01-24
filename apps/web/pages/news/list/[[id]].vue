<script setup>
// 页面配置
definePageMeta({
  layout: 'default'
})
</script>

<template>
  <div class="wrapper">
    <channel-page-list>
      <template #default="prop">
        <!-- 条件筛选 -->
        <div class="mart-30 marb-30">
          <!-- 分类 -->
          <channel-tabs-category v-model="prop.datas.categoryId" channel="news" />
          <!-- 标签 -->
          <channel-tabs-label v-model="prop.datas.labelId" :top="0" />
        </div>
        <!-- 列表 -->
        <channel-list-text-page
          channel="news"
          :category-id="prop.datas.categoryId"
          :label-id="prop.datas.labelId"
          :keyword="prop.datas.keyword"
          mode="4/3"
          img-width="30%"
          to="/news/show/{0}"
          :page-size="10"
          :ske-row="2"
          :show="{ title: true, info: true, click: true, msg: true, like: true, date: true }"
        />
      </template>
    </channel-page-list>
  </div>
</template>
