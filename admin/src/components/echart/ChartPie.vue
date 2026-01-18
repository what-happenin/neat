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
		},
        radius: {
            type: Array,
            default: () => ['40%', '70%']
        }
	})
	
	let chartInstance = null
	
	const initChart = () => {
		if(!chartInstance) return false
		
		chartInstance.setOption({
			title: { 
                text: props.title.text, 
                subtext: props.title.subtext, 
                left: 'center' 
            },
			tooltip: {
				trigger: 'item'
			},
			legend: {
				orient: 'vertical',
				left: 'left'
			},
			series: [
				{
					name: props.title.text,
					type: 'pie',
					radius: props.radius,
					data: props.data,
					emphasis: {
						itemStyle: {
							shadowBlur: 10,
							shadowOffsetX: 0,
							shadowColor: 'rgba(0, 0, 0, 0.5)'
						}
					}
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
