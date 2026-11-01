<script setup lang="ts">
import type { ChatAttachment } from '../composables/useAiChat'
import { Picture, Promotion, VideoCamera, VideoPause } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { ref } from 'vue'
import { CHAT_ATTACHMENT_ENABLED } from '@/constants/ai'

/**
 * 输入区：多行输入（Enter 发送 / Shift+Enter 换行）+ 发送/停止。
 * 附件入口由 CHAT_ATTACHMENT_ENABLED 控制：当前附件不参与模型推理，默认隐藏。
 */

/** 待发送附件（本地展示态，发送时逐个上传） */
interface PendingAttachment {
  type: 'image' | 'video'
  name: string
  file: File
  /** 本地预览地址（图片用 objectURL，video 用空） */
  previewUrl: string
}

const props = defineProps<{
  modelValue: string
  sending: boolean
  /** 上传单个附件（返回后端 filePath）；附件入口关闭时可不传 */
  upload?: (file: File) => Promise<ChatAttachment>
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: string): void
  (e: 'send', content: string, attachments: ChatAttachment[]): void
  (e: 'stop'): void
}>()

const attachmentInputRef = ref<HTMLInputElement | null>(null)
const pendingAttachments = ref<PendingAttachment[]>([])

/** 选择文件：仅接受图片/视频，限制单条 5 个、单文件 20MB */
function handleFileSelect(event: Event) {
  const input = event.target as HTMLInputElement
  const files = Array.from(input.files ?? [])
  input.value = '' // 允许重复选择同一文件

  const allowed = files.filter(file => file.type.startsWith('image/') || file.type.startsWith('video/'))
  const rejected = files.length - allowed.length
  if (rejected > 0)
    ElMessage.warning(`已忽略 ${rejected} 个非图片/视频文件`)

  for (const file of allowed) {
    if (pendingAttachments.value.length >= 5) {
      ElMessage.warning('单条消息最多携带 5 个附件')
      break
    }
    if (file.size > 20 * 1024 * 1024) {
      ElMessage.warning(`附件「${file.name}」超过 20MB，已跳过`)
      continue
    }
    const isImage = file.type.startsWith('image/')
    pendingAttachments.value.push({
      type: isImage ? 'image' : 'video',
      name: file.name,
      file,
      previewUrl: isImage ? URL.createObjectURL(file) : '',
    })
  }
}

/** 移除待发送附件（同时释放 objectURL） */
function removeAttachment(index: number) {
  const attach = pendingAttachments.value[index]
  if (attach?.previewUrl)
    URL.revokeObjectURL(attach.previewUrl)
  pendingAttachments.value.splice(index, 1)
}

/** 逐项上传后连同文本一起发送；任一失败则保留附件让用户重试 */
async function handleSend() {
  const text = props.modelValue
  if ((!text.trim() && pendingAttachments.value.length === 0) || props.sending)
    return

  try {
    const uploaded: ChatAttachment[] = []
    if (props.upload) {
      for (const attach of pendingAttachments.value) {
        uploaded.push(await props.upload(attach.file))
      }
    }
    emit('send', text, uploaded)
    pendingAttachments.value.forEach(attach => attach.previewUrl && URL.revokeObjectURL(attach.previewUrl))
    pendingAttachments.value = []
  }
  catch {
    // 上传失败内部已提示，此处保留附件原样，用户可重试
  }
}

/** Enter 发送；Shift+Enter 换行 */
function handleKeydown(event: KeyboardEvent) {
  if (event.key === 'Enter' && !event.shiftKey) {
    event.preventDefault()
    handleSend()
  }
}
</script>

<template>
  <div class="chat-input">
    <!-- 附件预览（开关关闭时不渲染） -->
    <div v-if="CHAT_ATTACHMENT_ENABLED && pendingAttachments.length > 0" class="attachment-preview">
      <div v-for="(attach, index) in pendingAttachments" :key="index" class="attachment-item">
        <img v-if="attach.type === 'image'" :src="attach.previewUrl" class="attachment-thumb" :alt="attach.name">
        <el-icon v-else class="attachment-video-icon">
          <VideoCamera />
        </el-icon>
        <span class="attachment-name">{{ attach.name }}</span>
        <span class="attachment-remove" @click="removeAttachment(index)">×</span>
      </div>
    </div>

    <div class="input-row">
      <el-tooltip v-if="CHAT_ATTACHMENT_ENABLED" content="上传图片/视频">
        <el-button text :icon="Picture" aria-label="上传附件" @click="attachmentInputRef?.click()" />
      </el-tooltip>

      <el-input
        :model-value="modelValue"
        type="textarea"
        :rows="1"
        resize="none"
        autosize
        :placeholder="sending ? '正在等待回复…' : '输入消息，Enter 发送，Shift+Enter 换行'"
        class="input-field"
        @update:model-value="emit('update:modelValue', $event)"
        @keydown="handleKeydown"
      />

      <el-button
        v-if="sending"
        type="danger"
        plain
        :icon="VideoPause"
        @click="emit('stop')"
      >
        停止
      </el-button>
      <el-button
        v-else
        type="primary"
        :icon="Promotion"
        :disabled="(!modelValue.trim() && pendingAttachments.length === 0) || sending"
        @click="handleSend"
      >
        发送
      </el-button>

      <input
        v-if="CHAT_ATTACHMENT_ENABLED"
        ref="attachmentInputRef"
        type="file"
        accept="image/*,video/*"
        multiple
        hidden
        @change="handleFileSelect"
      >
    </div>
  </div>
</template>

<style scoped lang="scss">
.chat-input {
  border-top: 1px solid var(--el-border-color-light);
  padding: 12px 16px 14px;
  background: var(--el-bg-color);
}

.attachment-preview {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-bottom: 8px;
}

.attachment-item {
  position: relative;
  display: flex;
  align-items: center;
  gap: 6px;
  padding: 4px 8px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 6px;
  font-size: 12px;
  color: var(--el-text-color-regular);
  background: var(--el-fill-color-lighter);
}

.attachment-thumb {
  width: 28px;
  height: 28px;
  object-fit: cover;
  border-radius: 4px;
}

.attachment-video-icon {
  font-size: 18px;
  color: var(--el-text-color-secondary);
}

.attachment-name {
  max-width: 140px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.attachment-remove {
  cursor: pointer;
  color: var(--el-text-color-secondary);
  font-size: 16px;
  line-height: 1;

  &:hover {
    color: var(--el-color-danger);
  }
}

.input-row {
  display: flex;
  align-items: flex-end;
  gap: 8px;
}

.input-field {
  flex: 1;
}

/* 输入框：浅灰底圆角卡片，聚焦时主题色描边（对话输入的高识别度反馈） */
:deep(.el-textarea__inner) {
  background: var(--el-fill-color-lighter);
  border: 1px solid transparent;
  border-radius: 10px;
  padding: 9px 12px;
  box-shadow: none;
  overflow-y: auto;
  transition: border-color 0.2s, box-shadow 0.2s;

  &:focus {
    border-color: var(--el-color-primary);
    box-shadow: 0 0 0 2px var(--el-color-primary-light-8);
    background: var(--el-bg-color);
  }
}
</style>
