import { ref, watch } from 'vue'
import { ElMessage } from 'element-plus'
import realtime from '../../utils/realtime'
import { exportFile } from '../../utils/fileUtils'
import { createRefineTask, startRefineTask, getRefineTaskResult, analyzeTemplate } from '../../api/smart-refine'
import { useRefineTaskMonitor } from './useRefineTaskMonitor'

/**
 * 智能精炼逻辑
 */
export const useSmartRefine = () => {
    // 引入任务监控 Hook
    const { 
        processingStatus, 
        uploadProgress, 
        processingLogs, 
        monitorErrorMsg,
        startMonitoring, 
        resetMonitor 
    } = useRefineTaskMonitor()

    // 状态
    const currentStep = ref('intro') // intro, upload, check, confirm, processing, result
    const taskId = ref(null)
    const checkResult = ref(null) // 存储校验结果
    const previewData = ref(null)
    const errorMsg = ref('')
    const isLoading = ref(false) // 通用 Loading 状态
    const loadingText = ref('')
    
    // 上传文件列表 (跨步骤维护)
    const fileList = ref([])
    // 目标模板文件
    const templateFile = ref(null)
    
    // 存储上传后的 Asset ID
    const templateAssetId = ref(null)
    const sourceAssetIds = ref([]) // Array of IDs

    // 监听监控错误
    watch(monitorErrorMsg, (val) => {
        if (val) errorMsg.value = val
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
        } else if (currentStep.value === 'confirm') {
            currentStep.value = 'check'
        }
    }

    // 设置模板文件
    const setTemplateFile = (file) => {
        console.log('setTemplateFile', file)
        templateFile.value = file
    }

    // 设置源文件列表
    const setSourceFiles = (files) => {
        console.log('setSourceFiles', files)
        // 简单处理，保留基本信息
        fileList.value = files.map(f => ({
            name: f.name,
            size: f.size,
            status: 'ready',
            type: f.name.split('.').pop(),
            raw: f
        }))
    }

    // 上传单个文件
    const uploadSingleFile = (file) => {
        return new Promise((resolve, reject) => {
            const formData = new FormData()
            formData.append('file', file)
            
            useHttp({
                method: 'file',
                url: '/api/system/uploads', // 假设这是上传接口
                data: formData,
                success: (res) => {
                    // 假设返回格式为 [{ assetId: 123, ... }]
                    if (res.data && res.data.length > 0) {
                        resolve(res.data[0])
                    } else {
                        reject(new Error('上传响应格式错误'))
                    }
                },
                error: (err) => {
                    reject(err)
                }
            })
        })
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
            const analysisRes = await analyzeTemplate(templateAssetId.value)
            const analysisData = analysisRes.data || analysisRes
            
            if (!analysisData.isValid) {
                 throw new Error('模板校验失败: ' + analysisData.message)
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
                    msg: '格式正确，可解析'
                })),
                warnings: analysisData.warnings || []
            }
            
            currentStep.value = 'check'
            
        } catch (e) {
            console.error(e)
            ElMessage.error('上传或校验失败: ' + (e.message || '未知错误'))
        } finally {
            isLoading.value = false
        }
    }

    // 开始流程
    const startFlow = () => {
        currentStep.value = 'upload'
    }

    // 第一步: 上传文件 (Legacy / Internal use - 这里的逻辑已经合并到 validateAndProceedToCheck)
    const uploadFiles = async (files) => {
        // Deprecated in favor of setSourceFiles + validateAndProceedToCheck
    }

    // 跳转到确认
    const goConfirm = () => {
        currentStep.value = 'confirm'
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
                    TargetFields: checkResult.value?.fields || []
                }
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

        } catch (e) {
            console.error(e)
            processingStatus.value = 'failed'
            ElMessage.error('启动任务失败: ' + (e.message || '未知错误'))
        }
    }

    // 第五步: 获取结果
    const fetchResult = async (jid, pageIndex = 1, pageSize = 20, status = -1) => {
        try {
            // 注意: 后端 PageParameter 使用 PageIndex
            const res = await getRefineTaskResult(jid, { pageIndex, pageSize, status })
            
            previewData.value = {
                total: res.data.total,
                success: res.data.success,
                failed: res.data.failed,
                pagedTotal: res.data.pagedTotal,
                columns: res.data.columns,
                rows: res.data.rows,
                pageIndex,
                pageSize,
                status
            }
            currentStep.value = 'result'
        } catch (e) {
            console.error(e)
            ElMessage.error('获取结果失败')
            processingStatus.value = 'failed'
        }
    }
    
    // 下载结果文件
    const downloadResultFile = async (jid) => {
        await exportFile({
            url: `/api/data-org/refine/tasks/${jid}/download`,
            params: {},
            fileName: `task_result_${jid}.xlsx`,
            loading: true,
            api: useHttp,
            onSuccess: (fileName) => {
                ElMessage.success(`下载成功：${fileName}`)
            },
            onError: (err) => {
                console.error(err)
                ElMessage.error('下载失败')
            }
        })
    }

    // 恢复任务 (刷新后重新连接)
    const recoverTask = (jid) => {
        if (!jid) return
        
        console.log('正在恢复任务状态...', jid)
        taskId.value = jid
        currentStep.value = 'processing'
        processingStatus.value = 'queueing' // 暂时设为 queueing，等待 SignalR 推送或 Polling 更新
        
        // 重新启动监控
        startMonitoring(jid, () => {
             // 完成时的回调
             setTimeout(() => {
                 fetchResult(jid)
             }, 1000)
        })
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
        recoverTask // Export new function
    }
}
