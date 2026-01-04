<template>
    <el-config-provider :locale="zhCn">
        <StepBaseLayout>
            <div class="step-result">
                <div class="step-result__module">
                    <!-- Success icon area -->
                    <div class="step-result__success-icon">
                        <el-icon class="icon-success"><CircleCheckFilled /></el-icon>
                        <h2 class="result-title">数据整理完成</h2>
                        <p class="result-desc">您的数据已成功整理并生成标准格式，请下载确认。</p>
                    </div>

                    <!-- Statistics (Optional) -->
                    <div class="step-result__stats" v-if="data">
                         <div class="stat-item">
                            <span class="value">{{ data.success || 0 }}</span>
                            <span class="label">成功条数</span>
                         </div>
                         <div class="stat-item">
                            <span class="value error">{{ data.failed || 0 }}</span>
                            <span class="label">失败条数</span>
                         </div>
                         <div class="stat-item">
                            <span class="value">{{ data.total || 0 }}</span>
                            <span class="label">总条数</span>
                         </div>
                    </div>
                </div>
            </div>

            <!-- 数据预览弹窗 -->
            <el-dialog
                v-model="showPreview"
                title="数据整理结果预览"
                width="85%"
                top="5vh"
                class="preview-dialog"
                destroy-on-close
                append-to-body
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

            <template #footer>
                <el-button @click="showPreview = true">预览结果</el-button>
                <el-button @click="$emit('retry')">返回首页</el-button>
                <el-button type="primary" size="large" @click="$emit('download')">下载结果文件</el-button>
            </template>
        </StepBaseLayout>
    </el-config-provider>
</template>

<script setup>
import StepBaseLayout from './StepBaseLayout.vue'
import { CircleCheckFilled } from '@element-plus/icons-vue'
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'
import { ref, watch } from 'vue'

const props = defineProps({
  data: Object
})

const emit = defineEmits(['download', 'retry', 'refresh'])

// 预览相关状态
const showPreview = ref(false)
const filterStatus = ref(-1)
const currentPage = ref(1)
const pageSize = ref(20)

// 监听 data 变化，更新分页信息（如果是外部刷新导致的数据变化）
watch(() => props.data, (newVal) => {
    if (newVal) {
        if (newVal.pageIndex) currentPage.value = newVal.pageIndex
        if (newVal.pageSize) pageSize.value = newVal.pageSize
        if (newVal.status !== undefined) filterStatus.value = newVal.status
    }
}, { immediate: true })

const handleFilterChange = () => {
    currentPage.value = 1 // 重置到第一页
    triggerRefresh()
}

const handlePageChange = () => {
    triggerRefresh()
}

const triggerRefresh = () => {
    emit('refresh', {
        pageIndex: currentPage.value,
        pageSize: pageSize.value,
        status: filterStatus.value
    })
}
</script>

<style scoped lang="scss">
// 样式已迁移至 assets/scss/_smart-refine.scss
.preview-table-container {
    .table-header-toolbar {
        margin-bottom: 15px;
    }
    .pagination-bar {
        margin-top: 15px;
        display: flex;
        justify-content: flex-end;
    }
}
</style>

<style scoped lang="scss">
// 样式已迁移至 assets/scss/_smart-refine.scss
</style>
