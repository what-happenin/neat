<template>
    <div class="template-manage-container">
        <!-- 顶部操作栏 -->
        <ListSearchPanel 
            title="我的模板库" 
            subtitle="管理您的自定义数据精炼模板，可用于新建精炼任务。"
        >
            <!-- 左侧筛选 -->
            <el-input 
                v-model="searchKeyword" 
                placeholder="模板名称/描述" 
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
                <el-button type="primary" @click="handleCreate">
                    <el-icon class="el-icon--left"><Plus /></el-icon>
                    新建模板
                </el-button>
            </template>
        </ListSearchPanel>

        <!-- 模板列表（通用分页表格封装） -->
        <div class="hidden-xs-only">
            <PageTable
                class="mart-20"
                :data="templateList"
                :loading="loading"
                :pagination="{ currentPage: currentPage, pageSize: pageSize, total: total }"
                @page-change="handlePageChange"
            >
                <el-table-column prop="name" label="模板名称" min-width="150">
                    <template #default="{ row }">
                        <span class="font-bold">{{ row.name }}</span>
                    </template>
                </el-table-column>
                <el-table-column prop="description" label="描述" min-width="200" show-overflow-tooltip></el-table-column>
                <el-table-column prop="fileName" label="文件名" min-width="220">
                    <template #default="{ row }">
                        <el-tag size="small" type="info"><el-icon class="mar-r-5"><Document /></el-icon>{{ row.fileName }}</el-tag>
                    </template>
                </el-table-column>
                <el-table-column prop="modifiedTime" label="修改时间" width="180"></el-table-column>
                <el-table-column label="操作" width="140" fixed="right">
                    <template #default="{ row }">
                        <el-button link type="primary" size="small" :title="'编辑'" @click="handleEdit(row)">
                            <el-icon><Edit /></el-icon>
                        </el-button>
                        <el-button link type="primary" size="small" :title="'下载'" @click="handleDownload(row)">
                            <el-icon><Download /></el-icon>
                        </el-button>
                        <el-button link type="danger" size="small" :title="'删除'" @click="handleDelete(row)">
                            <el-icon><Delete /></el-icon>
                        </el-button>
                    </template>
                </el-table-column>
                <template #empty>
                    <el-empty description="暂无自定义模板" />
                </template>
            </PageTable>
        </div>

        <!-- 移动端卡片视图 -->
        <div class="mobile-data-list hidden-sm-and-up mart-20">
            <account-mobile-data-card v-for="(item, index) in templateList" :key="index" :header="item.name">
                <template #header-right>
                    <el-tag size="small" type="info">{{ item.modifiedTime?.split(' ')[0] }}</el-tag>
                </template>
                
                <div class="info-row">
                    <span class="label">描述</span>
                    <span class="value">{{ item.description || '-' }}</span>
                </div>
                <div class="info-row">
                    <span class="label">文件</span>
                    <span class="value">{{ item.fileName }}</span>
                </div>
                
                <template #footer>
                    <el-button size="small" type="primary" plain :icon="Edit" @click="handleEdit(item)">编辑</el-button>
                    <el-button size="small" type="primary" plain :icon="Download" @click="handleDownload(item)">下载</el-button>
                    <el-button size="small" type="danger" plain :icon="Delete" @click="handleDelete(item)">删除</el-button>
                </template>
            </account-mobile-data-card>
            <el-empty v-if="templateList.length === 0" description="暂无自定义模板" />
            
            <!-- 移动端分页 -->
            <div class="pager-box mart-20">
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

        <!-- 新建/编辑弹窗 -->
        <TemplateModal
            v-model:visible="dialogVisible"
            :mode="dialogType"
            :initial-data="currentTemplate"
            @success="fetchData"
        />
    </div>
</template>

<script setup>
/**
 * 模板管理列表组件
 * 
 * 功能描述：
 * 1. 展示用户上传或创建的自定义精炼模板。
 * 2. 提供按名称搜索模板的功能。
 * 3. 支持新建、编辑、删除和下载模板文件。
 * 
 * 维护说明：
 * - 模板文件目前仅支持 .xlsx, .xls 格式。
 * - 新建时必须上传文件，编辑时可选。
 * - 列表数据支持客户端模拟分页和搜索。
 */
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Document, Upload, Search, Edit, Download, Delete } from '@element-plus/icons-vue'
import ListSearchPanel from '@/components/common/ListSearchPanel.vue'
import PageTable from '@/components/common/PageTable.vue'
import TemplateModal from '@/components/account/refine/TemplateModal.vue'
import { getTemplatePage, deleteTemplate } from '@/api/refine-template'

// --- 状态定义 (State) ---

// 加载状态
const loading = ref(false)
// 模板列表数据
const templateList = ref([])
// 当前页码
const currentPage = ref(1)
// 每页显示条数
const pageSize = ref(10)
// 总记录数
const total = ref(0)
// 搜索关键词
const searchKeyword = ref('')

// 弹窗控制
const dialogVisible = ref(false)
const dialogType = ref('create') // 'create' | 'edit'
const currentTemplate = ref({})

// --- 方法定义 (Methods) ---

/**
 * 获取模板列表数据
 * 支持搜索和分页
 */
const fetchData = async () => {
    loading.value = true
    try {
        const params = {
            pageIndex: currentPage.value,
            pageSize: pageSize.value,
            keyword: searchKeyword.value
        }
        const res = await getTemplatePage(params)
        templateList.value = res.data.items || []
        total.value = res.data.totalCount || 0
    } catch (error) {
        console.error('Fetch templates error:', error)
        ElMessage.error('获取模板列表失败')
    } finally {
        loading.value = false
    }
}

/**
 * 翻页事件处理
 * @param {Number} page 新页码
 */
const handlePageChange = (page) => {
    currentPage.value = page
    fetchData()
}

/**
 * 打开新建模板弹窗
 */
const handleCreate = () => {
    dialogType.value = 'create'
    currentTemplate.value = {}
    dialogVisible.value = true
}

/**
 * 打开编辑模板弹窗
 * @param {Object} row 当前行数据
 */
const handleEdit = (row) => {
    dialogType.value = 'edit'
    currentTemplate.value = { ...row }
    dialogVisible.value = true
}

/**
 * 删除模板
 * @param {Object} row 模板数据
 */
const handleDelete = (row) => {
    ElMessageBox.confirm(
        `确定要删除模板 "${row.name}" 吗？删除后不可恢复。`,
        '警告',
        {
            confirmButtonText: '确定',
            cancelButtonText: '取消',
            type: 'warning',
        }
    ).then(async () => {
        try {
            await deleteTemplate(row.id)
            ElMessage.success('删除成功')
            fetchData()
        } catch (error) {
            ElMessage.error('删除失败')
        }
    }).catch(() => {})
}

/**
 * 下载模板文件
 * @param {Object} row 模板数据
 */
const handleDownload = (row) => {
    if (row.url) {
        window.open(row.url, '_blank')
    } else {
        ElMessage.warning('该模板暂无下载链接')
    }
}

// --- 生命周期 ---
onMounted(() => {
    fetchData()
})
</script>

<style scoped>
.template-manage-container {
    padding: 0;
}

.header-actions {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;
}

.header-actions h3 {
    margin: 0 0 5px 0;
    font-size: 18px;
    font-weight: 600;
}

.sub-text {
    font-size: 13px;
}

.pagination-container {
    display: flex;
    justify-content: flex-end;
}

.w-100 {
    width: 100%;
}

.flex-center-y {
    display: flex;
    align-items: center;
}
</style>
