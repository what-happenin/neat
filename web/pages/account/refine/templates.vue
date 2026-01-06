<template>
	<NuxtLayout name="account">
		<template #location>
			<el-breadcrumb :separator-icon="ElIconArrowRight">
				<el-breadcrumb-item :to="{ path: '/' }">首页</el-breadcrumb-item>
				<el-breadcrumb-item :to="{ path: '/account' }">会员中心</el-breadcrumb-item>
				<el-breadcrumb-item>模板管理</el-breadcrumb-item>
			</el-breadcrumb>
		</template>
		<account-refine-template-list />
	</NuxtLayout>
</template>

<script setup>
	//路由守卫标识
	const metas = definePageMeta({
		auth: true
	})
</script>