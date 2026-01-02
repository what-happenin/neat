<template>
    <div class="step-layout-container">
        <!-- 步骤统一骨架：主内容区 -->
        <div class="step-content progress-content-override">
            <div class="progress-module">
                <div class="progress-circle">
                    <el-progress type="dashboard" :percentage="parseInt(displayProgress)" :status="status === 'failed' ? 'exception' : ''" :width="160">
                        <template #default="{ percentage }">
                            <span class="percentage-value">{{ percentage }}%</span>
                            <span class="percentage-label">处理中</span>
                        </template>
                    </el-progress>
                </div>

                <div class="log-container">
                    <div class="log-header">处理日志</div>
                    <div class="log-scroll-area">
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

        <!-- 步骤统一骨架：底部操作区 (进度中通常无操作，可放取消按钮) -->
        <div class="step-footer">
            <el-button v-if="status === 'failed'" type="primary" @click="$emit('restart')">重试任务</el-button>
        </div>
    </div>
</template>

<script setup>
import { computed, ref, watch, nextTick, onMounted, onUnmounted } from 'vue'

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
// 通用样式已抽离，此处覆盖特定需求
.step-layout-container {
    max-width: 800px; // 此页面内容较窄，限制最大宽度

    .step-content.progress-content-override {
        overflow: hidden; // 禁用外部滚动
        display: flex;
        justify-content: center;
        padding-top: 20px;
    }
}

.progress-module {
    width: 100%;
    max-width: 600px;
    display: flex;
    flex-direction: column;
    align-items: center;
    gap: 40px;

    .progress-circle {
        transform: scale(1.1);

        .percentage-value {
            display: block;
            font-size: 28px;
            font-weight: bold;
            color: #303133;
            line-height: 1.2;
        }

        .percentage-label {
            font-size: 14px;
            color: #909399;
        }
    }

    .log-container {
        width: 100%;
        background: #2b2b2b;
        border-radius: 8px;
        overflow: hidden;
        box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
        display: flex;
        flex-direction: column;
        height: 250px;

        .log-header {
            background: #1f1f1f;
            color: #ccc;
            padding: 8px 15px;
            font-size: 12px;
            border-bottom: 1px solid #333;
            text-transform: uppercase;
            letter-spacing: 1px;
        }

        .log-scroll-area {
            flex: 1;
            overflow-y: auto;
            padding: 15px;
            font-family: 'Consolas', 'Monaco', monospace;

            &::-webkit-scrollbar {
                width: 6px;
            }

            &::-webkit-scrollbar-thumb {
                background: #444;
                border-radius: 3px;
            }

            .log-item {
                margin-bottom: 6px;
                font-size: 13px;
                line-height: 1.5;

                .time {
                    color: #666;
                    margin-right: 10px;
                }

                .msg {
                    color: #4caf50;
                }

                &.placeholder {
                    color: #555;
                    font-style: italic;
                    text-align: center;
                    margin-top: 20px;
                }
            }
        }
    }
}
</style>
