<template>
    <div class="task-stats-panel">
        <!-- 基础统计卡片 -->
        <div class="stats-overview">
            <div class="stat-box success">
                <div class="label">成功条数</div>
                <div class="value">{{ data.success || 0 }}</div>
                <el-icon class="icon"><CircleCheckFilled /></el-icon>
            </div>
            <div class="stat-box error">
                <div class="label">失败条数</div>
                <div class="value">{{ data.failed || 0 }}</div>
                <el-icon class="icon"><CircleCloseFilled /></el-icon>
            </div>
            <div class="stat-box total">
                <div class="label">总条数</div>
                <div class="value">{{ data.total || 0 }}</div>
                <el-icon class="icon"><DataLine /></el-icon>
            </div>
        </div>

        <!-- 详细分析 (如果有错误) -->
        <div class="error-analysis mart-20" v-if="data.failed > 0">
            <h3>错误类型分布</h3>
            <div class="error-list">
                <div v-for="(err, index) in data.errorDistribution" :key="index" class="error-row">
                    <span>{{ err.type }}</span>
                    <el-progress :percentage="err.percent" :color="'#f56c6c'" style="width: 200px; margin: 0 10px;" />
                    <span>{{ err.count }}条</span>
                </div>
            </div>
        </div>
        
        <el-empty v-else description="完美！没有发现数据错误" class="mart-20" />
    </div>
</template>

<script setup>
/**
 * 任务统计面板组件 (Task Statistics Panel)
 * 
 * 功能描述：
 * 1. 展示单个精炼任务的执行结果统计（成功、失败、总数）。
 * 2. 如果存在失败数据，展示错误类型的分布情况。
 * 3. 采用卡片式布局和渐变色背景，提供直观的视觉反馈。
 * 
 * 维护说明：
 * - 这是一个纯展示组件 (Dumb Component)，数据由父组件通过 props 传入。
 * - 样式使用了 CSS 渐变，注意颜色搭配的一致性。
 */

import { CircleCheckFilled, CircleCloseFilled, DataLine } from '@element-plus/icons-vue'

// --- Props 定义 ---
defineProps({
    /**
     * 统计数据对象
     * 结构示例：
     * {
     *   success: 100, // 成功条数
     *   failed: 5,    // 失败条数
     *   total: 105,   // 总条数
     *   errorDistribution: [ // 错误分布数组
     *     { type: '必填缺失', count: 3, percent: 60 },
     *     { type: '格式错误', count: 2, percent: 40 }
     *   ]
     * }
     */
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
</script>

<style scoped lang="scss">
.stats-overview {
    display: flex;
    gap: 20px;
    
    .stat-box {
        flex: 1;
        padding: 20px;
        border-radius: 8px;
        position: relative;
        overflow: hidden;
        color: #fff;
        
        .label { font-size: 14px; opacity: 0.9; }
        .value { font-size: 32px; font-weight: bold; margin-top: 10px; }
        .icon { 
            position: absolute; 
            right: 10px; 
            bottom: 10px; 
            font-size: 40px; 
            opacity: 0.2; 
        }
        
        &.success { background: linear-gradient(135deg, #67c23a 0%, #85ce61 100%); }
        &.error { background: linear-gradient(135deg, #f56c6c 0%, #fd7e7e 100%); }
        &.total { background: linear-gradient(135deg, #409eff 0%, #79bbff 100%); }
    }
}

.error-analysis {
    h3 { margin-bottom: 15px; font-size: 16px; border-left: 4px solid #f56c6c; padding-left: 10px; }
    
    .error-row {
        display: flex;
        align-items: center;
        margin-bottom: 10px;
        font-size: 14px;
    }
}
</style>
