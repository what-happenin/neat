<script setup>
import { Upload } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { ref, watch } from 'vue'
// Nuxt 3 composables are auto-imported, but explicit import ensures availability if index not updated
import { useOssUpload } from '~/composables/useOssUpload'

const props = defineProps({
  modelValue: {
    type: Array,
    default: () => [],
  },
  limit: {
    type: Number,
    default: 5,
  },
  size: { // KB
    type: Number,
    default: 10240, // 10MB
  },
  exts: {
    type: String,
    default: 'jpg,png,pdf,doc,docx,xls,xlsx,zip,rar',
  },
  listType: {
    type: String,
    default: 'text',
  },
  dirType: {
    type: String,
    default: 'upload',
  },
  multiple: {
    type: Boolean,
    default: true,
  },
  showFileList: {
    type: Boolean,
    default: true,
  },
  tip: {
    type: String,
    default: '',
  },
})

const emit = defineEmits(['update:modelValue', 'success', 'error', 'change'])

const { uploadToOss } = useOssUpload()
const uploadRef = ref(null)
const fileList = ref([])

// 计算 accept 属性
const accept = computed(() => {
  return props.exts.split(',').map(ext => `.${ext.trim()}`).join(',')
})

// 初始化 fileList
watch(() => props.modelValue, (val) => {
  if (val) {
    fileList.value = val.map(item => ({
      name: item.originalName || item.fileName || item.name,
      url: item.filePath || item.url, // 根据后端返回字段调整
      status: 'success',
      uid: item.id || item.assetId || Math.random(),
      response: item,
    }))
  }
  else {
    fileList.value = []
  }
}, { immediate: true, deep: true })

function beforeUpload(file) {
  const fileName = file.name
  const ext = fileName.substring(fileName.lastIndexOf('.') + 1).toLowerCase()
  const allowedExts = props.exts.toLowerCase().split(',')

  if (!allowedExts.includes(ext)) {
    ElMessage.error(`不支持的文件类型: .${ext}，请上传 ${props.exts} 格式`)
    return false
  }

  if (file.size / 1024 > props.size) {
    ElMessage.error(`文件大小不能超过 ${props.size / 1024}MB`)
    return false
  }

  return true
}

async function customUpload(options) {
  const { file, onSuccess, onError } = options
  try {
    const res = await uploadToOss(file, props.dirType)
    onSuccess(res)
  }
  catch (err) {
    console.error(err)
    onError(err)
  }
}

function handleSuccess(response, uploadFile, uploadFiles) {
  // response 是 uploadToOss 返回的 FileDto
  emit('success', response)
  updateModelValue(uploadFiles)
}

function handleError(error, uploadFile, uploadFiles) {
  ElMessage.error(`上传失败: ${error.message || '未知错误'}`)
  emit('error', error)
}

function handleRemove(uploadFile, uploadFiles) {
  updateModelValue(uploadFiles)
}

function handleExceed() {
  ElMessage.warning(`最多只能上传 ${props.limit} 个文件`)
}

function updateModelValue(uploadFiles) {
  // 提取成功的文件的 response (即 FileDto)
  const result = uploadFiles
    .filter(f => f.status === 'success' && f.response)
    .map(f => f.response)

  emit('update:modelValue', result)
  emit('change', result)
}

defineExpose({
  uploadRef,
})
</script>

<template>
  <div class="oss-upload-box">
    <el-upload
      ref="uploadRef"
      class="oss-uploader"
      action="#"
      :http-request="customUpload"
      :before-upload="beforeUpload"
      :on-remove="handleRemove"
      :on-exceed="handleExceed"
      :on-success="handleSuccess"
      :on-error="handleError"
      :file-list="fileList"
      :show-file-list="showFileList"
      :list-type="listType"
      :limit="limit"
      :multiple="multiple"
      :accept="accept"
    >
      <slot>
        <el-button type="primary" :icon="Upload">
          点击上传
        </el-button>
      </slot>
      <template #tip>
        <div v-if="tip" class="el-upload__tip">
          {{ tip }}
        </div>
        <div v-else class="el-upload__tip">
          只能上传 {{ exts }} 文件，且不超过 {{ size / 1024 }}MB
        </div>
      </template>
    </el-upload>
  </div>
</template>

<style scoped>
.oss-upload-box {
	width: 100%;
}
</style>
