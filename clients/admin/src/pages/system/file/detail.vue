<script setup lang="ts">
import type { FileAssetDto } from '@/api/generated/system'
import { formatFileSize } from '@/utils/file'

/** 文件详情数据：生成 DTO + 页面既有的 metaJson 字段 */
type FileDetailData = FileAssetDto & { metaJson?: string | null }

const props = withDefaults(defineProps<{
  data?: FileDetailData
}>(), {
  data: () => ({}),
})
</script>

<template>
  <div class="file-detail">
    <el-descriptions :column="1" border>
      <el-descriptions-item :label="$t('system.file.id')" label-class-name="detail-label">
        {{ data.id }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('system.file.originalName')" label-class-name="detail-label">
        {{ data.originalName }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('system.file.path')" label-class-name="detail-label">
        <a :href="data.path ?? undefined" target="_blank" class="link">{{ data.path }}</a>
      </el-descriptions-item>
      <el-descriptions-item :label="$t('system.file.size')" label-class-name="detail-label">
        {{ formatFileSize(data.size) }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('system.file.extension')" label-class-name="detail-label">
        {{ data.fileExtension }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('system.file.contentType')" label-class-name="detail-label">
        {{ data.contentType }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('system.file.storageProvider')" label-class-name="detail-label">
        {{ data.storageProvider }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('system.file.sha256')" label-class-name="detail-label">
        {{ data.sha256 }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('system.file.createdTime')" label-class-name="detail-label">
        {{ data.createdTime }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('system.file.metaJson')" label-class-name="detail-label">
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
