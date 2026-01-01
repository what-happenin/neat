<template>
    <div class="step-layout-container">
        <!-- 步骤统一骨架：主内容区 -->
        <div class="step-content result-content-override">
            <div class="result-module-centered">
                <!-- 成功状态图标 -->
                <div class="success-icon-area">
                    <el-icon class="icon-success"><CircleCheckFilled /></el-icon>
                    <h2 class="result-title">数据整理完成</h2>
                    <p class="result-desc">您的数据已成功整理并生成标准格式，请下载确认。</p>
                </div>

                <!-- 统计卡片 -->
                <div class="result-stats" v-if="data">
                    <div class="stat-item success">
                        <div class="value">{{ data.success }}</div>
                        <div class="label">成功提取</div>
                    </div>
                    <div class="stat-divider"></div>
                    <div class="stat-item error">
                        <div class="value">{{ data.failed }}</div>
                        <div class="label">提取失败</div>
                    </div>
                    <div class="stat-divider"></div>
                    <div class="stat-item total">
                        <div class="value">{{ data.total }}</div>
                        <div class="label">总条目</div>
                    </div>
                </div>

                <!-- 核心操作区 -->
                <div class="main-actions">
                    <el-button type="primary" size="large" class="download-btn" @click="handleDownload">
                        <el-icon class="el-icon--left"><Download /></el-icon>
                        下载整理结果 (Excel)
                    </el-button>
                    
                    <div class="secondary-actions">
                        <el-button link type="primary" @click="showPreview = true">预览整理结果 >></el-button>
                    </div>
                </div>
            </div>
        </div>

        <!-- 步骤统一骨架：底部操作区 -->
        <div class="step-footer">
            <el-button @click="$emit('retry')">整理其他文件</el-button>
        </div>

        <!-- 数据预览弹窗 -->
        <el-dialog
            v-model="showPreview"
            title="数据整理结果预览"
            width="80%"
            top="5vh"
            class="preview-dialog"
            destroy-on-close
        >
            <div class="preview-table-container" v-if="data && data.rows">
                <div class="table-header-toolbar">
                    <el-radio-group v-model="filterStatus" size="small" @change="handleFilterChange">
                        <el-radio-button :label="-1">全部</el-radio-button>
                        <el-radio-button :label="2">成功</el-radio-button>
                        <el-radio-button :label="3">失败</el-radio-button>
                    </el-radio-group>
                </div>
                <el-table :data="data.rows" border stripe height="600px" style="width: 100%" class="custom-table">
                    <el-table-column 
                        v-for="col in data.columns" 
                        :key="col.prop" 
                        :prop="col.prop" 
                        :label="col.label" 
                        min-width="180" 
                        show-overflow-tooltip 
                    />
                </el-table>
                <div class="pagination-bar">
                    <el-pagination
                        v-model:current-page="currentPage"
                        v-model:page-size="pageSize"
                        :total="data.pagedTotal || data.total"
                        layout="total, prev, pager, next, sizes"
                        @current-change="handlePageChange"
                        @size-change="handlePageChange"
                    />
                </div>
            </div>
        </el-dialog>
    </div>
</template>

<script setup>
import { ref, watch } from 'vue'
import { CircleCheckFilled, Download } from '@element-plus/icons-vue'

const props = defineProps({
    data: Object
})

const emit = defineEmits(['download', 'retry', 'refresh'])

const showPreview = ref(false)
const filterStatus = ref(-1)
const currentPage = ref(1)
const pageSize = ref(20)

watch(() => props.data, (newVal) => {
    if (newVal) {
        if (newVal.pageIndex) currentPage.value = newVal.pageIndex
        if (newVal.pageSize) pageSize.value = newVal.pageSize
        if (newVal.status !== undefined) filterStatus.value = newVal.status
    }
}, { immediate: true })

const handleFilterChange = () => {
    currentPage.value = 1
    emitRefresh()
}

const handlePageChange = () => {
    emitRefresh()
}

const emitRefresh = () => {
    emit('refresh', {
        pageIndex: currentPage.value,
        pageSize: pageSize.value,
        status: filterStatus.value
    })
}

const handleDownload = () => {
    emit('download')
}
</script>

<style scoped lang="scss">
.step-layout-container {
    .step-content.result-content-override {
        display: flex;
        justify-content: center;
        align-items: center;
        padding: 40px 20px;
        min-height: 400px;
    }
}

.result-module-centered {
    display: flex;
    flex-direction: column;
    align-items: center;
    text-align: center;
    max-width: 600px;
    width: 100%;

    .success-icon-area {
        margin-bottom: 40px;
        .icon-success {
            font-size: 64px;
            color: #67c23a;
            margin-bottom: 20px;
        }
        .result-title {
            font-size: 24px;
            color: #303133;
            margin: 0 0 10px 0;
        }
        .result-desc {
            font-size: 14px;
            color: #909399;
            margin: 0;
        }
    }

    .result-stats {
        display: flex;
        justify-content: space-around;
        align-items: center;
        background: #f8f9fa;
        border-radius: 12px;
        padding: 24px;
        width: 100%;
        margin-bottom: 40px;
        border: 1px solid #ebeef5;

        .stat-item {
            flex: 1;
            display: flex;
            flex-direction: column;
            gap: 8px;

            .value {
                font-size: 32px;
                font-weight: bold;
                line-height: 1;
            }
            .label {
                font-size: 13px;
                color: #909399;
            }

            &.success .value { color: #67c23a; }
            &.error .value { color: #f56c6c; }
            &.total .value { color: #303133; }
        }

        .stat-divider {
            width: 1px;
            height: 40px;
            background: #e4e7ed;
            margin: 0 10px;
        }
    }

    .main-actions {
        display: flex;
        flex-direction: column;
        align-items: center;
        gap: 16px;
        width: 100%;

        .download-btn {
            width: 240px;
            height: 48px;
            font-size: 16px;
        }

        .secondary-actions {
            margin-top: 10px;
        }
    }
}

.preview-table-container {
    display: flex;
    flex-direction: column;
    height: 100%;

    .table-header-toolbar {
        padding: 10px 0;
        display: flex;
        justify-content: flex-end;
    }

    .pagination-bar {
        padding: 15px 0 0;
        display: flex;
        justify-content: flex-end;
    }
}
</style>
