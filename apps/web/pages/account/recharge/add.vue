<script setup>
// 路由守卫标识
const metas = definePageMeta({
  layout: 'account',
  auth: true,
})

// 设置动态面包屑
const breadcrumbs = useState('account-breadcrumbs')
breadcrumbs.value = [
  { text: '在线充值' },
]
</script>

<template>
  <div class="radius-box full pad-20">
    <account-recharge-edit-page />
  </div>
</template>
