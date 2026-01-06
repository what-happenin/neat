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
                placeholder="搜索模板名称" 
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
            <el-table-column prop="fileName" label="文件名" min-width="150">
                <template #default="{ row }">
                    <el-tag size="small" type="info"><el-icon class="mar-r-5"><Document /></el-icon>{{ row.fileName }}</el-tag>
                </template>
            </el-table-column>
            <el-table-column prop="updateTime" label="更新时间" width="180"></el-table-column>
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

        <!-- 新建/编辑弹窗 -->
        <el-dialog
            v-model="dialogVisible"
            :title="dialogType === 'create' ? '新建模板' : '编辑模板'"
            width="500px"
            :close-on-click-modal="false"
        >
            <el-form ref="formRef" :model="form" :rules="rules" label-width="80px">
                <el-form-item label="模板名称" prop="name">
                    <el-input v-model="form.name" placeholder="请输入模板名称" maxlength="20" show-word-limit />
                </el-form-item>
                <el-form-item label="描述" prop="description">
                    <el-input v-model="form.description" type="textarea" placeholder="请输入模板用途描述" rows="3" />
                </el-form-item>
                <el-form-item label="模板文件" prop="file" :required="dialogType === 'create'">
                    <el-upload
                        class="upload-demo w-100"
                        drag
                        action="#"
                        :auto-upload="false"
                        :limit="1"
                        :on-change="handleFileChange"
                        :on-remove="handleFileRemove"
                        :file-list="fileList"
                        accept=".xlsx,.xls"
                    >
                        <el-icon class="el-icon--upload"><Upload /></el-icon>
                        <div class="el-upload__text">
                             拖拽 Excel 文件到此处或 <em>点击上传</em>
                        </div>
                    </el-upload>
                    <div v-if="dialogType === 'edit' && !fileList.length" class="font-12 text-gray mart-5">
                        当前文件: {{ form.fileName }} (不上传则保持原文件)
                    </div>
                </el-form-item>
            </el-form>
            <template #footer>
                <span class="dialog-footer">
                    <el-button @click="dialogVisible = false">取消</el-button>
                    <el-button type="primary" :loading="submitting" @click="handleSubmit">
                        确定
                    </el-button>
                </span>
            </template>
        </el-dialog>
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
const submitting = ref(false)
const formRef = ref(null)

// 表单数据模型
const form = reactive({
    id: null,
    name: '',
    description: '',
    fileName: ''
})
// 上传文件列表
const fileList = ref([])

// 表单校验规则
const rules = {
    name: [
        { required: true, message: '请输入模板名称', trigger: 'blur' },
        { min: 2, max: 20, message: '长度在 2 到 20 个字符', trigger: 'blur' }
    ],
    file: [
        { 
            // 自定义校验器：新建模式下必须有文件
            validator: (rule, value, callback) => {
                if (dialogType.value === 'create' && fileList.value.length === 0) {
                    callback(new Error('请上传模板文件'))
                } else {
                    callback()
                }
            }, 
            trigger: 'change' 
        }
    ]
}

// --- 方法定义 (Methods) ---

/**
 * 获取模板列表数据
 * 支持搜索和分页
 */
const fetchData = async () => {
    loading.value = true
    try {
        // TODO: 对接后端接口 GET /api/data-org/refine/templates
        // 参数: page=currentPage.value, keyword=searchKeyword.value
        
        // 模拟 API 延迟
        await new Promise(resolve => setTimeout(resolve, 500))
        
        // 模拟数据
        let mockData = [
            { id: 1, name: '销售月报模板', description: '适用于各区域销售月度汇总', fileName: 'sales_monthly_v1.xlsx', updateTime: '2025-01-05 10:00:00' },
            { id: 2, name: '库存盘点表', description: '仓库季度盘点使用', fileName: 'inventory_q4.xlsx', updateTime: '2025-01-04 15:30:00' },
            { id: 3, name: '员工考勤表', description: 'HR部门考勤统计标准模板', fileName: 'hr_attendance_2025.xlsx', updateTime: '2024-12-30 09:20:00' },
        ]
        
        // 前端模拟搜索逻辑
        if (searchKeyword.value) {
            const kw = searchKeyword.value.toLowerCase()
            mockData = mockData.filter(item => item.name.toLowerCase().includes(kw))
        }

        templateList.value = mockData
        total.value = mockData.length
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
    // 重置表单
    form.id = null
    form.name = ''
    form.description = ''
    form.fileName = ''
    fileList.value = []
    dialogVisible.value = true
}

/**
 * 打开编辑模板弹窗
 * @param {Object} row 当前行数据
 */
const handleEdit = (row) => {
    dialogType.value = 'edit'
    // 填充表单
    form.id = row.id
    form.name = row.name
    form.description = row.description
    form.fileName = row.fileName
    fileList.value = [] // 编辑时默认不显示新上传的文件
    dialogVisible.value = true
}

/**
 * 处理文件选择变更
 * 限制只能上传一个文件
 */
const handleFileChange = (uploadFile, uploadFiles) => {
    fileList.value = uploadFiles.slice(-1) // 限制单文件
    // 触发校验
    if (formRef.value) formRef.value.validateField('file')
}

/**
 * 处理文件移除
 */
const handleFileRemove = () => {
    fileList.value = []
}

/**
 * 提交表单（新建或编辑）
 */
const handleSubmit = async () => {
    if (!formRef.value) return
    
    await formRef.value.validate(async (valid) => {
        if (valid) {
            submitting.value = true
            try {
                // TODO: 对接后端接口 POST/PUT /api/data-org/refine/templates
                // 模拟提交延迟
                await new Promise(resolve => setTimeout(resolve, 1000))
                
                ElMessage.success(dialogType.value === 'create' ? '创建成功' : '更新成功')
                dialogVisible.value = false
                fetchData() // 刷新列表
            } catch (error) {
                ElMessage.error('操作失败')
            } finally {
                submitting.value = false
            }
        }
    })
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
        // TODO: 对接后端接口 DELETE
        await new Promise(resolve => setTimeout(resolve, 500))
        ElMessage.success('删除成功')
        fetchData()
    }).catch(() => {})
}

/**
 * 下载模板文件
 * @param {Object} row 模板数据
 */
const handleDownload = (row) => {
    ElMessage.info(`开始下载: ${row.fileName}`)
    // 实际逻辑：window.open(row.downloadUrl)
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
