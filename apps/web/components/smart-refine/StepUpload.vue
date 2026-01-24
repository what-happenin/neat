<script setup>
import {
  ArrowRight as ElIconArrowRight,
  DocumentChecked as ElIconDocumentChecked,
  Files as ElIconFiles,
  FolderAdd as ElIconFolderAdd,
  InfoFilled as ElIconInfoFilled, // 引入 InfoFilled 图标
  Upload as ElIconUpload,
} from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { ref, watch } from 'vue'
import StepBaseLayout from './StepBaseLayout.vue'

const props = defineProps({
  loading: Boolean,
  loadingText: String, // 新增 Loading 文案
  existingTemplate: Object, // 已存在的模板文件（用于回退时恢复状态）
  existingSources: Array, // 已存在的源文件列表（用于回退时恢复状态）
})

const emit = defineEmits(['update:template', 'update:source', 'next', 'cancel'])

const templateFileList = ref([]) // 目标模板文件列表（仅限1个）
const sourceFileList = ref([]) // 原始数据文件列表

// 监听已有模板数据，用于步骤回退时恢复显示
watch(() => props.existingTemplate, (val) => {
  if (val && templateFileList.value.length === 0) {
    templateFileList.value = [{ name: val.name, raw: val }]
  }
}, { immediate: true })

// 监听已有源文件数据，用于步骤回退时恢复显示
watch(() => props.existingSources, (val) => {
  if (val && val.length > 0 && sourceFileList.value.length === 0) {
    sourceFileList.value = val.map(f => ({
      name: f.name,
      size: f.size,
      raw: f.raw || f,
    }))
  }
}, { immediate: true })

// 处理模板文件变更（限制单文件）
function handleTemplateChange(file, fileList) {
  templateFileList.value = fileList.slice(-1) // 始终保留最后一个文件
  emit('update:template', file.raw) // 向上层组件传递原始文件对象
}

// 处理模板移除
function handleTemplateRemove() {
  templateFileList.value = []
  emit('update:template', null)
}

// 处理源文件变更
function handleSourceChange(file, fileList) {
  sourceFileList.value = fileList
  emit('update:source', fileList.map(f => f.raw))
}

// 处理源文件移除
function handleSourceRemove(file, fileList) {
  sourceFileList.value = fileList
  emit('update:source', fileList.map(f => f.raw))
}

// 点击下一步前的校验
function handleNext() {
  if (templateFileList.value.length === 0) {
    ElMessage.warning('请先上传目标格式模板')
    return
  }
  if (sourceFileList.value.length === 0) {
    ElMessage.warning('请先上传待整理的原始文件')
    return
  }
  emit('next', {
    template: templateFileList.value[0].raw,
    sources: sourceFileList.value.map(f => f.raw),
  })
}
</script>

<template>
  <StepBaseLayout
    v-loading="loading"
    :element-loading-text="loadingText"
  >
    <div class="step-upload">
      <!-- 左侧：目标模板 -->
      <div class="step-upload__section">
        <div class="step-upload__header">
          <el-icon class="icon">
            <ElIconDocumentChecked />
          </el-icon>
          <span class="title">1. 上传目标格式模板 (必填)</span>
        </div>
        <div class="step-upload__desc">
          系统将学习此 Excel 的表头结构，作为整理结果的标准格式。
        </div>

        <div class="step-upload__box">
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
            <el-icon class="el-icon--upload">
              <ElIconUpload />
            </el-icon>
            <div class="el-upload__text">
              拖拽 Excel 模板到此处<br>或 <em>点击上传</em>
            </div>
          </el-upload>
        </div>
        <!-- 模板操作区域：下载示例与提示 -->
        <div class="step-upload__actions">
          <el-link type="primary" :underline="false" href="/templates/smart-refines/target_template1.xlsx" download="目标结构模板.xlsx">
            下载参考模板示例
          </el-link>
          <!-- 悬浮提示：使用 el-tooltip 与图标组合 -->
          <el-tooltip
            effect="dark"
            content="文件中每个字段的说明越清晰（如在表头添加批注），AI 数据整理结果越准确。"
            placement="top"
          >
            <el-icon class="info-icon">
              <ElIconInfoFilled />
            </el-icon>
          </el-tooltip>
        </div>
      </div>

      <!-- 右侧：原始文件 -->
      <div class="step-upload__section">
        <div class="step-upload__header">
          <el-icon class="icon">
            <ElIconFiles />
          </el-icon>
          <span class="title">2. 上传待整理原始文件</span>
        </div>
        <div class="step-upload__desc">
          支持 Excel、Word、PDF、图片等多种格式，支持批量上传。
        </div>

        <div class="step-upload__box">
          <!-- 复用现有上传组件或使用 el-upload -->
          <el-upload
            class="source-uploader"
            drag
            multiple
            action="#"
            accept=".xlsx,.xls,.doc,.docx,.pdf,.jpg,.jpeg,.png"
            :auto-upload="false"
            :on-change="handleSourceChange"
            :on-remove="handleSourceRemove"
            :file-list="sourceFileList"
          >
            <el-icon class="el-icon--upload">
              <ElIconFolderAdd />
            </el-icon>
            <div class="el-upload__text">
              拖拽文件到此处<br>
              <em>支持批量上传</em>
            </div>
          </el-upload>
        </div>

        <!-- 提示区域 -->
        <div class="step-upload__tips">
          <ul class="tips-list">
            <li>支持 Excel, Word, PDF, 图片 等多种格式</li>
            <li>单文件大小不超过 50MB，总页数不超过 100 页</li>
          </ul>
        </div>
      </div>
    </div>

    <template #footer>
      <el-button size="large" @click="$emit('cancel')">
        取消
      </el-button>
      <el-button type="primary" size="large" :loading="loading" @click="handleNext">
        开始校验 <el-icon class="el-icon--right">
          <ElIconArrowRight />
        </el-icon>
      </el-button>
    </template>
  </StepBaseLayout>
</template>

<style scoped lang="scss">
.step-upload {
  display: flex;
  gap: 40px;
  height: 100%;
  min-height: 400px;
  max-width: 1200px;
  margin: 0 auto;

  &__section {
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
  }

  &__header {
    display: flex;
    align-items: center;
    gap: 10px;
    margin-bottom: 10px;
    
    .icon { font-size: 1.2rem; color: var(--el-color-primary); }
    .title { font-weight: bold; font-size: 1.1rem; color: var(--el-text-color-primary); }
  }

  &__desc {
    font-size: 0.9rem;
    color: var(--el-text-color-secondary);
    margin-bottom: 20px;
    min-height: 40px; /* 对齐 */
  }

  &__box {
    flex: 1;
    display: flex;
    flex-direction: column;

    // Element Plus 样式覆盖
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

  &__actions {
    margin-top: 10px;
    text-align: center;
    display: flex;
    justify-content: center;
    align-items: center;
    gap: 8px;

    .info-icon {
      color: var(--el-text-color-secondary);
      font-size: 16px;
      cursor: pointer;
      transition: color 0.3s;
      
      &:hover {
        color: var(--el-color-primary);
      }
    }
  }

  &__tips {
    margin-top: 15px;
    background: #f4f4f5;
    padding: 10px 15px;
    border-radius: 4px;
    
    .tips-list {
      padding-left: 20px;
      margin: 0;
      li {
        color: var(--el-text-color-regular);
        font-size: 0.8rem;
        line-height: 1.5;
        list-style-type: disc;
      }
    }
  }
}

// Mobile Adaptation
@media only screen and (max-width: 768px) {
  .step-upload {
    flex-direction: column;
    gap: 20px;
    
    &__section {
      width: 100%;
    }
    
    &__box {
      :deep(.el-upload-dragger) {
        min-height: 150px;
      }
    }
  }
}
</style>
