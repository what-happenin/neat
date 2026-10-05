<script setup lang="ts">
import { computed, getCurrentInstance, ref, watch } from 'vue'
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

const { proxy } = getCurrentInstance()!

const auditLogApi = createApi(AuditLogApi)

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
  catch (err) {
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
  catch (e) {
    return { error: 'Invalid JSON', raw: str }
  }
}

// 解析 Header
const parsedHeaders = computed<ParsedHeader[]>(() => {
  if (!currentLog.value || !currentLog.value.requestHeaders)
    return []
  try {
    const headers: Record<string, unknown> = JSON.parse(currentLog.value.requestHeaders)
    return Object.keys(headers).map(key => ({ key, value: headers[key] }))
  }
  catch (e) {
    return []
  }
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
    top="5vh"
    title="日志详情"
    width="1280px"
    append-to-body
    destroy-on-close
  >
    <div v-if="currentLog" class="detail-container">
      <el-tabs v-model="activeTab" type="border-card">
        <!-- 基本信息 Tab -->
        <el-tab-pane label="基本信息" name="basic">
          <el-descriptions :column="2" border>
            <el-descriptions-item label="操作用户" label-class-name="w-100">
              {{ currentLog.userName }}
            </el-descriptions-item>
            <el-descriptions-item label="IP地址" label-class-name="w-100">
              {{ currentLog.ip }}
            </el-descriptions-item>
            <el-descriptions-item label="控制器">
              {{ currentLog.controllerName || '-' }}
            </el-descriptions-item>
            <el-descriptions-item label="动作">
              {{ currentLog.actionName || '-' }}
            </el-descriptions-item>
            <el-descriptions-item label="请求方式">
              <el-tag size="small">
                {{ currentLog.method }}
              </el-tag>
            </el-descriptions-item>
            <el-descriptions-item label="状态码">
              <el-tag :type="(currentLog.statusCode ?? 0) >= 400 ? 'danger' : 'success'">
                {{ currentLog.statusCode }}
              </el-tag>
            </el-descriptions-item>
            <el-descriptions-item label="耗时">
              <span :style="{ color: (currentLog.duration ?? 0) > 1000 ? 'orange' : 'inherit' }">{{ currentLog.duration }}ms</span>
            </el-descriptions-item>
            <el-descriptions-item label="操作时间">
              {{ currentLog.createdTime }}
            </el-descriptions-item>
            <el-descriptions-item label="操作系统">
              {{ currentLog.osInfo || '-' }}
            </el-descriptions-item>
            <el-descriptions-item label="浏览器">
              {{ currentLog.browserInfo || '-' }}
            </el-descriptions-item>

            <el-descriptions-item label="请求地址" :span="2">
              {{ currentLog.path }}
            </el-descriptions-item>
            <el-descriptions-item label="URL参数" :span="2">
              <div style="word-break: break-all;">
                {{ currentLog.query || '-' }}
              </div>
            </el-descriptions-item>

            <el-descriptions-item label="请求头">
              <div v-if="parsedHeaders.length > 0" class="headers-box">
                <div v-for="(item, index) in parsedHeaders" :key="index" class="header-row">
                  <span class="header-key">{{ item.key }}</span>
                  <span class="header-val">{{ item.value }}</span>
                </div>
              </div>
              <div v-else style="word-break: break-all;">
                {{ currentLog.requestHeaders || '-' }}
              </div>
            </el-descriptions-item>
          </el-descriptions>
        </el-tab-pane>

        <!-- 请求/响应信息 Tab -->
        <el-tab-pane label="请求/响应信息" name="req_res">
          <el-descriptions :column="1" border direction="vertical">
            <el-descriptions-item label="请求Body">
              <div class="json-wrapper">
                <div class="json-tools">
                  <el-button link type="primary" size="small" icon="FullScreen" @click="openFull('请求Body', currentLog.body)">
                    全屏查看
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

            <el-descriptions-item label="响应Body">
              <div class="json-wrapper">
                <div class="json-tools">
                  <el-button link type="primary" size="small" icon="FullScreen" @click="openFull('响应Body', currentLog.responseBody)">
                    全屏查看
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
        <el-tab-pane label="异常信息" name="error">
          <div v-if="currentLog.errorMessage" class="error-box">
            <pre>{{ currentLog.errorMessage }}</pre>
          </div>
          <el-empty v-else description="无异常信息" />
        </el-tab-pane>
      </el-tabs>
    </div>
    <div v-else v-loading="loading" style="height: 200px;" />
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
}
.w-100 {
  width: 100px;
}
.headers-box {
  max-height: 200px;
  overflow-y: auto;

  .header-row {
    display: flex;
    border-bottom: 1px solid #eee;
    padding: 4px 0;
    &:last-child {
      border-bottom: none;
    }

    .header-key {
      font-weight: bold;
      width: 150px;
      flex-shrink: 0;
      color: var(--el-text-color-regular);
    }
    .header-val {
      flex: 1;
      word-break: break-all;
      color: #333;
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
