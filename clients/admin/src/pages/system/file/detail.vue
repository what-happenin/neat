<script setup lang="ts">
import type { FileAssetDto } from '@/api/generated/system'
import { computed } from 'vue'
import VideoPlayer from '@/components/media/VideoPlayer.vue'
import { formatFileSize, isImageAsset, isVideoAsset, resolveAssetUrl } from '@/utils/file'

/**
 * 文件详情 —— 右侧抽屉内容，按文件类型分派预览：
 * 图片 → 大图预览（可点开灯箱）；PDF → iframe 内嵌 + 新窗口打开兜底；视频 → VideoPlayer；
 * 音频 → audio 播放；Office/压缩包/其它 → 提供下载按钮。
 * 路径统一用后端下发的 Url（OSS 公网域名），原始相对路径仅作信息展示。
 */

/** 文件详情数据：生成 DTO + 页面既有的 metaJson 字段 */
type FileDetailData = FileAssetDto & { metaJson?: string | null }

const props = withDefaults(defineProps<{
  data?: FileDetailData
}>(), {
  data: () => ({}),
})
/** 静态类型判定正则（模块级，避免反复编译） */
const PDF_EXT_RE = /\.pdf$/i
const AUDIO_MIME_RE = /^audio\//

/** 完整可访问 URL：优先用后端下发的 Url（OSS 公网域名），本地场景兜底 loadFile */
const fileUrl = computed(() => resolveAssetUrl(props.data))

const isImage = computed(() => isImageAsset(props.data))
const isPdf = computed(() => PDF_EXT_RE.test(props.data?.path ?? '') || (props.data?.contentType ?? '').toLowerCase() === 'application/pdf')
const isVideo = computed(() => isVideoAsset(props.data))
const isAudio = computed(() => AUDIO_MIME_RE.test(props.data?.contentType ?? ''))

/** 新窗口打开完整 URL（Office/压缩包走下载场景，浏览器行为由 Content-Disposition 决定） */
function openFile() {
  if (fileUrl.value)
    window.open(fileUrl.value, '_blank')
}

/** 复制完整链接 */
function copyLink() {
  if (!fileUrl.value)
    return
  navigator.clipboard.writeText(fileUrl.value)
}
</script>

<template>
  <div class="file-detail">
    <!-- 预预览内容（视频/图片/音频/PDF），无预览能力时给出下载入口 -->
    <div v-if="data.path" class="preview-area">
      <!-- 视频：内嵌播放器 -->
      <div v-if="isVideo && fileUrl" class="media-box">
        <VideoPlayer :src="fileUrl" />
      </div>

      <!-- 图片：大图预览，可点开查看原图 -->
      <div v-else-if="isImage && fileUrl" class="image-box">
        <el-image
          :src="fileUrl"
          fit="contain"
          class="preview-image"
          :preview-src-list="[fileUrl]"
          :preview-teleported="true"
        >
          <!-- 加载失败：图标 + 提示 + 下载兜底，避免占位过矮 -->
          <template #error>
            <div class="image-fallback">
              <el-icon :size="36">
                <PictureFilled />
              </el-icon>
              <span class="image-fallback-text">{{ $t('system.file.detail.loadFailed') }}</span>
              <el-button size="small" text type="primary" icon="Download" @click="openFile">
                {{ $t('system.file.actions.download') }}
              </el-button>
            </div>
          </template>
        </el-image>
      </div>

      <!-- PDF：浏览器内嵌预览；内嵌受阻（如跨域限制）时可新窗口打开兜底 -->
      <div v-else-if="isPdf && fileUrl" class="pdf-box">
        <iframe :src="fileUrl" class="pdf-frame" title="PDF 预览" />
        <div class="pdf-fallback">
          <span class="fallback-tip">{{ $t('system.file.detail.pdfEmbedHint') }}</span>
          <el-button link type="primary" icon="View" @click="openFile">
            {{ $t('system.file.actions.open') }}
          </el-button>
        </div>
      </div>

      <!-- 音频：内嵌播放 -->
      <div v-else-if="isAudio && fileUrl" class="audio-box">
        <audio :src="fileUrl" controls class="audio-player" />
      </div>

      <!-- 其它（Office/压缩包等）：仅提供下载/打开 -->
      <div v-else class="download-box">
        <el-empty :description="$t('system.file.detail.noPreview')" :image-size="64" />
        <div class="download-actions">
          <el-button type="primary" plain icon="Download" @click="openFile">
            {{ $t('system.file.actions.download') }}
          </el-button>
          <el-button icon="CopyDocument" @click="copyLink">
            {{ $t('system.file.actions.copyLink') }}
          </el-button>
        </div>
      </div>
    </div>

    <el-descriptions :column="1" border>
      <el-descriptions-item :label="$t('system.file.id')" label-class-name="detail-label">
        {{ data.id }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('system.file.originalName')" label-class-name="detail-label">
        {{ data.originalName }}
      </el-descriptions-item>
      <el-descriptions-item :label="$t('system.file.path')" label-class-name="detail-label">
        <!-- 相对路径仅作信息展示；完整 URL 提供 打开/复制 操作 -->
        <div class="path-row">
          <span class="path-raw">{{ data.path }}</span>
          <div v-if="fileUrl" class="path-actions">
            <el-button link type="primary" icon="Link" :title="$t('system.file.actions.copyLink')" @click="copyLink" />
            <el-button link type="primary" icon="View" :title="$t('system.file.actions.open')" @click="openFile" />
          </div>
        </div>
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
.file-detail {
  min-width: 0;
  overflow-x: hidden;
}

.preview-area {
  margin-bottom: 16px;
  max-width: 100%;
}

.media-box {
  width: 100%;
  max-width: 100%;
  min-width: 0;
}

.image-box {
  display: flex;
  justify-content: center;
  padding: 8px;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 4px;
  max-width: 100%;

  .preview-image {
    max-width: 100%;
    max-height: 360px;
  }

  /* 图片加载失败：图标 + 文字 + 下载居中，撑起合理高度避免过矮 */
  .image-fallback {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    gap: 6px;
    min-height: 200px;
    width: 100%;
    color: var(--el-text-color-secondary);
  }

  .image-fallback-text {
    font-size: 13px;
  }
}

.pdf-box {
  max-width: 100%;

  .pdf-frame {
    width: 100%;
    height: 420px;
    border: 1px solid var(--el-border-color-lighter);
    border-radius: 4px;
  }

  /* 内嵌预览不可用时的兜底提示行 */
  .pdf-fallback {
    display: flex;
    align-items: center;
    justify-content: flex-end;
    gap: 4px;
    margin-top: 4px;

    .fallback-tip {
      font-size: 12px;
      color: var(--el-text-color-secondary);
    }
  }
}

.audio-box {
  display: flex;
  justify-content: center;
  padding: 16px;
  background: var(--el-fill-color-light);
  border-radius: 4px;
  max-width: 100%;

  .audio-player {
    width: 100%;
    max-width: 480px;
  }
}

.download-box {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 8px;
  border: 1px dashed var(--el-border-color-lighter);
  border-radius: 4px;

  .download-actions {
    display: flex;
    gap: 12px;
    margin-top: 4px;
  }
}

.path-row {
  display: flex;
  align-items: center;
  gap: 8px;
  min-width: 0;
  max-width: 100%;

  .path-raw {
    overflow: hidden;
    white-space: nowrap;
    text-overflow: ellipsis;
    font-family: 'JetBrains Mono', Consolas, Menlo, monospace;
    font-size: 12px;
    color: var(--el-text-color-secondary);
  }

  .path-actions {
    display: flex;
    align-items: center;
    flex-shrink: 0;
  }
}

.link {
  color: var(--el-color-primary);
  text-decoration: none;
}
.link:hover {
  text-decoration: underline;
}
.json-content {
  word-break: break-all;
  overflow-wrap: anywhere;
  white-space: pre-wrap;
  font-family: monospace;
  max-height: 200px;
  overflow-y: auto;
}
:deep(.el-descriptions__cell) {
  min-width: 0;
  word-break: break-all;
}
:deep(.detail-label) {
  width: 120px;
  font-weight: bold;
}
</style>
