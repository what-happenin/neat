<script lang="ts" setup>
// 滑块验证码组件（T4 自绘，零依赖零版权）：拖拽拼图块到缺口即通过
// 实现说明：纯 CSS 绘制背景与缺口 + touch 事件换算偏移，不引入第三方库，
// 避免 uni-app 跨端（H5/小程序/App）canvas/手势差异与版权风险；
// 项目 MIT 开源，本组件即"开源可自托管"的演示方案，任意平台可跑。
// 用法：<SliderCaptcha @success="onSuccess" />
import { computed, ref } from 'vue'

defineOptions({
  name: 'SliderCaptcha',
})

const emit = defineEmits<{
  (e: 'success'): void
  (e: 'fail'): void
}>()

// ---- 缺口位置：随机产生（15% ~ 65% 区间，避免贴边） ----
function randomGap() {
  return 15 + Math.random() * 50
}

const gapPercent = ref(randomGap())
const gapLeftPx = ref(0)

// ---- 拖拽状态 ----
const trackWidth = ref(300)
const dragging = ref(false)
const startX = ref(0)
const offset = ref(0)
const status = ref<'idle' | 'dragging' | 'success'>('idle')
const failFlash = ref(false)

const KNOB_PX = 44
const maxOffset = computed(() => Math.max(0, trackWidth.value - KNOB_PX))

const knobStyle = computed(() => ({
  transform: `translateX(${Math.min(Math.max(offset.value, 0), maxOffset.value)}px)`,
}))

/** 拼图块：初始在轨道左端（跟随滑块），拖动时与滑块同步右移，目标落入缺口 */
const pieceStyle = computed(() => {
  const shift = Math.min(Math.max(offset.value, 0), maxOffset.value)
  return {
    transform: `translate(${shift}px, -50%)`,
  }
})

function measureTrack(e: any) {
  const el = e?.currentTarget
  if (el && el.offsetWidth > 0)
    trackWidth.value = el.offsetWidth
  gapLeftPx.value = (gapPercent.value / 100) * trackWidth.value
}

function onTouchStart(e: any) {
  if (status.value === 'success')
    return
  dragGStart(e)
}

function dragGStart(e: any) {
  dragging.value = true
  status.value = 'dragging'
  failFlash.value = false
  startX.value = e?.touches?.[0]?.clientX ?? 0
}

function onTouchMove(e: any) {
  if (!dragging.value)
    return
  const cur = e?.touches?.[0]?.clientX ?? 0
  offset.value = Math.min(Math.max(cur - startX.value, 0), maxOffset.value)
  if (typeof e?.preventDefault === 'function')
    e.preventDefault()
}

function onTouchEnd() {
  if (!dragging.value)
    return
  dragging.value = false
  const target = gapLeftPx.value
  const reach = offset.value
  if (Math.abs(reach - target) <= 6) {
    status.value = 'success'
    emit('success')
  }
  else {
    failFlash.value = true
    setTimeout(() => {
      failFlash.value = false
      offset.value = 0
      status.value = 'idle'
      reset()
    }, 420)
    emit('fail')
  }
}

function reset() {
  offset.value = 0
  status.value = 'idle'
  gapPercent.value = randomGap()
  gapLeftPx.value = (gapPercent.value / 100) * trackWidth.value
}
</script>

<template>
  <view class="slider-captcha">
    <!-- 缺口背景（模拟拼图底图），touch 在槽条上处理也可，这里承接 measure -->
    <view class="sc-track">
      <view
        class="sc-bg"
        @touchstart.capture="measureTrack"
      >
        <!-- 缺口的拼图块（随滑块同步移动，拖到原位即重合） -->
        <view
          class="sc-piece"
          :class="{ 'is-hit': status === 'success' }"
          :style="pieceStyle"
        >
          拼图
        </view>
        <!-- 缺口留白（拼图块的落点） -->
        <view
          class="sc-gap"
          :class="{ 'is-hit': status === 'success' }"
          :style="{ left: `${gapPercent}%` }"
        />
      </view>
    </view>

    <!-- 拖动滑块条 -->
    <view class="sc-bar">
      <view
        class="sc-knob"
        :class="{ 'is-success': status === 'success' }"
        :style="knobStyle"
        @touchstart.stop.prevent="onTouchStart"
        @touchmove.stop.prevent="onTouchMove"
        @touchend.stop="onTouchEnd"
        @touchcancel.stop="onTouchEnd"
      >
        <text class="sc-knob-icon">{{ status === 'success' ? '✓' : '⇢' }}</text>
      </view>
      <view class="sc-bar-text">
        {{ status === 'success' ? '验证通过' : '按住滑块拖到缺口处' }}
      </view>
    </view>

    <!-- 状态提示 -->
    <view v-if="failFlash" class="sc-tip is-fail">
      未对准缺口，请重试
    </view>
  </view>
</template>

<style lang="scss" scoped>
.slider-captcha {
  width: 100%;
}

.sc-track {
  position: relative;
  height: 160rpx;
  border-radius: var(--t-radius-md, 16rpx);
  overflow: hidden;
}

.sc-bg {
  position: relative;
  width: 100%;
  height: 100%;
  // 拼图底图：渐变 + 轻微斜纹，深色模式下跟随 token
  background:
    repeating-linear-gradient(
      120deg,
      transparent 0,
      transparent 14rpx,
      rgb(255 255 255 / 4%) 14rpx,
      rgb(255 255 255 / 4%) 28rpx
    ),
    var(--t-gradient-brand, linear-gradient(160deg, #1c1c1c 0%, #3d3d3d 100%));
  border-radius: var(--t-radius-md, 16rpx);
}

/* 缺口留白（拼图块的落点槽位） */
.sc-gap {
  position: absolute;
  top: 50%;
  width: 96rpx;
  height: 96rpx;
  border: 4rpx solid rgb(255 255 255 / 55%);
  border-radius: 12rpx;
  transform: translate(-50%, -50%);
  background-color: rgb(0 0 0 / 35%);
  box-shadow: 0 0 24rpx rgb(0 0 0 / 25%) inset;

  &.is-hit {
    border-color: var(--t-success, #67c23a);
  }
}

/* 拼图块：初始在轨道左端，随滑块右移，目标落入缺口 */
.sc-piece {
  position: absolute;
  top: 50%;
  left: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 96rpx;
  height: 96rpx;
  border-radius: 12rpx;
  font-size: 20rpx;
  color: rgb(255 255 255 / 90%);
  background-color: rgb(255 255 255 / 22%);
  transform: translate(0, -50%);
  will-change: transform;
  user-select: none;
  pointer-events: none;

  &.is-hit {
    background-color: rgb(103 194 58 / 55%);
    border: 2rpx solid var(--t-success, #67c23a);
  }
}

.sc-bar {
  position: relative;
  margin-top: 20rpx;
  height: 88rpx;
  border: 2rpx solid var(--t-border-strong, #dcdfe6);
  border-radius: 999rpx;
  background-color: var(--t-bg-fill, #f7f8fa);
  overflow: hidden;
}

.sc-bar-text {
  position: absolute;
  inset: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 24rpx;
  color: var(--t-text-aux, #999);
  pointer-events: none;
}

.sc-knob {
  position: absolute;
  top: 50%;
  left: 4rpx;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 76rpx;
  height: 76rpx;
  border-radius: 50%;
  background: var(--t-brand, #1c1c1c);
  color: var(--t-text-invert, #fff);
  box-shadow: 0 4rpx 12rpx rgb(0 0 0 / 24%);
  transform: translateY(-50%) translateX(0);
  z-index: 2;

  &.is-success {
    background-color: var(--t-success, #67c23a);
  }

  .sc-knob-icon {
    font-size: 32rpx;
    font-weight: 700;
  }
}

.sc-tip {
  margin-top: 16rpx;
  font-size: 22rpx;
  color: var(--t-danger, #f56c6c);
  text-align: center;
}
</style>
