<template>
	<el-dropdown trigger="click" @command="handleLangChange" class="lang-switch">
		<span class="el-dropdown-link" :class="props.colorClass">
			{{ locale === 'zh-CN' ? '中文' : 'En' }}
			<el-icon class="el-icon--right"><ArrowDown /></el-icon>
		</span>
		<template #dropdown>
			<el-dropdown-menu>
				<el-dropdown-item command="zh-CN">简体中文</el-dropdown-item>
				<el-dropdown-item command="en-US">English</el-dropdown-item>
			</el-dropdown-menu>
		</template>
	</el-dropdown>
</template>

<script setup>
	import { computed } from 'vue'
	import { useI18n } from 'vue-i18n'
	import { ArrowDown } from '@element-plus/icons-vue'
	import { useEnumStore } from '../../stores/enums.js'

	const props = defineProps({
		colorClass: {
			type: String,
			default: ''
		}
	})

	const { locale } = useI18n()
	const enumStore = useEnumStore()

	const handleLangChange = (lang) => {
		locale.value = lang
		localStorage.setItem('app_lang', lang)
		enumStore.clear()
		location.reload()
	}
</script>

<style scoped>
.el-dropdown-link {
	cursor: pointer;
	display: flex;
	align-items: center;
	outline: none;
    min-width: 40px;
    white-space: nowrap;   /* 防止中文两个字换行了 */
}
</style>