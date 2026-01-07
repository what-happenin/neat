<template>
    <!-- 顶部搜索面板 -->
    <ListSearchPanel
        title="我的任务列表"
        subtitle="管理您的数据精炼任务历史记录，任务结果保留 30 天。"
    >
        
        <!-- 筛选条件 -->
        <el-input 
            v-model="searchKeyword" 
            placeholder="搜索任务ID或模板名称" 
            style="width: 240px;"
            clearable
            @clear="fetchData"
            @keyup.enter="fetchData"
        >
            <template #prefix><el-icon><Search /></el-icon></template>
        </el-input>

        <el-button type="primary" @click="fetchData">查询</el-button>
        
        <!-- 右侧操作 -->
        <template #actions>
            <el-button type="primary" :title="'新建任务'" @click="navigateTo('/account/refine/create')">
                <el-icon class="el-icon--left"><Plus /></el-icon>
                新建任务
            </el-button>
            <el-button :title="'刷新'" @click="fetchData">
                <el-icon><Refresh /></el-icon>
            </el-button>
        </template>
    </ListSearchPanel>
    
    <!-- PC端表格 -->
    <div class="hidden-xs-only">
        <PageTable
            class="mart-20"
            :data="listData"
            :loading="loading"
            :pagination="{ currentPage: currentPage, pageSize: pageSize, total: total }"
            @page-change="handlePageChange"
        >
            <el-table-column prop="id" label="任务ID" width="100"></el-table-column>
            <el-table-column prop="templateName" label="使用模板" min-width="150">
                <template #default="{ row }">
                    {{ row.templateName || '智能推断 (系统)' }}
                </template>
            </el-table-column>
            <el-table-column prop="fileCount" label="文件数" width="100" align="center"></el-table-column>
            <el-table-column prop="status" label="状态" width="120">
                <template #default="{ row }">
                    <el-tag :type="getStatusType(row.status)">{{ getStatusText(row.status) }}</el-tag>
                </template>
            </el-table-column>
            <el-table-column prop="createTime" label="创建时间" width="180"></el-table-column>
            <el-table-column label="操作" width="140" fixed="right">
                <template #default="{ row }">
                    <el-button link type="primary" size="small" :title="'查看'" @click="handleView(row)">
                        <el-icon><View /></el-icon>
                    </el-button>
                    <el-button link type="warning" size="small"  :title="'统计分析'" @click="handleStats(row)">
                        <el-icon><DataAnalysis /></el-icon>
                    </el-button>
                    <el-button link type="primary" size="small"  :title="'下载'" @click="handleDownload(row)">
                        <el-icon><Download /></el-icon>
                    </el-button>
                    <el-button link type="danger" size="small" :title="'删除'" @click="handleDelete(row)">
                        <el-icon><Delete /></el-icon>
                    </el-button>
                </template>
            </el-table-column>
            <template #empty>
                <el-empty description="暂无精炼任务" />
            </template>
        </PageTable>
    </div>

    <!-- 移动端适配 (卡片视图) -->
    <div class="mobile-data-list hidden-sm-and-up mart-20">
        <account-mobile-data-card v-for="(item, index) in listData" :key="item.id || index" :header="`#${item.id}`">
            <template #header-right>
                <el-tag size="small" :type="getStatusType(item.status)">{{ getStatusText(item.status) }}</el-tag>
            </template>
            
            <div class="info-row">
                <span class="label">使用模板</span>
                <span class="value">{{ item.templateName || '智能推断 (系统)' }}</span>
            </div>
            <div class="info-row">
                <span class="label">文件数量</span>
                <span class="value">{{ item.fileCount }}</span>
            </div>
            <div class="info-row">
                <span class="label">创建时间</span>
                <span class="value">{{ item.createTime }}</span>
            </div>

            <template #footer>
                <el-button size="small" type="primary" plain :icon="View" @click="handleView(item)">查看</el-button>
                <el-button size="small" type="warning" plain :icon="DataAnalysis" v-if="item.status === 'completed' || item.status === 'failed'" @click="handleStats(item)">统计</el-button>
                <el-button size="small" type="success" plain :icon="Download" v-if="item.status === 'completed'" @click="handleDownload(item)">下载</el-button>
                <el-button size="small" type="danger" plain :icon="Delete" @click="handleDelete(item)">删除</el-button>
            </template>
        </account-mobile-data-card>
        <el-empty v-if="!loading && listData.length === 0" description="暂无精炼任务" />
        
        <!-- 移动端分页 -->
        <div class="pager-box mart-20" v-if="listData.length > 0">
            <el-pagination 
                small 
                background
                layout="prev, pager, next" 
                :total="total"
                :page-size="pageSize"
                :current-page="currentPage"
                @current-change="handlePageChange"
            />
        </div>
    </div>

    <!-- 统计抽屉 -->
    <el-drawer v-model="showStatsDrawer" title="任务统计分析" size="500px">
        <TaskStatsPanel v-if="currentStats" :data="currentStats" />
    </el-drawer>

    <!-- 详情弹窗 -->
    <TaskDetailsDialog v-model="showDetailsDialog" :task-id="currentTaskId" />
</template>

<script setup>
/**
 * 任务列表组件 (Task List Component)
 * 
 * 功能描述：
 * 1. 展示用户的精炼任务历史记录。
 * 2. 提供搜索（ID/模板名）和状态筛选功能。
 * 3. 支持查看详情、统计分析、下载结果和删除任务。
 * 
 * 维护说明：
 * - 列表数据通过 fetchData 方法获取，支持分页和筛选。
 * - 统计分析功能复用了 TaskStatsPanel 组件，以抽屉形式展示。
 * - 状态映射逻辑集中在 getStatusType 和 getStatusText 方法中。
 */

// Imports
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Refresh, DataLine, Search, View, Download, Delete, DataAnalysis } from '@element-plus/icons-vue'
import TaskStatsPanel from './TaskStatsPanel.vue'
import TaskDetailsDialog from './TaskDetailsDialog.vue'
import ListSearchPanel from '@/components/common/ListSearchPanel.vue'
import PageTable from '@/components/common/PageTable.vue'
import { getRefineTaskList, getRefineTaskStatistics, deleteRefineTask, downloadRefineTaskResult } from '@/api/smart-refine.js'

// --- 状态定义 (State) ---

// 页面加载状态
const loading = ref(false)
// 列表数据
const listData = ref([])
// 分页总数
const total = ref(0)
// 当前页码
const currentPage = ref(1)
// 每页条数
const pageSize = ref(10)

// 筛选条件
const searchKeyword = ref('') // 搜索关键词
const filterStatus = ref('')  // 状态筛选

// 统计抽屉控制
const showStatsDrawer = ref(false)
const currentStats = ref(null)

// 详情弹窗控制
const showDetailsDialog = ref(false)
const currentTaskId = ref(null)

// --- 方法定义 (Methods) ---

/**
 * 打开统计分析面板
 * @param {Object} row 任务行数据
 */
const handleStats = async (row) => {
    try {
        currentStats.value = null // Reset
        showStatsDrawer.value = true
        
        const res = await getRefineTaskStatistics(row.id)
        let data = null
        if (res && res.data) {
             data = res.data
        } else if (res && res.success !== undefined) {
             // If response is the body itself
             data = res
        }

        if (data) {
            // Transform backend data to component props format
            // Backend: { success, failed, total, errorDistribution: [{ type, count }] }
            const distribution = (data.errorDistribution || []).map(item => ({
                type: item.type || '未知错误',
                count: item.count,
                percent: data.failed > 0 ? Math.round((item.count / data.failed) * 100) : 0
            }))

            currentStats.value = {
                success: data.success,
                failed: data.failed,
                total: data.total,
                errorDistribution: distribution
            }
        }
    } catch (error) {
        console.error(error)
        ElMessage.error('获取统计数据失败')
    }
}

/**
 * 获取状态对应的 Element Plus 标签类型
 * @param {String} status 任务状态
 * @returns {String} 标签类型 (info/primary/success/danger)
 */
const getStatusType = (status) => {
    // 兼容数字和字符串
    const map = {
        0: 'info',      // Pending
        1: 'primary',   // Running
        2: 'success',   // Succeeded
        3: 'danger',    // Failed
        4: 'warning',   // PartiallySucceeded
        5: 'info',      // Canceled
        'pending': 'info',
        'processing': 'primary',
        'completed': 'success',
        'failed': 'danger'
    }
    return map[status] || 'info'
}

/**
 * 获取状态对应的中文文本
 * @param {String|Number} status 任务状态
 * @returns {String} 中文状态描述
 */
const getStatusText = (status) => {
    const map = {
        0: '等待中',
        1: '处理中',
        2: '已完成',
        3: '失败',
        4: '部分成功',
        5: '已取消',
        'pending': '等待中',
        'processing': '处理中',
        'completed': '已完成',
        'failed': '失败'
    }
    return map[status] || status
}

/**
 * 获取列表数据
 * 包含搜索和筛选逻辑
 */
const fetchData = async () => {
    loading.value = true
    try {
        const params = {
            pageIndex: currentPage.value,
            pageSize: pageSize.value,
            keyword: searchKeyword.value,
            status: filterStatus.value || null
        }
        
        const res = await getRefineTaskList(params)
        if (res && res.data) {
            listData.value = res.data.items || []
            total.value = res.data.totalCount || 0
        } else if (res && res.items) {
             // Fallback if useHttp returns body directly
            listData.value = res.items || []
            total.value = res.totalCount || 0
        }
    } catch (error) {
        console.error(error)
        // ElMessage.error('获取任务列表失败') // 避免首次加载失败报错干扰
    } finally {
        loading.value = false
    }
}

const handleView = (row) => {
    currentTaskId.value = row.id
    showDetailsDialog.value = true
}

const handleDownload = async (row) => {
    try {
        ElMessage.info('正在准备下载...')
        // 调用下载接口 (需要 verify useHttp 支持 responseType: 'blob')
        // 注意：downloadRefineTaskResult 在 api/smart-refine.js 中定义
        // 且 useHttp 必须配置 responseType: 'blob'
        const res = await downloadRefineTaskResult(row.id)
        
        // 检查响应是否有效
        if (!res || !res.data) {
             throw new Error('下载响应为空')
        }

        const blob = res.data
        const url = window.URL.createObjectURL(new Blob([blob]))
        const link = document.createElement('a')
        link.href = url
        
        // 尝试生成文件名 (由于 useHttp 可能未暴露 headers，这里使用默认格式)
        const fileName = `任务结果_${row.id}_${new Date().getTime()}.xlsx`
        
        link.setAttribute('download', fileName)
        document.body.appendChild(link)
        link.click()
        document.body.removeChild(link)
        window.URL.revokeObjectURL(url)
        
        ElMessage.success('下载已开始')
    } catch (e) {
        console.error(e)
        ElMessage.error('下载失败: ' + (e.message || '未知错误'))
    }
}

const handleDelete = (row) => {
    ElMessageBox.confirm('确定要删除该任务吗？', '提示', {
        type: 'warning',
        confirmButtonText: '删除',
        cancelButtonText: '取消'
    }).then(async () => {
        try {
            await deleteRefineTask(row.id)
            ElMessage.success('删除成功')
            // 移除本地数据
            fetchData()
        } catch (e) {
            console.error(e)
        }
    })
}

const handlePageChange = (page) => {
    currentPage.value = page
    fetchData()
}

onMounted(() => {
    fetchData()
})
</script>

<style scoped>
.flex-center-y {
    display: flex;
    align-items: center;
}
.pages {
    padding: 20px;
    display: flex;
    justify-content: center;
}

.search-input {
    width: 240px;
}

/* Mobile Adaptation */
@media (max-width: 768px) {
    .filter-item {
        width: 100% !important; /* Force full width on mobile */
    }
    
    .search-input {
        width: 100% !important;
    }
    
    .filter-btn {
        width: 100%;
        margin-left: 0 !important; 
    }
}
</style>
