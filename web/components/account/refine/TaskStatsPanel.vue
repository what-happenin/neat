<template>
    <div class="task-stats-panel">
        <!-- 上部：概览数据 -->
        <div class="overview-section">
            <div class="chart-box">
                <el-progress 
                    type="circle" 
                    :percentage="successRate" 
                    :status="progressStatus"
                    :width="120"
                >
                    <template #default="{ percentage }">
                        <span class="percentage-value">{{ percentage }}%</span>
                        <span class="percentage-label">成功率</span>
                    </template>
                </el-progress>
            </div>
            
            <div class="metrics-box">
                <div class="metric-item total">
                    <div class="metric-label">总条数</div>
                    <div class="metric-value">{{ data.total || 0 }}</div>
                </div>
                <div class="metric-item success">
                    <div class="metric-label">成功</div>
                    <div class="metric-value">{{ data.success || 0 }}</div>
                </div>
                <div class="metric-item failed">
                    <div class="metric-label">失败</div>
                    <div class="metric-value">{{ data.failed || 0 }}</div>
                </div>
            </div>
        </div>

        <!-- 分割线 -->
        <el-divider v-if="data.failed > 0" content-position="left">错误分布分析</el-divider>

        <!-- 下部：详细分析 (如果有错误) -->
        <div class="error-analysis" v-if="data.failed > 0">
            <div class="error-list">
                <div v-for="(err, index) in data.errorDistribution" :key="index" class="error-row">
                    <div class="row-header">
                        <span class="type-name" :title="err.type">{{ err.type }}</span>
                        <span class="count-badge">{{ err.count }}条</span>
                    </div>
                    <el-progress 
                        :percentage="err.percent" 
                        status="exception" 
                        :stroke-width="8" 
                        :show-text="false"
                    />
                    <div class="percent-text">{{ err.percent }}%</div>
                </div>
            </div>
        </div>
        
        <div v-else class="empty-state">
            <el-empty description="完美！没有发现数据错误" :image-size="80" />
        </div>
    </div>
</template>

<script setup>
/**
 * 任务统计面板组件 (Task Statistics Panel)
 * 
 * 改进版布局：
 * 1. 左侧环形进度条显示成功率。
 * 2. 右侧大数字显示核心指标。
 * 3. 底部清晰的错误分布条形图。
 */

import { computed } from 'vue'

const props = defineProps({
    data: {
        type: Object,
        default: () => ({
            success: 0,
            failed: 0,
            total: 0,
            errorDistribution: []
        })
    }
})

// 计算成功率
const successRate = computed(() => {
    const total = props.data.total || 0
    if (total <= 0) return 0
    return Math.round((props.data.success / total) * 100)
})

// 进度条状态颜色
const progressStatus = computed(() => {
    if (successRate.value === 100) return 'success'
    if (successRate.value < 60) return 'exception'
    return '' // default primary
})
</script>

<style scoped lang="scss">
.task-stats-panel {
    padding: 10px;
}

.overview-section {
    display: flex;
    align-items: center;
    margin-bottom: 20px;
    
    .chart-box {
        flex-shrink: 0;
        margin-right: 30px;
        display: flex;
        justify-content: center;
        
        .percentage-value {
            display: block;
            font-size: 24px;
            font-weight: bold;
            color: #303133;
        }
        
        .percentage-label {
            display: block;
            font-size: 12px;
            color: #909399;
            margin-top: 5px;
        }
    }
    
    .metrics-box {
        flex-grow: 1;
        display: grid;
        grid-template-columns: repeat(3, 1fr);
        gap: 15px;
        
        .metric-item {
            background-color: #f5f7fa;
            border-radius: 8px;
            padding: 15px;
            text-align: center;
            transition: all 0.3s;
            
            .metric-label {
                font-size: 13px;
                color: #606266;
                margin-bottom: 8px;
            }
            
            .metric-value {
                font-size: 20px;
                font-weight: bold;
                color: #303133;
            }
            
            &.total .metric-value { color: #409eff; }
            &.success .metric-value { color: #67c23a; }
            &.failed {
                .metric-value { color: #f56c6c; }
                background-color: #fef0f0; // Light red bg for emphasis
            }
        }
    }
}

.error-analysis {
    .error-row {
        margin-bottom: 15px;
        
        .row-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 5px;
            font-size: 13px;
            
            .type-name {
                font-weight: 500;
                color: #303133;
                max-width: 200px;
                overflow: hidden;
                text-overflow: ellipsis;
                white-space: nowrap;
            }
            
            .count-badge {
                background-color: #f5f7fa;
                padding: 2px 8px;
                border-radius: 10px;
                color: #909399;
                font-size: 12px;
            }
        }
        
        .percent-text {
            text-align: right;
            font-size: 12px;
            color: #909399;
            margin-top: 2px;
        }
    }
}

.empty-state {
    padding: 20px 0;
    text-align: center;
}
</style>