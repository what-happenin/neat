<script setup>
// 路由守卫标识
definePageMeta({
  layout: 'member',
  auth: true,
})

// 设置动态面包屑
const breadcrumbs = useState('account-breadcrumbs')
breadcrumbs.value = [
  { text: '账户积分' },
]
</script>

<template>
  <account-point-list-page />
</template>
