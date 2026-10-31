<script setup lang="ts">
import type { ChatMessage } from '../composables/useAiChat'
import { ArrowDown } from '@element-plus/icons-vue'
import { nextTick, onMounted, ref, watch } from 'vue'
import { CHAT_ATTACHMENT_ENABLED } from '@/constants/ai'
import { loadFile } from '@/utils/url/file-url'
import ChatMarkdown from './ChatMarkdown.vue'

/**
 * 消息流：欢迎态（空会话时展示）+ 消息气泡 + 附件（图片缩略/视频播放）。
 * 模型思考过程（reasoning）以可折叠面板展示：流式中自动展开，结束后自动收起，可手动切换。
 * 新消息或流式增量到达时自动滚动到底部。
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
/** 是否跟随到底部：用户手动往上翻历史时置 false，滚回底部后恢复 true */
const stickToBottom = ref(true)

/** 滚到底部；instant 用于首次渲染/切会话（跳过 smooth，避免看到从顶滚到底的过程） */
function scrollToBottom(instant = false): void {
  const el = scrollRef.value
  if (!el)
    return
  if (instant) {
    // .message-list 设了 scroll-behavior: smooth，这里临时关掉才能真正“瞬移”
    const prev = el.style.scrollBehavior
    el.style.scrollBehavior = 'auto'
    el.scrollTop = el.scrollHeight
    el.style.scrollBehavior = prev
    return
  }
  el.scrollTop = el.scrollHeight
}

/** 距底部 80px 内视为“在底部”（兼容内容渲染误差） */
function handleScroll(): void {
  const el = scrollRef.value
  if (!el)
    return
  stickToBottom.value = el.scrollHeight - el.clientHeight - el.scrollTop < 80
}

/** 内容变化（新消息/流式增量/切会话）后跟随到底部（用户上翻时不打扰） */
watch(
  () => [props.messages.length, props.messages.at(-1)?.content, props.messages.at(-1)?.reasoning],
  async () => {
    await nextTick()
    if (stickToBottom.value)
      scrollToBottom()
  },
  { deep: true, immediate: true },
)

/** 首次渲染（含刷新页面）：直接定位到最新消息底部，不用手动拉 */
onMounted(async () => {
  await nextTick()
  scrollToBottom(true)
  stickToBottom.value = true
})

/** 判断消息是否为「等待首个事件」的思考态（已有思考内容时不再显示三点动画） */
function isThinking(message: ChatMessage): boolean {
  return message.role === 'assistant' && message.streaming === true && !message.content && !message.reasoning
}

/** 思考面板展开状态：流式中默认展开，结束后默认收起；用户点过则以其选择为准 */
const reasoningToggle = ref<Record<string, boolean>>({})

function isReasoningOpen(message: ChatMessage): boolean {
  return reasoningToggle.value[message.id] ?? !!message.streaming
}

function toggleReasoning(message: ChatMessage): void {
  reasoningToggle.value = { ...reasoningToggle.value, [message.id]: !isReasoningOpen(message) }
}
</script>

<template>
  <div ref="scrollRef" class="message-list" @scroll.passive="handleScroll">
    <!-- 欢迎态：中央头像 + 项目相关推荐问题 -->
    <div v-if="messages.length === 0" class="welcome">
      <div class="welcome-avatar">
        简
      </div>
      <h2 class="welcome-title">
        你好，我是简序 AI 助手
      </h2>
      <p class="welcome-subtitle">
        {{ CHAT_ATTACHMENT_ENABLED
          ? '可以帮你梳理需求、分析代码、整理提交信息、解读项目文档。需要时也可以上传图片或视频一起讨论。'
          : '可以帮你梳理需求、分析代码、整理提交信息、解读项目文档。' }}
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
            <!-- 思考过程：可折叠面板（流式中自动展开，结束后默认收起） -->
            <div v-if="message.reasoning" class="reasoning">
              <button type="button" class="reasoning-head" @click="toggleReasoning(message)">
                <span class="reasoning-title">思考过程</span>
                <span v-if="message.streaming" class="reasoning-state">思考中…</span>
                <el-icon class="reasoning-arrow" :class="{ 'is-open': isReasoningOpen(message) }">
                  <ArrowDown />
                </el-icon>
              </button>
              <div v-show="isReasoningOpen(message)" class="reasoning-body">
                {{ message.reasoning }}
              </div>
            </div>

            <!-- 思考态：回复内容到达前展示「正在思考…」动画 -->
            <div v-if="isThinking(message)" class="thinking-box">
              <span class="thinking-dots"><i /><i /><i /></span>
              <span class="thinking-text">正在思考…</span>
            </div>
            <!-- 内容气泡：AI 回复按 Markdown 预览渲染（流式中带光标） -->
            <div v-else-if="!!message.content || !message.streaming" class="msg-bubble msg-bubble-ai">
              <ChatMarkdown :content="message.content ?? ''" :streaming="message.streaming" />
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

/* 思考过程（可折叠）：流式中展开、结束后收起，长文本内部滚动 */
.reasoning {
  margin-bottom: 8px;
  border: 1px dashed var(--el-border-color);
  border-radius: 10px;
  background: var(--el-fill-color-lighter);
  overflow: hidden;

  &-head {
    display: flex;
    align-items: center;
    gap: 8px;
    width: 100%;
    padding: 7px 12px;
    border: none;
    background: transparent;
    font-size: 12px;
    color: var(--el-text-color-secondary);
    cursor: pointer;
  }

  &-title {
    font-weight: 600;
  }

  &-state {
    color: var(--el-color-primary);
  }

  &-arrow {
    margin-left: auto;
    transition: transform 0.2s;

    &.is-open {
      transform: rotate(180deg);
    }
  }

  &-body {
    max-height: 240px;
    overflow-y: auto;
    padding: 0 12px 10px;
    font-size: 12px;
    line-height: 1.7;
    color: var(--el-text-color-secondary);
    white-space: pre-wrap;
    word-break: break-word;
  }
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
