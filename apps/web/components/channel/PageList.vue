<script setup>
// 获取当前站点信息
const siteConfig = await useSite('site')
// 声明变量
const datas = reactive({
  categoryId: 0, // 分类ID
  labelId: 0, // 标签ID
  keyword: null, // 查询关健字
  model: {}, // 当前分类信息
})
// 获取路由信息
const route = useRoute()
if (route.params.id) {
  datas.categoryId = Number.parseInt(route.params.id)
}
if (route.query.labelId) {
  datas.labelId = Number.parseInt(route.query.labelId)
}
// 关健字
if (route.query.keyword) {
  datas.keyword = route.query.keyword
}

// 服务端获取当前分类
const url = computed(() => datas.categoryId > 0 ? `/client/article/category/${datas.categoryId}` : null)
const { data: infoRes } = await useApi(url, { watch: [url] })

watchEffect(() => {
  if (infoRes.value?.data) {
    datas.model = infoRes.value.data
  }
})

// 监听路由变化更新数据
watch(() => route.params, (newParams) => {
  if (newParams.id) {
    datas.categoryId = Number.parseInt(newParams.id)
  }
})
watch(() => route.query, (newQuery) => {
  if (newQuery.labelId) {
    datas.labelId = Number.parseInt(newQuery.labelId)
  }
  if (newQuery.keyword) {
    datas.keyword = newQuery.keyword
  }
})

// 页面SEO设置
const seoTitle = datas.model?.seoTitle ? datas.model?.seoTitle : `${siteConfig.seoTitle}`
const seoKeyword = datas.model?.seoKeyword ? datas.model.seoKeyword : siteConfig.seoKeyword
const seoDescription = datas.model?.seoDescription ? datas.model.seoDescription : siteConfig.seoDescription
useSeoMeta({
  title: seoTitle,
  ogTitle: seoKeyword,
  description: seoDescription,
  ogDescription: seoDescription,
})
</script>

<template>
  <div>
    <slot :datas="datas" />
  </div>
</template>
