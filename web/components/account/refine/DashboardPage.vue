<template>
    <div class="dashboard-container">
        <div class="page-header">
            <h2>数据精炼概览</h2>
            <div class="filters">
                <el-radio-group v-model="timeRange" size="small">
                    <el-radio-button label="7days">近7天</el-radio-button>
                    <el-radio-button label="30days">近30天</el-radio-button>
                </el-radio-group>
            </div>
        </div>

        <!-- KPI Cards -->
        <el-row :gutter="20" class="mart-20">
            <el-col :span="6">
                <el-card shadow="hover" class="kpi-card">
                    <template #header>
                        <div class="card-header">
                            <span>总任务数</span>
                            <el-tag size="small" type="info">Total</el-tag>
                        </div>
                    </template>
                    <div class="kpi-value">128</div>
                    <div class="kpi-trend">
                        <span class="text-success"><el-icon><Top /></el-icon> 12%</span> 同比上周
                    </div>
                </el-card>
            </el-col>
            <el-col :span="6">
                <el-card shadow="hover" class="kpi-card">
                    <template #header>
                        <div class="card-header">
                            <span>平均成功率</span>
                            <el-tag size="small" type="success">Rate</el-tag>
                        </div>
                    </template>
                    <div class="kpi-value">94.5%</div>
                    <div class="kpi-trend">
                        <el-progress :percentage="94.5" :show-text="false" status="success" />
                    </div>
                </el-card>
            </el-col>
            <el-col :span="6">
                <el-card shadow="hover" class="kpi-card">
                    <template #header>
                        <div class="card-header">
                            <span>平均耗时</span>
                            <el-tag size="small" type="warning">Time</el-tag>
                        </div>
                    </template>
                    <div class="kpi-value">45s</div>
                    <div class="kpi-trend">
                        <span class="text-danger"><el-icon><Top /></el-icon> 5s</span> 较昨日
                    </div>
                </el-card>
            </el-col>
            <el-col :span="6">
                <el-card shadow="hover" class="kpi-card">
                    <template #header>
                        <div class="card-header">
                            <span>节省人工</span>
                            <el-tag size="small" type="primary">Save</el-tag>
                        </div>
                    </template>
                    <div class="kpi-value">~32h</div>
                    <div class="kpi-trend">
                        <span class="text-success">累计节省时间</span>
                    </div>
                </el-card>
            </el-col>
        </el-row>

        <!-- Charts Area -->
        <el-row :gutter="20" class="mart-20">
            <!-- Left: Trend & Distribution -->
            <el-col :span="16">
                <el-card shadow="never" class="chart-card">
                    <template #header>
                        <div class="card-header">
                            <span>任务趋势与分布</span>
                        </div>
                    </template>
                    <div class="chart-placeholder flex-center column">
                        <!-- Mock Trend Chart using CSS -->
                        <div class="simple-bar-chart">
                            <div class="bar-item" v-for="(item, index) in trendData" :key="index">
                                <div class="bar-track">
                                    <div class="bar-fill" :style="{ height: item.value + '%' }"></div>
                                </div>
                                <div class="bar-label">{{ item.date }}</div>
                            </div>
                        </div>
                        <div class="chart-legend mart-10">
                            <span class="dot primary"></span> 任务量趋势
                        </div>
                    </div>
                </el-card>
            </el-col>

            <!-- Right: Top Errors -->
            <el-col :span="8">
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
                            <el-progress :percentage="err.percent" :color="getErrorColor(index)" />
                        </div>
                    </div>
                </el-card>
            </el-col>
        </el-row>

        <!-- Recent Tasks Link -->
        <div class="mart-20 t-right">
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
 * - 目前所有数据均为 Mock 数据，需对接后端统计 API。
 * - 图表使用 CSS 实现简易柱状图，如需复杂交互建议引入 ECharts 或 Chart.js。
 */

import { ref } from 'vue'
import { Top, ArrowRight } from '@element-plus/icons-vue'

// --- 状态定义 (State) ---

// 时间范围筛选
const timeRange = ref('7days')

// --- Mock Data (模拟数据 - 需替换为 API 调用) ---

// 任务趋势数据 (用于柱状图)
const trendData = [
    { date: '01-01', value: 30 },
    { date: '01-02', value: 45 },
    { date: '01-03', value: 25 },
    { date: '01-04', value: 60 },
    { date: '01-05', value: 80 },
    { date: '01-06', value: 55 },
    { date: '01-07', value: 70 },
]

// 常见错误类型数据 (Top 5)
const topErrors = [
    { name: '必填字段缺失', count: 45, percent: 70 },
    { name: '日期格式错误', count: 23, percent: 45 },
    { name: '金额包含非数字', count: 12, percent: 25 },
    { name: '模板不匹配', count: 8, percent: 15 },
    { name: '文件损坏', count: 2, percent: 5 },
]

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

.chart-card {
    height: 420px;
    
    .chart-placeholder {
        height: 250px;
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
                
                .bar-track {
                    width: 12px;
                    height: 100%;
                    display: flex;
                    align-items: flex-end;
                    background-color: #f5f7fa;
                    border-radius: 6px;
                    overflow: hidden;
                }
                
                .bar-fill {
                    width: 100%;
                    background-color: var(--primary-color);
                    transition: height 0.5s ease;
                }
                
                .bar-label {
                    margin-top: 10px;
                    font-size: 12px;
                    color: #909399;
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
.dot { width: 8px; height: 8px; border-radius: 50%; display: inline-block; }
.dot.primary { background-color: var(--primary-color); }
</style>
