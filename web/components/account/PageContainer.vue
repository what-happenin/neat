<template>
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
</template>

<script setup>
/**
 * AccountPageContainer
 * 
 * Standard container for Member Center pages.
 * Handles Breadcrumbs (via useState), Padding, and standardized slots.
 * 
 * NOTE: The parent page MUST define `definePageMeta({ layout: 'account' })`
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

// 自动更新全局面包屑状态
const globalBreadcrumbs = useState('account-breadcrumbs')
// 监听 props 变化以支持动态更新
watch(() => props.breadcrumbs, (newVal) => {
    if (newVal && newVal.length) {
        // 转换简单的字符串数组为对象数组格式
        globalBreadcrumbs.value = newVal.map(item => {
            return typeof item === 'string' ? { text: item } : item
        })
    }
}, { immediate: true })
</script>

<style scoped>
/* Scoped styles if needed, but prefer global classes */
</style>