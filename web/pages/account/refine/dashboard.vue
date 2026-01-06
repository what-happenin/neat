<template>
    <RefineDashboard />
</template>

<script setup>
import RefineDashboard from '@/components/account/refine/DashboardPage.vue'

definePageMeta({
    layout: 'account',
    auth: true
})

// 设置动态面包屑
const breadcrumbs = useState('account-breadcrumbs')
breadcrumbs.value = [
    { text: '智能精炼' },
    { text: '数据概览' }
]
</script>
