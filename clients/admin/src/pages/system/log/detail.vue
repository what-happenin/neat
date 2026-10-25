<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { AuditLogApi } from '@/api/generated/system'

/** 请求日志详情（后端 audit-logs 返回，生成模型未提供 DTO） */
interface AuditLogDetail {
  id?: number
  userName?: string
  ip?: string
  controllerName?: string
  actionName?: string
  method?: string
  statusCode?: number
  duration?: number
  createdTime?: string
  osInfo?: string
  browserInfo?: string
  path?: string
  query?: string
  requestHeaders?: string
  body?: string
  responseBody?: string
  errorMessage?: string
}

/** 请求头解析后的展示项 */
interface ParsedHeader {
  key: string
  value: unknown
}

const props = withDefaults(defineProps<{
  modelValue?: boolean
  id?: string | number
}>(), {
  modelValue: false,
  id: 0,
})

const emits = defineEmits<{
  'update:modelValue': [val: boolean]
}>()

const auditLogApi = createApi(AuditLogApi)
const { t } = useI18n()

const visible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

const loading = ref(false)
const currentLog = ref<AuditLogDetail | null>(null)
const activeTab = ref('basic')

// 监听弹窗显示，加载数据
watch(() => props.modelValue, (val) => {
  if (val && props.id) {
    loadData(props.id)
  }
  else {
    // 关闭时重置
    if (!val) {
      currentLog.value = null
      activeTab.value = 'basic'
    }
  }
})

// 加载日志详情
async function loadData(id: number | string) {
  loading.value = true
  try {
    // 生成客户端 returnRaw 模式返回原始 AxiosResponse，这里按响应体形状收窄（运行期不变）
    const res = await auditLogApi.apiAdminSystemAuditLogsIdGet(id as number).then(res => res.data as unknown as AuditLogDetail)
    currentLog.value = res
  }
  catch {
    // error handled by interceptor
  }
  finally {
    loading.value = false
  }
}

// 解析 JSON
function parseJson(str?: string | null): Record<string, unknown> {
  if (!str)
    return {}
  try {
    return JSON.parse(str)
  }
  catch {
    return { error: 'Invalid JSON', raw: str }
  }
}

/** 请求头文本行分隔符（模块级常量，避免在 computed 内每次调用重复编译正则） */
const HEADER_LINE_SPLIT_RE = /\r?\n/

// 解析 Header（兼容后端两种存储格式）
// 1. 原始 HTTP 头文本（当前后端 GlobalRequestFilter 实际格式）：每行 "Key: Value"
// 2. JSON 对象字符串：{"Key": "Value"}（兼容历史/其他数据源）
const parsedHeaders = computed<ParsedHeader[]>(() => {
  const raw = currentLog.value?.requestHeaders
  if (!raw)
    return []

  // 先按 JSON 解析（对象格式）
  try {
    const headers: Record<string, unknown> = JSON.parse(raw)
    if (headers && typeof headers === 'object' && !Array.isArray(headers))
      return Object.keys(headers).map(key => ({ key, value: headers[key] }))
  }
  catch {
    // 非 JSON，继续按原始文本行解析
  }

  // 原始文本：每行 "Key: Value"，按首个冒号分隔
  return raw
    .split(HEADER_LINE_SPLIT_RE)
    .map(line => line.trim())
    .filter(Boolean)
    .map((line) => {
      const idx = line.indexOf(':')
      if (idx === -1)
        return { key: line, value: '' }
      return { key: line.slice(0, idx).trim(), value: line.slice(idx + 1).trim() }
    })
})

// 全屏 JSON 查看
const fullVisible = ref(false)
const fullTitle = ref('')
const fullData = ref<Record<string, unknown>>({})

function openFull(title: string, jsonStr?: string | null) {
  fullTitle.value = title
  fullData.value = parseJson(jsonStr)
  fullVisible.value = true
}
</script>

<template>
  <el-dialog
    v-model="visible"
    class="log-detail-dialog"
    :title="$t('system.requestLog.title')"
    width="1280px"
    append-to-body
    destroy-on-close
  >
    <div v-if="currentLog" class="detail-container">
      <el-tabs v-model="activeTab" type="border-card">
        <!-- 基本信息 Tab -->
        <el-tab-pane :label="$t('system.requestLog.tab.basic')" name="basic">
          <el-descriptions :column="2" border label-width="110px">
            <el-descriptions-item :label="$t('system.requestLog.operatorUser')">
              {{ currentLog.userName }}
            </el-descriptions-item>
            <el-descriptions-item :label="$t('system.requestLog.ipAddress')">
              {{ currentLog.ip }}
            </el-descriptions-item>
            <el-descriptions-item :label="$t('system.requestLog.controller')">
              {{ currentLog.controllerName || '-' }}
            </el-descriptions-item>
            <el-descriptions-item :label="$t('system.requestLog.action')">
              {{ currentLog.actionName || '-' }}
            </el-descriptions-item>
            <el-descriptions-item :label="$t('system.requestLog.method')">
              <el-tag size="small">
                {{ currentLog.method }}
              </el-tag>
            </el-descriptions-item>
            <el-descriptions-item :label="$t('system.requestLog.statusCode')">
              <el-tag :type="(currentLog.statusCode ?? 0) >= 400 ? 'danger' : 'success'">
                {{ currentLog.statusCode }}
              </el-tag>
            </el-descriptions-item>
            <el-descriptions-item :label="$t('system.requestLog.duration')">
              <span :style="{ color: (currentLog.duration ?? 0) > 1000 ? 'orange' : 'inherit' }">{{ currentLog.duration }}ms</span>
            </el-descriptions-item>
            <el-descriptions-item :label="$t('system.requestLog.createdTime')">
              {{ currentLog.createdTime }}
            </el-descriptions-item>
            <el-descriptions-item :label="$t('system.requestLog.os')">
              {{ currentLog.osInfo || '-' }}
            </el-descriptions-item>
            <el-descriptions-item :label="$t('system.requestLog.browser')">
              {{ currentLog.browserInfo || '-' }}
            </el-descriptions-item>

            <el-descriptions-item :label="$t('system.requestLog.requestUrl')" :span="2">
              {{ currentLog.path }}
            </el-descriptions-item>
            <el-descriptions-item :label="$t('system.requestLog.urlParams')" :span="2">
              <div style="word-break: break-all;">
                {{ currentLog.query || '-' }}
              </div>
            </el-descriptions-item>

            <el-descriptions-item :label="$t('system.requestLog.requestHeaders')" :span="2">
              <div v-if="parsedHeaders.length > 0" class="headers-box">
                <div v-for="(item, index) in parsedHeaders" :key="index" class="header-row">
                  <span
                    v-copy:click="item.key"
                    class="header-key"
                    :title="`${$t('system.requestLog.copy')} ${item.key}`"
                  >{{ item.key }}:</span>
                  <span
                    v-copy:click="String(item.value)"
                    class="header-val"
                    :title="$t('system.requestLog.copyValue')"
                  >{{ item.value }}</span>
                </div>
              </div>
              <div v-else style="word-break: break-all;">
                {{ currentLog.requestHeaders || '-' }}
              </div>
            </el-descriptions-item>
          </el-descriptions>
        </el-tab-pane>

        <!-- 请求/响应信息 Tab -->
        <el-tab-pane :label="$t('system.requestLog.tab.reqRes')" name="req_res">
          <el-descriptions :column="1" border direction="vertical">
            <el-descriptions-item :label="$t('system.requestLog.requestBody')">
              <div class="json-wrapper">
                <div class="json-tools">
                  <el-button link type="primary" size="small" icon="FullScreen" @click="openFull(t('system.requestLog.requestBody'), currentLog.body)">
                    {{ $t('system.requestLog.fullscreen') }}
                  </el-button>
                </div>
                <div class="json-scroll">
                  <json-viewer
                    :value="parseJson(currentLog.body)"
                    copyable
                    boxed
                    sort
                    :expanded="false"
                    :expand-depth="3"
                  />
                </div>
              </div>
            </el-descriptions-item>

            <el-descriptions-item :label="$t('system.requestLog.responseBody')">
              <div class="json-wrapper">
                <div class="json-tools">
                  <el-button link type="primary" size="small" icon="FullScreen" @click="openFull(t('system.requestLog.responseBody'), currentLog.responseBody)">
                    {{ $t('system.requestLog.fullscreen') }}
                  </el-button>
                </div>
                <div class="json-scroll">
                  <json-viewer
                    :value="parseJson(currentLog.responseBody)"
                    copyable
                    boxed
                    sort
                    :expanded="false"
                    :expand-depth="3"
                  />
                </div>
              </div>
            </el-descriptions-item>
          </el-descriptions>
        </el-tab-pane>

        <!-- 异常信息 Tab -->
        <el-tab-pane :label="$t('system.requestLog.tab.error')" name="error">
          <div v-if="currentLog.errorMessage" class="error-box">
            <pre>{{ currentLog.errorMessage }}</pre>
          </div>
          <el-empty v-else :description="$t('system.requestLog.noError')" />
        </el-tab-pane>
      </el-tabs>
    </div>
    <div v-else v-loading="loading" style="height: 62vh;" />
  </el-dialog>

  <!-- 全屏查看 JSON 的弹窗 -->
  <el-dialog v-model="fullVisible" :title="fullTitle" fullscreen append-to-body destroy-on-close>
    <div class="full-json-box">
      <json-viewer
        :value="fullData"
        copyable
        boxed
        sort
        expanded
        :expand-depth="3"
      />
    </div>
  </el-dialog>
</template>

<style scoped lang="scss">
.detail-container {
  padding: 10px;
  flex: 1;
  min-height: 0;
  // flex 列布局 + 高度撑满 dialog body，el-tabs 高度闭环
  display: flex;
  flex-direction: column;

  :deep(.el-tabs) {
    flex: 1;
    min-height: 0;
    display: flex;
    flex-direction: column;
  }

  :deep(.el-tabs__content) {
    flex: 1;
    min-height: 0;
    overflow-y: auto;
  }
}
.headers-box {
  max-height: 240px;
  overflow-y: auto;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 4px;

  .header-row {
    display: flex;
    align-items: flex-start;
    padding: 4px 8px;
    border-bottom: 1px solid var(--el-border-color-lighter);
    transition: background-color .15s;

    &:last-child {
      border-bottom: none;
    }

    &:hover {
      background: var(--el-fill-color-light);
    }

    .header-key {
      width: 220px;
      flex-shrink: 0;
      margin-right: 8px;
      font-family: 'JetBrains Mono', Consolas, Menlo, monospace;
      font-size: 12px;
      color: var(--el-color-primary);
      cursor: pointer;
      user-select: none;
    }
    .header-val {
      flex: 1;
      font-family: 'JetBrains Mono', Consolas, Menlo, monospace;
      font-size: 12px;
      color: var(--el-text-color-regular);
      // 语义断行：允许长 token 断行但优先在可断点断，避免 break-all 硬切字母
      overflow-wrap: anywhere;
      cursor: pointer;
    }
  }
}

.json-wrapper {
  position: relative;
  border: 1px solid var(--el-border-color);
  border-radius: 4px;
  background-color: var(--el-fill-color-lighter);

  .json-tools {
    position: absolute;
    top: 5px;
    right: 10px;
    z-index: 10;
  }

  .json-scroll {
    max-height: 500px;
    overflow-y: auto;
    padding: 10px;
  }
}

.error-box {
  background: #fff0f0;
  color: #f56c6c;
  padding: 10px;
  border-radius: 4px;
  pre {
    white-space: pre-wrap;
    word-break: break-all;
  }
}

.full-json-box {
  padding: 20px;
  height: 100%;
  overflow-y: auto;
  background-color: #f5f7fa;
}
</style>

<style lang="scss">
/* 弹窗级布局（非 scoped：el-dialog append-to-body 挂到 body 下，scoped 样式匹配不到），
   用 .log-detail-dialog 类隔离，不影响其它弹窗 */
.log-detail-dialog {
  display: flex;
  flex-direction: column;
  min-height: 85vh;
  margin-top: 7vh;
  margin-bottom: 0;
  overflow: hidden;

  .el-dialog__body {
    flex: 1;
    min-height: 0;
    overflow: hidden;
    display: flex;
    flex-direction: column;
  }
}
</style>
