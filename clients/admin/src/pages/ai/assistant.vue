<!--
  assistant.vue
  功能：AI 助手（双 Tab：AI 对话 / AI 生图）
  - 对话：消息气泡 + 输入发送，会话为前端内存态（1.0 不持久化）
  - 生图：描述输入 + 尺寸选择 + 图片网格预览
-->
<script setup lang="ts">
import type { AiChatMessageDto, AiImageResponseDto } from '@/api/generated/system'
import { ElMessage } from 'element-plus'
import { ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { AiApi } from '@/api/generated/system'

const aiApi = createApi(AiApi)

/** 对话消息列表（user/assistant） */
const messages = ref<AiChatMessageDto[]>([])
const input = ref('')
const sending = ref(false)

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

/** 从响应中提取可读错误信息（http 拦截器已统一弹错，此处兜底展示） */
function errorText(error: unknown): string {
  const detail = (error as { response?: { data?: { message?: string } } })?.response?.data?.message
  return detail || '请求失败，请稍后重试'
}

/** 发送对话消息 */
async function sendMessage() {
  const text = input.value.trim()
  if (!text || sending.value)
    return
  messages.value.push({ role: 'user', content: text })
  input.value = ''
  sending.value = true
  try {
    const res = await aiApi.apiAdminAiChatPost({ messages: messages.value })
    messages.value.push({ role: 'assistant', content: res.data.content ?? '（模型未返回内容）' })
  }
  catch (error) {
    messages.value.push({ role: 'assistant', content: errorText(error) })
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
</script>

<script lang="ts">
export default {
  data() {
    return {
      activeTab: 'chat',
    }
  },
}
</script>

<template>
  <div class="ai-container">
    <el-card shadow="never" class="ai-card" :body-style="{ height: '100%' }">
      <el-tabs v-model="activeTab" class="ai-tabs">
        <el-tab-pane label="AI 对话" name="chat">
          <div class="chat-panel">
            <el-scrollbar class="chat-messages">
              <template v-if="messages.length > 0">
                <div
                  v-for="(message, index) in messages"
                  :key="index"
                  class="message-row"
                  :class="message.role === 'user' ? 'is-user' : 'is-assistant'"
                >
                  <div class="bubble">
                    {{ message.content }}
                  </div>
                </div>
              </template>
              <el-empty v-else description="开始与 AI 对话" :image-size="80" />
            </el-scrollbar>
            <div class="chat-input">
              <el-input
                v-model="input"
                type="textarea"
                :rows="2"
                placeholder="输入你的问题，回车发送（Ctrl+Enter 换行）"
                resize="none"
                @keydown.enter.exact.prevent="sendMessage"
              />
              <el-button type="primary" :loading="sending" :disabled="!input.trim()" @click="sendMessage">
                发送
              </el-button>
            </div>
          </div>
        </el-tab-pane>

        <el-tab-pane label="AI 生图" name="image">
          <div class="image-panel">
            <div class="image-input">
              <el-input
                v-model="prompt"
                type="textarea"
                :rows="4"
                placeholder="描述你想生成的图片，例如：一只戴着程序员帽子的柴犬，赛博朋克风格"
                resize="none"
              />
              <div class="image-actions">
                <el-select v-model="size" style="width: 180px;">
                  <el-option
                    v-for="option in sizeOptions"
                    :key="option.value"
                    :label="option.label"
                    :value="option.value"
                  />
                </el-select>
                <el-button type="primary" :loading="generating" :disabled="!prompt.trim()" @click="generateImage">
                  生成图片
                </el-button>
              </div>
            </div>
            <div class="image-result">
              <el-empty v-if="images.length === 0 && !generating" description="生成结果将展示在这里" :image-size="80" />
              <div v-else-if="images.length > 0" class="image-grid">
                <el-image
                  v-for="(url, index) in images"
                  :key="index"
                  :src="url"
                  :preview-src-list="images"
                  :initial-index="index"
                  fit="cover"
                  class="image-item"
                />
              </div>
            </div>
          </div>
        </el-tab-pane>
      </el-tabs>
    </el-card>
  </div>
</template>

<style scoped lang="scss">
.ai-container {
  padding: 15px;
  height: 100%;
  box-sizing: border-box;
}

.ai-card {
  height: 100%;
  box-sizing: border-box;
}

.ai-tabs {
  height: 100%;
  display: flex;
  flex-direction: column;
}

.chat-panel,
.image-panel {
  height: 100%;
  display: flex;
  flex-direction: column;
}

.chat-messages {
  flex: 1;
  margin-bottom: 12px;
  border: 1px solid var(--el-border-color-light);
  border-radius: 6px;
  padding: 12px;
  box-sizing: border-box;
}

.message-row {
  display: flex;
  margin-bottom: 12px;

  &.is-user {
    justify-content: flex-end;

    .bubble {
      background: var(--el-color-primary-light-9);
      border: 1px solid var(--el-color-primary-light-5);
    }
  }

  &.is-assistant {
    justify-content: flex-start;

    .bubble {
      background: var(--el-fill-color-light);
    }
  }
}

.bubble {
  max-width: 70%;
  padding: 8px 12px;
  border-radius: 8px;
  line-height: 1.6;
  white-space: pre-wrap;
  word-break: break-word;
}

.chat-input {
  display: flex;
  gap: 12px;
  align-items: flex-end;
}

.image-input {
  flex-shrink: 0;
  margin-bottom: 12px;
}

.image-actions {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-top: 8px;
}

.image-result {
  flex: 1;
  min-height: 0;
}

.image-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
  gap: 12px;
}

.image-item {
  width: 100%;
  height: 220px;
  border-radius: 6px;
}
</style>
