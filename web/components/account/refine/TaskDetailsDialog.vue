<template>
    <el-dialog
        v-model="visible"
        title="任务详情"
        width="1200px"
        append-to-body
        destroy-on-close
    >
        <div v-if="loading" class="loading-box">
            <el-skeleton :rows="5" animated />
        </div>
        <div v-else-if="taskData" class="detail-content">
            <el-descriptions :column="4" border>
                <el-descriptions-item label="任务 ID">{{ taskData.id }}</el-descriptions-item>
                <el-descriptions-item label="任务状态">
                    <el-tag :type="getStatusType(taskData.status)">{{ getStatusText(taskData.status) }}</el-tag>
                </el-descriptions-item>
                <el-descriptions-item label="使用模板">{{ taskData.templateName || '智能推断 (系统)' }}</el-descriptions-item>
                <el-descriptions-item label="文件数量">{{ taskData.fileCount }} 个文件</el-descriptions-item>
                <el-descriptions-item label="创建时间">{{ taskData.createTime }}</el-descriptions-item>
                <el-descriptions-item label="开始时间">{{ taskData.startTime || '-' }}</el-descriptions-item>
                <el-descriptions-item label="结束时间">{{ taskData.endTime || '-' }}</el-descriptions-item>
                
                <el-descriptions-item label="处理进度">
                    <el-progress :percentage="taskData.progress" :status="taskData.status === 'failed' ? 'exception' : ''" />
                </el-descriptions-item>
                
                <el-descriptions-item label="统计数据">
                    <div class="stats-row">
                        <span class="stat-item success">成功: {{ taskData.succeeded }}</span>
                        <el-divider direction="vertical" />
                        <span class="stat-item failed">失败: {{ taskData.failed }}</span>
                        <el-divider direction="vertical" />
                        <span class="stat-item total">总计: {{ taskData.total }}</span>
                    </div>
                </el-descriptions-item>

                <el-descriptions-item label="结果信息" v-if="taskData.resultMessage">
                    <div class="result-msg">{{ taskData.resultMessage }}</div>
                </el-descriptions-item>
            </el-descriptions>
        </div>
        <el-empty v-else description="未找到任务信息" />

        <template #footer>
            <span class="dialog-footer">
                <el-button @click="visible = false">关闭</el-button>
                <el-button type="primary" @click="handleDownload" v-if="taskData?.status === 'completed' || taskData?.status === 'partially_succeeded'">
                    下载结果
                </el-button>
            </span>
        </template>
    </el-dialog>
</template>

<script setup>
import { ref, watch } from 'vue'
import { getRefineTaskDetails, downloadRefineTaskResult } from '@/api/smart-refine.js'
import { ElMessage } from 'element-plus'

const props = defineProps({
    taskId: {
        type: [String, Number],
        default: null
    },
    modelValue: {
        type: Boolean,
        default: false
    }
})

const emit = defineEmits(['update:modelValue'])

const visible = ref(false)
const loading = ref(false)
const taskData = ref(null)

// Sync visibility with v-model
watch(() => props.modelValue, (val) => {
    visible.value = val
    if (val && props.taskId) {
        fetchDetails()
    }
})

watch(visible, (val) => {
    emit('update:modelValue', val)
})

const fetchDetails = async () => {
    loading.value = true
    try {
        const res = await getRefineTaskDetails(props.taskId)
        if (res && (res.data || res.id)) {
            taskData.value = res.data || res
        }
    } catch (error) {
        console.error(error)
        ElMessage.error('获取任务详情失败')
    } finally {
        loading.value = false
    }
}

const handleDownload = async () => {
    try {
        ElMessage.info('正在准备下载...')
        const res = await downloadRefineTaskResult(props.taskId)
        if (!res || !res.data) throw new Error('下载响应为空')

        const blob = res.data
        const url = window.URL.createObjectURL(new Blob([blob]))
        const link = document.createElement('a')
        link.href = url
        const fileName = `任务结果_${props.taskId}_${new Date().getTime()}.xlsx`
        link.setAttribute('download', fileName)
        document.body.appendChild(link)
        link.click()
        document.body.removeChild(link)
        window.URL.revokeObjectURL(url)
        ElMessage.success('下载已开始')
    } catch (e) {
        ElMessage.error('下载失败: ' + (e.message || '未知错误'))
    }
}

// 状态辅助函数 (复用 ListPage 逻辑)
const getStatusType = (status) => {
    const map = {
        0: 'info', 1: 'primary', 2: 'success', 3: 'danger', 4: 'warning', 5: 'info',
        'pending': 'info', 'processing': 'primary', 'completed': 'success', 'failed': 'danger'
    }
    return map[status] || 'info'
}

const getStatusText = (status) => {
    const map = {
        0: '等待中', 1: '处理中', 2: '已完成', 3: '失败', 4: '部分成功', 5: '已取消',
        'pending': '等待中', 'processing': '处理中', 'completed': '已完成', 'failed': '失败'
    }
    return map[status] || status
}
</script>

<style scoped>
.loading-box {
    padding: 10px;
}
.detail-content {
    padding: 5px;
}
.stats-row {
    display: flex;
    align-items: center;
}
.stat-item {
    font-weight: bold;
}
.stat-item.success { color: #67c23a; }
.stat-item.failed { color: #f56c6c; }
.stat-item.total { color: #409eff; }
.result-msg {
    white-space: pre-wrap;
    color: #606266;
    max-height: 100px;
    overflow-y: auto;
}
</style>