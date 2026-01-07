<template>
    <div class="dashboard-container">
        <div class="page-header">
            <h2>数据精炼概览</h2>
            <div class="filters">
                <el-radio-group v-model="timeRange" size="small" @change="handleTimeRangeChange">
                    <el-radio-button :label="7">近7天</el-radio-button>
                    <el-radio-button :label="30">近30天</el-radio-button>
                </el-radio-group>
            </div>
        </div>

        <!-- KPI Cards -->
        <el-row :gutter="20" class="mart-20">
            <el-col :xs="12" :sm="12" :md="6" :lg="6" :xl="6">
                <el-card shadow="hover" class="kpi-card">
                    <template #header>
                        <div class="card-header">
                            <span>总任务数</span>
                            <el-tag size="small" type="info">Total</el-tag>
                        </div>
                    </template>
                    <div class="kpi-value">{{ stats.totalTasks }}</div>
                    <div class="kpi-trend">
                        <!-- <span class="text-success"><el-icon><Top /></el-icon> 12%</span> 同比上周 -->
                        <span class="text-info">累计任务</span>
                    </div>
                </el-card>
            </el-col>
            <el-col :xs="12" :sm="12" :md="6" :lg="6" :xl="6">
                <el-card shadow="hover" class="kpi-card">
                    <template #header>
                        <div class="card-header">
                            <span>平均成功率</span>
                            <el-tag size="small" type="success">Rate</el-tag>
                        </div>
                    </template>
                    <div class="kpi-value">{{ stats.successRate }}%</div>
                    <div class="kpi-trend">
                        <el-progress :percentage="stats.successRate" :show-text="false" status="success" />
                    </div>
                </el-card>
            </el-col>
            <el-col :xs="12" :sm="12" :md="6" :lg="6" :xl="6">
                <el-card shadow="hover" class="kpi-card">
                    <template #header>
                        <div class="card-header">
                            <span>平均耗时</span>
                            <el-tag size="small" type="warning">Time</el-tag>
                        </div>
                    </template>
                    <div class="kpi-value">{{ stats.averageDurationSeconds }}s</div>
                    <div class="kpi-trend">
                        <!-- <span class="text-danger"><el-icon><Top /></el-icon> 5s</span> 较昨日 -->
                        <span class="text-warning">每条数据</span>
                    </div>
                </el-card>
            </el-col>
            <el-col :xs="12" :sm="12" :md="6" :lg="6" :xl="6">
                <el-card shadow="hover" class="kpi-card">
                    <template #header>
                        <div class="card-header">
                            <span>节省人工</span>
                            <el-tag size="small" type="primary">Save</el-tag>
                        </div>
                    </template>
                    <div class="kpi-value">~{{ stats.estimatedLaborSavedHours || 0 }}h</div>
                    <div class="kpi-trend">
                        <span class="text-success">累计节省时间</span>
                    </div>
                </el-card>
            </el-col>
        </el-row>

        <!-- Charts Area -->
        <el-row :gutter="20" class="mart-20">
            <!-- Left: Trend & Distribution -->
            <el-col :xs="24" :sm="24" :md="16" :lg="16" :xl="16">
                <el-card shadow="never" class="chart-card">
                    <template #header>
                        <div class="card-header">
                            <span>任务趋势与分布</span>
                        </div>
                    </template>
                    <div class="chart-placeholder flex-center column">
                        <!-- Stacked Bar Chart -->
                        <div class="simple-bar-chart">
                            <div class="bar-item" v-for="(item, index) in trendData" :key="index">
                                <!-- Tooltip showing details -->
                                <el-tooltip 
                                    effect="dark" 
                                    :content="`日期: ${item.date}<br/>总计: ${item.total}<br/>成功: ${item.success}<br/>失败: ${item.failed}`" 
                                    raw-content
                                    placement="top"
                                >
                                    <div class="bar-track-wrapper">
                                        <!-- Number on top -->
                                        <div class="bar-value-label" v-if="item.total > 0">{{ item.total }}</div>
                                        
                                        <div class="bar-track" :style="{ height: item.heightPercent + '%' }">
                                            <!-- Failed Part (Top) -->
                                            <div class="bar-segment failed" :style="{ height: item.failedRatio + '%', display: item.failed > 0 ? 'block' : 'none' }"></div>
                                            <!-- Success Part (Bottom) -->
                                            <div class="bar-segment success" :style="{ height: item.successRatio + '%', display: item.success > 0 ? 'block' : 'none' }"></div>
                                        </div>
                                    </div>
                                </el-tooltip>
                                <div class="bar-label">{{ item.date }}</div>
                            </div>
                        </div>
                        <div class="chart-legend mart-10">
                            <span class="legend-item"><span class="dot success"></span> 成功</span>
                            <span class="legend-item"><span class="dot failed"></span> 失败/部分失败</span>
                        </div>
                    </div>
                </el-card>
            </el-col>

            <!-- Right: Top Errors -->
            <el-col :xs="24" :sm="24" :md="8" :lg="8" :xl="8">
                <el-card shadow="never" class="chart-card">
                    <template #header>
                        <div class="card-header">
                            <span>常见错误类型 Top 5</span>
                        </div>
                    </template>
                    <div class="error-list">
                        <div v-for="(err, index) in topErrors" :key="index" class="error-item">
                            <div class="error-info">
                                <span class="error-name">{{ index + 1 }}. {{ err.name }}</span>
                                <span class="error-count">{{ err.count }}次</span>
                            </div>
                            <el-progress :percentage="err.percent" :color="getErrorColor(index)" :show-text="false" />
                        </div>
                    </div>
                </el-card>
            </el-col>
        </el-row>

        <!-- Recent Tasks Link -->
        <div class="mart-20 action-bar">
            <el-button link type="primary" @click="navigateTo('/account/refine/list')">
                查看详细任务列表 <el-icon><ArrowRight /></el-icon>
            </el-button>
        </div>
    </div>
</template>

<script setup>
/**
 * 精炼任务仪表盘 (Dashboard Page)
 * 
 * 功能描述：
 * 1. 展示精炼任务的核心 KPI（任务总数、成功率、耗时、节省人工）。
 * 2. 提供可视化的任务趋势图（Mock 实现，未引入 ECharts）。
 * 3. 展示常见错误类型分布，帮助用户优化数据源。
 * 4. 支持按时间范围筛选数据（近7天/近30天）。
 * 
 * 维护说明：
 * - 数据已对接后端统计 API。
 * - 图表使用 CSS 实现简易柱状图，如需复杂交互建议引入 ECharts 或 Chart.js。
 */

import { ref, onMounted } from 'vue'
import { Top, ArrowRight } from '@element-plus/icons-vue'
import { getRefineGlobalStatistics } from '../../../api/smart-refine'

// --- 状态定义 (State) ---

// 时间范围筛选
const timeRange = ref(7)
const loading = ref(false)

const stats = ref({
    totalTasks: 0,
    successRate: 0,
    averageDurationSeconds: 0,
    estimatedLaborSavedHours: 0,
    topErrorTypes: {},
    weeklyTrend: []
})

const trendData = ref([])
const topErrors = ref([])

const loadData = async () => {
    loading.value = true
    try {
        const res = await getRefineGlobalStatistics({ days: timeRange.value })
        const data = res.data || res
        
        stats.value = data
        
        // Transform WeeklyTrend to trendData
        if (data.weeklyTrend && data.weeklyTrend.length > 0) {
            // Find max total for scaling
            const maxTotal = Math.max(...data.weeklyTrend.map(t => t.total), 1) // Avoid 0
            
            trendData.value = data.weeklyTrend.map(t => {
                const total = t.total
                const success = t.success
                const failed = t.failed
                
                // Calculate ratios
                // heightPercent: visual height of the bar relative to max value (max 85% to leave room for label)
                const heightPercent = total > 0 ? (total / maxTotal * 85) : 0
                
                // Segment ratios (within the bar)
                const successRatio = total > 0 ? (success / total * 100) : 0
                const failedRatio = total > 0 ? (failed / total * 100) : 0
                
                return {
                    date: t.date,
                    total,
                    success,
                    failed,
                    heightPercent,
                    successRatio,
                    failedRatio
                }
            })
        } else {
            trendData.value = []
        }
        
        // Transform TopErrorTypes to topErrors
        if (data.topErrorTypes) {
            // 计算总错误数作为分母，或者直接用最大值
            const values = Object.values(data.topErrorTypes)
            const maxVal = values.length > 0 ? Math.max(...values) : 1
            
            topErrors.value = Object.entries(data.topErrorTypes).map(([key, value]) => ({
                name: key,
                count: value,
                percent: maxVal > 0 ? Math.round(value / maxVal * 100) : 0
            }))
        } else {
            topErrors.value = []
        }
    } catch (e) {
        console.error('Failed to load dashboard stats', e)
    } finally {
        loading.value = false
    }
}

const handleTimeRangeChange = () => {
    loadData()
}

onMounted(() => {
    loadData()
})

// --- 辅助方法 (Helpers) ---

/**
 * 根据索引获取错误进度条颜色
 * @param {Number} index 索引
 * @returns {String} 颜色值
 */
const getErrorColor = (index) => {
    // 前三名使用警示色，后续使用灰色
    const colors = ['#f56c6c', '#e6a23c', '#e6a23c', '#909399', '#909399']
    return colors[index] || '#909399'
}
</script>

<style scoped lang="scss">
.dashboard-container {
    padding: 0;
}

.page-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    
    h2 {
        margin: 0;
        font-size: 20px;
        font-weight: 600;
    }
}

.kpi-card {
    height: 100%; /* 确保卡片高度一致 */
    
    .card-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
    }
    
    .kpi-value {
        font-size: 28px;
        font-weight: bold;
        margin: 10px 0;
        color: #303133;
    }
    
    .kpi-trend {
        font-size: 13px;
        color: #909399;
        display: flex;
        align-items: center;
        gap: 5px;
    }
}

.action-bar {
    display: flex;
    justify-content: flex-end;
}

.chart-card {
    height: 380px;
    
    .chart-placeholder {
        height: 300px;
        width: 100%;
        
        .simple-bar-chart {
            display: flex;
            align-items: flex-end;
            justify-content: space-around;
            height: 200px;
            width: 100%;
            padding-bottom: 20px;
            border-bottom: 1px solid #eee;
            
            .bar-item {
                display: flex;
                flex-direction: column;
                align-items: center;
                width: 40px;
                height: 100%;
                justify-content: flex-end;
                cursor: pointer; /* indicate hoverable */
                
                .bar-track-wrapper {
                    width: 100%;
                    height: 100%;
                    display: flex;
                    flex-direction: column;
                    justify-content: flex-end;
                    align-items: center;
                    position: relative;
                }

                .bar-value-label {
                    font-size: 12px;
                    color: #606266;
                    margin-bottom: 4px;
                    font-weight: bold;
                }

                .bar-track {
                    width: 16px; /* Slightly wider */
                    /* height set by inline style */
                    display: flex;
                    flex-direction: column; /* Stack failed on top of success */
                    background-color: #f5f7fa; /* bg for empty part if any, usually covered */
                    border-radius: 4px;
                    overflow: hidden;
                }
                
                .bar-segment {
                    width: 100%;
                    transition: height 0.5s ease;
                }

                .bar-segment.success {
                    background-color: #67c23a;
                }
                
                .bar-segment.failed {
                    background-color: #f56c6c;
                }
                
                .bar-label {
                    margin-top: 10px;
                    font-size: 12px;
                    color: #909399;
                }
                
                &:hover {
                    .bar-label { color: #303133; font-weight: 500; }
                    .bar-track { opacity: 0.9; }
                }
            }
        }
    }
}

.error-list {
    height: 320px; /* 固定高度 */
    overflow-y: auto; /* 超出滚动 */
    padding-right: 10px; /* 避免滚动条遮挡 */
    
    .error-item {
        margin-bottom: 20px;
        
        .error-info {
            display: flex;
            justify-content: space-between;
            margin-bottom: 5px;
            font-size: 14px;
            
            .error-name {
                color: #606266;
            }
            
            .error-count {
                font-weight: bold;
                color: #303133;
            }
        }
    }
}

.text-success { color: #67c23a; }
.text-danger { color: #f56c6c; }
.flex-center { display: flex; align-items: center; justify-content: center; }
.column { flex-direction: column; }
.mart-10 { margin-top: 10px; }
.chart-legend { font-size: 12px; color: #606266; display: flex; align-items: center; gap: 5px; }
.legend-item {
    display: flex;
    align-items: center;
    margin-right: 15px;
    font-size: 12px;
    color: #606266;
    
    .dot {
        width: 8px;
        height: 8px;
        border-radius: 50%;
        margin-right: 5px;
        
        &.success { background-color: #67c23a; }
        &.failed { background-color: #f56c6c; }
    }
}
</style>
