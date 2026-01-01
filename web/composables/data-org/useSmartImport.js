import { ref } from 'vue'
import { ElMessage } from 'element-plus'

/**
 * 智能导入逻辑 (Mock 模式)
 * 允许前端在没有后端的情况下进行开发。
 */
export const useSmartImport = () => {
    // 状态
    const currentStep = ref('intro') // intro, upload, check, confirm, processing, result
    const uploadProgress = ref(0)
    const processingStatus = ref('') 
    const taskId = ref(null)
    const checkResult = ref(null) // 存储校验结果
    const previewData = ref(null)
    const errorMsg = ref('')
    
    // 上传文件列表 (跨步骤维护)
    const fileList = ref([])
    // 目标模板文件
    const templateFile = ref(null)

    // 重置状态
    const reset = () => {
        currentStep.value = 'intro'
        uploadProgress.value = 0
        processingStatus.value = ''
        taskId.value = null
        checkResult.value = null
        previewData.value = null
        errorMsg.value = ''
        fileList.value = []
        templateFile.value = null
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

    // 校验并进入下一步
    const validateAndProceedToCheck = async () => {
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
        const loadingInstance = ElMessage({
            message: '正在校验文件...',
            type: 'info',
            duration: 0
        })
        
        try {
            await performCheck()
            loadingInstance.close()
        } catch (e) {
            loadingInstance.close()
            ElMessage.error('校验失败，请重试')
        }
    }

    // 开始流程
    const startFlow = () => {
        currentStep.value = 'upload'
    }

    // 第一步: 上传文件 (Legacy / Internal use)
    const uploadFiles = async (files) => {
        if (!files || files.length === 0) return
        
        // 模拟上传过程
        currentStep.value = 'uploading_sim' // 临时内部状态
        uploadProgress.value = 0
        
        // 模拟上传进度
        const interval = setInterval(() => {
            uploadProgress.value += 10
            if (uploadProgress.value >= 100) {
                clearInterval(interval)
                // 存储文件并进入校验步骤
                fileList.value = Array.from(files).map(f => ({
                    name: f.name,
                    size: f.size,
                    status: 'ready'
                }))
                performCheck()
            }
        }, 100)
    }

    // 第二步: 自动校验 (Mock)
    const performCheck = async () => {
        // 模拟 API 校验延迟
        await new Promise(resolve => setTimeout(resolve, 800))
        
        // Mock 校验结果
        checkResult.value = {
            passed: true,
            files: fileList.value.map(f => ({
                ...f,
                valid: true,
                pages: Math.floor(Math.random() * 10) + 1, // Mock 页数
                msg: '格式正确，可解析'
            })),
            warnings: [] // ['第2页图片略模糊']
        }
        
        currentStep.value = 'check'
    }

    // 跳转到确认
    const goConfirm = () => {
        currentStep.value = 'confirm'
    }

    // 第三步 -> 第四步: 开始处理
    const startProcessing = async () => {
        currentStep.value = 'processing'
        processingStatus.value = 'queueing'
        taskId.value = 'MOCK-TASK-' + Date.now()

        // 模拟队列
        setTimeout(() => {
            processingStatus.value = 'processing'
            simulateProgress()
        }, 1000)
    }

    // 模拟服务端进度
    const simulateProgress = () => {
        let progress = 0
        const interval = setInterval(() => {
            progress += 5
            uploadProgress.value = progress // 复用此变量作为处理进度条
            
            if (progress >= 100) {
                clearInterval(interval)
                processingStatus.value = 'completed'
                fetchMockResult()
            }
        }, 200)
    }

    // 第五步: 获取结果 (Mock)
    const fetchMockResult = () => {
        previewData.value = {
            total: 15,
            success: 12,
            failed: 3,
            columns: [
                { prop: 'id', label: '序号' },
                { prop: 'question', label: '题目内容' },
                { prop: 'type', label: '题型' },
                { prop: 'answer', label: '答案' }
            ],
            rows: Array(10).fill(0).map((_, i) => ({
                id: i + 1,
                question: `这是一个模拟的题目内容测试文本 ${i + 1}`,
                type: i % 2 === 0 ? '选择题' : '填空题',
                answer: i % 2 === 0 ? 'A' : 'Mock Answer'
            }))
        }
        currentStep.value = 'result'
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
        setTemplateFile,
        setSourceFiles,
        validateAndProceedToCheck,
        startFlow,
        uploadFiles,
        reset,
        goConfirm,
        startProcessing
    }
}
