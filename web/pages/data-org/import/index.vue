<template>
    <div class="smart-refine-page-container">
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
                            <SmartRefineStepUpload 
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
                            <SmartRefineStepCheck 
                                :checkResult="checkResult" 
                                @next="goConfirm" 
                                @back="goBack"
                                @cancel="reset" 
                            />
                        </div>

                        <!-- Step 3: 确认 -->
                        <div v-if="currentStep === 'confirm'" class="step-wrapper centered-wrapper fade-in">
                            <SmartRefineStepConfirm 
                                :fileList="fileList" 
                                @start="startProcessing" 
                                @back="goBack" 
                            />
                        </div>

                        <!-- Step 4: 处理中 -->
                        <div v-if="currentStep === 'processing'" class="step-wrapper centered-wrapper fade-in">
                            <SmartRefineStepProgress 
                                :progress="uploadProgress" 
                                :status="processingStatus" 
                                :logs="processingLogs"
                                @restart="startProcessing"
                            />
                        </div>

                        <!-- Step 5: 结果 -->
                        <div v-if="currentStep === 'result'" class="step-wrapper fade-in">
                            <SmartRefineStepResult 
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
import { useSmartRefine } from '../../../composables/smart-refine/useSmartRefine'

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
const isInitializing = ref(true) // 防止初始化时的路由抖动导致重置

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
    loadingText,
    recoverTask
} = useSmartRefine()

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
    if (isReady.value && !isInitializing.value) {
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
    console.log('initStep', step, tid)
    
    // 1. 处理带 TaskID 的状态 (Result, Processing)
    if (tid) {
        if (step === 'result') {
            fetchResult(tid)
        } else if (step === 'processing') {
            if (recoverTask) {
                recoverTask(tid)
            } else {
                console.error('recoverTask method not found')
            }
        }
        return
    }

    // 2. 处理无 TaskID 的状态 (Upload, Check, Confirm)
    if (step === 'upload') {
        currentStep.value = 'upload'
    } else if (step === 'check' || step === 'confirm') {
        // 刷新导致内存数据丢失，回退到 Upload
        currentStep.value = 'upload'
        ElMessage.warning('刷新页面导致文件状态丢失，请重新上传')
    }
}

// 结果页刷新 (分页/过滤)
const handleResultRefresh = (params) => {
    if (taskId.value) {
        fetchResult(taskId.value, params.pageIndex, params.pageSize, params.status)
    }
}

onMounted(async () => {
    await router.isReady()
    mounted.value = true
    isReady.value = true
    
    // 尝试恢复状态
    try {
        initStep()
    } catch (e) {
        console.error('initStep failed', e)
    } finally {
        // 延迟关闭初始化状态，防止路由快速变化触发 reset
        setTimeout(() => {
            isInitializing.value = false
        }, 500)
    }
})

const activeStepIndex = computed(() => {
    switch(currentStep.value) {
        case 'upload': 
        case 'uploading_sim': 
            return 0
        case 'check': 
            return 1    
        case 'confirm': 
            return 2
        case 'processing': 
            return 3
        case 'result': 
            return 4 // 完成状态对应的索引，el-steps 是 0-4，这里应该是 4 (finish-status会处理)
        default: 
            return 0
    }
})

// 当前步骤引导文案配置

const downloadResult = () => {
    // 确保 taskId 存在
    const jid = taskId.value || route.query.taskId
    if (jid) {
        downloadResultFile(jid)
    } else {
        ElMessage.warning('任务ID丢失，无法下载')
    }
}

</script>

<style scoped lang="scss">
// 通用样式已抽离至 assets/scss/_smart-refine.scss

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
</style>
