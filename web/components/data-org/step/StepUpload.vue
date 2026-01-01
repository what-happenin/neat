<template>
  <div class="step-layout-container">
    <!-- 步骤统一骨架：主内容区 -->
    <div class="step-content">
      <div class="upload-split-layout">
        
        <!-- 左侧：目标模板 -->
        <div class="upload-section template-section">
            <div class="section-header">
                <el-icon class="icon"><ElIconDocumentChecked /></el-icon>
                <span class="title">1. 上传目标格式模板 (必填)</span>
            </div>
            <div class="section-desc">
                系统将学习此 Excel 的表头结构，作为整理结果的标准格式。
            </div>
            
            <div class="upload-box">
                <el-upload
                    class="template-uploader"
                    drag
                    action="#"
                    :auto-upload="false"
                    :limit="1"
                    :on-change="handleTemplateChange"
                    :on-remove="handleTemplateRemove"
                    :file-list="templateFileList"
                >
                    <el-icon class="el-icon--upload"><ElIconUpload /></el-icon>
                    <div class="el-upload__text">
                        拖拽 Excel 模板到此处<br>或 <em>点击上传</em>
                    </div>
                </el-upload>
            </div>
            <div class="template-actions">
                <el-button link type="primary" size="small">下载标准模板示例</el-button>
            </div>
        </div>

        <!-- 右侧：原始文件 -->
        <div class="upload-section source-section">
            <div class="section-header">
                <el-icon class="icon"><ElIconFiles /></el-icon>
                <span class="title">2. 上传待整理原始文件</span>
            </div>
            <div class="section-desc">
                仅支持 Excel 文件，支持批量上传。
            </div>

            <div class="upload-box source-box">
                <!-- 复用现有上传组件或使用 el-upload -->
                 <el-upload
                    class="source-uploader"
                    drag
                    multiple
                    action="#"
                    accept=".xlsx,.xls"
                    :auto-upload="false"
                    :on-change="handleSourceChange"
                    :on-remove="handleSourceRemove"
                    :file-list="sourceFileList"
                >
                    <el-icon class="el-icon--upload"><ElIconFolderAdd /></el-icon>
                    <div class="el-upload__text">
                        拖拽 Excel 文件到此处<br>
                        <em>支持批量上传</em>
                    </div>
                </el-upload>
            </div>
            
             <!-- 提示区域 -->
            <div class="upload-tips-container">
                <ul class="tips-list">
                    <li>仅支持 .xlsx, .xls 格式</li>
                    <li>单文件大小不超过 50MB，总页数不超过 100 页</li>
                </ul>
            </div>
        </div>

      </div>
    </div>
    
    <!-- 步骤统一骨架：底部操作区 -->
    <div class="step-footer">
        <el-button size="large" @click="$emit('cancel')">取消</el-button>
        <el-button type="primary" size="large" :loading="loading" @click="handleNext">
            开始校验 <el-icon class="el-icon--right"><ElIconArrowRight /></el-icon>
        </el-button>
    </div>
  </div>
</template>

<script setup>
import { ref, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { 
    DocumentChecked as ElIconDocumentChecked, 
    Upload as ElIconUpload,
    Files as ElIconFiles,
    FolderAdd as ElIconFolderAdd,
    ArrowRight as ElIconArrowRight
} from '@element-plus/icons-vue'

const props = defineProps({
  loading: Boolean,
  existingTemplate: Object,
  existingSources: Array
})

const emit = defineEmits(['update:template', 'update:source', 'next', 'cancel'])

const templateFileList = ref([])
const sourceFileList = ref([])

watch(() => props.existingTemplate, (val) => {
    if (val && templateFileList.value.length === 0) {
        templateFileList.value = [{ name: val.name, raw: val }]
    }
}, { immediate: true })

watch(() => props.existingSources, (val) => {
    if (val && val.length > 0 && sourceFileList.value.length === 0) {
         sourceFileList.value = val.map(f => ({ 
             name: f.name, 
             size: f.size, 
             raw: f.raw || f
         }))
    }
}, { immediate: true })

const handleTemplateChange = (file, fileList) => {
    templateFileList.value = fileList.slice(-1) // Keep only last one
    emit('update:template', file.raw)
}

const handleTemplateRemove = () => {
    templateFileList.value = []
    emit('update:template', null)
}

const handleSourceChange = (file, fileList) => {
    sourceFileList.value = fileList
    emit('update:source', fileList.map(f => f.raw))
}

const handleSourceRemove = (file, fileList) => {
    sourceFileList.value = fileList
    emit('update:source', fileList.map(f => f.raw))
}

const handleNext = () => {
    if (templateFileList.value.length === 0) {
        ElMessage.warning('请先上传目标格式模板')
        return
    }
    if (sourceFileList.value.length === 0) {
        ElMessage.warning('请上传需要整理的原始文件')
        return
    }
    emit('next')
}
</script>

<style scoped lang="scss">
// 通用样式已抽离，此处仅保留本步骤特有样式
.step-layout-container {
  max-width: 1200px; /* 覆盖默认宽度适配双栏 */
}

.upload-split-layout {
    display: flex;
    gap: 40px;
    height: 100%;
    min-height: 400px;

    .upload-section {
        flex: 1;
        display: flex;
        flex-direction: column;
        background: #fff;
        border: 1px solid #EBEEF5;
        border-radius: 8px;
        padding: 20px;
        transition: all 0.3s;

        &:hover {
            box-shadow: 0 4px 12px rgba(0,0,0,0.05);
            border-color: #dcdfe6;
        }

        .section-header {
            display: flex;
            align-items: center;
            gap: 10px;
            margin-bottom: 10px;
            
            .icon { font-size: 1.2rem; color: #409EFF; }
            .title { font-weight: bold; font-size: 1.1rem; color: #303133; }
        }

        .section-desc {
            font-size: 0.9rem;
            color: #909399;
            margin-bottom: 20px;
            min-height: 40px; /* 对齐 */
        }

        .upload-box {
            flex: 1;
            display: flex;
            flex-direction: column;

            :deep(.el-upload) {
                width: 100%;
                .el-upload-dragger {
                    width: 100%;
                    height: 100%;
                    min-height: 200px;
                    display: flex;
                    flex-direction: column;
                    justify-content: center;
                    align-items: center;
                    background: #fbfdff;
                }
            }
            
            :deep(.el-upload-list) {
                max-height: 150px;
                overflow-y: auto;
                margin-top: 10px;
            }
        }

        .template-actions {
            margin-top: 10px;
            text-align: center;
        }

        .upload-tips-container {
            margin-top: 15px;
            background: #f4f4f5;
            padding: 10px 15px;
            border-radius: 4px;
            
            .tips-list {
                padding-left: 20px;
                margin: 0;
                li {
                    color: #606266;
                    font-size: 0.8rem;
                    line-height: 1.5;
                    list-style-type: disc;
                }
            }
        }
    }
}
</style>