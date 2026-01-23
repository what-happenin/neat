<script setup>
// 路由守卫标识
const metas = definePageMeta({
  layout: 'account',
  auth: true,
})

// 设置动态面包屑
const breadcrumbs = useState('account-breadcrumbs')
breadcrumbs.value = [
  { text: '管理首页' },
]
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
