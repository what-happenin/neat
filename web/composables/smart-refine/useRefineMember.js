import { ref } from 'vue'
import { ElMessage } from 'element-plus'
import { useSmartRefine } from './useSmartRefine'
import { createRefineTask, startRefineTask, analyzeTemplate } from '../../api/smart-refine'
import { useOssUpload } from '../useOssUpload'

/**
 * 会员版智能精炼逻辑 (继承自 useSmartRefine)
 */
export const useRefineMember = () => {
    // 继承基础逻辑
    const base = useSmartRefine()
    
    // 解构需要覆盖或使用的状态
    const { 
        currentStep, isLoading, errorMsg, 
        fileList, templateFile, templateAssetId, sourceAssetIds, 
        checkResult, taskId, processingStatus,
        startMonitoring, fetchResult
    } = base

    // 新增状态
    const selectedTemplateId = ref(null) // 选中的模板ID
    const selectedTemplateData = ref(null) // 选中的模板详情

    // 引入 OSS 直传 Hook
    const { uploadToOss } = useOssUpload()

    // 覆盖: 校验并进入下一步
    const validateAndProceedToCheck = async () => {
        console.log('useRefineMember: validateAndProceedToCheck')
        
        // 校验源文件
        if (fileList.value.length === 0) {
            ElMessage.warning('请上传待整理原始文件')
            return
        }

        // 校验模板 (必须二选一：上传的新模板 或 已选的系统模板)
        if (!templateFile.value && !selectedTemplateId.value) {
             ElMessage.warning('请选择或上传精炼模板')
             return
        }

        isLoading.value = true
        try {
            let analysisData = null

            // 分支 A: 使用上传的模板 (走原有逻辑)
            if (templateFile.value) {
                // 上传模板
                if (!templateAssetId.value) {
                    const tmplRes = await uploadToOss(templateFile.value, 'smart-refine')
                    templateAssetId.value = tmplRes.assetId
                }
                // 分析模板
                const analysisRes = await analyzeTemplate(templateAssetId.value)
                analysisData = analysisRes.data || analysisRes
            } 
            // 分支 B: 使用已有模板
            else if (selectedTemplateId.value && selectedTemplateData.value) {
                // 使用已选模板的数据
                // 假设 selectedTemplateData 结构包含 { configJson: { fields: [] } }
                // 或者直接就是 fields 列表，这里需要跟后端对齐
                // 暂时假设 selectedTemplateData 就是 Template 实体
                const config = selectedTemplateData.value.configJson ? JSON.parse(selectedTemplateData.value.configJson) : {}
                
                analysisData = {
                    isValid: true,
                    message: `使用模板：${selectedTemplateData.value.name}`,
                    fields: config.fields || [], 
                    warnings: []
                }
            }

            if (!analysisData || !analysisData.isValid) {
                throw new Error('模板校验失败: ' + (analysisData?.message || '未知错误'))
            }

            // 2. 上传源文件 (支持多文件)
            const ids = []
            for (const fileItem of fileList.value) {
                // 避免重复上传
                if (fileItem.status === 'ready' || !fileItem.assetId) {
                     // 简单处理：如果是 File 对象则上传
                     const sourceRes = await uploadToOss(fileItem.raw || fileItem, 'smart-refine')
                     fileItem.assetId = sourceRes.assetId 
                     ids.push(sourceRes.assetId)
                } else {
                     ids.push(fileItem.assetId)
                }
            }
            sourceAssetIds.value = ids

            // 3. 构造校验结果
            checkResult.value = {
                passed: analysisData.isValid,
                message: analysisData.message,
                fields: analysisData.fields,
                files: fileList.value.map(f => ({
                    ...f,
                    valid: true,
                    pages: 1, // 暂时无法在前端获取页数，需后端处理
                    msg: '格式正确'
                })),
                warnings: analysisData.warnings || []
            }

            currentStep.value = 'check'

        } catch (e) {
            console.error(e)
            ElMessage.error('校验失败: ' + e.message)
        } finally {
            isLoading.value = false
        }
    }

    // 覆盖: 开始处理
    const startProcessing = async () => {
         if (processingStatus.value === 'queueing' || processingStatus.value === 'processing') return

        try {
            isLoading.value = true
            
            // 构造 Meta
            const meta = {
                SourceFileIds: sourceAssetIds.value,
                TemplateId: selectedTemplateId.value || null, 
                TemplateFileId: templateAssetId.value || null,
                IsMember: true 
            }

            // 1. 创建任务
            const res = await createRefineTask(meta)
            const data = res.data || res
            const newTaskId = data.jobId || data.JobId
            
            if (!newTaskId) {
                console.error('Create Task Response:', res)
                throw new Error('创建任务成功但未能获取任务ID')
            }
            
            taskId.value = newTaskId

            // 2. 启动任务
            await startRefineTask(newTaskId)
            
            // 3. 开始监控
            startMonitoring(newTaskId, () => {
                // 完成时的回调：延迟一下跳转结果页
                setTimeout(() => {
                    fetchResult(newTaskId)
                }, 1000)
            })
            
            currentStep.value = 'processing'

        } catch (e) {
             console.error(e)
             ElMessage.error('任务启动失败: ' + e.message)
        } finally {
            isLoading.value = false
        }
    }

    return {
        ...base, // 展开基础方法和状态
        selectedTemplateId,
        selectedTemplateData,
        validateAndProceedToCheck, // 覆盖
        startProcessing // 覆盖
    }
}