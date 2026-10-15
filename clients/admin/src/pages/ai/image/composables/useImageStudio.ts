import { ElMessage } from 'element-plus'
import { ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { AiApi } from '@/api/generated/system'

/** 生图历史条目（localStorage 本地保存） */
export interface ImageHistoryItem {
  prompt: string
  size: string
  urls: string[]
  createdAt: number
}

const aiApi = createApi(AiApi)
const STORAGE_KEY = 'ai.image.history.v1'

/** 可读错误兜底 */
function errorText(error: unknown): string {
  const detail = (error as { response?: { data?: { message?: string } } })?.response?.data?.message
  return detail || '生成失败，请稍后重试'
}

/** 读取本地历史（损坏时降级为空） */
function loadHistory(): ImageHistoryItem[] {
  try {
    const raw = localStorage.getItem(STORAGE_KEY)
    if (!raw)
      return []
    const parsed = JSON.parse(raw) as ImageHistoryItem[]
    return Array.isArray(parsed) ? parsed : []
  }
  catch {
    return []
  }
}

/**
 * 生图工坊核心逻辑：提示词 + 尺寸 → 调 ai/image 文生图 → 结果展示与本地历史。
 * loading（接口轮询等待）与历史持久化均收口在此。
 */
export function useImageStudio() {
  const prompt = ref('')
  const size = ref('1024*1024')
  const generating = ref(false)
  const images = ref<string[]>([])
  const history = ref<ImageHistoryItem[]>(loadHistory())

  /** 尺寸选项（与后端 ai/image size 参数对齐） */
  const sizeOptions = [
    { label: '1024 × 1024（方形）', value: '1024*1024' },
    { label: '1280 × 720（横版）', value: '1280*720' },
    { label: '720 × 1280（竖版）', value: '720*1280' },
  ]

  /** 示例提示词（快捷填充） */
  const presets = [
    { title: '产品海报', prompt: '现代 SaaS 产品海报，明亮背景，极简排版，品牌蓝主色调' },
    { title: '运营插图', prompt: '企业后台插图风格，扁平化，柔和渐变，科技感但不过度花哨' },
    { title: '封面插画', prompt: '知识库封面插画，简洁构图，专业办公环境，适合文档头图' },
  ]

  function persist(next: ImageHistoryItem[]): void {
    history.value = next
    localStorage.setItem(STORAGE_KEY, JSON.stringify(next))
  }

  /** 生成：成功写入 history（新在前，上限 50 条） */
  async function generate() {
    const text = prompt.value.trim()
    if (!text || generating.value)
      return
    generating.value = true
    images.value = []
    try {
      const res = await aiApi.apiAdminAiImagePost({ prompt: text, size: size.value })
      const urls = res.data?.urls ?? []
      images.value = urls
      if (urls.length === 0)
        ElMessage.warning('未生成图片，请调整描述后重试')
      persist([{ prompt: text, size: size.value, urls, createdAt: Date.now() }, ...history.value].slice(0, 50))
    }
    catch (error) {
      ElMessage.error(errorText(error))
    }
    finally {
      generating.value = false
    }
  }

  function removeHistory(index: number): void {
    const next = [...history.value]
    next.splice(index, 1)
    persist(next)
  }

  return {
    prompt,
    size,
    sizeOptions,
    presets,
    generating,
    images,
    history,
    generate,
    removeHistory,
  }
}
