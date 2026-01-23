<script setup>
// 不使用布局
definePageMeta({ layout: false })

// 获取当前站点信息
const siteConfig = await useSite('site')
// 页面SEO设置
useSeoMeta({
  title: `用户注册 - ${siteConfig.seoTitle}`,
  description: siteConfig.seoDescription,
})
</script>

<template>
  <div class="login-page-container">
    <div class="login-brand-side hidden-xs-only">
      <common-login-brand />
    </div>
    <div class="login-form-side">
      <NuxtLink to="/" class="top-home-link">
        <i class="iconfont icon-home" /> 返回首页
      </NuxtLink>
      <div class="mobile-header hidden-sm-and-up">
        <i class="iconfont icon-shujuhuitong" />
        <span>DataOrg</span>
      </div>
      <common-page-register title="注册" />
      <div class="login-footer-copyright">
        <p>© 2024 DataOrg. All rights reserved.</p>
      </div>
    </div>
  </div>
</template>
