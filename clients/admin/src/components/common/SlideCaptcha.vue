<script setup lang="ts">
/**
 * 滑块行为验证组件（Vue3 自研，协议对齐 LazySlideCaptcha 官方前端组件）
 *
 * 交互形态（参考 FastAPIAdmin 登录页）：
 *  - 常态只渲染一条紧凑入口按钮条（与输入框等高），不占登录页空间；
 *  - 点击入口展开居中弹层，弹层内展示背景图/滑块图并捕获拖动 → 收集轨迹 → 派发 finish 事件；
 *  - 校验通过后自动收起弹层，入口条变为"验证通过"常驻成功态。
 *
 * 职责边界：
 *  - 纯 UI 交互；接口调用（生成题面 / 校验轨迹）由父组件负责（与官方 Demo 同模式），
 *    组件仅暴露 startRequestGenerate / endRequestGenerate / startRequestVerify / endRequestVerify 状态机方法；
 *  - 贴图生成、缺口定位、轨迹判定全部在后端（LazySlideCaptcha），本组件不自研任何算法。
 */
import { computed, onBeforeUnmount, ref } from 'vue'

interface Props {
  /** 拖动条文字 / 弹层标题（未传 entryText 时兼作入口文案） */
  text?: string
  /** 入口按钮文案（验证通过前展示） */
  entryText?: string
  /** 验证通过提示 */
  successTip?: string
  /** 验证失败提示 */
  failTip?: string
  /** 是否显示"换一张"刷新入口 */
  showRefresh?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  text: '',
  entryText: '',
  successTip: '',
  failTip: '',
  showRefresh: true,
})

const emit = defineEmits<{
  /** 拖动结束：携带与后端 SlideCheckRequest 对齐的轨迹数据 */
  (e: 'finish', data: SlideTrackPayload): void
  /** 需要题面：入口首次展开、点击"换一张"时触发，父组件据此生成题面 */
  (e: 'refresh'): void
}>()

/** 与后端 SlideCheckRequest / LazySlideCaptcha SlideTrack 对齐的轨迹载荷 */
export interface SlideTrackPayload {
  backgroundImageWidth: number
  backgroundImageHeight: number
  sliderImageWidth: number
  sliderImageHeight: number
  startTime: Date
  endTime: Date
  tracks: { x: number, y: number, t: number }[]
}

const dragBarEl = ref<HTMLElement>()
const backgroundEl = ref<HTMLImageElement>()
const sliderEl = ref<HTMLImageElement>()
const progressEl = ref<HTMLElement>()
const handlerEl = ref<HTMLElement>()

/** 背景图（含凹槽，base64 data URL；由父组件经 endRequestGenerate 注入） */
const bgSrc = ref<string>()
/** 滑块图（base64 data URL；由父组件经 endRequestGenerate 注入） */
const pieceSrc = ref<string>()

/** 弹层是否展开 */
const open = ref(false)

const isMoving = ref(false)
const isPassing = ref(false)
const isFinish = ref(false)
const x = ref(0)
/** 起点横向坐标（用于计算相对位移） */
const startX = ref(0)
/** 起点纵向坐标（用于计算相对位移） */
const startY = ref(0)
/** 拖动开始时间（收集轨迹起点） */
const startSlidingTime = ref<Date>()
/** 拖动轨迹 */
const tracks = ref<{ x: number, y: number, t: number }[]>([])

/** 弹层标题 / 拖动条提示，验证失败后临时替换为失败文案 */
const failMessage = ref('')

/** 拼图区固定高度（用户偏好扁宽比例：只加宽、不加高，不再随背景图等比放大） */
const FIELD_HEIGHT = 200

/** 图片区高度（固定值，扁宽比例；后端仅按横向 percent 判定缺口，纵向不参与校验） */
const fieldHeight = computed(() => `${FIELD_HEIGHT}px`)

/** 验证提示是否展示（成功/失败浮层） */
const showTip = ref(false)
/** 生成中 / 校验中遮罩 */
const showLoading = ref(false)

/** 成功态自动收起弹层的定时器 */
let closeTimer: number | undefined

function reset() {
  x.value = 0
  bgSrc.value = undefined
  pieceSrc.value = undefined
  tracks.value = []
  isMoving.value = false
  isFinish.value = false
  showTip.value = false
  showLoading.value = false
  failMessage.value = ''
  if (progressEl.value)
    progressEl.value.style.width = '0px'
  if (sliderEl.value)
    sliderEl.value.style.left = '0px'
  if (handlerEl.value)
    handlerEl.value.style.left = '0px'
}

function removeEventListeners() {
  window.removeEventListener('touchmove', handleDragMoving)
  window.removeEventListener('touchend', handleDragFinish)
  window.removeEventListener('mousemove', handleDragMoving)
  window.removeEventListener('mouseup', handleDragFinish)
}

function handleDragStart(e: MouseEvent | TouchEvent) {
  if (isPassing.value || !bgSrc.value || !pieceSrc.value || isFinish.value)
    return
  window.addEventListener('touchmove', handleDragMoving, { passive: false })
  window.addEventListener('touchend', handleDragFinish)
  window.addEventListener('mousemove', handleDragMoving)
  window.addEventListener('mouseup', handleDragFinish)

  isMoving.value = true
  startSlidingTime.value = new Date()
  const pageX = e instanceof TouchEvent ? e.touches[0].pageX : e.pageX
  const pageY = e instanceof TouchEvent ? e.touches[0].pageY : e.pageY
  startX.value = pageX
  startY.value = pageY
  x.value = 0
}

function handleDragMoving(e: MouseEvent | TouchEvent) {
  const maxX = dragBarEl.value ? dragBarEl.value.offsetWidth - handlerEl.value!.offsetWidth : 0
  if (!isMoving.value || isPassing.value || !bgSrc.value || !pieceSrc.value || isFinish.value)
    return

  const pageX = e instanceof TouchEvent ? e.touches[0].pageX : e.pageX
  const pageY = e instanceof TouchEvent ? e.touches[0].pageY : e.pageY
  let offsetX = pageX - startX.value
  const offsetY = pageY - startY.value

  // 限制在拖动条范围内（handler 宽 = bar 高）
  offsetX = Math.max(0, Math.min(offsetX, maxX))

  x.value = offsetX
  if (sliderEl.value)
    sliderEl.value.style.left = `${offsetX}px`
  if (handlerEl.value)
    handlerEl.value.style.left = `${offsetX}px`
  if (progressEl.value && dragBarEl.value)
    progressEl.value.style.width = `${offsetX + (dragBarEl.value.offsetHeight / 2)}px`

  tracks.value.push({
    x: Math.round(offsetX),
    y: Math.round(offsetY),
    t: Date.now() - startSlidingTime.value!.getTime(),
  })
}

function handleDragFinish() {
  if (!isMoving.value || isPassing.value || !bgSrc.value || !pieceSrc.value || isFinish.value)
    return
  isMoving.value = false
  removeEventListeners()
  if (tracks.value.length === 0)
    return
  isFinish.value = true
  emit('finish', {
    backgroundImageWidth: backgroundEl.value?.offsetWidth || 0,
    backgroundImageHeight: backgroundEl.value?.offsetHeight || 0,
    sliderImageWidth: sliderEl.value?.offsetWidth || 0,
    sliderImageHeight: sliderEl.value?.offsetHeight || 0,
    startTime: startSlidingTime.value!,
    endTime: new Date(),
    tracks: tracks.value,
  })
}

function handleRefresh() {
  failMessage.value = ''
  reset()
  emit('refresh')
}

/** 点击入口 / 父组件主动打开弹层；无题面时请求生成 */
function openDialog() {
  if (isPassing.value)
    return
  open.value = true
  if (!bgSrc.value || !pieceSrc.value)
    emit('refresh')
}

/** 关闭弹层（遮罩 / 关闭按钮 / 校验成功后自动收起）；未通过时复位待验证状态 */
function closeDialog() {
  removeEventListeners()
  if (!isPassing.value)
    reset()
  open.value = false
}

/** 父组件开始请求生成题面时调用 */
function startRequestGenerate() {
  reset()
  showLoading.value = true
}

/** 父组件拿到题面后调用（src/sliderSrc 任一生成为 null 视为失败，交由父组件降级） */
function endRequestGenerate(src: string | null, sliderSrc: string | null) {
  showLoading.value = false
  if (!src || !sliderSrc) {
    reset()
    return
  }
  bgSrc.value = src
  pieceSrc.value = sliderSrc
  // 切图后强制复位拖动位置（换上新图片后 offsetWidth 需重新计算）
  x.value = 0
  if (sliderEl.value)
    sliderEl.value.style.left = '0px'
}

/** 父组件开始请求校验时调用 */
function startRequestVerify() {
  showLoading.value = true
}

/** 父组件拿到校验结果后调用（passing=true 常驻成功态，弹层自动收起） */
function endRequestVerify(passing: boolean) {
  showLoading.value = false
  isPassing.value = passing
  if (!passing)
    failMessage.value = props.failTip || ''
  showTip.value = true
  if (passing) {
    // 展示成功浮层后自动收起弹层，入口变通过态
    window.clearTimeout(closeTimer)
    closeTimer = window.setTimeout(() => {
      open.value = false
    }, 500)
  }
}

/** 组件挂起/销毁时清理全局事件与定时器（避免泄漏） */
function cleanup() {
  removeEventListeners()
  window.clearTimeout(closeTimer)
}

onBeforeUnmount(cleanup)

defineExpose({ startRequestGenerate, endRequestGenerate, startRequestVerify, endRequestVerify, reset, openDialog, closeDialog })
</script>

<template>
  <div class="slide-captcha">
    <!-- 常态：紧凑入口条（不占登录页空间；验证通过后常驻成功态） -->
    <button type="button" class="slide-entry" :class="{ 'is-pass': isPassing }" :disabled="isPassing" @click="openDialog">
      <svg
        v-if="!isPassing"
        class="slide-entry__icon"
        width="15"
        height="15"
        viewBox="0 0 24 24"
        xmlns="http://www.w3.org/2000/svg"
        aria-hidden="true"
      >
        <path fill="currentColor" d="M12 15.5a1.5 1.5 0 0 0 1.5-1.5c0-1.32-1.5-1.5-1.5-3.5-1.44 0-2 .6-2 1.5a1.5 1.5 0 0 0 1.5 1.5c.2 0 .37.05.5.13V15.5Zm0 4.5c-4.69 0-8.5-3.81-8.5-8.5S7.31 3 12 3s8.5 3.81 8.5 8.5S16.69 20 12 20Zm0-1.5c3.87 0 7-3.13 7-7s-3.13-7-7-7-7 3.13-7 7 3.13 7 7 7Z" />
      </svg>
      <svg
        v-else
        class="slide-entry__icon"
        width="15"
        height="15"
        viewBox="0 0 24 24"
        xmlns="http://www.w3.org/2000/svg"
        aria-hidden="true"
      >
        <path fill="currentColor" d="M9 16.17 4.83 12l-1.42 1.41L9 19 21 7l-1.41-1.41z" />
      </svg>
      <span class="slide-entry__text">{{ isPassing ? successTip : (entryText || text) }}</span>
      <svg
        v-if="!isPassing"
        class="slide-entry__arrow"
        width="12"
        height="12"
        viewBox="0 0 24 24"
        xmlns="http://www.w3.org/2000/svg"
        aria-hidden="true"
      >
        <path fill="currentColor" d="M8.59 16.59 13.17 12 8.59 7.41 10 6l6 6-6 6z" />
      </svg>
    </button>

    <!-- 展开弹层（居中卡片 + 全屏遮罩） -->
    <Teleport to="body">
      <div v-if="open" class="slide-overlay" @click.self="closeDialog">
        <div class="slide-dialog" role="dialog" aria-modal="true">
          <button v-if="!isPassing" type="button" class="slide-dialog__close" aria-label="close" @click="closeDialog">
            <svg width="14" height="14" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg" aria-hidden="true">
              <path fill="currentColor" d="M18.3 5.71 12 12l6.3 6.29-1.41 1.42L10.59 13.4 4.3 19.7l-1.41-1.41L9.17 12 2.88 5.71l1.41-1.42L10.59 10.6l6.3-6.3z" />
            </svg>
          </button>
          <p class="slide-dialog__title">
            {{ text }}
          </p>

          <!-- 图片区：背景图 + 可拖动滑块图 -->
          <div class="slide-field" :style="{ height: fieldHeight }">
            <img v-if="bgSrc" ref="backgroundEl" :src="bgSrc" class="slide-bg" alt="slider captcha background">
            <img
              v-if="pieceSrc"
              ref="sliderEl"
              :src="pieceSrc"
              class="slide-piece"
              alt="slider piece"
            >
            <!-- 生成中遮罩 -->
            <div v-if="showLoading" class="slide-mask slide-mask--loading">
              <span class="slide-spinner" />
            </div>
            <!-- 校验结果浮层（成功 / 失败） -->
            <div v-if="showTip && !showLoading" class="slide-mask" :class="isPassing ? 'is-pass' : 'is-fail'">
              <svg
                v-if="isPassing"
                width="28"
                height="28"
                viewBox="0 0 28 28"
                xmlns="http://www.w3.org/2000/svg"
                aria-hidden="true"
              >
                <g stroke="#fff" stroke-width="1.6" fill="none" stroke-linecap="round" stroke-linejoin="round">
                  <path d="M22.776 4.073A13.2 13.2 0 0 0 14 .75C6.682.75.75 6.682.75 14S6.682 27.25 14 27.25 27.25 21.318 27.25 14c0-.284-.009-.566-.027-.845" />
                  <path d="M7 12.5l7 7 13-13" />
                </g>
              </svg>
              <svg
                v-else
                width="28"
                height="28"
                viewBox="0 0 28 28"
                xmlns="http://www.w3.org/2000/svg"
                aria-hidden="true"
              >
                <g stroke="#fff" stroke-width="1.6" fill="none" stroke-linecap="round" stroke-linejoin="round">
                  <circle cx="14" cy="14" r="13.25" />
                  <path d="M8.75 8.75l10.5 10.5M19.25 8.75l-10.5 10.5" />
                </g>
              </svg>
              <div class="slide-mask__text">
                {{ isPassing ? successTip : (failMessage || failTip) }}
              </div>
            </div>
          </div>

          <!-- 拖动条 -->
          <div ref="dragBarEl" class="slide-bar">
            <div ref="progressEl" class="slide-progress" />
            <span class="slide-bar__text">{{ isPassing ? successTip : (failMessage || text) }}</span>
            <div
              ref="handlerEl"
              class="slide-handler"
              :class="{ 'is-locked': isPassing }"
              @mousedown.prevent="handleDragStart"
              @touchstart.prevent="handleDragStart"
            >
              <svg
                v-if="isPassing"
                width="16"
                height="16"
                viewBox="0 0 24 24"
                xmlns="http://www.w3.org/2000/svg"
                aria-hidden="true"
              >
                <path fill="currentColor" d="M9 16.17 4.83 12l-1.42 1.41L9 19 21 7l-1.41-1.41z" />
              </svg>
              <svg
                v-else
                width="18"
                height="18"
                viewBox="0 0 24 24"
                xmlns="http://www.w3.org/2000/svg"
                aria-hidden="true"
              >
                <path fill="currentColor" d="M12 4l-1.41 1.41L16.17 11H4v2h12.17l-5.58 5.59L12 20l8-8z" />
              </svg>
            </div>
          </div>

          <!-- 换一张 -->
          <div v-if="showRefresh && !isPassing" class="slide-actions">
            <button type="button" class="slide-refresh" @click="handleRefresh">
              <svg width="14" height="14" viewBox="0 0 20 20" xmlns="http://www.w3.org/2000/svg" aria-hidden="true">
                <path fill="currentColor" d="M10 4c2.05 0 3.91 1.04 5 2.68V5.5A1 1 0 0 1 17 5.5V8.5a1 1 0 0 1-1 1h-3a1 1 0 1 1 0-2h1.58A6 6 0 1 0 10 16c.88 0 1.73-.2 2.5-.57a1 1 0 0 1 .9 1.79A8 8 0 1 1 10 4Z" />
              </svg>
              <span>{{ $t('account.auth.loginSlideRefresh') }}</span>
            </button>
          </div>
        </div>
      </div>
    </Teleport>
  </div>
</template>

<style lang="scss" scoped>
.slide-captcha {
  user-select: none;
  width: 100%;
}

// ---- 常态入口条 ----
.slide-entry {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 6px;
  width: 100%;
  height: 40px;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 8px;
  background: #f7f8fa;
  color: rgba(28, 28, 28, 0.6);
  font-size: 14px;
  cursor: pointer;
  transition: border-color 0.2s, background-color 0.2s, color 0.2s;

  &:hover:not(:disabled) {
    border-color: var(--el-color-primary);
    color: var(--el-color-primary);
    background: color-mix(in srgb, var(--el-color-primary) 6%, #fff);
  }

  &:disabled {
    cursor: default;
    opacity: 1;
  }

  &.is-pass {
    border-color: color-mix(in srgb, var(--el-color-success) 45%, transparent);
    background: color-mix(in srgb, var(--el-color-success) 10%, #fff);
    color: var(--el-color-success);
  }
}

.slide-entry__icon {
  flex: none;
}

.slide-entry__text {
  line-height: 1;
}

.slide-entry__arrow {
  flex: none;
  opacity: 0.55;
}

// ---- 弹层遮罩 ----
.slide-overlay {
  position: fixed;
  inset: 0;
  z-index: 1905;
  display: flex;
  align-items: center;
  justify-content: center;
  background: rgba(0, 0, 0, 0.45);
  animation: slide-fade-in 0.18s ease-out;
}

// ---- 弹层卡片 ----
.slide-dialog {
  position: relative;
  width: 340px;
  max-width: calc(100vw - 40px);
  padding: 14px 14px 10px;
  border-radius: 12px;
  background: #fff;
  box-shadow: 0 12px 40px rgba(0, 0, 0, 0.22);
  animation: slide-pop-in 0.2s ease-out;
}

.slide-dialog__close {
  position: absolute;
  top: 8px;
  right: 8px;
  z-index: 3;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 24px;
  height: 24px;
  border: none;
  border-radius: 50%;
  background: transparent;
  color: rgba(28, 28, 28, 0.4);
  cursor: pointer;
  transition: color 0.2s, background-color 0.2s;

  &:hover {
    color: #fff;
    background: var(--el-color-danger);
  }
}

.slide-dialog__title {
  height: 20px;
  margin: 0 0 10px;
  padding-left: 2px;
  color: #303133;
  font-size: 13px;
  font-weight: 500;
  line-height: 20px;
}

@keyframes slide-fade-in {
  from {
    opacity: 0;
  }

  to {
    opacity: 1;
  }
}

@keyframes slide-pop-in {
  from {
    opacity: 0;
    transform: scale(0.96) translateY(6px);
  }

  to {
    opacity: 1;
    transform: scale(1) translateY(0);
  }
}

// ---- 图片区 ----
.slide-field {
  position: relative;
  width: 100%;
  overflow: hidden;
  border-radius: 8px;
  background: #f2f3f5;
}

.slide-bg {
  display: block;
  width: 100%;
  height: 100%;
  object-fit: cover;
}

// 滑块图绝对定位于背景图上层，left 由拖动位移驱动（top 随背景等比，滑块图内部已含裁切 Y 位）
.slide-piece {
  position: absolute;
  top: 0;
  left: 0;
  display: block;
  height: 100%;
  pointer-events: none;
}

// ---- 遮罩 / 状态浮层 ----
.slide-mask {
  position: absolute;
  inset: 0;
  z-index: 2;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 8px;
  background: rgba(28, 28, 28, 0.72);
  border-radius: 8px;
  color: #fff;

  &.is-pass {
    background: rgba(52, 199, 89, 0.82);
  }

  &.is-fail {
    background: rgba(255, 77, 79, 0.82);
  }

  &--loading {
    background: rgba(244, 245, 246, 0.85);
  }
}

.slide-mask__text {
  padding: 0 12px;
  font-size: 14px;
  line-height: 1.5;
  text-align: center;
}

.slide-spinner {
  width: 26px;
  height: 26px;
  border: 3px solid rgba(28, 28, 28, 0.18);
  border-top-color: var(--el-color-primary);
  border-radius: 50%;
  animation: slide-spin 0.7s linear infinite;
}

@keyframes slide-spin {
  to {
    transform: rotate(360deg);
  }
}

// ---- 拖动条 ----
.slide-bar {
  position: relative;
  display: flex;
  align-items: center;
  justify-content: center;
  height: 44px;
  margin-top: 10px;
  overflow: hidden;
  border-radius: 8px;
  background: #f2f3f5;
  color: rgba(28, 28, 28, 0.55);
}

.slide-progress {
  position: absolute;
  left: 0;
  height: 100%;
  width: 0;
  background: color-mix(in srgb, var(--el-color-primary) 12%, transparent);
}

.slide-bar__text {
  position: relative;
  z-index: 1;
  font-size: 13px;
  white-space: nowrap;
}

.slide-handler {
  position: absolute;
  top: 3px;
  left: 3px;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 38px;
  height: 38px;
  border-radius: 6px;
  background: #fff;
  color: var(--el-color-primary);
  cursor: grab;
  box-shadow: 0 2px 6px rgba(0, 0, 0, 0.12);
  transition: background-color 0.2s;

  &.is-locked {
    cursor: default;
    background: color-mix(in srgb, var(--el-color-success) 12%, #fff);
    color: var(--el-color-success);
  }

  &:active {
    cursor: grabbing;
  }
}

// ---- 换一张 ----
.slide-actions {
  display: flex;
  justify-content: flex-end;
  margin-top: 8px;
}

.slide-refresh {
  display: inline-flex;
  align-items: center;
  gap: 4px;
  border: none;
  background: transparent;
  padding: 2px;
  color: rgba(28, 28, 28, 0.6);
  font-size: 12px;
  cursor: pointer;
  transition: color 0.2s;

  &:hover {
    color: var(--el-color-primary);
  }
}
</style>
