<script setup lang="ts">
import type { Component } from 'vue'
import { ArrowLeftBold, ArrowRightBold, Close, Delete, RefreshRight, Remove } from '@element-plus/icons-vue'
import { computed, nextTick, onBeforeUnmount, onMounted, reactive, resolveDynamicComponent, useTemplateRef, watch } from 'vue'

/** 单个标签页的展示模型：标题、图标与是否允许关闭都由布局层提前算好。 */
export interface LayoutTabViewItem {
  key: string
  routeName: string
  title: string
  path: string
  icon?: string | null
  closable: boolean
}

/** 右键菜单状态：只记录可见性、定位点和当前命中的标签。 */
interface ContextMenuState {
  visible: boolean
  x: number
  y: number
  targetName: string
}

/** 横向滚动状态：除了左右可滚，还要区分“是否真的发生溢出”。 */
interface ScrollState {
  hasOverflow: boolean
  canScrollLeft: boolean
  canScrollRight: boolean
}

const props = defineProps<{
  tabs: LayoutTabViewItem[]
  activeKey: string
}>()

const emit = defineEmits<{
  select: [name: string]
  close: [name: string]
  refresh: [name: string]
  closeOthers: [name: string]
  closeAll: []
}>()

const contextMenu = reactive<ContextMenuState>({
  visible: false,
  x: 0,
  y: 0,
  targetName: '',
})
const scrollState = reactive<ScrollState>({
  hasOverflow: false,
  canScrollLeft: false,
  canScrollRight: false,
})
const tabsRootRef = useTemplateRef<HTMLDivElement>('tabsRoot')
let scrollWrapEl: HTMLElement | null = null
let resizeObserver: ResizeObserver | null = null
let rafId = 0
let scrollTimer = 0

const contextTab = computed(() => props.tabs.find(tab => tab.key === contextMenu.targetName) || null)
/** 只有真正溢出时才显示左右滚动按钮，避免无意义占位。 */
const showScrollActions = computed(() => scrollState.hasOverflow)

/** 关闭右键菜单并清空命中状态，避免下一次打开沿用旧目标。 */
function hideContextMenu() {
  contextMenu.visible = false
  contextMenu.targetName = ''
}

/** 右键标签时记录坐标，让菜单按点击位置原地弹出。 */
function handleContextMenu(tabName: string, event: MouseEvent) {
  event.preventDefault()
  contextMenu.visible = true
  contextMenu.targetName = tabName
  contextMenu.x = event.clientX
  contextMenu.y = event.clientY
}

function handleDocumentClick() {
  hideContextMenu()
}

/** 统一拿到 el-scrollbar 的内部滚动容器，便于按钮和滚轮逻辑复用。 */
function getScrollWrap() {
  return tabsRootRef.value?.querySelector('.el-scrollbar__wrap') as HTMLElement | null
}

/** 根据当前滚动容器的真实宽度，计算是否溢出以及左右边界状态。 */
function updateScrollState() {
  const wrap = scrollWrapEl || getScrollWrap()
  if (!wrap) {
    scrollState.hasOverflow = false
    scrollState.canScrollLeft = false
    scrollState.canScrollRight = false
    return
  }

  scrollState.hasOverflow = wrap.scrollWidth > wrap.clientWidth + 1
  scrollState.canScrollLeft = wrap.scrollLeft > 0
  scrollState.canScrollRight = wrap.scrollLeft + wrap.clientWidth < wrap.scrollWidth - 1
}

/** 把状态刷新调度到下一帧，等 DOM 与样式完全落定后再测量，避免首帧误判。 */
function scheduleUpdateScrollState() {
  if (rafId)
    cancelAnimationFrame(rafId)

  rafId = requestAnimationFrame(() => {
    rafId = 0
    updateScrollState()
  })
}

/** 当前激活标签切换后，自动滚动到可视区域内，减少“找不到当前标签”的感受。 */
function scrollActiveTabIntoView() {
  const activeTab = tabsRootRef.value?.querySelector<HTMLElement>('.layout-tab-item.is-active')
  activeTab?.scrollIntoView({ behavior: 'smooth', block: 'nearest', inline: 'nearest' })
}

/** 左右按钮滚动固定距离，并在滚动后重新计算边界状态。 */
function scrollTabs(offset: number) {
  const wrap = scrollWrapEl || getScrollWrap()
  if (!wrap)
    return

  wrap.scrollBy({ left: offset, behavior: 'smooth' })
  if (scrollTimer)
    window.clearTimeout(scrollTimer)

  scrollTimer = window.setTimeout(scheduleUpdateScrollState, 220)
}

/** 鼠标滚轮映射为横向滚动，方便标签较多时快速滑动。 */
function handleWheel(event: WheelEvent) {
  const wrap = scrollWrapEl || getScrollWrap()
  if (!wrap || !scrollState.hasOverflow || Math.abs(event.deltaY) <= Math.abs(event.deltaX))
    return

  event.preventDefault()
  wrap.scrollLeft += event.deltaY
  updateScrollState()
}

/** 菜单图标来自字符串配置，运行时解析成真正的 Vue 组件。 */
function resolveIcon(icon?: string | null): Component | null {
  if (!icon)
    return null

  return resolveDynamicComponent(icon) as Component
}

onMounted(() => {
  document.addEventListener('click', handleDocumentClick)
  scrollWrapEl = getScrollWrap()
  scrollWrapEl?.addEventListener('scroll', updateScrollState, { passive: true })
  window.addEventListener('resize', scheduleUpdateScrollState)

  if (tabsRootRef.value) {
    resizeObserver = new ResizeObserver(() => {
      scheduleUpdateScrollState()
    })
    resizeObserver.observe(tabsRootRef.value)
  }

  nextTick(() => {
    scrollActiveTabIntoView()
    scheduleUpdateScrollState()
  })
})

onBeforeUnmount(() => {
  document.removeEventListener('click', handleDocumentClick)
  scrollWrapEl?.removeEventListener('scroll', updateScrollState)
  scrollWrapEl = null
  window.removeEventListener('resize', scheduleUpdateScrollState)
  resizeObserver?.disconnect()
  resizeObserver = null

  if (scrollTimer)
    window.clearTimeout(scrollTimer)
  if (rafId)
    cancelAnimationFrame(rafId)
})

watch(
  () => props.tabs.map(tab => `${tab.key}:${tab.title}`).join('|'),
  async () => {
    await nextTick()
    scrollActiveTabIntoView()
    scheduleUpdateScrollState()
  },
  { immediate: true },
)

watch(
  () => props.activeKey,
  async () => {
    await nextTick()
    scrollActiveTabIntoView()
    scheduleUpdateScrollState()
  },
)
</script>

<template>
  <div ref="tabsRoot" class="layout-tabs" :class="{ 'has-scroll-actions': showScrollActions }">
    <el-scrollbar class="layout-tabs-scrollbar" @wheel="handleWheel">
      <div class="layout-tabs-list" role="tablist" :aria-label="$t('common.layoutTabs.ariaLabel')">
        <div
          v-for="tab in props.tabs"
          :key="tab.key"
          class="layout-tab-item"
          :class="{ 'is-active': tab.key === props.activeKey, 'is-closable': tab.closable }"
          @contextmenu="handleContextMenu(tab.key, $event)"
        >
          <button
            type="button"
            class="layout-tab-trigger"
            role="tab"
            :aria-selected="tab.key === props.activeKey"
            :tabindex="tab.key === props.activeKey ? 0 : -1"
            @click="emit('select', tab.key)"
          >
            <component :is="resolveIcon(tab.icon)" v-if="tab.icon" class="layout-tab-icon" />
            <span class="layout-tab-title">{{ tab.title }}</span>
          </button>
          <button
            v-if="tab.closable"
            type="button"
            class="layout-tab-close"
            :aria-label="`${$t('common.layoutTabs.closeCurrent')}: ${tab.title}`"
            @click.stop="emit('close', tab.key)"
          >
            <el-icon><Close /></el-icon>
          </button>
        </div>
      </div>
    </el-scrollbar>

    <div v-if="showScrollActions" class="layout-tabs-actions">
      <button
        type="button"
        class="tabs-scroll-button"
        :disabled="!scrollState.canScrollLeft"
        :aria-label="$t('common.layoutTabs.scrollLeft')"
        @click="scrollTabs(-220)"
      >
        <el-icon><ArrowLeftBold /></el-icon>
      </button>
      <button
        type="button"
        class="tabs-scroll-button"
        :disabled="!scrollState.canScrollRight"
        :aria-label="$t('common.layoutTabs.scrollRight')"
        @click="scrollTabs(220)"
      >
        <el-icon><ArrowRightBold /></el-icon>
      </button>
    </div>

    <div
      v-if="contextMenu.visible && contextTab"
      class="layout-tab-context-menu"
      :style="{ left: `${contextMenu.x}px`, top: `${contextMenu.y}px` }"
      @click.stop
    >
      <button type="button" class="context-menu-item" @click="emit('refresh', contextTab.key); hideContextMenu()">
        <el-icon><RefreshRight /></el-icon>
        {{ $t('common.layoutTabs.refresh') }}
      </button>
      <button
        type="button"
        class="context-menu-item"
        :disabled="!contextTab.closable"
        @click="emit('close', contextTab.key); hideContextMenu()"
      >
        <el-icon><Remove /></el-icon>
        {{ $t('common.layoutTabs.closeCurrent') }}
      </button>
      <button type="button" class="context-menu-item" @click="emit('closeOthers', contextTab.key); hideContextMenu()">
        <el-icon><Close /></el-icon>
        {{ $t('common.layoutTabs.closeOthers') }}
      </button>
      <button type="button" class="context-menu-item" @click="emit('closeAll'); hideContextMenu()">
        <el-icon><Delete /></el-icon>
        {{ $t('common.layoutTabs.closeAll') }}
      </button>
    </div>
  </div>
</template>

<style scoped lang="scss">
.layout-tabs {
  position: relative;
  border-bottom: 1px solid var(--el-border-color-lighter);
  background: var(--el-bg-color);
  padding-bottom: 2px;

  &.has-scroll-actions {
    padding-right: 76px;
  }
}

.layout-tabs-scrollbar {
  width: 100%;

  :deep(.el-scrollbar__wrap) {
    overflow-y: hidden;
  }

  :deep(.el-scrollbar__bar.is-horizontal) {
    left: 12px;
    right: 12px;
    bottom: 1px;
    height: 5px;
  }

  :deep(.el-scrollbar__thumb) {
    /* 与全局滚动条变量保持一致：加深可见度，默认态不依赖 hover */
    background-color: var(--el-scrollbar-thumb-color);
    border-radius: 999px;
  }
}

.layout-tabs.has-scroll-actions {
  .layout-tabs-scrollbar {
    :deep(.el-scrollbar__bar.is-horizontal) {
      right: 84px;
    }
  }
}

.layout-tabs-list {
  display: inline-flex;
  min-width: 100%;
  padding: 0 12px 4px;
  gap: 6px;
  white-space: nowrap;
}

.layout-tab-item {
  display: inline-flex;
  flex: 0 0 auto;
  align-items: center;
  gap: 6px;
  height: 36px;
  margin: 0;
  padding: 0 8px;
  border: 0;
  border-bottom: 2px solid transparent;
  background: transparent;
  color: var(--el-text-color-regular);
  cursor: pointer;
  transition: color 0.2s ease, background-color 0.2s ease, border-color 0.2s ease;

  &:hover {
    color: var(--el-text-color-primary);
    background: var(--el-fill-color-light);
  }

  &.is-active {
    color: var(--el-color-primary);
    border-bottom-color: var(--el-color-primary);
    background: color-mix(in srgb, var(--el-color-primary) 8%, transparent);
    .layout-tab-title {
      font-weight: 600;
    }
  }
}

.layout-tab-trigger {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  height: 100%;
  padding: 0;
  border: 0;
  background: transparent;
  color: inherit;
  cursor: pointer;
}

.layout-tab-icon {
  width: 14px;
  height: 14px;
  color: inherit;
}

.layout-tab-title {
  max-width: 148px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  font-size: 13px;
  line-height: 1;
}

.layout-tab-close {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 24px;
  height: 24px;
  padding: 0;
  border: 0;
  background: transparent;
  color: var(--el-text-color-placeholder);
  cursor: pointer;

  &:hover {
    color: var(--el-text-color-primary);
  }
}

.layout-tab-close :deep(svg) {
  width: 14px;
  height: 14px;
}

.layout-tabs-actions {
  position: absolute;
  top: 50%;
  right: 10px;
  display: inline-flex;
  gap: 6px;
  padding-left: 10px;
  transform: translateY(-50%);
  background: linear-gradient(90deg, transparent 0%, var(--el-bg-color) 18px, var(--el-bg-color) 100%);
}

.tabs-scroll-button {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 24px;
  height: 24px;
  padding: 0;
  border: 0;
  border-radius: 6px;
  background: transparent;
  color: var(--el-text-color-secondary);
  cursor: pointer;

  &:hover:not(:disabled) {
    background: var(--el-fill-color-light);
    color: var(--el-text-color-primary);
  }

  &:disabled {
    color: var(--el-text-color-disabled);
    cursor: not-allowed;
  }
}

.layout-tab-context-menu {
  position: fixed;
  z-index: 2100;
  min-width: 128px;
  padding: 6px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 8px;
  background: var(--el-bg-color);
  box-shadow: var(--el-box-shadow-light);
}

.context-menu-item {
  display: flex;
  align-items: center;
  gap: 8px;
  width: 100%;
  height: 32px;
  padding: 0 10px;
  border: 0;
  border-radius: 6px;
  background: transparent;
  color: var(--el-text-color-regular);
  font-size: 13px;
  text-align: left;
  cursor: pointer;

  &:hover {
    background: var(--el-fill-color-light);
    color: var(--el-color-primary);
  }

  &:disabled {
    color: var(--el-text-color-disabled);
    cursor: not-allowed;
  }
}
</style>
