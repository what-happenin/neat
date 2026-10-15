<script setup lang="ts">
import type { ChatMessage } from '../composables/useAiChat'
import { nextTick, ref, watch } from 'vue'
import { loadFile } from '@/utils/url/file-url'

/**
 * 消息流：欢迎态（空会话时展示）+ 消息气泡 + 附件（图片缩略/视频播放）。
 * AI 回复前展示「思考中」过程动画（对齐 DeepSeek/元宝的过程感），
 * 收到内容后进入打字机输出；新消息或打字机推进时自动滚动到底部。
 */

const props = defineProps<{
  messages: ChatMessage[]
  sending: boolean
}>()

const emit = defineEmits<{
  /** 点击推荐问题卡片 → 直接发送（父组件调用 sendMessage） */
  (e: 'useTemplate', text: string): void
}>()

/** 推荐问题（欢迎态快速开始，内容贴合本项目场景） */
const SUGGESTIONS = [
  '解释一下 Neat 的分层架构和依赖方向',
  '帮我把这次改动整理成一条约定式提交信息',
  '梳理新增一个领域模块需要动哪些文件',
  '结合代码生成器，给一个列表页的设计建议',
]

const scrollRef = ref<HTMLDivElement | null>(null)

/** 内容变化（新消息/打字机推进/切会话）后滚动到底部 */
watch(
  () => [props.messages.length, props.messages.at(-1)?.content],
  async () => {
    await nextTick()
    const el = scrollRef.value
    if (el)
      el.scrollTop = el.scrollHeight
  },
  { deep: true },
)

/** 判断消息是否为「等待 AI 回复内容前」的思考态 */
function isThinking(message: ChatMessage): boolean {
  return message.role === 'assistant' && message.streaming === true && !message.content
}
</script>

<template>
  <div ref="scrollRef" class="message-list">
    <!-- 欢迎态：中央头像 + 项目相关推荐问题 -->
    <div v-if="messages.length === 0" class="welcome">
      <div class="welcome-avatar">
        简
      </div>
      <h2 class="welcome-title">
        你好，我是简序 AI 助手
      </h2>
      <p class="welcome-subtitle">
        可以帮你梳理需求、分析代码、整理提交信息、解读项目文档。<br>需要时也可以上传图片或视频一起讨论。
      </p>
      <div class="welcome-actions">
        <button
          v-for="(item, index) in SUGGESTIONS"
          :key="index"
          class="suggestion-card"
          @click="emit('useTemplate', item)"
        >
          {{ item }}
        </button>
      </div>
    </div>

    <!-- 消息流：新增消息带淡入过渡 -->
    <TransitionGroup
      v-else
      name="msg-slide"
      tag="div"
      class="msg-flow"
    >
      <template v-for="message in messages" :key="message.id">
        <!-- 用户消息（右侧主色气泡） -->
        <div v-if="message.role === 'user'" class="msg-row msg-user">
          <div class="msg-bubble msg-bubble-user">
            <div class="msg-text">
              {{ message.content }}
            </div>
            <div v-if="message.attachments?.length" class="msg-attachments">
              <img
                v-for="(attach, index) in message.attachments.filter(a => a.type === 'image')"
                :key="`img-${index}`"
                class="attach-image"
                :src="loadFile(attach.url)"
                :alt="attach.name"
                @click="loadFile(attach.url)"
              >
              <video
                v-for="(attach, index) in message.attachments.filter(a => a.type === 'video')"
                :key="`video-${index}`"
                class="attach-video"
                :src="loadFile(attach.url)"
                controls
              />
            </div>
          </div>
        </div>

        <!-- AI 回复（左侧：头像 + 思考态 / 打字机气泡） -->
        <div v-else class="msg-row msg-ai">
          <div class="msg-avatar">
            简
          </div>
          <div class="msg-ai-content">
            <!-- 思考过程：回复内容到达前展示「正在思考…」动画 -->
            <div v-if="isThinking(message)" class="thinking-box">
              <span class="thinking-dots"><i /><i /><i /></span>
              <span class="thinking-text">正在思考…</span>
            </div>
            <!-- 内容气泡（打字机输出中带光标） -->
            <div v-else class="msg-bubble msg-bubble-ai">
              <div class="msg-text">
                {{ message.content }}
                <span v-if="message.streaming" class="typing-caret" />
              </div>
            </div>
          </div>
        </div>
      </template>
    </TransitionGroup>
  </div>
</template>

<style scoped lang="scss">
.message-list {
  flex: 1;
  min-height: 0;
  overflow-y: auto;
  padding: 20px 24px;
  background: var(--ai-chat-bg, var(--el-fill-color-lighter));
  scroll-behavior: smooth;
}

/* 欢迎态 */
.welcome {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 100%;
  padding: 24px 0;
  text-align: center;

  .welcome-avatar {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 60px;
    height: 60px;
    border-radius: 18px;
    background: linear-gradient(135deg, var(--el-color-primary), var(--el-color-success));
    color: #fff;
    font-size: 26px;
    font-weight: 700;
    margin-bottom: 18px;
    box-shadow: 0 6px 16px rgba(64, 158, 255, 0.25);
  }

  .welcome-title {
    margin: 0 0 10px;
    font-size: 20px;
    color: var(--el-text-color-primary);
  }

  .welcome-subtitle {
    margin: 0 0 28px;
    max-width: 480px;
    font-size: 13px;
    color: var(--el-text-color-secondary);
    line-height: 1.8;
  }

  .welcome-actions {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(210px, 1fr));
    gap: 10px;
    max-width: 560px;
    width: 100%;
  }

  .suggestion-card {
    padding: 12px 16px;
    border: 1px solid var(--el-border-color-light);
    border-radius: 10px;
    background: var(--el-bg-color);
    font-size: 13px;
    color: var(--el-text-color-regular);
    text-align: left;
    cursor: pointer;
    transition: all 0.2s;

    &:hover {
      transform: translateY(-1px);
      border-color: var(--el-color-primary-light-5);
      color: var(--el-color-primary);
      box-shadow: 0 4px 12px rgba(0, 0, 0, 0.06);
    }
  }
}

/* 消息流容器与过渡 */
.msg-flow {
  display: flex;
  flex-direction: column;
}

.msg-slide-enter-active {
  transition: all 0.25s ease;
}
.msg-slide-enter-from {
  opacity: 0;
  transform: translateY(8px);
}

/* 消息行 */
.msg-row {
  display: flex;
  gap: 10px;
  margin-bottom: 18px;

  &.msg-user {
    justify-content: flex-end;
  }
}

.msg-avatar {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 32px;
  height: 32px;
  margin-top: 2px;
  border-radius: 50%;
  background: linear-gradient(135deg, var(--el-color-primary), var(--el-color-success));
  color: #fff;
  font-size: 14px;
  font-weight: 600;
}

.msg-ai-content {
  max-width: 76%;
  min-width: 0;
}

.msg-bubble {
  padding: 11px 15px;
  border-radius: 14px;
  font-size: 14px;
  line-height: 1.75;
  word-break: break-word;
  box-shadow: 0 1px 2px rgba(0, 0, 0, 0.04);

  &-user {
    max-width: 76%;
    background: linear-gradient(135deg, var(--el-color-primary), var(--el-color-primary-light-3));
    color: #fff;
    border-bottom-right-radius: 4px;
  }

  &-ai {
    background: var(--el-bg-color);
    color: var(--el-text-color-primary);
    border-top-left-radius: 4px;
  }
}

.msg-text {
  white-space: pre-wrap;
}

/* 思考过程 */
.thinking-box {
  display: inline-flex;
  align-items: center;
  gap: 10px;
  padding: 11px 16px;
  border-radius: 14px;
  border-top-left-radius: 4px;
  background: var(--el-bg-color);
  box-shadow: 0 1px 2px rgba(0, 0, 0, 0.04);

  .thinking-dots {
    display: inline-flex;
    gap: 4px;

    i {
      width: 5px;
      height: 5px;
      border-radius: 50%;
      background: var(--el-color-primary);
      animation: dot-bounce 1.2s infinite ease-in-out;

      &:nth-child(2) { animation-delay: 0.15s; }
      &:nth-child(3) { animation-delay: 0.3s; }
    }
  }

  .thinking-text {
    font-size: 13px;
    color: var(--el-text-color-secondary);
  }
}

@keyframes dot-bounce {
  0%, 60%, 100% { transform: translateY(0); opacity: 0.4; }
  30% { transform: translateY(-4px); opacity: 1; }
}

/* 打字机光标 */
.typing-caret {
  display: inline-block;
  width: 2px;
  height: 1.1em;
  margin-left: 3px;
  vertical-align: text-bottom;
  background: var(--el-color-primary);
  animation: caret-blink 0.9s step-end infinite;
}

@keyframes caret-blink {
  0%, 100% { opacity: 1; }
  50% { opacity: 0; }
}

/* 附件 */
.msg-attachments {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-top: 8px;

  .attach-image {
    width: 120px;
    height: 120px;
    object-fit: cover;
    border-radius: 8px;
    cursor: zoom-in;
  }

  .attach-video {
    width: 260px;
    max-height: 180px;
    border-radius: 8px;
    background: #000;
  }
}
</style>
