<script setup>
// 路由守卫标识
const metas = definePageMeta({
  layout: 'account',
  auth: true,
})
</script>

<template>
  <AccountPageContainer :breadcrumbs="['会员中心', '修改密码']">
    <account-setting-password-page />
  </AccountPageContainer>
</template>
