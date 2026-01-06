<template>
	<account-recharge-list-page />
</template>

<script setup>
	//路由守卫标识
	const metas = definePageMeta({
		layout: 'account',
		auth: true
	})

	// 设置动态面包屑
	const breadcrumbs = useState('account-breadcrumbs')
	breadcrumbs.value = [
		{ text: '充值记录' }
	]
</script>