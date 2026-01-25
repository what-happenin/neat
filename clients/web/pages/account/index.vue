<script setup>
console.log('=== Account Index Page Setup Start ===')

// 路由守卫标识
definePageMeta({
  layout: 'member',
  auth: true,
})

onMounted(() => {
  console.log('=== Account Index Page Mounted ===')
})

console.log('=== Account Index Page Setup End ===')
</script>

<template>
  <el-row :gutter="20">
    <el-col :span="12">
      <account-balance-total-box title="账户余额" />
    </el-col>
    <el-col :span="12">
      <account-point-total-box title="账户积分" />
    </el-col>
  </el-row>

  <div class="bar-title mart-20">
    <div class="title">
      待处理投搞
    </div>
  </div>
  <account-contribute-list-top :top="4" :status="2" img-width="20%" to="/account/contribute/edit/{0}" />
</template>
