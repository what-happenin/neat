<script setup>
// 路由守卫标识
const metas = definePageMeta({
  layout: 'account',
  auth: true,
})
</script>

<template>
  <AccountPageContainer :breadcrumbs="['会员中心', '个人资料']">
    <account-setting-info-page />
  </AccountPageContainer>
</template>
