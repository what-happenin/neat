<script setup lang="ts">
import type { AiModuleItem, AiPromptTemplateItem } from '../data'
import type { AiChatMessageDto } from '@/api/generated/system'
import { ChatDotRound, Search } from '@element-plus/icons-vue'
import { computed, nextTick, ref, watch } from 'vue'

interface ChatSessionItem {
  id: string
  title: string
  summary: string
  updatedAt: string
}

const props = defineProps<{
  input: string
  sending: boolean
  messages: AiChatMessageDto[]
  templates: AiPromptTemplateItem[]
  sessions: ChatSessionItem[]
  activeSessionId: string
  modules: AiModuleItem[]
}>()

const emit = defineEmits<{
  'send': []
  'useTemplate': [template: AiPromptTemplateItem]
  'update:input': [value: string]
  'selectSession': [sessionId: string]
  'createSession': []
  'openModule': [key: string]
}>()

const inputValue = computed({
  get: () => props.input,
  set: value => emit('update:input', value),
})

const endRef = ref<HTMLElement | null>(null)

watch(() => props.messages.map(item => `${item.role}:${item.content?.length ?? 0}`).join('|'), async () => {
  await nextTick()
  endRef.value?.scrollIntoView({ behavior: 'smooth', block: 'end' })
})
</script>

<template>
  <div class="chat-layout">
    <el-row :gutter="16">
      <el-col :xs="24" :xl="6">
        <el-card shadow="never" class="side-card">
          <template #header>
            <div class="session-head">
              <span class="section-title">会话列表</span>
              <el-button type="primary" plain size="small" @click="emit('createSession')">
                新建
              </el-button>
            </div>
          </template>

          <el-input placeholder="会话搜索预留" disabled>
            <template #prefix>
              <el-icon><Search /></el-icon>
            </template>
          </el-input>

          <div class="session-list">
            <button
              v-for="item in props.sessions"
              :key="item.id"
              type="button"
              class="session-item"
              :class="{ 'is-active': item.id === props.activeSessionId }"
              @click="emit('selectSession', item.id)"
            >
              <div class="session-title">
                {{ item.title }}
              </div>
              <div class="session-summary">
                {{ item.summary }}
              </div>
              <div class="session-time">
                {{ item.updatedAt }}
              </div>
            </button>
          </div>
        </el-card>

        <el-card shadow="never" class="side-card">
          <template #header>
            <div class="section-title">
              快捷提示
            </div>
          </template>

          <div class="template-list">
            <div v-for="item in props.templates.slice(0, 2)" :key="item.id" class="template-item">
              <div class="template-title">
                {{ item.title }}
              </div>
              <div class="template-scene">
                {{ item.scene }}
              </div>
              <div class="template-tags">
                <el-tag v-for="tag in item.tags" :key="tag" size="small" effect="plain">
                  {{ tag }}
                </el-tag>
              </div>
              <el-button text type="primary" @click="emit('useTemplate', item)">
                带入输入框
              </el-button>
            </div>
          </div>
        </el-card>

        <el-card shadow="never" class="side-card">
          <template #header>
            <div class="section-title">
              后续扩展
            </div>
          </template>

          <div class="module-list">
            <button
              v-for="item in props.modules"
              :key="item.key"
              type="button"
              class="module-item"
              @click="emit('openModule', item.key)"
            >
              <div class="module-title">
                {{ item.title }}
              </div>
              <div class="module-desc">
                {{ item.subtitle }}
              </div>
            </button>
          </div>
        </el-card>
      </el-col>

      <el-col :xs="24" :xl="18">
        <el-card shadow="never" class="chat-card">
          <template #header>
            <div class="chat-head">
              <div>
                <div class="section-title">
                  AI 助手
                </div>
                <div class="section-desc">
                  当前先重点打磨对话体验，提示词库、知识库和生图工坊都保留了扩展入口。
                </div>
              </div>
              <div class="header-tags">
                <el-tag effect="light" type="success">
                  界面预览
                </el-tag>
                <el-tag effect="light" type="warning">
                  会话未持久化
                </el-tag>
              </div>
            </div>
          </template>

          <el-scrollbar class="chat-messages">
            <div v-if="props.messages.length > 0" class="message-list">
              <div
                v-for="(message, index) in props.messages"
                :key="index"
                class="message-row"
                :class="message.role === 'user' ? 'is-user' : 'is-assistant'"
              >
                <div class="message-card">
                  <div class="message-author">
                    {{ message.role === 'user' ? '你' : 'AI 助手' }}
                  </div>
                  <div class="bubble">
                    {{ message.content }}
                    <span v-if="message.role === 'assistant' && (message as any).streaming" class="typing-cursor" />
                  </div>
                </div>
              </div>
            </div>
            <div v-else class="empty-state">
              <div class="empty-icon">
                <el-icon><ChatDotRound /></el-icon>
              </div>
              <div class="empty-title">
                AI 助手
              </div>
              <div class="empty-desc">
                现在先把对话界面打磨出来。你可以直接提问，也可以从下面的推荐问题开始。
              </div>
              <div class="quick-grid">
                <button
                  v-for="item in props.templates"
                  :key="item.id"
                  type="button"
                  class="quick-card"
                  @click="emit('useTemplate', item)"
                >
                  <div class="quick-title">
                    {{ item.title }}
                  </div>
                  <div class="quick-desc">
                    {{ item.scene }}
                  </div>
                </button>
              </div>
            </div>
            <div ref="endRef" />
          </el-scrollbar>

          <div class="chat-input">
            <el-input
              v-model="inputValue"
              type="textarea"
              :rows="4"
              resize="none"
              placeholder="输入你的问题，回车发送（Ctrl+Enter 换行）"
              @keydown.enter.exact.prevent="emit('send')"
            />
            <div class="chat-actions">
              <div class="input-tip">
                当前为前端流式展示效果，便于先看界面体验。
              </div>
              <el-button plain @click="emit('update:input', '')">
                清空输入
              </el-button>
              <el-button type="primary" :loading="props.sending" :disabled="!props.input.trim()" @click="emit('send')">
                发送
              </el-button>
            </div>
          </div>
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>

<style scoped lang="scss">
.chat-layout,
.template-list,
.message-list,
.session-list,
.module-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.side-card,
.chat-card {
  border-radius: 12px;
}

.section-title,
.template-title,
.module-title,
.session-title,
.empty-title {
  font-size: 16px;
  font-weight: 600;
  color: var(--el-text-color-primary);
}

.section-desc,
.template-scene,
.module-desc,
.session-summary,
.empty-desc,
.input-tip {
  margin-top: 6px;
  font-size: 13px;
  line-height: 1.7;
  color: var(--el-text-color-secondary);
}

.session-head,
.header-tags {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
}

.session-list,
.template-list,
.module-list {
  margin-top: 12px;
}

.session-item,
.module-item {
  width: 100%;
  padding: 12px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 12px;
  background: var(--el-fill-color-blank);
  text-align: left;
  cursor: pointer;
}

.session-item.is-active {
  border-color: var(--el-color-primary);
  background: var(--el-color-primary-light-9);
}

.session-summary,
.session-time {
  margin-top: 6px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}

.template-item {
  padding: 14px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 12px;
  background: var(--el-fill-color-blank);
}

.template-tags {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-top: 10px;
}

.chat-head {
  display: flex;
  justify-content: space-between;
  gap: 16px;
  align-items: flex-start;
}

.chat-messages {
  height: 460px;
  margin-bottom: 16px;
  padding: 16px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 12px;
  box-sizing: border-box;
}

.message-row {
  display: flex;

  &.is-user {
    justify-content: flex-end;

    .message-card {
      align-items: flex-end;
    }

    .bubble {
      background: var(--el-color-primary-light-9);
      border-color: var(--el-color-primary-light-5);
    }
  }

  &.is-assistant {
    justify-content: flex-start;

    .bubble {
      background: var(--el-fill-color-light);
    }
  }
}

.message-card {
  display: flex;
  flex-direction: column;
  gap: 6px;
  max-width: 78%;
}

.message-author {
  font-size: 12px;
  color: var(--el-text-color-secondary);
}

.bubble {
  padding: 10px 14px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 12px;
  line-height: 1.7;
  white-space: pre-wrap;
  word-break: break-word;
  position: relative;
}

.typing-cursor {
  display: inline-block;
  width: 8px;
  height: 16px;
  margin-left: 4px;
  border-radius: 4px;
  background: var(--el-color-primary);
  vertical-align: middle;
  animation: blink 1s infinite;
}

.empty-state {
  min-height: 420px;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
}

.empty-icon {
  font-size: 54px;
  color: var(--el-color-primary);
}

.quick-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 12px;
  width: 100%;
  max-width: 680px;
  margin-top: 24px;
}

.quick-card {
  padding: 16px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 12px;
  background: var(--el-fill-color-blank);
  text-align: left;
  cursor: pointer;
}

.quick-title {
  font-size: 15px;
  font-weight: 600;
  color: var(--el-text-color-primary);
}

.quick-desc {
  margin-top: 8px;
  font-size: 13px;
  line-height: 1.7;
  color: var(--el-text-color-secondary);
}

.chat-input {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.chat-actions {
  display: flex;
  align-items: center;
  justify-content: flex-end;
  gap: 12px;
}

@media only screen and (max-width: 768px) {
  .chat-head,
  .chat-actions,
  .header-tags,
  .session-head {
    flex-direction: column;
    align-items: stretch;
  }

  .chat-messages {
    height: 360px;
  }

  .quick-grid {
    grid-template-columns: 1fr;
  }
}

@keyframes blink {
  0%, 100% {
    opacity: 1;
  }
  50% {
    opacity: 0.2;
  }
}
</style>
