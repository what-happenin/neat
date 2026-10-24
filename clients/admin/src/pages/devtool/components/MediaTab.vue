<script setup lang="ts">
import { reactive, ref } from 'vue'
import ImageGallery from '@/components/media/ImageGallery.vue'
import VideoPlayer from '@/components/media/VideoPlayer.vue'

// --- 演示视频源 ---
// 正常源用 CC0 公共样本（MDN interactive-examples），断网/被墙时自动落到降级态；
// 搭配一个必然失败的 /upload 路径演示 videoFormatError 降级文案。
const demoVideos = {
  /** 可正常播放的 CC0 演示视频 */
  ok: 'https://interactive-examples.mdn.mozilla.net/media/cc0-videos/flower.mp4',
  /** 故意指向不存在的站内路径，用于验证加载失败降级提示 */
  bad: '/upload/demo/not-exist.mp4',
}

// VideoPlayer 当前 props 值（便于改动后视觉回归）
interface DemoVideoProps {
  autoplay: boolean
  muted: boolean
  controls: boolean
}
const videoProps = reactive<DemoVideoProps>({
  autoplay: false,
  muted: false,
  controls: true,
})

// --- 演示图片来源 ---
// 内联 SVG 数据源：离线可用、不依赖外部图床；loadFile 对 data: 前缀直通
function svg(color: string, label: string): string {
  const body = `<svg xmlns="http://www.w3.org/2000/svg" width="800" height="800"><rect width="100%" height="100%" fill="${color}"/><text x="50%" y="50%" font-size="72" fill="#fff" text-anchor="middle" dominant-baseline="middle">${label}</text></svg>`
  return `data:image/svg+xml;charset=utf-8,${encodeURIComponent(body)}`
}

const DEMO_COLORS = ['#409eff', '#67c23a', '#e6a23c', '#f56c6c', '#909399']
const demoImages = DEMO_COLORS.map((color, index) => svg(color, String(index + 1).padStart(2, '0')))

// ImageGallery 当前 props 值（便于改动后视觉回归）
interface DemoGalleryProps {
  columns: number
  gap: number
  thumbFit: 'cover' | 'contain'
  showActions: boolean
}
const galleryProps = reactive<DemoGalleryProps>({
  columns: 0,
  gap: 8,
  thumbFit: 'cover',
  showActions: false,
})
const singleImage = ref([demoImages[0]])

// 网格列数选项（value=0 表示自适应）
const columnOptions = [
  { label: '自适应', value: 0 },
  { label: '2 列', value: 2 },
  { label: '3 列', value: 3 },
  { label: '4 列', value: 4 },
]

// 缩略图裁切选项
const fitOptions = [
  { label: 'cover（填满裁切）', value: 'cover' },
  { label: 'contain（完整显示）', value: 'contain' },
]
</script>

<template>
  <div class="component-group">
    <el-row :gutter="20">
      <el-col :span="12">
        <el-card shadow="hover" header="VideoPlayer (正常播放)">
          <VideoPlayer :src="demoVideos.ok" :autoplay="videoProps.autoplay" :muted="videoProps.muted" :controls="videoProps.controls" />
          <div class="value-display text-ellipsis">
            src: {{ demoVideos.ok }}
          </div>
        </el-card>
      </el-col>
      <el-col :span="12">
        <el-card shadow="hover" header="VideoPlayer (加载失败降级)">
          <VideoPlayer :src="demoVideos.bad" />
          <div class="value-display text-ellipsis">
            src: {{ demoVideos.bad }}
            <br>
            props: autoplay=false / muted=false / controls=true → 失败走 el-empty 降级文案
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-row :gutter="20" class="mt-20">
      <el-col :span="12">
        <el-card shadow="hover" header="ImageGallery (单图 · 可点击放大)">
          <ImageGallery
            :urls="singleImage"
            :columns="galleryProps.columns"
            :gap="galleryProps.gap"
            :thumb-fit="galleryProps.thumbFit"
            :show-actions="galleryProps.showActions"
          />
          <div class="value-display text-ellipsis">
            urls: 共 1 张 → {{ singleImage[0].slice(0, 56) }}…
          </div>
        </el-card>
      </el-col>
      <el-col :span="12">
        <el-card shadow="hover" header="ImageGallery (多图网格 · 灯箱切换/缩放/旋转)">
          <ImageGallery
            :urls="demoImages"
            :columns="galleryProps.columns"
            :gap="galleryProps.gap"
            :thumb-fit="galleryProps.thumbFit"
            :show-actions="galleryProps.showActions"
          />
          <div class="value-display text-ellipsis">
            urls: 共 {{ demoImages.length }} 张
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- 演示参数面板：改动即时反映到上方两组组件，用于视觉回归 -->
    <el-card shadow="never" class="mt-20 demo-panel">
      <template #header>
        <div class="demo-panel__header">
          <span class="demo-panel__title">演示参数</span>
          <el-tag size="small" type="info" effect="plain">
            改动即生效 · 回归参考
          </el-tag>
        </div>
      </template>

      <div class="demo-panel__body">
        <div class="demo-control">
          <span class="demo-control__label">网格列数</span>
          <el-segmented v-model="galleryProps.columns" :options="columnOptions" size="small" />
        </div>

        <div class="demo-control">
          <span class="demo-control__label">缩略图裁切</span>
          <el-segmented v-model="galleryProps.thumbFit" :options="fitOptions" size="small" />
        </div>

        <div class="demo-control demo-control--gap">
          <span class="demo-control__label">间距 {{ galleryProps.gap }}px</span>
          <el-slider v-model="galleryProps.gap" :min="0" :max="24" :step="2" class="gap-slider" />
        </div>

        <div class="demo-control demo-control--tags">
          <el-tag size="small" effect="plain">
            columns: {{ galleryProps.columns || '自适应' }}
          </el-tag>
          <el-tag size="small" effect="plain">
            thumbFit: {{ galleryProps.thumbFit }}
          </el-tag>
          <el-tag size="small" effect="plain">
            showActions: {{ galleryProps.showActions }}
          </el-tag>
        </div>
      </div>
    </el-card>
  </div>
</template>

<style lang="scss" scoped>
.component-group {
  padding: 10px;
}
.mt-20 { margin-top: 20px; }

// 演示参数面板：横向排布 + 弹性换行，标签与控件垂直居中对齐
.demo-panel {
  &__header {
    display: flex;
    align-items: center;
    gap: 8px;
  }
  &__title {
    font-size: 14px;
    font-weight: 600;
  }
  &__body {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    gap: 12px 40px;
  }
}
.demo-control {
  display: flex;
  align-items: center;
  gap: 10px;

  &__label {
    font-size: 13px;
    color: var(--el-text-color-regular);
    white-space: nowrap;
  }
  &--gap {
    flex: 0 0 auto;
  }
  &--tags {
    margin-left: auto;
    flex-wrap: wrap;
  }
}
.gap-slider {
  width: 160px;
}
.value-display {
  margin-top: 10px;
  padding: 8px;
  background-color: #f4f4f5;
  border-radius: 4px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
  font-family: monospace;
  line-height: 1.6;
}
.text-ellipsis {
  white-space: normal;
  word-break: break-all;
}
</style>
