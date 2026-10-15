<script setup lang="ts">
import type { Component } from 'vue'
import type { AiModuleKey } from './data'
import type { AiChatMessageDto, AiImageResponseDto } from '@/api/generated/system'
import { ElMessage } from 'element-plus'
import { computed, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { AiApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'
import AiChatPanel from './components/AiChatPanel.vue'
import AiImageStudio from './components/AiImageStudio.vue'
import AiKnowledgePanel from './components/AiKnowledgePanel.vue'
import AiModuleNav from './components/AiModuleNav.vue'
import AiPromptLibrary from './components/AiPromptLibrary.vue'
import {
  aiKnowledgeItems,
  
  aiModules,
  aiPromptTemplates,
  aiStylePresets
} from './data'

const aiApi = createApi(AiApi)
const activeModule = ref<AiModuleKey>('chat')

interface ChatMessage extends AiChatMessageDto {
  id: string
  streaming?: boolean
}

interface ChatSession {
  id: string
  title: string
  summary: string
  updatedAt: string
  messages: ChatMessage[]
}

/** 对话消息列表（user/assistant） */
const input = ref('')
const sending = ref(false)
const sessions = ref<ChatSession[]>([])
const activeSessionId = ref('')

/** 文生图状态 */
const prompt = ref('')
const size = ref('1024*1024')
const generating = ref(false)
const images = ref<string[]>([])

/** 尺寸选项 */
const sizeOptions = [
  { label: '1024 × 1024（方形）', value: '1024*1024' },
  { label: '1280 × 720（横版）', value: '1280*720' },
  { label: '720 × 1280（竖版）', value: '720*1280' },
]

initializeSessions()

function initializeSessions() {
  const firstSession = createSession('新对话')
  sessions.value = [firstSession]
  activeSessionId.value = firstSession.id
}

function createSession(title = '新对话'): ChatSession {
  return {
    id: `session_${Date.now()}_${Math.random().toString(36).slice(2, 8)}`,
    title,
    summary: '点击左下方输入框开始提问',
    updatedAt: '刚刚',
    messages: [],
  }
}

function createMessage(role: 'user' | 'assistant', content: string, streaming = false): ChatMessage {
  return {
    id: `msg_${Date.now()}_${Math.random().toString(36).slice(2, 8)}`,
    role,
    content,
    streaming,
  }
}

function currentTimeLabel(): string {
  return new Date().toLocaleTimeString('zh-CN', { hour: '2-digit', minute: '2-digit' })
}

function patchSession(sessionId: string, updater: (session: ChatSession) => ChatSession) {
  sessions.value = sessions.value.map(session =>
    session.id === sessionId ? updater(session) : session,
  )
}

function createNewSession() {
  const session = createSession()
  sessions.value = [session, ...sessions.value]
  activeSessionId.value = session.id
  input.value = ''
}

function selectSession(sessionId: string) {
  activeSessionId.value = sessionId
}

function updateSessionMeta(sessionId: string, latestText: string) {
  patchSession(sessionId, session => ({
    ...session,
    title: session.messages.filter(message => message.role === 'user').length <= 1
      ? latestText.slice(0, 16) || session.title
      : session.title,
    summary: latestText.slice(0, 24) || session.summary,
    updatedAt: currentTimeLabel(),
  }))
}

function setStreamingMessage(sessionId: string, messageId: string, content: string, streaming: boolean) {
  patchSession(sessionId, session => ({
    ...session,
    messages: session.messages.map(message =>
      message.id === messageId ? { ...message, content, streaming } : message,
    ),
    updatedAt: currentTimeLabel(),
  }))
}

async function playTypingEffect(sessionId: string, messageId: string, fullText: string) {
  const text = fullText || '（模型未返回内容）'
  let partial = ''
  for (const char of text) {
    partial += char
    setStreamingMessage(sessionId, messageId, partial, true)
    await new Promise(resolve => setTimeout(resolve, 18))
  }
  setStreamingMessage(sessionId, messageId, text, false)
  updateSessionMeta(sessionId, text)
}

const activeSession = computed(() =>
  sessions.value.find(session => session.id === activeSessionId.value) ?? sessions.value[0],
)

const chatModules = computed(() =>
  aiModules.filter(item => item.key !== 'chat'),
)

/** 从响应中提取可读错误信息（http 拦截器已统一弹错，此处兜底展示） */
function errorText(error: unknown): string {
  const detail = (error as { response?: { data?: { message?: string } } })?.response?.data?.message
  return detail || '请求失败，请稍后重试'
}

/** 发送对话消息 */
async function sendMessage() {
  const text = input.value.trim()
  const session = activeSession.value
  if (!text || sending.value || !session)
    return

  const userMessage = createMessage('user', text)
  const assistantMessage = createMessage('assistant', '', true)
  const requestMessages: AiChatMessageDto[] = [
    ...session.messages.map(message => ({ role: message.role, content: message.content })),
    { role: 'user', content: text },
  ]

  patchSession(session.id, currentSession => ({
    ...currentSession,
    messages: [...currentSession.messages, userMessage, assistantMessage],
    title: currentSession.messages.length === 0 ? text.slice(0, 16) || currentSession.title : currentSession.title,
    summary: '正在等待回复...',
    updatedAt: currentTimeLabel(),
  }))
  input.value = ''
  sending.value = true
  try {
    const res = await aiApi.apiAdminAiChatPost({ messages: requestMessages })
    await playTypingEffect(session.id, assistantMessage.id, res.data.content ?? '（模型未返回内容）')
  }
  catch (error) {
    const text = errorText(error)
    setStreamingMessage(session.id, assistantMessage.id, text, false)
    updateSessionMeta(session.id, text)
  }
  finally {
    sending.value = false
  }
}

/** 生成图片 */
async function generateImage() {
  if (!prompt.value.trim() || generating.value)
    return
  generating.value = true
  images.value = []
  try {
    const res = await aiApi.apiAdminAiImagePost({ prompt: prompt.value, size: size.value })
    const urls = (res.data as AiImageResponseDto | undefined)?.urls ?? []
    images.value = urls
    if (urls.length === 0)
      ElMessage.warning('未生成图片，请调整描述后重试')
  }
  catch (error) {
    ElMessage.error(errorText(error))
  }
  finally {
    generating.value = false
  }
}

function handleOpenModule(key: AiModuleKey) {
  activeModule.value = key
}

function handleUseTemplate(template: { content: string }) {
  input.value = template.content
  activeModule.value = 'chat'
}

function handleUseStylePreset(preset: { prompt: string }) {
  prompt.value = preset.prompt
  activeModule.value = 'image'
}

const modulesByKey = Object.fromEntries(aiModules.map(item => [item.key, item])) as Record<AiModuleKey, (typeof aiModules)[number]>

const moduleRegistry: Record<
  AiModuleKey,
  {
    title: string
    component: Component
    getProps: () => Record<string, unknown>
    getEvents: () => Record<string, (...args: any[]) => void>
  }
> = {
  chat: {
    title: modulesByKey.chat.title,
    component: AiChatPanel,
    getProps: () => ({
      input: input.value,
      sending: sending.value,
      messages: activeSession.value?.messages ?? [],
      templates: aiPromptTemplates,
      sessions: sessions.value,
      activeSessionId: activeSessionId.value,
      modules: chatModules.value,
    }),
    getEvents: () => ({
      'send': sendMessage,
      'useTemplate': handleUseTemplate,
      selectSession,
      'createSession': createNewSession,
      'openModule': handleOpenModule,
      'update:input': (value: string) => {
        input.value = value
      },
    }),
  },
  prompts: {
    title: modulesByKey.prompts.title,
    component: AiPromptLibrary,
    getProps: () => ({
      templates: aiPromptTemplates,
    }),
    getEvents: () => ({
      useTemplate: handleUseTemplate,
    }),
  },
  knowledge: {
    title: modulesByKey.knowledge.title,
    component: AiKnowledgePanel,
    getProps: () => ({
      items: aiKnowledgeItems,
    }),
    getEvents: () => ({}),
  },
  image: {
    title: modulesByKey.image.title,
    component: AiImageStudio,
    getProps: () => ({
      prompt: prompt.value,
      size: size.value,
      generating: generating.value,
      images: images.value,
      sizeOptions,
      stylePresets: aiStylePresets,
    }),
    getEvents: () => ({
      'generate': generateImage,
      'usePreset': handleUseStylePreset,
      'update:prompt': (value: string) => {
        prompt.value = value
      },
      'update:size': (value: string) => {
        size.value = value
      },
    }),
  },
}

const currentModule = computed(() => moduleRegistry[activeModule.value])
const currentTitle = computed(() => currentModule.value.title)
const currentProps = computed(() => currentModule.value.getProps())
const currentEvents = computed(() => currentModule.value.getEvents())
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: 'AI 模块' }, { title: currentTitle }]">
    <PageForm :title="currentTitle">
      <el-alert
        type="info"
        :closable="false"
        show-icon
        title="当前先重点看 AI 对话界面效果，同时为提示词库、知识库和生图工坊保留扩展入口。"
        style="margin-bottom: 16px;"
      />

      <div class="ai-container">
        <el-row :gutter="16">
          <el-col :xs="24" :xl="7">
            <AiModuleNav :items="aiModules" :active-key="activeModule" @select="handleOpenModule" />
          </el-col>

          <el-col :xs="24" :xl="17">
            <KeepAlive>
              <component
                :is="currentModule.component"
                v-bind="currentProps"
                v-on="currentEvents"
              />
            </KeepAlive>
          </el-col>
        </el-row>
      </div>
    </PageForm>
  </PageContainer>
</template>

<style scoped lang="scss">
.ai-container {
  min-height: 760px;
}
</style>
