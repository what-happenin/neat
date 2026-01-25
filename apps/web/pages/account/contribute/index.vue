<script setup>
// 路由守卫标识
definePageMeta({
  layout: 'member',
  auth: true,
})

// 设置动态面包屑
const breadcrumbs = useState('account-breadcrumbs')
breadcrumbs.value = [
  { text: '稿件管理' },
]
</script>

<template>
  <account-contribute-list />
</template>
