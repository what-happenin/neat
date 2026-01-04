<template>
    <StepBaseLayout>
        <div class="step-progress">
            <div class="step-progress__module">
                <div class="step-progress__circle">
                    <el-progress type="dashboard" :percentage="parseInt(displayProgress)" :status="status === 'failed' ? 'exception' : ''" :width="160">
                        <template #default="{ percentage }">
                            <span class="percentage-value">{{ percentage }}%</span>
                            <span class="percentage-label">处理中</span>
                        </template>
                    </el-progress>
                </div>

                <div class="step-progress__logs">
                    <div class="log-header">处理日志</div>
                    <div class="log-scroll-area" ref="logScrollArea">
                        <div class="log-item" v-for="(log, idx) in reversedLogs" :key="idx">
                            <span class="time">[{{ log.time }}]</span>
                            <span class="msg">{{ log.msg }}</span>
                        </div>
                        <div class="log-item placeholder" v-if="logs.length === 0">
                            等待任务开始...
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <template #footer>
            <el-button v-if="status === 'failed'" type="primary" @click="$emit('restart')">重试任务</el-button>
        </template>
    </StepBaseLayout>
</template>

<script setup>
import { computed, ref, watch, nextTick, onMounted, onUnmounted } from 'vue'
import StepBaseLayout from './StepBaseLayout.vue'

const props = defineProps({
  progress: Number,
  status: String, // queueing, processing, completed, failed
  logs: {
    type: Array,
    default: () => []
  }
})

const emit = defineEmits(['restart'])

// 日志倒序展示（最新的在最上面）
const reversedLogs = computed(() => {
    return [...props.logs].reverse()
})

// 自动滚动到顶部（因为是最新的在上面）
const logScrollArea = ref(null)

watch(() => props.logs, () => {
    nextTick(() => {
        if (logScrollArea.value) {
            logScrollArea.value.scrollTop = 0
        }
    })
}, { deep: true })

// 进度条感知优化 (Fake Progress)
const displayProgress = ref(0)
let progressTimer = null

// 监听真实进度并插值
watch(() => props.progress, (newVal) => {
    if (newVal >= 100) {
        displayProgress.value = 100
        return
    }
    // 如果真实进度大于显示进度，直接跟上
    if (newVal > displayProgress.value) {
        displayProgress.value = newVal
    }
}, { immediate: true })

// 启动慢速增长动画
const startFakeProgress = () => {
    stopFakeProgress()
    progressTimer = setInterval(() => {
        if (props.status === 'completed' || props.status === 'failed') {
            stopFakeProgress()
            return
        }
        
        // 只有在处理中且未完成时才增长
        if (displayProgress.value < 99) {
            // 随机增加 0.1 ~ 0.5，但不能超过 props.progress 太多 (例如最多超前 5%)
            // 这里我们只做平滑过渡，还是不要超过真实进度太多，或者在真实进度停滞时给予一点点反馈
            // 策略：如果 displayProgress < props.progress，快速追赶
            // 如果 displayProgress >= props.progress，缓慢蠕动（假装在动），但上限受控
            
            // 简单策略：仅在 props.progress 停滞时，允许 displayProgress 缓慢增长到 props.progress + 10 (上限95)
            const ceiling = Math.min(props.progress + 15, 95)
            
            if (displayProgress.value < ceiling) {
                displayProgress.value = parseFloat((displayProgress.value + Math.random() * 0.2).toFixed(1))
            }
        }
    }, 500)
}

const stopFakeProgress = () => {
    if (progressTimer) {
        clearInterval(progressTimer)
        progressTimer = null
    }
}

onMounted(() => {
    startFakeProgress()
})

onUnmounted(() => {
    stopFakeProgress()
})
</script>

<style scoped lang="scss">
// 样式已迁移至 assets/scss/_smart-refine.scss
</style>
