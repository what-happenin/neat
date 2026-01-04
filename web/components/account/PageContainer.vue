<template>
	<NuxtLayout name="account">
		<template #location>
			<el-breadcrumb :separator-icon="ElIconArrowRight" v-if="breadcrumbs && breadcrumbs.length">
				<el-breadcrumb-item :to="{ path: '/' }">首页</el-breadcrumb-item>
				<el-breadcrumb-item v-for="(item, index) in breadcrumbs" :key="index">
					{{ item }}
				</el-breadcrumb-item>
			</el-breadcrumb>
		</template>
		
		<div class="account-page-container radius-box full pad-20">
			<!-- Toolbar Slot (Optional) -->
			<div class="page-toolbar marb-20" v-if="$slots.toolbar">
				<slot name="toolbar" />
			</div>
			
			<!-- Main Content Slot -->
			<div class="page-content">
				<slot />
			</div>
			
			<!-- Footer Slot (Optional) -->
			<div class="page-footer mart-20" v-if="$slots.footer">
				<slot name="footer" />
			</div>
		</div>
	</NuxtLayout>
</template>

<script setup>
/**
 * AccountPageContainer
 * 
 * Standard container for Member Center pages.
 * Handles Breadcrumbs, Padding, and standardized slots.
 * 
 * Slots:
 * - default: Main content
 * - toolbar: Top toolbar (search, buttons)
 * - footer: Bottom actions
 */
const props = defineProps({
	// Array of breadcrumb items (e.g. ['会员中心', '设置'])
	breadcrumbs: {
		type: Array,
		default: () => []
	},
	// Optional page title (if different from last breadcrumb)
	title: {
		type: String,
		default: ''
	}
})
</script>

<style scoped>
/* Scoped styles if needed, but prefer global classes */
</style>