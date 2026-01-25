<script setup>
// 路由守卫标识
definePageMeta({
  layout: 'member',
  auth: true,
})

// 设置动态面包屑
const breadcrumbs = useState('account-breadcrumbs')
breadcrumbs.value = [
  { text: '充值记录' },
]
</script>

<template>
  <account-recharge-list-page />
</template>
