<template>
  <div class="upload-zone">
    <el-upload
      class="upload-drop-area"
      drag
      action="#"
      multiple
      :auto-upload="false"
      :on-change="handleChange"
      :on-remove="handleRemove"
      :file-list="fileList"
      :limit="10"
      accept=".xlsx,.xls,.csv"
    >
      <el-icon class="el-icon--upload"><UploadFilled /></el-icon>
      <div class="el-upload__text">
        拖拽 Excel/CSV 文件到此处 或 <em>点击上传</em>
      </div>
      <template #tip>
        <div class="el-upload__tip">
          支持文件: .xlsx, .xls, .csv。最大 10MB/文件。
        </div>
      </template>
    </el-upload>
    
    <div class="actions" v-if="fileList.length > 0">
        <el-button type="primary" size="large" @click="emitUpload" :loading="loading">
            开始智能整理
        </el-button>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'

const props = defineProps({
    loading: Boolean
})

const emit = defineEmits(['upload'])

const fileList = ref([])

const handleChange = (uploadFile, uploadFiles) => {
  fileList.value = uploadFiles
}

const handleRemove = (file, uploadFiles) => {
  fileList.value = uploadFiles
}

const emitUpload = () => {
    emit('upload', fileList.value)
}
</script>

<style scoped lang="scss">
.upload-zone {
    width: 100%;
    max-width: 800px;
    margin: 0 auto;
    text-align: center;
    
    .upload-drop-area {
        :deep(.el-upload-dragger) {
            padding: 40px;
            background-color: var(--el-fill-color-lighter);
            border: 2px dashed var(--el-border-color);
            border-radius: 8px;
            transition: all 0.3s;
            
            &:hover {
                border-color: var(--el-color-primary);
                background-color: var(--el-color-primary-light-9);
            }
        }
    }
    
    .actions {
        margin-top: 20px;
    }
}
</style>
