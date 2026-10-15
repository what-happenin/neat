<script setup lang="ts">
import { watch } from 'vue'
import { useRoute } from 'vue-router'
import PageContainer from '@/components/layout/PageContainer.vue'
import ChatHeader from './components/ChatHeader.vue'
import ChatInput from './components/ChatInput.vue'
import ChatMessageList from './components/ChatMessageList.vue'
import ChatSidebar from './components/ChatSidebar.vue'
import { useAiChat } from './composables/useAiChat'

/**
 * AI 对话页（高保真原型）。
 * 布局：左侧会话侧栏 + 右侧（头部 / 消息流 / 输入区）。
 * 业务逻辑收敛在 useAiChat：会话本地持久化、多轮提交、打字机、附件上传。
 */
const route = useRoute()
const {
  sessions,
  messages,
  activeSessionId,
  activeSession,
  input,
  sending,
  createSession,
  selectSession,
  removeSession,
  clearSession,
  sendMessage,
  uploadAttachment,
} = useAiChat()

/** 从生图工坊"带去对话"跳转：把 query.prompt 带入输入框 */
watch(
  () => route.query.prompt,
  (prompt) => {
    if (typeof prompt === 'string' && prompt.trim())
      input.value = prompt
  },
  { immediate: true },
)
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: 'AI 助手' }, { title: 'AI 对话' }]">
    <div class="chat-page">
      <ChatSidebar
        :sessions="sessions"
        :active-id="activeSessionId"
        class="chat-side"
        @create="createSession"
        @select="selectSession"
        @remove="removeSession"
      />

      <div class="chat-main">
        <ChatHeader
          :title="activeSession?.title ?? '新对话'"
          :message-count="messages.length"
          @clear="activeSession && clearSession(activeSession.id)"
        />
        <ChatMessageList :messages="messages" :sending="sending" class="chat-content" @use-template="text => sendMessage(text)" />
        <ChatInput
          v-model="input"
          :sending="sending"
          :upload="uploadAttachment"
          class="chat-footer"
          @send="sendMessage"
        />
      </div>
    </div>
  </PageContainer>
</template>

<style scoped lang="scss">
.chat-page {
  display: flex;
  gap: 0;
  height: calc(100vh - 130px);
  min-height: 480px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 8px;
  overflow: hidden;
  background: var(--el-bg-color);
}

.chat-side {
  width: 260px;
  flex-shrink: 0;
}

.chat-main {
  display: flex;
  flex-direction: column;
  flex: 1;
  min-width: 0;
}

.chat-content {
  min-height: 0;
}

.chat-footer {
  flex-shrink: 0;
}

/* 窄屏：隐藏侧栏，只保留对话区（原型阶段保证基本可用即可） */
@media only screen and (max-width: 768px) {
  .chat-side {
    display: none;
  }
  .chat-page {
    height: calc(100vh - 90px);
  }
}
</style>
