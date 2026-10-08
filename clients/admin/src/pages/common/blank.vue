<script setup lang="ts">
/**
 * 通用空白/占位页
 * 用途：给「尚未实现 / 组件缺失」的菜单一个可访问的落点，
 * 避免动态路由找不到组件后命中通配符跳到 404（problem #12）。
 */
import PageContainer from '@/components/layout/PageContainer.vue'
</script>

<template>
  <PageContainer>
    <el-empty description="该模块正在建设中，敬请期待" />
  </PageContainer>
</template>
