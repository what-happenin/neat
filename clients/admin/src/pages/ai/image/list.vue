<script setup lang="ts">
import { useRouter } from 'vue-router'
import PageContainer from '@/components/layout/PageContainer.vue'
import ImageGallery from './components/ImageGallery.vue'
import ImagePromptForm from './components/ImagePromptForm.vue'
import { useImageStudio } from './composables/useImageStudio'

/**
 * 生图工坊页（高保真原型）：提示词 + 尺寸 → 文生图 → 结果展示 + 本地历史。
 * 支持历史条目一键"用此提示词对话"跳转到 AI 对话页。
 */
const router = useRouter()
const {
  prompt,
  size,
  sizeOptions,
  presets,
  generating,
  images,
  history,
  generate,
  removeHistory,
} = useImageStudio()

/** 携带提示词跳转 AI 对话页 */
function goChat(text: string) {
  router.push({ path: '/ai/chat', query: { prompt: text } })
}
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: 'AI 助手' }, { title: '生图工坊' }]">
    <div class="image-page">
      <div class="studio-panel">
        <div class="panel-title">
          生成设置
        </div>
        <ImagePromptForm
          v-model="prompt"
          :size="size"
          :sizes="sizeOptions"
          :generating="generating"
          :presets="presets"
          @update:size="size = $event"
          @generate="generate"
        />
      </div>

      <div class="studio-panel">
        <div class="panel-title">
          图片
        </div>
        <ImageGallery
          :images="images"
          :history="history"
          :generating="generating"
          @remove-history="removeHistory"
          @go-chat="goChat"
        />
      </div>
    </div>
  </PageContainer>
</template>

<style scoped lang="scss">
.image-page {
  display: flex;
  flex-direction: column;
  gap: 16px;
  max-width: 960px;
}

.studio-panel {
  padding: 16px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 8px;
  background: var(--el-bg-color);
}

.panel-title {
  margin-bottom: 12px;
  font-size: 14px;
  font-weight: 600;
  color: var(--el-text-color-primary);
}
</style>
