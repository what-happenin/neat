<script setup lang="ts">
import { computed, ref } from 'vue'
import { loadFile } from '@/utils/url/file-url'

/**
 * ImageGallery —— 通用图片只读展示组件（与 upload 系组件严格分离）
 *
 * 定位：文件资产 / 富文本 / 业务实体的多图展示场景。
 * 传原始路径（相对 /upload/* 或 OSS key），内部统一 loadFile 拼绝对地址；
 * data:/blob:/http 前缀直通。1 张 → 单图大图；N 张 → 网格缩略图；
 * 点击进 el-image-viewer 灯箱（缩放 / 旋转 / 键盘切换，teleported 挂 body）。
 *
 * 严格只读：不含上传 / 删除 / 编辑，需写操作的场景请用 upload/ImageUpload、upload/FileUpload。
 * showActions 为预留占位 prop（默认 false），后续扩展（如"下载 / 复制链接"）时再渲染操作区。
 */
export interface ImageGalleryProps {
  /** 原始图片路径集合（相对 / 绝对，内部 loadFile 拼接）；不传等同空集合 */
  urls?: string[]
  /** 网格列数；0 表示按容器宽度自适应（auto-fill 最小 160px） */
  columns?: number
  /** 网格间距（px） */
  gap?: number
  /** 缩略图裁切方式 */
  thumbFit?: 'cover' | 'contain'
  /** 是否渲染操作区（预留占位，本期固定只读展示） */
  showActions?: boolean
}

const props = withDefaults(defineProps<ImageGalleryProps>(), {
  urls: () => [],
  columns: 0,
  gap: 8,
  thumbFit: 'cover',
  showActions: false,
})

// 过滤空串并统一拼绝对地址（loadFile 对绝对地址 / data: / blob: 直通）
const resolved = computed(() => props.urls.filter(Boolean).map(url => loadFile(url)))
const empty = computed(() => resolved.value.length === 0)
const isSingle = computed(() => resolved.value.length === 1)

// 灯箱状态：v-if 挂载 / 销毁，关闭即重建，避免多实例残留
const viewerVisible = ref(false)
const viewerIndex = ref(0)

function openViewer(index: number) {
  viewerIndex.value = index
  viewerVisible.value = true
}

// 自适应列数：columns > 0 固定列，否则按最小 160px 自动填充
const gridStyle = computed(() => {
  const columns = props.columns > 0 ? props.columns : null
  return {
    gap: `${props.gap}px`,
    ...(columns
      ? { gridTemplateColumns: `repeat(${columns}, minmax(0, 1fr))` }
      : { gridTemplateColumns: 'repeat(auto-fill, minmax(160px, 1fr))' }),
  }
})
</script>

<template>
  <div class="image-gallery">
    <!-- 空态：无图可展示 -->
    <el-empty v-if="empty" class="image-gallery__empty" :image-size="80" />

    <!-- 单图：大图展示，可点击灯箱放大 -->
    <el-image
      v-else-if="isSingle"
      class="image-gallery__single"
      :src="resolved[0]"
      :fit="thumbFit"
      @click="openViewer(0)"
    />

    <!-- 多图网格（TransitionGroup：列数/数量变化时入场与位移平滑过渡，避免跳变） -->
    <TransitionGroup
      v-else
      tag="div"
      class="image-gallery__grid"
      name="gallery"
      :style="gridStyle"
    >
      <div
        v-for="(url, index) in resolved"
        :key="`${url}-${index}`"
        class="image-gallery__cell"
        @click="openViewer(index)"
      >
        <el-image
          class="image-gallery__thumb"
          :src="url"
          :fit="thumbFit"
          lazy
        />
      </div>
    </TransitionGroup>

    <!-- 操作区（预留占位，接入方可通过 #actions 插槽扩展） -->
    <div
      v-if="showActions && !empty"
      class="image-gallery__actions"
    >
      <slot name="actions" />
    </div>

    <!-- 灯箱：teleported 挂 body，关闭销毁重建 -->
    <el-image-viewer
      v-if="viewerVisible"
      :url-list="resolved"
      :initial-index="viewerIndex"
      teleported
      @close="viewerVisible = false"
    />
  </div>
</template>

<style scoped lang="scss">
.image-gallery {
  width: 100%;

  &__empty {
    background: #fff;
  }

  &__single {
    display: block;
    width: 100%;
    max-height: 420px;
    border-radius: var(--el-border-radius-base);
    overflow: hidden;
    cursor: zoom-in;
    background: var(--el-fill-color-light);
  }

  &__grid {
    display: grid;
    width: 100%;
  }

  &__cell {
    aspect-ratio: 1 / 1;
    border-radius: var(--el-border-radius-base);
    overflow: hidden;
    cursor: pointer;
    background: var(--el-fill-color-light);

    &:hover {
      box-shadow: 0 0 0 2px var(--el-color-primary);
    }
  }

  &__thumb {
    width: 100%;
    height: 100%;
    display: block;
  }

  &__actions {
    margin-top: 8px;
    display: flex;
    justify-content: flex-end;
    gap: 8px;
  }
}

// TransitionGroup 动画：入场淡入缩放 + 列数变化时的位移动画
.gallery-enter-from,
.gallery-leave-to {
  opacity: 0;
  transform: scale(0.92);
}
.gallery-enter-active {
  transition: opacity 0.25s ease, transform 0.25s ease;
}
.gallery-leave-active {
  transition: opacity 0.2s ease, transform 0.2s ease;
}
.gallery-move {
  transition: transform 0.3s ease;
}
</style>
