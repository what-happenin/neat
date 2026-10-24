<script setup lang="ts">
import type { ImageHistoryItem } from '../composables/useImageStudio'
import { Delete, Download, MagicStick, Picture } from '@element-plus/icons-vue'
import { ref } from 'vue'
import { loadFile } from '@/utils/url/file-url'

/**
 * 图片展示区：当前生成结果（大图预览 + 下载）+ 历史记录（网格，可复用提示词/删除）。
 */
defineProps<{
  images: string[]
  history: ImageHistoryItem[]
  generating: boolean
}>()

const emit = defineEmits<{
  (e: 'removeHistory', index: number): void
  (e: 'goChat', prompt: string): void
}>()

/** 点击缩略图放大预览 */
const dialogVisible = ref(false)
const previewUrl = ref('')

function openPreview(url: string) {
  previewUrl.value = url
  dialogVisible.value = true
}

/** 下载图片（直接用全地址触发浏览器下载） */
function downloadUrl(url: string) {
  const anchor = document.createElement('a')
  anchor.href = loadFile(url)
  anchor.download = `ai-${Date.now()}.png`
  document.body.appendChild(anchor)
  anchor.click()
  document.body.removeChild(anchor)
}
</script>

<template>
  <div class="gallery">
    <!-- 当前生成结果 -->
    <template v-if="images.length > 0">
      <div class="section-title">
        生成结果
      </div>
      <el-empty v-if="generating" description="正在生成图片，请稍候…" />
      <div v-else class="result-grid">
        <div v-for="url in images" :key="url" class="result-item">
          <img :src="loadFile(url)" class="result-img" alt="生成结果" @click="openPreview(url)">
          <div class="result-actions">
            <el-button size="small" :icon="Download" @click="downloadUrl(url)">
              下载
            </el-button>
          </div>
        </div>
      </div>
    </template>

    <!-- 历史记录 -->
    <template v-if="history.length > 0">
      <div class="section-title">
        历史生成
        <span class="section-sub">（本地保存，最多 50 条）</span>
      </div>
      <div class="history-grid">
        <div v-for="(item, index) in history" :key="`${item.createdAt}-${index}`" class="history-item">
          <img
            v-if="item.urls[0]"
            :src="loadFile(item.urls[0])"
            class="history-img"
            :alt="item.prompt"
            @click="openPreview(item.urls[0])"
          >
          <div class="history-meta">
            <span class="history-prompt">{{ item.prompt }}</span>
            <span class="history-size">{{ item.size }}</span>
          </div>
          <div class="history-actions">
            <el-button size="small" text :icon="MagicStick" @click="emit('goChat', item.prompt)">
              用此提示词对话
            </el-button>
            <el-button size="small" text type="danger" :icon="Delete" @click="emit('removeHistory', index)" />
          </div>
        </div>
      </div>
    </template>

    <!-- 空态：引导占位，避免打开即空白 -->
    <el-empty
      v-if="images.length === 0 && history.length === 0 && !generating"
      description="输入提示词，点击「生成图片」开始"
      class="gallery-empty"
    >
      <template #image>
        <el-icon class="empty-icon" :size="56">
          <Picture />
        </el-icon>
      </template>
    </el-empty>

    <!-- 大图预览浮层 -->
    <el-dialog v-model="dialogVisible" width="auto" align-center destroy-on-close>
      <img :src="loadFile(previewUrl)" style="max-width: 720px; max-height: 70vh; border-radius: 6px;" alt="大图预览">
    </el-dialog>
  </div>
</template>

<style scoped lang="scss">
.gallery {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.section-title {
  font-size: 14px;
  font-weight: 600;
  color: var(--el-text-color-primary);
}

.section-sub {
  font-size: 12px;
  font-weight: 400;
  color: var(--el-text-color-secondary);
}

// 空态引导：占位填满避免右侧空白，图标用品牌色
.gallery-empty {
  min-height: 280px;
  border-radius: 8px;
  background: var(--el-fill-color-lighter);

  :deep(.empty-icon) {
    color: var(--el-color-primary-light-5);
  }
}

.result-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(320px, 1fr));
  gap: 14px;
}

.result-item {
  position: relative;

  .result-img {
    width: 100%;
    aspect-ratio: 1;
    object-fit: cover;
    border-radius: 8px;
    cursor: zoom-in;
  }

  .result-actions {
    display: flex;
    justify-content: center;
    margin-top: 8px;
  }
}

.history-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(180px, 1fr));
  gap: 14px;
}

.history-item {
  position: relative;
  border: 1px solid var(--el-border-color-light);
  border-radius: 8px;
  overflow: hidden;
  background: var(--el-bg-color);

  .history-img {
    width: 100%;
    aspect-ratio: 1;
    object-fit: cover;
    cursor: zoom-in;
    display: block;
  }

  .history-meta {
    padding: 8px;
    display: flex;
    flex-direction: column;
    gap: 2px;

    .history-prompt {
      font-size: 12px;
      color: var(--el-text-color-primary);
      display: -webkit-box;
      -webkit-line-clamp: 2;
      -webkit-box-orient: vertical;
      overflow: hidden;
    }

    .history-size {
      font-size: 11px;
      color: var(--el-text-color-secondary);
    }
  }

  .history-actions {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 0 4px 4px;
  }
}
</style>
