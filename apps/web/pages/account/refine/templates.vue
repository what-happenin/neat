<script setup>
// 路由守卫标识
definePageMeta({
  layout: 'member',
  auth: true,
})

// 设置动态面包屑
const breadcrumbs = useState('account-breadcrumbs')
breadcrumbs.value = [
  { text: '模板管理' },
]
</script>

<template>
  <account-refine-template-list />
</template>
