<script setup>
// 引入图标
import {
  ArrowRight,
  CircleCheck,
  Cpu,
  Download,
  Lightning,
  List,
  MagicStick,
  SuccessFilled,
  UploadFilled,
} from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'

import SmartRefineStepCheck from '@/components/account/refine/wizard/StepCheck.vue'
import SmartRefineStepConfirm from '@/components/account/refine/wizard/StepConfirm.vue'
import SmartRefineStepProgress from '@/components/account/refine/wizard/StepProgress.vue'
import SmartRefineStepResult from '@/components/account/refine/wizard/StepResult.vue'
// 导入组件
import SmartRefineStepUpload from '@/components/account/refine/wizard/StepUpload.vue'

// 使用相对路径导入，确保能够正确找到文件
import { useSmartRefine } from '../../../composables/refine/useRefineTask'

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
  recoverTask,
} = useSmartRefine()

// 监听状态变化，同步到 URL
watch([currentStep, taskId], ([newStep, newTaskId]) => {
  // 等待初始化完成且挂载后再同步 URL，防止初始化时覆盖 URL 参数
  if (!isReady.value || !mounted.value)
    return

  const query = { ...route.query }
  if (newStep && newStep !== 'intro') {
    query.step = newStep
  }
  else {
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
function initStep() {
  const { step, taskId: tid } = route.query
  console.log('initStep', step, tid)

  // 1. 处理带 TaskID 的状态 (Result, Processing)
  if (tid) {
    if (step === 'result') {
      fetchResult(tid)
    }
    else if (step === 'processing') {
      if (recoverTask) {
        recoverTask(tid)
      }
      else {
        console.error('recoverTask method not found')
      }
    }
    return
  }

  // 2. 处理无 TaskID 的状态 (Upload, Check, Confirm)
  if (step === 'upload') {
    currentStep.value = 'upload'
  }
  else if (step === 'check' || step === 'confirm') {
    // 刷新导致内存数据丢失，回退到 Upload
    currentStep.value = 'upload'
    ElMessage.warning('刷新页面导致文件状态丢失，请重新上传')
  }
}

// 结果页刷新 (分页/过滤)
function handleResultRefresh(params) {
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
  }
  catch (e) {
    console.error('initStep failed', e)
  }
  finally {
    // 延迟关闭初始化状态，防止路由快速变化触发 reset
    setTimeout(() => {
      isInitializing.value = false
    }, 500)
  }
})

const activeStepIndex = computed(() => {
  switch (currentStep.value) {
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

function downloadResult() {
  // 确保 taskId 存在
  const jid = taskId.value || route.query.taskId
  if (jid) {
    downloadResultFile(jid)
  }
  else {
    ElMessage.warning('任务ID丢失，无法下载')
  }
}
</script>

<template>
  <div class="smart-refine-page-container">
    <template v-if="isReady">
      <!-- 欢迎页 / Intro Screen -->
      <div v-if="currentStep === 'intro'" class="intro-screen fade-in">
        <div class="intro-content">
          <div class="intro-hero-text">
            <h1 class="main-title">
              智能数据整理
            </h1>
            <h2 class="sub-title">
              一键生成标准格式
            </h2>
            <p class="desc">
              上传任意格式原始文件，系统自动按【目标模板】清洗、去重、结构化，<br>直接生成可用数据。
            </p>
          </div>

          <div class="intro-action">
            <el-button type="primary" size="large" class="start-btn" @click="startFlow">
              开始整理数据 <el-icon class="el-icon--right">
                <ArrowRight />
              </el-icon>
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
                :loading-text="loadingText"
                :existing-template="templateFile"
                :existing-sources="fileList"
                @update:template="setTemplateFile"
                @update:source="setSourceFiles"
                @next="validateAndProceedToCheck"
              />
            </div>

            <!-- Step 2: 校验 -->
            <div v-if="currentStep === 'check'" class="step-wrapper centered-wrapper fade-in">
              <SmartRefineStepCheck
                :check-result="checkResult"
                @next="goConfirm"
                @back="goBack"
                @cancel="reset"
              />
            </div>

            <!-- Step 3: 确认 -->
            <div v-if="currentStep === 'confirm'" class="step-wrapper centered-wrapper fade-in">
              <SmartRefineStepConfirm
                :file-list="fileList"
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

<style scoped lang="scss">
// 页面级容器
.smart-refine-page-container {
  padding: 40px 20px;
  max-width: 1600px;
  margin: 0 auto;
  min-height: 90vh;
  display: flex;
  flex-direction: column;

  // Intro Screen 样式
  .intro-screen {
    flex: 1;
    display: flex;
    align-items: center;
    justify-content: center;
    min-height: 80vh;

    .intro-content {
      text-align: center;
      max-width: 800px;

      .intro-hero-text {
        margin-bottom: 60px;

        .main-title {
          font-size: 3.5rem;
          font-weight: 800;
          margin-bottom: 55px;
          color: var(--el-color-primary);
          letter-spacing: 2px;
        }

        .sub-title {
          font-size: 2rem;
          color: var(--el-text-color-primary);
          margin-bottom: 35px;
          font-weight: 600;
        }

        .desc {
          font-size: 1.1rem;
          color: var(--el-text-color-regular);
          line-height: 1.8;
        }
      }

      .intro-action {
        margin-bottom: 80px;

        .start-btn {
          padding: 25px 60px;
          font-size: 1.3rem;
          border-radius: 50px;
          box-shadow: 0 10px 30px rgba(64, 158, 255, 0.3);
          transition: all 0.3s;

          &:hover {
            transform: translateY(-5px);
            box-shadow: 0 15px 40px rgba(64, 158, 255, 0.4);
          }
        }
      }

      .intro-features {
        display: flex;
        justify-content: center;
        gap: 80px;
        min-height: 120px;

        .feature-item {
          display: flex;
          flex-direction: column;
          align-items: center;
          gap: 15px;
          color: var(--el-text-color-secondary);
          min-width: 100px;

          .el-icon {
            font-size: 4rem;
            color: var(--el-color-primary);
            background: rgba(64, 158, 255, 0.1);
            padding: 15px;
            border-radius: 12px;
          }

          span {
            font-size: 0.9rem;
          }
        }
      }
    }
  }

  // 步骤条区域
  .page-steps-nav {
    max-width: 1200px;
    margin: 0 auto 20px;
    width: 100%;

    :deep(.custom-steps) {
      margin-bottom: 0;
      .el-step__title {
        font-size: 14px;
        font-weight: 500;
      }
      .el-step__icon {
        width: 28px;
        height: 28px;
        font-size: 14px;
      }
    }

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
          color: var(--el-color-primary);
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
          strong { font-size: 1.25rem; color: var(--el-text-color-primary); margin-bottom: 6px; }
          span { font-size: 1rem; color: var(--el-text-color-regular); }
        }
      }
    }
  }

  // 主内容卡片容器
  .page-main-card {
    background: #fff;
    border-radius: 12px;
    box-shadow: 0 4px 20px rgba(0, 0, 0, 0.05);
    margin-bottom: 20px;
    width: 100%;
    max-width: 1400px;
    margin-left: auto;
    margin-right: auto;
    height: 75vh;
    min-height: 600px;
    max-height: 1200px;
    display: flex;
    flex-direction: column;
    overflow: hidden;

    .card-scroll-area {
      flex: 1;
      display: flex;
      flex-direction: column;
      overflow: hidden;
      padding: 0;

      .step-wrapper {
        flex: 1;
        display: flex;
        flex-direction: column;
        height: 100%;

        // Centered Wrapper for sparse content steps
        &.centered-wrapper {
          // 如果有需要垂直居中的场景，可以在这里添加样式
          // 但通常 StepBaseLayout 内部处理了
        }
      }
    }
  }
}

// 通用动画
.fade-in {
  animation: fadeIn 0.4s ease-in-out;
}
@keyframes fadeIn {
  from { opacity: 0; transform: translateY(10px); }
  to { opacity: 1; transform: translateY(0); }
}

/* =========================================
   Mobile Adaptation (Phase 1: Global Layout)
   ========================================= */
@media only screen and (max-width: 768px) {
  .smart-refine-page-container {
    padding: 10px; // Reduce padding
    min-height: auto; // Disable fixed min-height
    height: auto; // Allow content to dictate height
    display: block; // Switch from flex column if needed

    .intro-screen {
      padding: 40px 20px; // 增加内边距，避免内容贴边
      min-height: 60vh !important; // 恢复适度的最小高度
      display: flex !important; // 确保 Flex 布局生效
      flex-direction: column;
      justify-content: center;

      .intro-content {
        width: 100%;
        max-width: 100%; // 防止溢出

        .intro-hero-text {
          margin-bottom: 30px; // 恢复适度间距
          text-align: center; // 确保文字居中

          .main-title {
            font-size: 1.8rem !important;
            margin-bottom: 1rem;
            line-height: 1.3;
          }

          .sub-title {
            font-size: 1.1rem !important;
            margin-bottom: 1rem;
            color: var(--el-text-color-regular);
          }

          .desc {
            font-size: 0.95rem !important;
            padding: 0 10px;
            line-height: 1.6;
          }
        }

        .intro-features {
          flex-direction: column;
          gap: 30px;

          .feature-item {
            flex-direction: row;
            justify-content: center;

            .el-icon {
              font-size: 2.5rem;
              padding: 10px;
            }
          }
        }
      }
    }

    .page-main-card {
      // Reset fixed heights from PC version
      height: auto !important;
      min-height: auto !important;
      max-height: none !important;

      // Enable native scrolling
      overflow: visible !important;

      margin-bottom: 20px;
      border-radius: 8px;
      width: 100%;
    }
  }
}
</style>
