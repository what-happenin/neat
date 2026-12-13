import type { Ref } from 'vue'
import { computed, nextTick, onMounted, onUnmounted, ref, shallowRef, watch } from 'vue'
import service from '@/request/http'

export interface AnnouncementMarqueeItem {
  id: number
  title: string
  summary: string
  content: string
  pubTime?: string | null
}

const DAILY_CLOSE_KEY_PREFIX = 'announcement-marquee-closed'
// 跑马灯速度（px/s）：数值越小越慢；若需继续微调，优先改这里。
const DEFAULT_SPEED = 42

function buildTodayCloseKey(date = new Date()) {
  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${DAILY_CLOSE_KEY_PREFIX}-${year}-${month}-${day}`
}

// 关闭状态按“今日公告签名”保存：同一天若后台发了新公告，签名变化后会重新显示。
function readClosedSignatureForToday() {
  return localStorage.getItem(buildTodayCloseKey()) ?? ''
}

function buildMarqueeSignature(items: AnnouncementMarqueeItem[]) {
  return items
    .map(item => `${item.id}:${item.pubTime ?? ''}`)
    .join('|')
}

export function useAnnouncementMarquee(enabled: Readonly<Ref<boolean | null | undefined>>) {
  const items = ref<AnnouncementMarqueeItem[]>([])
  const activeItem = ref<AnnouncementMarqueeItem | null>(null)
  const detailVisible = shallowRef(false)
  const paused = shallowRef(false)
  const hiddenByUser = shallowRef(false)
  const offset = shallowRef(0)
  const contentWidth = shallowRef(0)
  const firstGroupRef = ref<HTMLElement | null>(null)

  const shouldRender = computed(() =>
    enabled.value !== false && !hiddenByUser.value && items.value.length > 0)

  const trackStyle = computed(() => ({
    transform: `translate3d(-${offset.value}px, 0, 0)`,
  }))

  let rafId = 0
  let lastFrameTime = 0
  let requestId = 0

  function stopAnimation() {
    if (rafId) {
      cancelAnimationFrame(rafId)
      rafId = 0
    }
  }

  function startAnimation() {
    if (rafId || paused.value || !shouldRender.value || contentWidth.value <= 0) {
      return
    }

    lastFrameTime = performance.now()
    rafId = requestAnimationFrame(step)
  }

  function step(timestamp: number) {
    const delta = (timestamp - lastFrameTime) / 1000
    lastFrameTime = timestamp
    offset.value += DEFAULT_SPEED * delta
    if (offset.value >= contentWidth.value) {
      offset.value -= contentWidth.value
    }
    rafId = requestAnimationFrame(step)
  }

  async function measureTrack() {
    await nextTick()
    contentWidth.value = firstGroupRef.value?.scrollWidth ?? 0
    if (contentWidth.value > 0 && offset.value >= contentWidth.value) {
      offset.value = offset.value % contentWidth.value
    }
    stopAnimation()
    startAnimation()
  }

  async function load() {
    const currentRequestId = ++requestId
    if (enabled.value === false) {
      hiddenByUser.value = false
      stopAnimation()
      items.value = []
      return
    }

    try {
      const res = await service.get('/api/admin/notification/announcements/marquee?top=5')
      const nextItems = Array.isArray(res) ? (res as AnnouncementMarqueeItem[]) : []
      const currentSignature = buildMarqueeSignature(nextItems)
      // 只校验“请求仍是最新 + 功能仍启用”；关闭动作靠 requestId 失效旧请求，
      // 同日新公告是否显示则由下方“签名是否一致”决定，不能直接用 hiddenByUser 短路。
      if (
        currentRequestId !== requestId
        || enabled.value === false
      ) {
        return
      }

      hiddenByUser.value = currentSignature.length > 0 && readClosedSignatureForToday() === currentSignature
      if (hiddenByUser.value) {
        stopAnimation()
        items.value = []
        return
      }

      items.value = nextItems
      offset.value = 0
      await measureTrack()
    }
    catch {
      if (currentRequestId !== requestId) {
        return
      }
      stopAnimation()
      items.value = []
    }
  }

  function onMouseEnter() {
    paused.value = true
    stopAnimation()
  }

  function onMouseLeave() {
    paused.value = false
    startAnimation()
  }

  function openDetail(item: AnnouncementMarqueeItem) {
    activeItem.value = item
    detailVisible.value = true
    stopAnimation()
  }

  function closeDetail() {
    detailVisible.value = false
    activeItem.value = null
    startAnimation()
  }

  function closeForToday() {
    const currentSignature = buildMarqueeSignature(items.value)
    if (!currentSignature) {
      return
    }

    requestId++
    hiddenByUser.value = true
    localStorage.setItem(buildTodayCloseKey(), currentSignature)
    stopAnimation()
    items.value = []
  }

  function syncDismissState() {
    if (enabled.value !== false) {
      void load()
    }
  }

  function handleResize() {
    void measureTrack()
  }

  onMounted(() => {
    window.addEventListener('resize', handleResize)
    window.addEventListener('focus', syncDismissState)
    document.addEventListener('visibilitychange', syncDismissState)
  })

  onUnmounted(() => {
    window.removeEventListener('resize', handleResize)
    window.removeEventListener('focus', syncDismissState)
    document.removeEventListener('visibilitychange', syncDismissState)
    stopAnimation()
  })

  watch(enabled, () => {
    void load()
  }, { immediate: true })

  return {
    items,
    activeItem,
    detailVisible,
    firstGroupRef,
    shouldRender,
    trackStyle,
    onMouseEnter,
    onMouseLeave,
    openDetail,
    closeDetail,
    closeForToday,
  }
}
