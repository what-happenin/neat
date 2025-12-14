<template>
	<div ref="divRef">
		<el-form ref="formRef" :model="props.modelValue" :rules="props.rules" :label-position="datas.position" :label-width="props.labelWidth">
			<!-- 统一滚动容器：可配置开关与高度，默认开启，提升弹框滚动体验 -->
			<el-scrollbar v-if="props.useScrollbar" :style="{ maxHeight: props.scrollHeight }" class="dt-formbox__scroll">
				<el-tabs v-model="datas.activeName" type="card">
					<slot></slot>
				</el-tabs>
			</el-scrollbar>
			<template v-else>
				<el-tabs v-model="datas.activeName" type="card">
					<slot></slot>
				</el-tabs>
			</template>
		</el-form>
	</div>
</template>

<script setup>
	import { ref,reactive,nextTick,onMounted } from "vue"
	//定义REF
	const formRef = ref(null)
	const divRef = ref(null)
	//接收props传值
	const props = defineProps({
		modelValue: {
			type: Object,
			default: null,
		},
		rules: {
			type: Object,
			default: null,
		},
		labelWidth: {
			type: String,
			default: '120px',
		},
		activeName: {
			type: String,
			default: null,
		},
		// 是否启用内置滚动容器
		useScrollbar: {
			type: Boolean,
			default: false,
		},
		// 滚动容器高度（建议 vh），默认 72vh
		scrollHeight: {
			type: String,
			default: '72vh',
		},
	})
	//定义组件属性
	const datas = reactive({
		activeName: props.activeName,
		position: 'right'
	})
	
	//暴露组件方法
	defineExpose({
		form: formRef,
		// 跨标签切换：用于校验失败时聚焦错误页签
		switchTab: (name) => { datas.activeName = name }
	})
	
	//页面加载完成事件
	onMounted(() => {
		nextTick(() => {
			const resizeObserver = new ResizeObserver(entries => {
				entries.forEach(entry => {
					if(entry.target.offsetWidth < 400) {
						datas.position = 'top'
					} else {
						datas.position = 'right'
					}
				})
			})
			resizeObserver.observe(divRef.value)
		})
	})
	
</script>

<style scoped>
/* 通用滚动条美化，仅作用于本组件内部 */
:deep(.dt-formbox__scroll .el-scrollbar__wrap) {
	overflow-x: hidden;
}
:deep(.dt-formbox__scroll .el-scrollbar__wrap::-webkit-scrollbar) {
	width: 8px;
}
:deep(.dt-formbox__scroll .el-scrollbar__wrap::-webkit-scrollbar-thumb) {
	background: rgba(0,0,0,0.25);
	border-radius: 4px;
}
:deep(.dt-formbox__scroll .el-scrollbar__wrap::-webkit-scrollbar-track) {
	background: transparent;
}
</style>
