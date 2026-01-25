<script setup>
import { formatFileSize } from '@/utils/file'

const props = defineProps({
  data: {
    type: Object,
    default: () => ({}),
  },
})
</script>

<template>
  <div class="file-detail">
    <el-descriptions :column="1" border>
      <el-descriptions-item :label="$t('setting.file.id')" label-class-name="detail-label">
        {{ data.id }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('setting.file.originalName')" label-class-name="detail-label">
        {{ data.originalName }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('setting.file.path')" label-class-name="detail-label">
        <a :href="data.path" target="_blank" class="link">{{ data.path }}</a>
      </el-descriptions-item>
      <el-descriptions-item :label="$t('setting.file.size')" label-class-name="detail-label">
        {{ formatFileSize(data.size) }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('setting.file.extension')" label-class-name="detail-label">
        {{ data.fileExtension }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('setting.file.contentType')" label-class-name="detail-label">
        {{ data.contentType }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('setting.file.storageProvider')" label-class-name="detail-label">
        {{ data.storageProvider }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('setting.file.sha256')" label-class-name="detail-label">
        {{ data.sha256 }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('setting.file.createdTime')" label-class-name="detail-label">
        {{ data.createdTime }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('setting.file.metaJson')" label-class-name="detail-label">
        <div class="json-content">
          {{ data.metaJson }}
        </div>
      </el-descriptions-item>
    </el-descriptions>
  </div>
</template>

<style scoped>
.link {
  color: var(--el-color-primary);
  text-decoration: none;
}
.link:hover {
  text-decoration: underline;
}
.json-content {
  word-break: break-all;
  white-space: pre-wrap;
  font-family: monospace;
  max-height: 200px;
  overflow-y: auto;
}
:deep(.detail-label) {
  width: 120px;
  font-weight: bold;
}
</style>
