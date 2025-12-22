<template>
  <el-dialog 
    v-model="visible" 
    :title="title" 
    :width="width" 
    :close-on-click-modal="false"
    @close="handleClose"
  >
    <div class="excel-import-dialog">
      <!-- 提示信息 -->
      <el-alert type="info" :closable="false" style="margin-bottom: 20px;">
        <template #title>
          <div>
            <p style="margin-bottom: 8px;">📋 导入说明：</p>
            <p style="margin-bottom: 4px;">1. 请先<a href="javascript:void(0)" @click="handleDownloadTemplate" style="color: #409EFF; cursor: pointer; text-decoration: underline;">下载导入模板</a>，按照模板格式填写数据</p>
            <p style="margin-bottom: 4px;">2. 支持 {{ acceptText }} 格式的文件</p>
            <p style="margin-bottom: 4px;">3. 文件大小不超过 {{ maxSizeText }}</p>
            <p>4. 导入完成后会显示成功和失败的详细信息</p>
          </div>
        </template>
      </el-alert>

      <!-- 文件选择 -->
      <el-upload
        ref="uploadRef"
        :auto-upload="false"
        :show-file-list="true"
        :limit="1"
        :on-change="handleFileChange"
        :on-exceed="handleExceed"
        :accept="accept"
        drag
      >
        <el-icon class="el-icon--upload"><upload-filled /></el-icon>
        <div class="el-upload__text">
          将文件拖到此处，或<em>点击选择文件</em>
        </div>
        <template #tip>
          <div class="el-upload__tip">
            只能上传 {{ acceptText }} 文件，且不超过 {{ maxSizeText }}
          </div>
        </template>
      </el-upload>

      <!-- 导入结果 -->
      <div v-if="importResult" class="import-result" style="margin-top: 20px;">
        <el-alert 
          :type="importResult.hasErrors ? 'warning' : 'success'" 
          :closable="false"
        >
          <template #title>
            <div>
              <p style="font-weight: bold; margin-bottom: 8px;">
                {{ importResult.message }}
              </p>
              <p>总计：{{ importResult.totalCount }} 条</p>
              <p>成功：{{ importResult.successCount }} 条</p>
              <p v-if="importResult.failureCount > 0" style="color: #E6A23C;">
                失败：{{ importResult.failureCount }} 条
              </p>
            </div>
          </template>
        </el-alert>

        <!-- 错误详情 -->
        <div v-if="importResult.hasErrors && importResult.errors?.length > 0" style="margin-top: 15px;">
          <el-divider content-position="left">错误详情（最多显示前 {{ maxErrorDisplay }} 条）</el-divider>
          <el-table 
            :data="importResult.errors.slice(0, maxErrorDisplay)" 
            border 
            size="small" 
            max-height="300"
          >
            <el-table-column prop="rowNumber" label="行号" width="80" align="center" />
            <el-table-column prop="fieldName" label="字段" width="120" />
            <el-table-column prop="errorMessage" label="错误信息" show-overflow-tooltip />
          </el-table>
        </div>
      </div>
    </div>

    <template #footer>
      <div class="dialog-footer">
        <el-button @click="handleClose">{{ importResult ? '关闭' : '取消' }}</el-button>
        <el-button 
          v-if="!importResult"
          type="primary" 
          :loading="importing" 
          @click="handleImport"
        >
          开始导入
        </el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup>
import { ref, computed, watch, getCurrentInstance } from 'vue'
import { UploadFilled } from '@element-plus/icons-vue'
import { importFile, exportFile } from '@/utils/fileUtils'

const { proxy } = getCurrentInstance()

/**
 * 通用 Excel 导入对话框组件
 * 
 * 功能特性：
 * 1. 支持拖拽上传和点击选择
 * 2. 自动文件类型和大小验证
 * 3. 导入结果展示（成功/失败条数、错误详情）
 * 4. 支持模板下载（弹框内链接）
 * 5. 可扩展支持其他文件格式（CSV、Word、PDF 等）
 * 
 * @props {boolean} modelValue - 对话框显示状态（v-model）
 * @props {string} title - 对话框标题（默认：'导入数据'）
 * @props {string} importUrl - 导入接口 URL（必填）
 * @props {string} templateUrl - 模板下载接口 URL（可选，不传则不显示下载链接）
 * @props {string} accept - 接受的文件类型（默认：'.xlsx,.xls'）
 * @props {number} maxSize - 最大文件大小（字节，默认：10MB）
 * @props {string} width - 对话框宽度（默认：'600px'）
 * @props {number} maxErrorDisplay - 最多显示错误条数（默认：20）
 * @props {Object} extraData - 额外的表单数据（可选）
 * 
 * @emits update:modelValue - 更新对话框显示状态
 * @emits success - 导入成功回调，参数：result（导入结果对象）
 * @emits error - 导入失败回调，参数：error（错误对象）
 * 
 * @example
 * <ExcelImportDialog
 *   v-model="importVisible"
 *   title="导入题目"
 *   import-url="/testing/question/import"
 *   template-url="/testing/question/import/template"
 *   @success="handleImportSuccess"
 * />
 */

const props = defineProps({
  modelValue: {
    type: Boolean,
    default: false
  },
  title: {
    type: String,
    default: '导入数据'
  },
  importUrl: {
    type: String,
    required: true
  },
  templateUrl: {
    type: String,
    default: ''
  },
  accept: {
    type: String,
    default: '.xlsx,.xls'
  },
  maxSize: {
    type: Number,
    default: 10 * 1024 * 1024 // 10MB
  },
  width: {
    type: String,
    default: '600px'
  },
  maxErrorDisplay: {
    type: Number,
    default: 20
  },
  extraData: {
    type: Object,
    default: () => ({})
  }
})

const emit = defineEmits(['update:modelValue', 'success', 'error'])

const uploadRef = ref(null)
const importing = ref(false)
const importResult = ref(null)
const selectedFile = ref(null)

const visible = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

// 接受的文件类型文本
const acceptText = computed(() => {
  return props.accept.replace(/\./g, '').replace(/,/g, ' 和 ').toUpperCase()
})

// 最大文件大小文本
const maxSizeText = computed(() => {
  const size = props.maxSize
  if (size < 1024) return `${size} B`
  if (size < 1024 * 1024) return `${(size / 1024).toFixed(0)} KB`
  return `${(size / 1024 / 1024).toFixed(0)} MB`
})

// 监听对话框打开，重置状态
watch(() => props.modelValue, (newVal) => {
  if (newVal) {
    resetState()
  }
})

// 重置状态
const resetState = () => {
  importResult.value = null
  selectedFile.value = null
  if (uploadRef.value) {
    uploadRef.value.clearFiles()
  }
}

// 下载模板
const handleDownloadTemplate = async () => {
  if (!props.templateUrl) {
    proxy.$message.warning('未配置模板下载地址')
    return
  }

  await exportFile({
    url: props.templateUrl,
    params: {},
    loading: true,
    onSuccess: (fileName) => {
      proxy.$message.success(`模板下载成功：${fileName}`)
    },
    api: proxy.$api
  })
}

// 文件选择变化
const handleFileChange = (file) => {
  selectedFile.value = file.raw
  importResult.value = null // 清空之前的导入结果
}

// 文件超出限制
const handleExceed = () => {
  proxy.$message.warning('只能选择一个文件')
}

// 验证文件
const validateFile = () => {
  if (!selectedFile.value) {
    proxy.$message.warning('请先选择要导入的文件')
    return false
  }

  // 验证文件类型
  const fileName = selectedFile.value.name
  const ext = fileName.substring(fileName.lastIndexOf('.')).toLowerCase()
  const acceptExts = props.accept.split(',').map(e => e.trim())
  
  if (!acceptExts.includes(ext)) {
    proxy.$message.error(`只支持 ${acceptText.value} 格式的文件`)
    return false
  }

  // 验证文件大小
  if (selectedFile.value.size > props.maxSize) {
    proxy.$message.error(`文件大小不能超过 ${maxSizeText.value}`)
    return false
  }

  return true
}

// 开始导入
const handleImport = async () => {
  if (!validateFile()) {
    return
  }

  const result = await importFile({
    url: props.importUrl,
    file: selectedFile.value,
    extraData: props.extraData,
    onBefore: () => { importing.value = true },
    onSuccess: (result) => {
      importResult.value = result
      
      // 触发成功回调
      emit('success', result)
      
      // 显示提示
      if (result.hasErrors) {
        proxy.$message.warning(result.message)
      } else {
        proxy.$message.success(result.message)
      }
    },
    onError: (error) => {
      console.error('导入失败:', error)
      emit('error', error)
    },
    onFinally: () => { importing.value = false },
    api: proxy.$api
  })
}

// 关闭对话框
const handleClose = () => {
  visible.value = false
}
</script>

<style scoped>
.excel-import-dialog {
  /* 可根据需要添加自定义样式 */
}

.el-upload__text em {
  color: #409EFF;
  font-style: normal;
}

:deep(.el-alert__title) {
  line-height: 1.6;
}
</style>

