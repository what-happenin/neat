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

        <el-select v-model="filterStatus" placeholder="任务状态" style="width: 140px;" clearable @change="fetchData">
            <el-option label="全部状态" value="" />
            <el-option label="处理中" value="processing" />
            <el-option label="已完成" value="completed" />
            <el-option label="失败" value="failed" />
        </el-select>

        <el-button type="primary" @click="fetchData">查询</el-button>
        
        <!-- 右侧操作 -->
        <template #actions>
            <el-button type="primary" :title="'新建任务'" @click="navigateTo('/account/refine/create')">
                <el-icon><Plus /></el-icon>
            </el-button>
            <el-button :title="'刷新'" @click="fetchData">
                <el-icon><Refresh /></el-icon>
            </el-button>
        </template>
    </ListSearchPanel>
    
	<div class="radius-box hidden">
        <!-- 骨架屏 -->
		<el-skeleton :loading="loading" animated>
			<template #template>
				<div class="pad-20">
					<el-skeleton-item variant="p" style="width: 100%; margin-bottom: 10px;" />
                    <el-skeleton-item variant="p" style="width: 100%; margin-bottom: 10px;" />
                    <el-skeleton-item variant="p" style="width: 100%; margin-bottom: 10px;" />
                    <el-skeleton-item variant="p" style="width: 80%" />
				</div>
			</template>
            
            <!-- 表格 -->
            <template #default>
                <div class="table-responsive-wrapper hidden-xs-only">
                    <PageTable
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
                                <el-button link type="warning" size="small" v-if="row.status === 'completed' || row.status === 'failed'" :title="'统计分析'" @click="handleStats(row)">
                                    <el-icon><DataAnalysis /></el-icon>
                                </el-button>
                                <el-button link type="primary" size="small" v-if="row.status === 'completed'" :title="'下载'" @click="handleDownload(row)">
                                    <el-icon><Download /></el-icon>
                                </el-button>
                                <el-button link type="danger" size="small" :title="'删除'" @click="handleDelete(row)">
                                    <el-icon><Delete /></el-icon>
                                </el-button>
                            </template>
                        </el-table-column>
                    </PageTable>
                </div>

                <!-- 移动端适配 (简单列表) -->
                <div class="hidden-sm-and-up pad-20">
                    <div v-for="item in listData" :key="item.id" class="marb-20" style="border-bottom: 1px solid #eee; padding-bottom: 15px;">
                        <div style="display: flex; justify-content: space-between; margin-bottom: 8px;">
                            <span style="font-weight: bold;">#{{ item.id }}</span>
                            <el-tag size="small" :type="getStatusType(item.status)">{{ getStatusText(item.status) }}</el-tag>
                        </div>
                        <div style="font-size: 14px; color: #666; margin-bottom: 5px;">模板: {{ item.templateName || '智能推断' }}</div>
                        <div style="font-size: 14px; color: #999;">时间: {{ item.createTime }}</div>
                        <div class="t-right mart-10">
                            <el-button link type="warning" size="small" :title="'统计分析'" @click="handleStats(item)">
                                <el-icon><DataAnalysis /></el-icon>
                            </el-button>
                        </div>
                    </div>
                </div>
                
                
                
                <!-- 空状态 -->
                <el-empty v-if="!loading && listData.length === 0" description="暂无精炼任务" />
            </template>
		</el-skeleton>

        <!-- 统计抽屉 -->
        <el-drawer v-model="showStatsDrawer" title="任务统计分析" size="500px">
            <TaskStatsPanel v-if="currentStats" :data="currentStats" />
        </el-drawer>
	</div>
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
import ListSearchPanel from '@/components/common/ListSearchPanel.vue'
import PageTable from '@/components/common/PageTable.vue'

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

// --- 方法定义 (Methods) ---

/**
 * 打开统计分析面板
 * @param {Object} row 任务行数据
 */
const handleStats = (row) => {
    // 模拟获取统计数据
    // 实际开发时应调用 API: await getTaskStats(row.id)
    const total = Math.floor(Math.random() * 500) + 50
    const failed = Math.floor(Math.random() * 20)
    
    currentStats.value = {
        total: total,
        success: total - failed,
        failed: failed,
        // 如果有失败数据，生成模拟的错误分布
        errorDistribution: failed > 0 ? [
            { type: '必填项缺失', count: Math.ceil(failed * 0.6), percent: 60 },
            { type: '格式不正确', count: Math.floor(failed * 0.4), percent: 40 }
        ] : []
    }
    showStatsDrawer.value = true
}

/**
 * 获取状态对应的 Element Plus 标签类型
 * @param {String} status 任务状态
 * @returns {String} 标签类型 (info/primary/success/danger)
 */
const getStatusType = (status) => {
    const map = {
        'pending': 'info',      // 等待中 - 灰色
        'processing': 'primary',// 处理中 - 蓝色
        'completed': 'success', // 完成 - 绿色
        'failed': 'danger'      // 失败 - 红色
    }
    return map[status] || 'info'
}

/**
 * 获取状态对应的中文文本
 * @param {String} status 任务状态
 * @returns {String} 中文状态描述
 */
const getStatusText = (status) => {
    const map = {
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
        // TODO: 对接后端接口 GET /api/data-org/refine/tasks/history
        // 参数: page=currentPage.value, pageSize=pageSize.value, keyword=searchKeyword.value, status=filterStatus.value
        
        // 模拟网络延迟
        await new Promise(r => setTimeout(r, 500))
        
        // Mock data (模拟数据)
        let mockList = [
            { id: 1001, templateName: '通用简历提取', fileCount: 5, status: 'completed', createTime: '2025-01-05 10:00:00' },
            { id: 1002, templateName: '合同关键信息', fileCount: 1, status: 'processing', createTime: '2025-01-06 09:30:00' },
            { id: 1003, templateName: '', fileCount: 12, status: 'failed', createTime: '2025-01-06 14:20:00' },
            { id: 1004, templateName: '采购订单识别', fileCount: 3, status: 'completed', createTime: '2025-01-04 11:00:00' },
            { id: 1005, templateName: '发票验真', fileCount: 20, status: 'pending', createTime: '2025-01-06 15:00:00' }
        ]

        // 前端模拟筛选逻辑 (实际应由后端处理)
        if (searchKeyword.value) {
            const kw = searchKeyword.value.toLowerCase()
            mockList = mockList.filter(item => 
                item.id.toString().includes(kw) || 
                (item.templateName && item.templateName.toLowerCase().includes(kw))
            )
        }

        if (filterStatus.value) {
            mockList = mockList.filter(item => item.status === filterStatus.value)
        }

        listData.value = mockList
        total.value = mockList.length
    } finally {
        loading.value = false
    }
}

const handleView = (row) => {
    ElMessage.info('查看详情功能开发中')
}

const handleDownload = (row) => {
    ElMessage.success('开始下载结果...')
}

const handleDelete = (row) => {
    ElMessageBox.confirm('确定要删除该任务吗？', '提示', {
        type: 'warning',
        confirmButtonText: '删除',
        cancelButtonText: '取消'
    }).then(() => {
        // TODO: 对接后端接口 DELETE
        ElMessage.success('删除成功')
        // 移除本地数据
        fetchData()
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
</style>
