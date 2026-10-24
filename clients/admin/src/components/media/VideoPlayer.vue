<script setup lang="ts">
/**
 * 视频播放器薄封装（后台文件资产预览场景）
 *
 * 选型说明：场景为后台管理员自看（mp4/webm 为主），现代浏览器原生控件已含
 * 进度/音量/全屏/倍速，故用原生 <video> 薄封装，零新增依赖。
 * 未来出现统一皮肤/键位美化诉求再叠加 plyr（组件接口不变可无痛替换），
 * 流媒体需求出现后再组合引入 hls.js。
 *
 * 播放链路：assets 存的 path 是相对路径（本地 /upload/* 或 OSS 公共读 key），
 * 由 loadFile 统一拼成绝对地址，本地与 OSS 单活，不走后端 GetAsync 代理（避免全量 MemoryStream）。
 */
import { computed, onBeforeUnmount, ref, watch } from 'vue'
import { loadFile } from '@/utils/url/file-url'

const props = withDefaults(defineProps<{
  /** 相对资产路径（内部走 loadFile 拼绝对地址） */
  src?: string | null
  /** 封面图（可选预留，本期不生成海报） */
  poster?: string | null
  /** 是否自动播放（弹窗场景建议 false，否则浏览器静音策略可能拦截） */
  autoplay?: boolean
  /** 是否静音（自动播放时必须配合 muted 才可能拉起） */
  muted?: boolean
  /** 是否显示原生控件 */
  controls?: boolean
}>(), {
  src: '',
  poster: '',
  autoplay: false,
  muted: false,
  controls: true,
})

const videoRef = ref<HTMLVideoElement>()
/** 加载失败（格式不支持 / 地址 4xx 等）时降级提示 */
const failed = ref(false)

const videoUrl = computed(() => loadFile(props.src))
const posterUrl = computed(() => loadFile(props.poster))

// src 变化时重置失败态（弹窗内切换资产可重新尝试）
watch(() => props.src, () => { failed.value = false })

function handleError() {
  failed.value = true
}

/** 卸载时释放播放器：停止播放并让出 src，防止列表多实例在后台继续解码/加载 */
function cleanup() {
  const el = videoRef.value
  if (!el) 
return
  el.pause()
  el.removeAttribute('src')
  el.load()
}

// 组件随弹窗 v-if 挂载/卸载：卸载即清理
onBeforeUnmount(cleanup)

defineExpose({
  cleanup,
})
</script>

<template>
  <div class="video-player">
    <video
      v-if="!failed"
      ref="videoRef"
      class="video-player__video"
      :src="videoUrl"
      :poster="posterUrl || undefined"
      :controls="controls"
      :autoplay="autoplay"
      :muted="muted"
      playsinline
      preload="metadata"
      @error="handleError"
    />
    <el-empty v-else :description="$t('components.media.videoFormatError')" :image-size="80" />
  </div>
</template>

<style scoped>
.video-player {
  width: 100%;
  background: #000;
  border-radius: var(--el-border-radius-base);
  overflow: hidden;
}
.video-player__video {
  display: block;
  width: 100%;
  max-height: 60vh;
  object-fit: contain;
  background: #000;
}
</style>
