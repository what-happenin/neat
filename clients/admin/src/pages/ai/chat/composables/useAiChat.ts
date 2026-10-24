import type { AiChatMessageDto } from '@/api/generated/system'
import { ElMessage } from 'element-plus'
import { computed, onMounted, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { AiApi } from '@/api/generated/system'
import service from '@/request/http'

/** 消息附件（上传后得到的 filePath，展示时用 loadFile 拼全地址） */
export interface ChatAttachment {
  type: 'image' | 'video'
  /** file-assets 上传返回的文件相对路径 */
  url: string
  name: string
}

/** 聊天消息：后端 DTO + 前端展示字段（附件 / 打字机状态） */
export interface ChatMessage extends AiChatMessageDto {
  id: string
  attachments?: ChatAttachment[]
  streaming?: boolean
}

/** 会话：localStorage 本地持久化（后端无会话接口，本轮原型先在本地保存） */
export interface ChatSession {
  id: string
  title: string
  createdAt: number
  messages: ChatMessage[]
}

const aiApi = createApi(AiApi)
const STORAGE_KEY = 'ai.chat.sessions.v1'

/** 可读错误兜底（http 拦截器已统一弹错，此处不再提示，仅向上提供文案） */
function errorText(error: unknown): string {
  const detail = (error as { response?: { data?: { message?: string } } })?.response?.data?.message
  return detail || '请求失败，请稍后重试'
}

/** 临时唯一 id */
function uid(prefix: string): string {
  return `${prefix}_${Date.now()}_${Math.random().toString(36).slice(2, 8)}`
}

/** 读取本地会话（数据损坏时降级为空，不阻塞使用） */
function loadSessions(): ChatSession[] {
  try {
    const raw = localStorage.getItem(STORAGE_KEY)
    if (!raw)
      return []
    const parsed = JSON.parse(raw) as ChatSession[]
    return Array.isArray(parsed) ? parsed : []
  }
  catch {
    return []
  }
}

/** 持久化会话到 localStorage */
function saveSessions(sessions: ChatSession[]): void {
  localStorage.setItem(STORAGE_KEY, JSON.stringify(sessions))
}

/**
 * AI 对话核心逻辑：会话增删改查（本地持久化）、多轮消息提交、
 * 附件上传（走通用 file-assets 接口）、打字机式回复。
 * 页面只需组装组件，业务状态全部收口在此。
 */
export function useAiChat() {
  const sessions = ref<ChatSession[]>(loadSessions())
  const activeSessionId = ref('')
  const input = ref('')
  const sending = ref(false)

  /** 当前会话：无激活 id 时兜底取第一个，保证始终有可聊会话 */
  const activeSession = computed<ChatSession | undefined>(
    () => sessions.value.find(session => session.id === activeSessionId.value) ?? sessions.value[0],
  )

  /** 会话列表（新建在前） */
  const sessionList = computed(() => [...sessions.value].sort((a, b) => b.createdAt - a.createdAt))

  /** 当前会话消息（组件渲染源） */
  const messages = computed(() => activeSession.value?.messages ?? [])

  /** 不可变更新会话列表并持久化（对齐项目不可变性红线） */
  function persist(updater: (list: ChatSession[]) => ChatSession[]): void {
    sessions.value = updater(sessions.value)
    saveSessions(sessions.value)
  }

  function patchSession(id: string, updater: (session: ChatSession) => ChatSession): void {
    persist(list => list.map(session => (session.id === id ? updater(session) : session)))
  }

  /** 新建会话（置顶并激活） */
  function createSession(): void {
    const session: ChatSession = { id: uid('session'), title: '新对话', createdAt: Date.now(), messages: [] }
    persist(list => [session, ...list])
    activeSessionId.value = session.id
    input.value = ''
  }

  /** 首次进入自动建一个空会话，保证界面不是空白 */
  onMounted(() => {
    if (sessions.value.length === 0)
      createSession()
  })

  function selectSession(id: string): void {
    activeSessionId.value = id
  }

  /** 删除会话（若删除的是当前会话则退回"无激活"，自动落到第一个） */
  function removeSession(id: string): void {
    persist(list => list.filter(session => session.id !== id))
    if (activeSessionId.value === id)
      activeSessionId.value = ''
  }

  /** 清空会话消息（保留会话壳） */
  function clearSession(id: string): void {
    patchSession(id, session => ({ ...session, messages: [] }))
  }

  function createMessage(role: 'user' | 'assistant', payload: { content: string, attachments?: ChatAttachment[] }): ChatMessage {
    return {
      id: uid('msg'),
      role,
      content: payload.content,
      attachments: payload.attachments,
      streaming: role === 'assistant',
    }
  }

  /** 上传图片/视频 → 返回附件信息；失败已弹错，向上抛错误让输入区还原 */
  async function uploadAttachment(file: File): Promise<ChatAttachment> {
    const isImage = file.type.startsWith('image/')
    const formData = new FormData()
    formData.append('file', file)
    try {
      const res = await service<unknown, Array<{ filePath: string }>>({
        method: 'post',
        url: '/api/admin/system/file-assets',
        data: formData,
        headers: { 'Content-Type': 'multipart/form-data' },
      })
      const filePath = res[0]?.filePath
      if (!filePath)
        throw new Error('上传未返回文件地址')
      return { type: isImage ? 'image' : 'video', url: filePath, name: file.name }
    }
    catch (error) {
      ElMessage.error(`附件上传失败：${errorText(error)}`)
      throw error
    }
  }

  /** 打字机渐进输出；结束后关闭 streaming 标记 */
  async function playTyping(sessionId: string, messageId: string, fullText: string): Promise<void> {
    const text = fullText || '（模型未返回内容）'
    let partial = ''
    for (const char of text) {
      partial += char
      patchSession(sessionId, session => ({
        ...session,
        messages: session.messages.map(message =>
          message.id === messageId ? { ...message, content: partial, streaming: true } : message,
        ),
      }))
      await new Promise(resolve => setTimeout(resolve, 18))
    }
    patchSession(sessionId, session => ({
      ...session,
      messages: session.messages.map(message =>
        message.id === messageId ? { ...message, content: text, streaming: false } : message,
      ),
    }))
  }

  /**
   * 发送一条用户消息：
   * - 把整段历史拼进 messages 提交（接口为多轮格式，天然自带上下文）
   * - 附件仅作展示（本轮后端无图片通道），content 追加 `[附件：N 个]` 占位说明
   */
  async function sendMessage(content: string, attachments: ChatAttachment[] = []): Promise<void> {
    const session = activeSession.value
    const text = content.trim()
    if (!text || sending.value || !session)
      return

    const contentWithAttach = attachments.length > 0 ? `${text}\n[附件：${attachments.length} 个]` : text
    const userMessage = createMessage('user', { content: contentWithAttach, attachments })
    const assistantMessage = createMessage('assistant', { content: '' })
    const requestMessages: AiChatMessageDto[] = [
      ...session.messages.map(message => ({ role: message.role, content: message.content ?? '' })),
      { role: 'user', content: userMessage.content ?? '' },
    ]

    patchSession(session.id, currentSession => ({
      ...currentSession,
      title: currentSession.messages.length === 0 ? (text.slice(0, 16) || currentSession.title) : currentSession.title,
      messages: [...currentSession.messages, userMessage, assistantMessage],
    }))
    input.value = ''
    sending.value = true

    try {
      const res = await aiApi.apiAdminAiChatPost({ messages: requestMessages })
      await playTyping(session.id, assistantMessage.id, res.data.content ?? '（模型未返回内容）')
    }
    catch (error) {
      // 失败时把错误文案落到 assistant 消息，用户可直接看到原因
      patchSession(session.id, currentSession => ({
        ...currentSession,
        messages: currentSession.messages.map(message =>
          message.id === assistantMessage.id ? { ...message, content: errorText(error), streaming: false } : message,
        ),
      }))
    }
    finally {
      sending.value = false
    }
  }

  return {
    sessions: sessionList,
    activeSession,
    messages,
    activeSessionId,
    input,
    sending,
    createSession,
    selectSession,
    removeSession,
    clearSession,
    sendMessage,
    uploadAttachment,
  }
}
