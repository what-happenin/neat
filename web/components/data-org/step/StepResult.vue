<template>
    <div class="step-layout-container">
        <!-- 步骤统一骨架：主内容区 -->
        <div class="step-content result-content-override">
            <div class="result-module">
                <!-- 统计卡片 -->
                <div class="result-stats" v-if="data">
                    <el-row :gutter="20">
                        <el-col :span="8">
                            <div class="stat-card success-bg">
                                <div class="label">成功提取</div>
                                <div class="value success-text">{{ data.success }}</div>
                            </div>
                        </el-col>
                        <el-col :span="8">
                            <div class="stat-card error-bg">
                                <div class="label">提取失败</div>
                                <div class="value error-text">{{ data.failed }}</div>
                            </div>
                        </el-col>
                        <el-col :span="8">
                            <div class="stat-card">
                                <div class="label">总条目</div>
                                <div class="value">{{ data.total }}</div>
                            </div>
                        </el-col>
                    </el-row>
                </div>

                <!-- 预览表格：内部滚动核心区域 -->
                <div class="preview-table-container" v-if="data && data.rows">
                    <div class="table-header-title">数据预览</div>
                    <el-table :data="data.rows" border stripe height="100%" style="width: 100%" class="custom-table">
                        <el-table-column v-for="col in data.columns" :key="col.prop" :prop="col.prop" :label="col.label" />
                    </el-table>
                </div>
            </div>
        </div>

        <!-- 步骤统一骨架：底部操作区 -->
        <div class="step-footer">
            <el-button @click="$emit('retry')">整理其他文件</el-button>
            <el-button type="primary" @click="$emit('download')">下载结果 (Excel)</el-button>
        </div>
    </div>
</template>

<script setup>
defineProps({
    data: Object
})

defineEmits(['download', 'retry'])
</script>

<style scoped lang="scss">
// 通用样式已抽离，此处覆盖特定需求
.step-layout-container {
    // 覆盖默认 content 样式以支持表格内部滚动
    .step-content.result-content-override {
        display: flex;
        flex-direction: column;
        overflow: hidden; // 禁用外部滚动，交由内部表格
        padding: 0 20px;
    }
}

.result-module {
    height: 100%;
    display: flex;
    flex-direction: column;

    .result-stats {
        margin-bottom: 20px;
        margin-top: 20px;
        flex-shrink: 0;

        .stat-card {
            background: #f8f9fa;
            border-radius: 8px;
            padding: 15px;
            text-align: center;
            border: 1px solid #ebeef5;

            .label {
                font-size: 13px;
                color: #909399;
                margin-bottom: 5px;
            }

            .value {
                font-size: 24px;
                font-weight: 600;
                color: #303133;
            }

            &.success-bg {
                background: #f0f9eb;
                border-color: #e1f3d8;
            }

            &.error-bg {
                background: #fef0f0;
                border-color: #fde2e2;
            }

            .success-text {
                color: #67c23a;
            }

            .error-text {
                color: #f56c6c;
            }
        }
    }

    .preview-table-container {
        flex: 1;
        display: flex;
        flex-direction: column;
        overflow: hidden;
        border: 1px solid #ebeef5;
        border-radius: 8px;

        .table-header-title {
            padding: 10px 15px;
            background: #f5f7fa;
            border-bottom: 1px solid #ebeef5;
            font-weight: 600;
            font-size: 14px;
            color: #606266;
        }

        .custom-table {
            flex: 1;
        }
    }
}
</style>
