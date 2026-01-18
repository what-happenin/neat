<template>
	<div ref="chartRef" class="chart-box" :style="`width:${props.width};height:${props.height};`"></div>
</template>

<script setup>
	import { ref,reactive,nextTick,onMounted,watch } from "vue"
	import * as echarts from 'echarts'
	
	const chartRef = ref(null)
	
	const props = defineProps({
		data: {
			type: Array,
			default: []
		},
        indicator: {
            type: Array,
            default: []
        },
		title: {
			text: '',
			subtext: ''
		},
		width: {
			type: String,
			default: '100%'
		},
		height: {
			type: String,
			default: '320px'
		}
	})
	
	let chartInstance = null
	
	const initChart = () => {
		if(!chartInstance) return false
		
		chartInstance.setOption({
			title: { 
                text: props.title.text
            },
            tooltip: {},
			legend: {
				data: props.data.map(item => item.name),
                right: 0
			},
            radar: {
                indicator: props.indicator
            },
			series: [
				{
					name: props.title.text,
					type: 'radar',
					data: props.data
				}
			]
		})
	}
	
	onMounted(async() => {
		await nextTick()
		chartInstance = echarts.init(chartRef.value)
		initChart()
		const resizeObserver = new ResizeObserver(entries => {
			entries.forEach(entry => {
				chartInstance.resize()
			})
		})
		resizeObserver.observe(chartRef.value)
	})
	
	watch(() => props.data, (newVal) => {
		if (newVal) {
			initChart()
		}
	},{ deep: true })
</script>
