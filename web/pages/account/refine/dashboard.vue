<template>
    <NuxtLayout name="account">
        <template #location>
            <el-breadcrumb :separator-icon="ElIconArrowRight">
                <el-breadcrumb-item :to="{ path: '/' }">首页</el-breadcrumb-item>
                <el-breadcrumb-item :to="{ path: '/account' }">会员中心</el-breadcrumb-item>
                <el-breadcrumb-item>智能精炼</el-breadcrumb-item>
                <el-breadcrumb-item>数据概览</el-breadcrumb-item>
            </el-breadcrumb>
        </template>
        <RefineDashboard />
    </NuxtLayout>
</template>

<script setup>
import RefineDashboard from '@/components/account/refine/DashboardPage.vue'

definePageMeta({
    auth: true
})
</script>
