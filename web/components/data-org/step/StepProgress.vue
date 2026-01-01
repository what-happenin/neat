<template>
    <div class="step-layout-container">
        <!-- 步骤统一骨架：主内容区 -->
        <div class="step-content progress-content-override">
            <div class="progress-module">
                <div class="progress-circle">
                    <el-progress type="dashboard" :percentage="progress" :status="status === 'failed' ? 'exception' : ''" :width="160">
                        <template #default="{ percentage }">
                            <span class="percentage-value">{{ percentage }}%</span>
                            <span class="percentage-label">处理中</span>
                        </template>
                    </el-progress>
                </div>

                <div class="log-container">
                    <div class="log-header">处理日志</div>
                    <div class="log-scroll-area">
                        <div class="log-item" v-for="(log, idx) in logs" :key="idx">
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
            <!-- 预留取消按钮 -->
        </div>
    </div>
</template>

<script setup>
import { computed, ref, watch } from 'vue'

const props = defineProps({
  progress: Number,
  status: String // queueing, processing, completed, failed
})

// Mock Logs
const logs = ref([])

watch(() => props.progress, (newVal) => {
  if (newVal > 0 && logs.value.length === 0) {
    addLog('开始解析文件结构...')
  }
  if (newVal > 30 && logs.value.length === 1) {
    addLog('正在识别文本内容...')
  }
  if (newVal > 60 && logs.value.length === 2) {
    addLog('进行智能数据提取...')
  }
  if (newVal >= 100 && logs.value.length === 3) {
    addLog('整理完成！')
  }
})

function addLog(msg) {
  const now = new Date()
  const timeStr = `${now.getHours().toString().padStart(2, '0')}:${now.getMinutes().toString().padStart(2, '0')}:${now.getSeconds().toString().padStart(2, '0')}`
  logs.value.push({
    time: timeStr,
    msg
  })
}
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
