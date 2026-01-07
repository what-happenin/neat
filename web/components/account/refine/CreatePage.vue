<template>
    <div class="refine-create-page">
        <!-- Page Header -->
        <div class="page-header marb-20">
            <h2>新建精炼任务</h2>
            <div class="actions">
                <el-button link @click="navigateTo('/account/refine/list')">
                    <el-icon class="mar-r-5"><List /></el-icon> 任务列表
                </el-button>
            </div>
        </div>

        <!-- 步骤条 -->
        <div class="steps-box marb-30">
             <el-steps :active="activeStepIndex" finish-status="success" align-center>
                <el-step title="选择与上传" :icon="Upload" />
                <el-step title="校验设置" :icon="SetUp" />
                <el-step title="确认任务" :icon="CircleCheck" />
                <el-step title="智能整理" :icon="VideoPlay" />
                <el-step title="完成" :icon="Finished" />
            </el-steps>
        </div>

        <!-- Step 1: 上传 -->
        <div v-if="currentStep === 'intro' || currentStep === 'upload'" class="step-content">
            <el-row :gutter="20">
                <!-- 左侧：模板选择 -->
                <el-col :md="12" :xs="24" class="marb-20">
                    <el-card class="box-card h-100" style="min-height: 410px;">
                        <template #header>
                            <div class="card-header">
                                <span class="fw-bold">1. 选择精炼模板</span>
                                <el-tag size="small" type="info" class="float-right ml-2">决定数据结构</el-tag>
                            </div>
                        </template>
                        <el-tabs v-model="templateTab" class="demo-tabs">
                            <el-tab-pane label="手动上传" name="upload">
                                <div class="upload-area">
                                    <el-upload
                                        drag
                                        action="#"
                                        :auto-upload="false"
                                        :limit="1"
                                        :on-change="handleTemplateFileChange"
                                        :on-remove="handleTemplateFileRemove"
                                        :file-list="templateFileList"
                                    >
                                        <el-icon class="el-icon--upload"><Upload /></el-icon>
                                        <div class="el-upload__text">拖拽 Excel 模板文件到此处</div>
                                    </el-upload>
                                    <div class="tips mart-10 text-gray font-12">
                                        上传包含表头的 Excel 文件，系统将自动学习其结构。
                                    </div>
                                </div>
                            </el-tab-pane>
                            <el-tab-pane label="我的模板" name="mine">
                                <div v-if="myTemplates.length > 0" class="template-list">
                                    <div 
                                        v-for="t in myTemplates" :key="t.id" 
                                        class="template-item"
                                        :class="{ active: selectedTemplateId === t.id }"
                                        @click="handleSelectTemplate(t)"
                                    >
                                        <div class="title-row">
                                            <span class="name">{{ t.name }}</span>
                                            <el-icon v-if="selectedTemplateId === t.id" class="check-icon"><Check /></el-icon>
                                        </div>
                                        <div class="desc">{{ t.description }}</div>
                                    </div>
                                </div>
                                <el-empty v-else description="暂无自定义模板，请先创建" :image-size="80">
                                     <el-button type="primary" link @click="navigateTo('/account/refine/templates')">去创建模板</el-button>
                                </el-empty>
                            </el-tab-pane>
                            <el-tab-pane label="系统预置" name="system">
                                <div class="template-list">
                                    <div 
                                        v-for="t in systemTemplates" :key="t.id" 
                                        class="template-item"
                                        :class="{ active: selectedTemplateId === t.id }"
                                        @click="handleSelectTemplate(t)"
                                    >
                                        <div class="title-row">
                                            <span class="name">{{ t.name }}</span>
                                            <el-icon v-if="selectedTemplateId === t.id" class="check-icon"><Check /></el-icon>
                                        </div>
                                        <div class="desc">{{ t.description }}</div>
                                    </div>
                                </div>
                            </el-tab-pane>
                        </el-tabs>
                    </el-card>
                </el-col>

                <!-- 右侧：文件上传 -->
                <el-col :md="12" :xs="24" class="marb-20">
                     <el-card class="box-card h-100">
                        <template #header>
                            <div class="card-header">
                                <span class="fw-bold">2. 上传原始文件</span>
                                <el-tag size="small" type="info" class="float-right ml-2">支持批量</el-tag>
                            </div>
                        </template>
                         <el-upload
                            class="source-uploader"
                            drag
                            multiple
                            action="#"
                            :auto-upload="false"
                            :on-change="handleSourceFileChange"
                            :on-remove="handleSourceFileRemove"
                            :file-list="sourceFileList"
                        >
                            <el-icon class="el-icon--upload"><FolderAdd /></el-icon>
                            <div class="el-upload__text">拖拽多个文件到此处<br><em>支持 Excel/Word/PDF/图片</em></div>
                        </el-upload>
                        <div class="file-stat mart-10" v-if="fileList.length > 0">
                            已选择 {{ fileList.length }} 个文件
                        </div>
                     </el-card>
                </el-col>
            </el-row>

            <div class="actions d-flex justify-end" style="margin-top: 20px;">
                <el-button  type="primary" size="large" :loading="isLoading" @click="validateAndProceedToCheck" style="width: 200px;">
                    下一步：校验设置 <el-icon class="el-icon--right"><ArrowRight /></el-icon>
                </el-button>
            </div>
        </div>

        <!-- Step 2: 校验 -->
        <div v-else-if="currentStep === 'check'" class="step-content centered-wrapper">
             <SmartRefineStepCheck 
                :checkResult="checkResult" 
                @next="goConfirm" 
                @back="goBack"
                @cancel="reset" 
            />
        </div>

        <!-- Step 3: 确认 -->
        <div v-else-if="currentStep === 'confirm'" class="step-content centered-wrapper">
             <SmartRefineStepConfirm 
                :fileList="fileList" 
                :estimatedPoints="estimatedPoints"
                :insufficientBalance="insufficientBalance"
                @start="startProcessing" 
                @back="goBack" 
            />
        </div>

        <!-- Step 4: 处理中 -->
        <div v-else-if="currentStep === 'processing'" class="step-content centered-wrapper">
             <SmartRefineStepProgress 
                :progress="uploadProgress" 
                :status="processingStatus" 
                :logs="processingLogs"
                @restart="startProcessing"
            />
        </div>

        <!-- Step 5: 结果 -->
        <div v-else-if="currentStep === 'result'" class="step-content">
             <SmartRefineStepResult 
                :data="previewData" 
                @download="handleDownload" 
                @retry="reset" 
                @refresh="handleResultRefresh"
            />
        </div>
    </div>
</template>

<script setup>
/**
 * 新建精炼任务页面 (Create Task Page)
 * 
 * 功能描述：
 * 1. 引导用户完成任务创建的五步流程：选择模板/上传文件 -> 校验 -> 确认 -> 处理 -> 结果。
 * 2. 支持从系统预置、我的模板选择，或临时上传 Excel 模板。
 * 3. 支持批量上传原始数据文件（Excel/Word/PDF/图片）。
 * 4. 复用 useRefineMember Hook 处理核心业务逻辑。
 * 
 * 维护说明：
 * - 步骤状态流转由 activeStepIndex 和 currentStep 控制。
 * - 模板数据目前为 Mock 数据，需对接后端 API。
 * - 文件上传使用 Element Plus Upload 组件，未自动上传，需在确认步骤统一处理。
 */

import { ref, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { useRefineMember } from '@/composables/smart-refine/useRefineMember'
import { Check, Upload, ArrowRight, FolderAdd, SetUp, CircleCheck, VideoPlay, Finished, List } from '@element-plus/icons-vue'

// 获取用户信息 (Nuxt useState)
const userInfo = useState('dtcms_web_user_info')

// --- 业务逻辑 Hook (Business Logic) ---
// 使用会员版 Hook，封装了状态管理和 API 交互
const { 
    currentStep,      // 当前步骤标识 ('intro'|'upload'|'check'|'confirm'|'processing'|'result')
    isLoading,        // 加载状态
    checkResult,      // 校验结果数据
    fileList,         // 待处理文件列表
    uploadProgress,   // 上传/处理进度 (0-100)
    processingStatus, // 处理状态文本
    processingLogs,   // 处理日志数组
    previewData,      // 结果预览数据
    
    // Actions (操作方法)
    validateAndProceedToCheck, // 校验并进入下一步
    goBack,                    // 返回上一步
    goConfirm,                 // 进入确认步骤
    reset,                     // 重置/重新开始
    startProcessing,           // 开始处理任务
    setTemplateFile,           // 设置临时模板文件
    setSourceFiles,            // 设置源文件列表
    downloadResultFile,        // 下载结果文件
    fetchResult,               // 获取结果
    
    // Member Specific (会员特有状态)
    selectedTemplateId,   // 选中的模板 ID
    selectedTemplateData, // 选中的模板详情
    taskId                // 任务ID
} = useRefineMember()

// --- 本地状态 (Local State) ---

// 处理下载
const handleDownload = () => {
    if (taskId.value) {
        downloadResultFile(taskId.value)
    } else {
        ElMessage.warning('任务ID丢失，无法下载')
    }
}

// 处理结果刷新 (分页/过滤)
const handleResultRefresh = (params) => {
    if (taskId.value) {
        fetchResult(taskId.value, params.pageIndex, params.pageSize, params.status)
    }
}

// 模板选择 Tab 激活项 ('system' | 'mine' | 'upload')
const templateTab = ref('upload')
// 临时模板文件列表 (Element Upload 组件用)
const templateFileList = ref([])
// 源文件列表 (Element Upload 组件用)
const sourceFileList = ref([])

// --- Mock Data (模拟数据 - 需替换为 API 调用) ---

// 系统预置模板
const systemTemplates = [
    { 
        id: 1, 
        name: '通用简历提取', 
        description: '自动提取姓名、电话、邮箱、学历、工作年限等核心信息。',
        configJson: JSON.stringify({
            fields: [
                { name: '姓名', required: true },
                { name: '电话', required: true },
                { name: '学历', required: false },
                { name: '工作年限', required: false }
            ]
        })
    },
    { 
        id: 2, 
        name: '采购合同关键信息', 
        description: '提取合同编号、甲乙方、金额、签订日期、付款方式。',
        configJson: JSON.stringify({
            fields: [
                { name: '合同编号', required: true },
                { name: '甲方', required: true },
                { name: '乙方', required: true },
                { name: '金额', required: true },
                { name: '签订日期', required: true }
            ]
        })
    }
]

// 用户自定义模板 (我的模板)
const myTemplates = [
    { id: 101, name: '销售月报模板', description: '适用于各区域销售月度汇总' },
    { id: 102, name: '库存盘点表', description: '仓库季度盘点使用' },
    { id: 103, name: '员工考勤表', description: 'HR部门考勤统计标准模板' }
]

// --- 计算属性 (Computed) ---

/**
 * 计算当前步骤索引，用于 el-steps 组件
 * @returns {Number} 0-4
 */
const activeStepIndex = computed(() => {
    const map = {
        'intro': 0,
        'upload': 0,
        'check': 1,
        'confirm': 2,
        'processing': 3,
        'result': 4
    }
    return map[currentStep.value] || 0
})

// --- 事件处理方法 (Event Handlers) ---

/**
 * 选择预置或自定义模板
 * @param {Object} tmpl 模板对象
 */
const handleSelectTemplate = (tmpl) => {
    selectedTemplateId.value = tmpl.id
    selectedTemplateData.value = tmpl
    // 清空上传的临时模板，确保互斥
    templateFileList.value = []
    setTemplateFile(null)
}

/**
 * 处理临时模板文件上传变更
 * @param {Object} file Element Plus 文件对象
 * @param {Array} fileList 文件列表
 */
const handleTemplateFileChange = (file, fileList) => {
    templateFileList.value = fileList.slice(-1) // 限制单文件
    setTemplateFile(file.raw)
    // 清除已选的预置/自定义模板，确保互斥
    selectedTemplateId.value = null
    selectedTemplateData.value = null
}

/**
 * 移除临时模板文件
 */
const handleTemplateFileRemove = () => {
    templateFileList.value = []
    setTemplateFile(null)
}

/**
 * 处理源文件上传变更
 * @param {Object} file Element Plus 文件对象
 * @param {Array} fileList 文件列表
 */
const handleSourceFileChange = (file, fileList) => {
    sourceFileList.value = fileList
    setSourceFiles(fileList.map(f => f.raw))
}

/**
 * 移除源文件
 */
const handleSourceFileRemove = (file, fileList) => {
    sourceFileList.value = fileList
    setSourceFiles(fileList.map(f => f.raw))
}
</script>

<style scoped lang="scss">
.page-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding-bottom: 20px;
    border-bottom: 1px solid #eee;

    h2 {
        margin: 0;
        font-size: 20px;
        font-weight: 600;
        color: #303133;
    }
}

.ml-2 {
    margin-left: 0.5rem;
}

.mar-r-5 {
    margin-right: 5px;
}

.h-100 {
    height: 100%;
}
.actions {
    display: flex;
    justify-content: flex-end;
    margin-top: 30px;
}
.template-list {
    max-height: 300px;
    overflow-y: auto;
    
    .template-item {
        padding: 12px;
        border: 1px solid #eee;
        border-radius: 4px;
        margin-bottom: 10px;
        cursor: pointer;
        transition: all 0.3s;
        
        &:hover {
            border-color: var(--primary-color);
            background-color: var(--el-color-primary-light-9);
        }
        
        &.active {
            border-color: var(--primary-color);
            background-color: var(--el-color-primary-light-9);
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
        }
        
        .title-row {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 5px;
            
            .name {
                font-weight: bold;
                color: #333;
            }
            
            .check-icon {
                color: var(--primary-color);
            }
        }
        
        .desc {
            font-size: 12px;
            color: #888;
            line-height: 1.4;
        }
    }
}

.centered-wrapper {
    max-width: 900px;
    margin: 0 auto;
}
</style>
