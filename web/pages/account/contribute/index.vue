<template>
	<NuxtLayout name="account">
		<template #location>
			<el-breadcrumb :separator-icon="ElIconArrowRight">
				<el-breadcrumb-item :to="{ path: '/' }">首页</el-breadcrumb-item>
				<el-breadcrumb-item :to="{ path: '/account' }">会员中心</el-breadcrumb-item>
				<el-breadcrumb-item>稿件管理</el-breadcrumb-item>
			</el-breadcrumb>
		</template>
		<account-contribute-list-page />
	</NuxtLayout>
</template>

<script setup>
	//路由守卫标识
	const metas = definePageMeta({
		auth: true
	})
</script>