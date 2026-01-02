<template>
    <el-config-provider :locale="zhCn">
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
                <el-button size="large" @click="$emit('retry')">继续整理</el-button>
            </div>

            <!-- 数据预览弹窗 -->
            <el-dialog
                v-model="showPreview"
                title="数据整理结果预览"
                width="85%"
                top="5vh"
                class="preview-dialog"
                destroy-on-close
            >
                <div class="preview-table-container" v-if="data && data.rows">
                    <div class="table-header-toolbar">
                        <el-radio-group v-model="filterStatus" size="default" @change="handleFilterChange">
                            <el-radio-button :label="-1">全部数据</el-radio-button>
                            <el-radio-button :label="2">仅看成功</el-radio-button>
                            <el-radio-button :label="3">仅看失败</el-radio-button>
                        </el-radio-group>
                    </div>
                    <el-table 
                        :data="data.rows" 
                        border 
                        stripe 
                        height="550px" 
                        style="width: 100%" 
                        class="custom-table"
                        size="small"
                        :header-cell-style="{ background: '#f5f7fa', color: '#606266' }"
                    >
                        <el-table-column 
                            v-for="col in data.columns" 
                            :key="col.prop" 
                            :prop="col.prop" 
                            :label="col.label" 
                            min-width="150" 
                            show-overflow-tooltip 
                        />
                    </el-table>
                    <div class="pagination-bar">
                        <el-pagination
                            v-model:current-page="currentPage"
                            v-model:page-size="pageSize"
                            :total="data.pagedTotal || data.total"
                            :page-sizes="[10, 20, 50, 100]"
                            layout="total, sizes, prev, pager, next, jumper"
                            background
                            @current-change="handlePageChange"
                            @size-change="handlePageChange"
                        />
                    </div>
                </div>
            </el-dialog>
        </div>
    </el-config-provider>
</template>

<script setup>
import { ref, watch } from 'vue'
import { CircleCheckFilled, Download } from '@element-plus/icons-vue'
import zhCn from 'element-plus/es/locale/lang/zh-cn'
import { ElConfigProvider } from 'element-plus'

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
        // 仅当后端返回了明确的分页信息时才更新，防止本地分页状态被重置
        if (newVal.pageIndex !== undefined) currentPage.value = newVal.pageIndex
        if (newVal.pageSize !== undefined) pageSize.value = newVal.pageSize
        if (newVal.status !== undefined) filterStatus.value = newVal.status
    }
}, { immediate: true })

const handleFilterChange = () => {
    currentPage.value = 1
    emitRefresh()
}

const handlePageChange = () => {
    // 确保在翻页时触发刷新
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
        padding: 40px 40px; // 增加左右内边距
        min-height: 500px;  // 增加最小高度
    }
}

.retry-btn {
    min-width: 140px;
    font-size: 16px;
}

.result-module-centered {
    display: flex;
    flex-direction: column;
    align-items: center;
    text-align: center;
    max-width: 800px; // 增加最大宽度，使布局更舒展
    width: 100%;

    .success-icon-area {
        margin-bottom: 50px;
        .icon-success {
            font-size: 72px; // 稍微调大图标
            color: #67c23a;
            margin-bottom: 24px;
        }
        .result-title {
            font-size: 26px;
            color: #303133;
            margin: 0 0 12px 0;
            font-weight: 600;
        }
        .result-desc {
            font-size: 15px;
            color: #606266;
            margin: 0;
        }
    }

    .result-stats {
        display: flex;
        justify-content: space-around;
        align-items: center;
        background: #fff; // 改为白色背景
        border-radius: 8px;
        padding: 30px;
        width: 100%;
        margin-bottom: 50px;
        border: 1px solid #ebeef5;
        box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.05); // 增加轻微阴影

        .stat-item {
            flex: 1;
            display: flex;
            flex-direction: column;
            gap: 10px;

            .value {
                font-size: 36px;
                font-weight: bold;
                line-height: 1;
                font-family: 'Helvetica Neue', Helvetica, 'PingFang SC', 'Hiragino Sans GB', 'Microsoft YaHei', '微软雅黑', Arial, sans-serif;
            }
            .label {
                font-size: 14px;
                color: #909399;
            }

            &.success .value { color: #67c23a; }
            &.error .value { color: #f56c6c; }
            &.total .value { color: #303133; }
        }

        .stat-divider {
            width: 1px;
            height: 50px;
            background: #ebeef5;
            margin: 0 20px;
        }
    }

    .main-actions {
        display: flex;
        flex-direction: column;
        align-items: center;
        gap: 20px;
        width: 100%;

        .download-btn {
            width: 280px;
            height: 52px;
            font-size: 18px;
            border-radius: 6px;
        }

        .secondary-actions {
            margin-top: 10px;
            .el-button {
                font-size: 15px;
            }
        }
    }
}

.preview-table-container {
    display: flex;
    flex-direction: column;
    height: 100%;
    padding: 0 20px; // 增加左右内边距

    .table-header-toolbar {
        padding: 15px 0;
        display: flex;
        justify-content: flex-end;
        border-bottom: 1px solid #ebeef5;
        margin-bottom: 15px;
    }

    .custom-table {
        border-radius: 4px;
        overflow: hidden;
    }

    .pagination-bar {
        padding: 20px 0;
        display: flex;
        justify-content: flex-end;
        background: #fff;
    }
}

:deep(.preview-dialog) {
    border-radius: 8px;
    overflow: hidden;
    
    .el-dialog__header {
        margin-right: 0;
        padding: 20px 24px;
        border-bottom: 1px solid #ebeef5;
    }
    
    .el-dialog__body {
        padding: 0 !important; // 重置默认 padding，由内部容器控制
        background: #fcfcfc;
    }
}

</style>
