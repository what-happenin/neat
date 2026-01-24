import { ElMessage } from 'element-plus'
import { ref, watch } from 'vue'
import { analyzeTemplate, createRefineTask, getRefineTaskResult, startRefineTask } from '@/api'
import { exportFile } from '../../utils/download'
import realtime from '../../utils/realtime'
import { useOssUpload } from '../useOssUpload'
import { useRefineTaskMonitor } from './useRefineTaskMonitor'

/**
 * 智能精炼逻辑
 */
export function useSmartRefine() {
  // 引入 OSS 直传 Hook
  const { uploadToOss } = useOssUpload()

  // 引入任务监控 Hook
  const {
    processingStatus,
    uploadProgress,
    processingLogs,
    monitorErrorMsg,
    startMonitoring,
    resetMonitor,
  } = useRefineTaskMonitor()

  // 状态
  const currentStep = ref('intro') // intro, upload, check, confirm, processing, result
  const taskId = ref<string | null>(null)
  const checkResult = ref<any>(null) // 存储校验结果
  const previewData = ref<any>(null)
  const errorMsg = ref('')
  const isLoading = ref(false) // 通用 Loading 状态
  const loadingText = ref('')

  // 上传文件列表 (跨步骤维护)
  interface FileItem {
    name: string
    size: number
    status: string
    type: string
    raw: File
    assetId?: string
  }
  const fileList = ref<FileItem[]>([])
  // 目标模板文件
  const templateFile = ref<File | null>(null)

  // 存储上传后的 Asset ID
  const templateAssetId = ref<string | null>(null)
  const sourceAssetIds = ref<string[]>([]) // Array of IDs

  // 监听监控错误
  watch(monitorErrorMsg, (val) => {
    if (val)
      errorMsg.value = val
  })

  // 重置状态
  const reset = () => {
    currentStep.value = 'intro'
    taskId.value = null
    checkResult.value = null
    previewData.value = null
    errorMsg.value = ''
    fileList.value = []
    templateFile.value = null
    templateAssetId.value = null
    sourceAssetIds.value = []

    resetMonitor()
  }

  // 上一步 (流程回退)
  const goBack = () => {
    if (currentStep.value === 'check') {
      currentStep.value = 'upload'
      checkResult.value = null
    }
    else if (currentStep.value === 'confirm') {
      currentStep.value = 'check'
    }
  }

  // 设置模板文件
  const setTemplateFile = (file: File) => {
    console.log('setTemplateFile', file)
    templateFile.value = file
    templateAssetId.value = null // Clear cached asset ID
  }

  // 设置源文件列表
  const setSourceFiles = (files: File[]) => {
    console.log('setSourceFiles', files)
    // 简单处理，保留基本信息
    fileList.value = files.map(f => ({
      name: f.name,
      size: f.size,
      status: 'ready',
      type: f.name.split('.').pop() || '',
      raw: f,
    }))
  }

  // 上传单个文件 (改为 OSS 直传)
  const uploadSingleFile = async (file: File) => {
    // 使用 OSS 直传 Hook
    // 注意：uploadToOss 返回的是单个 FileDto 对象，而不是数组
    const res = await uploadToOss(file, 'smart-refine')
    return res
  }

  // 校验并进入下一步 (包含实际上传)
  const validateAndProceedToCheck = async () => {
    ElMessage({
      message: '系统正在加速校验文件准确性,请稍后,...',
      type: 'info',
      duration: 5000,
      showClose: true,
    })
    console.log('validateAndProceedToCheck')
    if (!templateFile.value) {
      errorMsg.value = '请上传目标格式模板'
      ElMessage.warning(errorMsg.value)
      return
    }
    if (fileList.value.length === 0) {
      errorMsg.value = '请上传待整理原始文件'
      ElMessage.warning(errorMsg.value)
      return
    }

    // 进入 Loading 状态
    isLoading.value = true

    try {
      // 1. 上传模板文件
      if (!templateAssetId.value) { // 避免重复上传
        console.log('正在上传模板文件...', templateFile.value)
        const tmplRes = await uploadSingleFile(templateFile.value)
        console.log('模板上传结果:', tmplRes)

        if (!tmplRes || !tmplRes.assetId) {
          throw new Error('模板上传失败: 未能获取到 Asset ID')
        }
        templateAssetId.value = tmplRes.assetId
      }

      // 1.5 分析模板文件 (新增)
      console.log('正在分析模板...', templateAssetId.value)
      if (!templateAssetId.value) {
        throw new Error('模板上传失败: 未获取到 Asset ID')
      }
      const analysisRes = await analyzeTemplate(templateAssetId.value)
      const analysisData = analysisRes.data || analysisRes

      if (!analysisData.isValid) {
        throw new Error(`模板校验失败: ${analysisData.message}`)
      }

      // 2. 上传源文件
      // 支持多文件处理
      const ids = []
      for (const fileItem of fileList.value) {
        const sourceRes = await uploadSingleFile(fileItem.raw)
        ids.push(sourceRes.assetId)
      }
      sourceAssetIds.value = ids

      // 3. 构造校验结果 (结合模板分析)
      checkResult.value = {
        passed: analysisData.isValid,
        message: analysisData.message,
        fields: analysisData.fields, // 模板字段
        files: fileList.value.map(f => ({
          ...f,
          valid: true,
          pages: 1,
          msg: '格式正确，可解析',
        })),
        warnings: analysisData.warnings || [],
      }

      currentStep.value = 'check'
    }
    catch (e: any) {
      console.error(e)
      ElMessage.error(`上传或校验失败: ${e.message || '未知错误'}`)
    }
    finally {
      isLoading.value = false
    }
  }

  // 开始流程
  const startFlow = () => {
    currentStep.value = 'upload'
  }

  // 第一步: 上传文件 (Legacy / Internal use - 这里的逻辑已经合并到 validateAndProceedToCheck)
  const uploadFiles = async (files: any) => {
    // Deprecated in favor of setSourceFiles + validateAndProceedToCheck
  }

  // 跳转到确认
  const goConfirm = () => {
    currentStep.value = 'confirm'
  }

  // 第五步: 获取结果
  const fetchResult = async (jid: string, pageIndex = 1, pageSize = 20, status = -1) => {
    try {
      // 注意: 后端 PageParameter 使用 PageIndex
      const res = await getRefineTaskResult(jid, { pageIndex, pageSize, status })
      const data = res.data || res

      previewData.value = {
        total: data.total,
        success: data.success,
        failed: data.failed,
        pagedTotal: data.pagedTotal,
        columns: data.columns,
        rows: data.rows,
        pageIndex,
        pageSize,
        status,
      }
      currentStep.value = 'result'
    }
    catch (e) {
      console.error(e)
      ElMessage.error('获取结果失败')
      processingStatus.value = 'failed'
    }
  }

  // 第三步 -> 第四步: 开始处理
  const startProcessing = async () => {
    // 防止重复点击
    if (processingStatus.value === 'queueing' || processingStatus.value === 'processing') {
      return
    }

    if (!sourceAssetIds.value.length) {
      ElMessage.error('文件 ID 丢失，请重新上传')
      return
    }

    currentStep.value = 'processing'
    processingStatus.value = 'queueing'

    try {
      // 1. 创建任务
      const meta = {
        SourceFileIds: sourceAssetIds.value,
        SourceFileId: sourceAssetIds.value[0], // 兼容旧字段
        TemplateFileId: templateAssetId.value,
        ClientId: realtime.getGuestId(), // 注入 Guest ID
        Config: {
          ProcessorType: 'Llm', // 默认使用 LLM
          Model: 'bailian-v1',
          // 传递目标字段结构，指导 AI 进行映射
          TargetFields: checkResult.value?.fields || [],
        },
      }

      const res = await createRefineTask(meta)
      const jid = res.data.jobId || res.data.JobId
      taskId.value = jid

      // 2. 启动监控 (Realtime + Polling)
      startMonitoring(jid, () => {
        // 完成时的回调：延迟一下跳转结果页
        setTimeout(() => {
          fetchResult(jid)
        }, 1000)
      })

      // 3. 启动任务
      await startRefineTask(jid)

      // 注意：startRefineTask 只是触发启动，后续状态由监控 Hook 维护
    }
    catch (e: any) {
      console.error(e)
      processingStatus.value = 'failed'
      ElMessage.error(`启动任务失败: ${e.message || '未知错误'}`)
    }
  }

  // 3. 下载结果
  const downloadResultFile = async (jid: string) => {
    if (!jid)
      return
    const url = `/api/business/refine/tasks/${jid}/result`
    await exportFile({
      url,
      api: useHttp, // 需要传入 api 方法
      loading: true,
      fileName: `精炼结果_${jid}.xlsx`,
    })
  }

  // 恢复任务 (从外部调用)
  const recoverTask = (jid: string) => {
    taskId.value = jid
    currentStep.value = 'processing'
    startMonitoring(jid)
  }

  return {
    currentStep,
    uploadProgress,
    processingStatus,
    taskId,
    checkResult,
    previewData,
    errorMsg,
    fileList,
    templateFile,
    templateAssetId,
    sourceAssetIds,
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
    startMonitoring,
  }
}
