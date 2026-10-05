<script setup>
import { UploadFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, ref, watch } from 'vue'
import { exportFile, importFile } from '@/utils/file'

/**
 * 通用文件导入对话框组件
 *
 * @example
 * <ImportDialog
 *   v-model="importVisible"
 *   title="导入题目"
 *   import-url="/testing/question/import"
 *   template-url="/testing/question/import/template"
 *   accept=".xlsx,.csv"
 *   @success="handleImportSuccess"
 * />
 */

const props = defineProps({
  modelValue: {
    type: Boolean,
    default: false,
  },
  title: {
    type: String,
    default: '导入数据',
  },
  importUrl: {
    type: String,
    required: true,
  },
  templateUrl: {
    type: String,
    default: '',
  },
  accept: {
    type: String,
    default: '.xlsx,.xls',
  },
  maxSize: {
    type: Number,
    default: 10 * 1024 * 1024, // 10MB
  },
  width: {
    type: String,
    default: '800px',
  },
  maxErrorDisplay: {
    type: Number,
    default: 20,
  },
  extraData: {
    type: Object,
    default: () => ({}),
  },
})

const emit = defineEmits(['update:modelValue', 'success', 'error'])

const { proxy } = getCurrentInstance()

const uploadRef = ref(null)
const importing = ref(false)
const importResult = ref(null)
const selectedFile = ref(null)
const view = ref('upload') // 'upload' | 'result'

const visible = computed({
  get: () => props.modelValue,
  set: val => emit('update:modelValue', val),
})

// 从 accept prop 动态计算支持的模板格式
const templateFormats = computed(() => {
  return props.accept.split(',').map(ext => ext.trim().replace('.', ''))
})

const acceptText = computed(() => {
  return props.accept.replace(/\./g, '').replace(/,/g, ' 和 ').toUpperCase()
})

const maxSizeText = computed(() => {
  const size = props.maxSize
  if (size < 1024)
    return `${size} B`
  if (size < 1024 * 1024)
    return `${(size / 1024).toFixed(0)} KB`
  return `${(size / 1024 / 1024).toFixed(0)} MB`
})

watch(() => props.modelValue, (newVal) => {
  if (newVal) {
    resetState()
  }
})

function resetState() {
  view.value = 'upload'
  importResult.value = null
  selectedFile.value = null
  if (uploadRef.value) {
    uploadRef.value.clearFiles()
  }
}

function goBackToUpload() {
  resetState()
}

async function handleDownloadTemplate(format) {
  if (!props.templateUrl) {
    proxy.$message.warning('未配置模板下载地址')
    return
  }

  await exportFile({
    url: `${props.templateUrl}?format=${format}`,
    params: {},
    loading: true,
    onSuccess: (fileName) => {
      proxy.$message.success(`模板下载成功：${fileName}`)
    },
    api: proxy.$api,
  })
}

function handleFileChange(file) {
  selectedFile.value = file.raw
}

function handleExceed() {
  proxy.$message.warning('只能选择一个文件')
}

function validateFile() {
  if (!selectedFile.value) {
    proxy.$message.warning('请先选择要导入的文件')
    return false
  }

  const fileName = selectedFile.value.name
  const ext = fileName.substring(fileName.lastIndexOf('.')).toLowerCase()
  const acceptExts = props.accept.split(',').map(e => e.trim())

  if (!acceptExts.includes(ext)) {
    proxy.$message.error(`只支持 ${acceptText.value} 格式的文件`)
    return false
  }

  if (selectedFile.value.size > props.maxSize) {
    proxy.$message.error(`文件大小不能超过 ${maxSizeText.value}`)
    return false
  }

  return true
}

async function handleImport() {
  if (!validateFile()) {
    return
  }

  await importFile({
    url: props.importUrl,
    file: selectedFile.value,
    extraData: props.extraData,
    onBefore: () => { importing.value = true },
    onSuccess: (result) => {
      importResult.value = result
      view.value = 'result' // 切换到结果视图
      emit('success', result)
      // 不再在这里显示全局消息，因为结果视图已经足够清晰
    },
    onError: (error) => {
      console.error('导入失败:', error)
      emit('error', error)
    },
    onFinally: () => { importing.value = false },
    api: proxy.$api,
  })
}

function handleClose() {
  visible.value = false
}
</script>

<template>
  <el-dialog v-model="visible" :title="title" :width="width" :close-on-click-modal="false" @close="handleClose">
    <!-- 视图容器 -->
    <div class="import-dialog-container">
      <!-- 上传视图 -->
      <div v-if="view === 'upload'" class="view-upload">
        <!-- 提示信息 -->
        <el-alert type="info" :closable="false" style="margin-bottom: 20px;">
          <template #title>
            <div>
              <p style="margin-bottom: 4px; display: flex; align-items: center;">
                <span>1. 请先下载导入模板，按照模板格式填写数据</span>
                <el-button-group size="small" style="margin-left: 10px;">
                  <el-button
                    v-for="format in templateFormats"
                    :key="format"
                    type="primary"
                    link
                    @click="handleDownloadTemplate(format)"
                  >
                    下载 {{ format.toUpperCase() }} 模板
                  </el-button>
                </el-button-group>
              </p>
              <p style="margin-bottom: 4px;">
                2. 支持 {{ acceptText }} 格式的文件
              </p>
              <p style="margin-bottom: 4px;">
                3. 文件大小不超过 {{ maxSizeText }}
              </p>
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
          <el-icon class="el-icon--upload">
            <UploadFilled />
          </el-icon>
          <div class="el-upload__text">
            将文件拖到此处，或<em>点击选择文件</em>
          </div>
          <template #tip>
            <div class="el-upload__tip">
              只能上传 {{ acceptText }} 文件，且不超过 {{ maxSizeText }}
            </div>
          </template>
        </el-upload>
      </div>

      <!-- 结果视图 -->
      <div v-else-if="view === 'result' && importResult" class="view-result">
        <el-alert :type="importResult.hasErrors ? 'warning' : 'success'" :closable="false">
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
          <el-divider content-position="left">
            错误详情（最多显示前 {{ maxErrorDisplay }} 条）
          </el-divider>
          <el-table :data="importResult.errors.slice(0, maxErrorDisplay)" border size="small" max-height="300">
            <el-table-column prop="rowNumber" label="行号" width="80" align="center" />
            <el-table-column prop="fieldName" label="字段" width="120" />
            <el-table-column prop="errorMessage" label="错误信息" show-overflow-tooltip />
          </el-table>
        </div>
      </div>
    </div>

    <template #footer>
      <div class="dialog-footer">
        <!-- 上传视图的按钮 -->
        <template v-if="view === 'upload'">
          <el-button @click="handleClose">
            取消
          </el-button>
          <el-button type="primary" :loading="importing" @click="handleImport">
            开始导入
          </el-button>
        </template>
        <!-- 结果视图的按钮 -->
        <template v-else-if="view === 'result'">
          <el-button @click="goBackToUpload">
            返回重新上传
          </el-button>
          <el-button type="primary" @click="handleClose">
            关闭
          </el-button>
        </template>
      </div>
    </template>
  </el-dialog>
</template>

<style scoped>
.import-dialog-container {
  min-height: 380px; /* 给一个最小高度，防止视图切换时对话框大小跳动 */
}

.el-upload__text em {
  color: var(--el-color-primary);
  font-style: normal;
}

:deep(.el-alert__title) {
  line-height: 1.6;
}
</style>
