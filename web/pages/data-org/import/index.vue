<template>
    <div class="smart-import-page-container">
        <template v-if="isReady">
            <!-- 欢迎页 / Intro Screen -->
            <div v-if="currentStep === 'intro'" class="intro-screen fade-in">
                <div class="intro-content">
                    <div class="intro-hero-text">
                        <h1 class="main-title">智能数据整理</h1>
                        <h2 class="sub-title">一键生成标准格式</h2>
                        <p class="desc">
                            上传任意格式原始文件，系统自动按【目标模板】清洗、去重、结构化，<br>直接生成可用数据。
                        </p>
                    </div>
                    
                    <div class="intro-action">
                        <el-button type="primary" size="large" class="start-btn" @click="startFlow">
                            开始整理数据 <el-icon class="el-icon--right"><ArrowRight /></el-icon>
                        </el-button>
                    </div>

                    <div class="intro-features">
                        <div class="feature-item">
                            <el-icon><Lightning /></el-icon>
                            <span>极速处理</span>
                        </div>
                        <div class="feature-item">
                            <el-icon><MagicStick /></el-icon>
                            <span>智能识别</span>
                        </div>
                        <div class="feature-item">
                            <el-icon><Download /></el-icon>
                            <span>一键导出</span>
                        </div>
                    </div>
                </div>
            </div>

            <!-- 正式流程区域 (非 Intro 状态显示) -->
            <template v-else>
                <!-- 步骤导航区域 -->
                <div class="page-steps-nav">
                    <ClientOnly v-if="mounted">
                        <el-steps :active="activeStepIndex" finish-status="success" align-center class="custom-steps">
                            <el-step title="上传资料" :icon="UploadFilled" />
                            <el-step title="校验设置" :icon="CircleCheck" />
                            <el-step title="确认任务" :icon="List" />
                            <el-step title="智能整理" :icon="Cpu" />
                            <el-step title="完成" :icon="SuccessFilled" />
                        </el-steps>
                    </ClientOnly>
                </div>

                <!-- 主内容区域 -->
                <div class="page-main-card">
                    <div class="card-scroll-area">
                        <!-- Step 1: 上传 -->
                        <div v-if="currentStep === 'upload' || currentStep === 'uploading_sim'" class="step-wrapper fade-in">
                            <DataOrgStepUpload 
                                :loading="isLoading" 
                                :loadingText="loadingText"
                                :existingTemplate="templateFile"
                                :existingSources="fileList"
                                @update:template="setTemplateFile"
                                @update:source="setSourceFiles"
                                @next="validateAndProceedToCheck"
                            />
                        </div>

                        <!-- Step 2: 校验 -->
                        <div v-if="currentStep === 'check'" class="step-wrapper centered-wrapper fade-in">
                            <DataOrgStepCheck 
                                :checkResult="checkResult" 
                                @next="goConfirm" 
                                @back="goBack"
                                @cancel="reset" 
                            />
                        </div>

                        <!-- Step 3: 确认 -->
                        <div v-if="currentStep === 'confirm'" class="step-wrapper centered-wrapper fade-in">
                            <DataOrgStepConfirm 
                                :fileList="fileList" 
                                @start="startProcessing" 
                                @back="goBack" 
                            />
                        </div>

                        <!-- Step 4: 处理中 -->
                        <div v-if="currentStep === 'processing'" class="step-wrapper centered-wrapper fade-in">
                            <DataOrgStepProgress 
                                :progress="uploadProgress" 
                                :status="processingStatus" 
                                :logs="processingLogs"
                                @restart="startProcessing"
                            />
                        </div>

                        <!-- Step 5: 结果 -->
                        <div v-if="currentStep === 'result'" class="step-wrapper fade-in">
                            <DataOrgStepResult 
                                :data="previewData" 
                                @download="downloadResult" 
                                @retry="reset" 
                                @refresh="handleResultRefresh"
                            />
                        </div>
                    </div>
                </div>
            </template>
        </template>
    </div>
</template>

<script setup>
import { computed, ref, onMounted, watch, nextTick } from 'vue'
import { ElMessageBox, ElMessage } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
// 使用相对路径导入，确保能够正确找到文件
import { useSmartImport } from '../../composables/data-org/useSmartImport'

// 引入图标
import { 
    UploadFilled, 
    CircleCheck, 
    List, 
    Cpu, 
    SuccessFilled,
    Lightning,
    MagicStick,
    Download,
    ArrowRight
} from '@element-plus/icons-vue'

const router = useRouter()
const route = useRoute()

const mounted = ref(false)
const isReady = ref(false)

const { 
    currentStep, 
    uploadProgress, 
    processingStatus, 
    taskId, 
    checkResult,
    previewData, 
    errorMsg, 
    fileList,
    templateFile,
    uploadFiles, 
    reset,
    goBack,
    goConfirm,
    startProcessing,
    setTemplateFile,
    setSourceFiles,
    validateAndProceedToCheck,
    startFlow,
    processingLogs,
    fetchResult,
    downloadResultFile,
    isLoading,
    loadingText
} = useSmartImport()

// 监听状态变化，同步到 URL
watch([currentStep, taskId], ([newStep, newTaskId]) => {
    // 等待初始化完成且挂载后再同步 URL，防止初始化时覆盖 URL 参数
    if (!isReady.value || !mounted.value) return

    const query = { ...route.query }
    if (newStep && newStep !== 'intro') {
        query.step = newStep
    } else {
        delete query.step
    }
    
    if (newTaskId) {
        query.taskId = newTaskId
    }
    
    router.replace({ query })
})

// 监听路由参数变化，处理浏览器后退或"回到首页"
watch(() => route.query, (newQuery) => {
    if (isReady.value) {
        // 如果 URL 中没有 step 参数，且当前不是 intro，说明用户点击了首页或后退到了首页
        if (!newQuery.step && currentStep.value !== 'intro') {
            reset()
        }
        // 可以根据需要处理其他路由变化情况
    }
})

// 初始化恢复状态
const initStep = () => {
    const { step, taskId: tid } = route.query
    
    if (step === 'result' && tid) {
        taskId.value = tid
        fetchResult(tid)
        currentStep.value = 'result' // 确保步骤也切换
    } else if (step === 'processing' && tid) {
        taskId.value = tid
        currentStep.value = 'processing'
    } else if (step === 'upload') {
        currentStep.value = 'upload'
    } else if (step === 'check' || step === 'confirm') {
        // 由于 check 和 confirm 依赖内存数据 (fileList/checkResult)，刷新后数据丢失
        // 无法直接恢复到这些步骤，因此回退到 upload 步骤
        currentStep.value = 'upload'
        ElMessage.warning('刷新页面导致文件状态丢失，请重新上传')
    }
}

onMounted(async () => {
    await router.isReady() // 确保路由参数已解析
    initStep()
    isReady.value = true // 初始化完成，显示内容
    nextTick(() => {
        mounted.value = true
    })
})

const activeStepIndex = ref(0)

watch(currentStep, (newVal) => {
    switch(newVal) {
        case 'upload': 
        case 'uploading_sim': 
            activeStepIndex.value = 0
            break
        case 'check': 
            activeStepIndex.value = 1
            break
        case 'confirm': 
            activeStepIndex.value = 2
            break
        case 'processing': 
            activeStepIndex.value = 3
            break
        case 'result': 
            activeStepIndex.value = 5 // 完成
            break
        default: 
            activeStepIndex.value = 0
    }
}, { immediate: true })

// 当前步骤引导文案配置

const downloadResult = () => {
    if (taskId.value) {
        downloadResultFile(taskId.value)
    }
}

const handleResultRefresh = ({ pageIndex, pageSize, status }) => {
    if (taskId.value) {
        fetchResult(taskId.value, pageIndex, pageSize, status)
    }
}
</script>

<style scoped lang="scss">
// 通用样式已抽离至 assets/scss/_smart-import.scss

.page-steps-nav {
    .step-guide-card {
        background: #f0f7ff;
        border: 1px solid #d9ecff;
        border-radius: 8px;
        padding: 20px 30px;
        display: flex;
        align-items: center;
        justify-content: center;
        
        .guide-content {
            display: flex;
            align-items: center;
            gap: 20px;
            
            .guide-icon {
                color: #409EFF;
                background: #fff;
                border-radius: 50%;
                padding: 12px;
                width: 48px;
                height: 48px;
                box-sizing: border-box;
                box-shadow: 0 4px 12px rgba(64, 158, 255, 0.2);
            }

            .guide-text {
                display: flex;
                flex-direction: column;
                strong { font-size: 1.25rem; color: #303133; margin-bottom: 6px; }
                span { font-size: 1rem; color: #606266; }
            }
        }
    }
}

.content-scroll-area {
    // 确保子组件占满
    .step-wrapper {
        height: 100%;
    }
}

.features-section {
    margin-top: auto; /* 推到底部 */
    .feature-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
        gap: 30px;
        
        .feature-card {
            text-align: center;
            padding: 30px;
            background: #f9faFC;
            border-radius: 8px;
            transition: transform 0.3s;
            
            &:hover { transform: translateY(-5px); }
            
            .icon { font-size: 3rem; color: #409EFF; margin-bottom: 20px; }
            h3 { font-size: 1.2rem; margin-bottom: 10px; }
            p { color: #666; line-height: 1.6; }
        }
    }
}
</style>
