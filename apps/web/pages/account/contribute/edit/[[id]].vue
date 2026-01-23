<script setup>
// 路由守卫标识
const metas = definePageMeta({
  layout: 'account',
  auth: true,
})

// 设置动态面包屑
const breadcrumbs = useState('account-breadcrumbs')
breadcrumbs.value = [
  { text: '投搞管理' },
  { text: '编辑投搞' },
]
</script>

<template>
  <div class="radius-box full pad-20">
    <account-contribute-edit-page />
  </div>
</template>
