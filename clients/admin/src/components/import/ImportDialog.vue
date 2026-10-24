<script setup lang="ts">
import type { UploadFile, UploadInstance } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import { UploadFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onUnmounted, ref, watch } from 'vue'
import { exportFile, importFile } from '@/utils/file'
import { useImportPoll } from './use-import-poll'
import { useImportRealtime } from './use-import-realtime'

/** 补上 element-plus 的全局属性 $message 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 单条导入错误 */
export interface ImportErrorItem {
  /** 行号 */
  rowNumber: number | string
  /** 字段名 */
  fieldName?: string
  /** 错误信息 */
  errorMessage?: string
}

/** 导入结果（与后端导入接口返回结构一致） */
export interface ImportResult {
  /** 是否存在错误 */
  hasErrors: boolean
  /** 结果提示 */
  message: string
  /** 总条数 */
  totalCount: number
  /** 成功条数 */
  successCount: number
  /** 失败条数 */
  failureCount: number
  /** 错误明细 */
  errors?: ImportErrorItem[]
}

/** ImportDialog 属性 */
export interface ImportDialogProps {
  /** 是否显示对话框（v-model） */
  modelValue?: boolean
  /** 对话框标题 */
  title?: string
  /** 导入接口地址（必填） */
  importUrl: string
  /**
   * 异步导入作业状态查询地址（可选）
   * 配了则上传接口返回 { taskId }，组件按每 2 秒轮询 pollUrl?taskId=xxx，直到 done/failed；
   * 未配则按同步导入处理（上传接口直接返回导入结果）。
   */
  pollUrl?: string
  /**
   * 实时模式-完成事件名（如 job.completed）
   * 配了则上传接口返回 { [jobIdField]: jobId }，组件订阅实时事件等待结果，不再轮询 pollUrl。
   */
  realtimeDoneEvent?: string
  /** 实时模式-失败事件名（如 job.failed） */
  realtimeFailedEvent?: string
  /** 实时模式-进度事件名（如 job.progress，可选：用于更新等待进度条百分比） */
  realtimeProgressEvent?: string
  /** 上传接口返回的任务标识字段名（默认 taskId；实时模式通常传 jobId） */
  jobIdField?: string
  /** 模板下载地址 */
  templateUrl?: string
  /** multipart 文件字段名（默认 file；个别后端约定不同，如 area 导入为 uploadFile） */
  fileFieldName?: string
  /** 允许的文件类型（逗号分隔） */
  accept?: string
  /** 文件大小上限（字节） */
  maxSize?: number
  /** 对话框宽度 */
  width?: string
  /** 错误明细最多显示条数 */
  maxErrorDisplay?: number
  /** 附加的表单数据 */
  extraData?: Record<string, unknown>
}

/** ImportDialog 事件 */
export interface ImportDialogEmits {
  'update:modelValue': [val: boolean]
  'success': [result: ImportResult]
  'error': [error: unknown]
}

/**
 * 通用文件导入对话框组件
 *
 * @example
 * <ImportDialog
 *   v-model="importVisible"
 *   title="导入题目"
 *   import-url="/testing/question/import"
 *   template-url="/testing/question/import/template"
 *   accept=".xlsx,.csv"
 *   @success="handleImportSuccess"
 * />
 */

const props = withDefaults(defineProps<ImportDialogProps>(), {
  modelValue: false,
  title: '导入数据',
  templateUrl: '',
  accept: '.xlsx,.xls',
  pollUrl: '',
  realtimeDoneEvent: '',
  realtimeFailedEvent: '',
  realtimeProgressEvent: '',
  jobIdField: 'taskId',
  fileFieldName: 'file',
  // 10MB
  maxSize: 10 * 1024 * 1024,
  width: '800px',
  maxErrorDisplay: 20,
  extraData: () => ({}),
})
const emit = defineEmits<ImportDialogEmits>()
// 静态正则提到模块作用域，避免每次调用重复编译
const DOT_RE = /\./g
const COMMA_RE = /,/g

// 获取全局属性（setup 阶段组件实例与公共实例必然存在，断言仅为通过类型检查，运行期不变）
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage

const uploadRef = ref<UploadInstance>()
const importing = ref(false)
const importResult = ref<ImportResult | null>(null)
const selectedFile = ref<File | null>(null)
const view = ref<'upload' | 'result'>('upload')

// 异步导入作业轮询（配 pollUrl 时使用）：done → 进结果视图 / failed → 报错；关闭弹窗由 stopPolling 清理
const { polling, pollMessage, start: startPolling, stop: stopPolling } = useImportPoll({
  pollUrl: props.pollUrl,
  onDone: (status) => {
    const inserted = status.inserted ?? 0
    const updated = status.updated ?? 0
    importResult.value = {
      hasErrors: false,
      message: status.message || '导入完成',
      totalCount: inserted + updated,
      successCount: inserted + updated,
      failureCount: 0,
    }
    emit('success', importResult.value)
    view.value = 'result'
  },
  onFailed: (message) => {
    proxy.$message.error(message)
    emit('error', new Error(message))
  },
})

// 异步导入作业实时等待（配 realtimeDoneEvent/realtimeFailedEvent 时使用）：订阅 job.* 事件按 jobId 过滤，无轮询
const realtimeMode = computed(() => !!(props.realtimeDoneEvent && props.realtimeFailedEvent))
const { waiting: realtimeWaiting, progressValue: realtimeProgressValue, subscribe: subscribeRealtime, unsubscribe: unsubscribeRealtime } = useImportRealtime({
  doneEvent: props.realtimeDoneEvent || 'job.completed',
  failedEvent: props.realtimeFailedEvent || 'job.failed',
  progressEvent: props.realtimeProgressEvent,
  onDone: (payload) => {
    const inserted = payload.inserted ?? 0
    const updated = payload.updated ?? 0
    const total = inserted + updated
    importResult.value = {
      hasErrors: (payload.failed ?? 0) > 0,
      message: payload.message || `导入完成：新增 ${inserted} 条，更新 ${updated} 条`,
      totalCount: total || (payload.total ?? 0),
      successCount: (payload.succeeded ?? 0) || total,
      failureCount: payload.failed ?? 0,
    }
    emit('success', importResult.value)
    view.value = 'result'
  },
  onFailed: (payload) => {
    proxy.$message.error(payload.message || '导入失败')
    emit('error', new Error(payload.message || '导入失败'))
  },
})

const visible = computed<boolean>({
  get: () => props.modelValue,
  set: val => emit('update:modelValue', val),
})

// 从 accept prop 动态计算支持的模板格式
const templateFormats = computed<string[]>(() => {
  return props.accept.split(',').map(ext => ext.trim().replace('.', ''))
})

const acceptText = computed(() => {
  return props.accept.replace(DOT_RE, '').replace(COMMA_RE, ' 和 ').toUpperCase()
})

const maxSizeText = computed(() => {
  const size = props.maxSize
  if (size < 1024)
    return `${size} B`
  if (size < 1024 * 1024)
    return `${(size / 1024).toFixed(0)} KB`
  return `${(size / 1024 / 1024).toFixed(0)} MB`
})

function resetState() {
  stopPolling()
  unsubscribeRealtime()
  view.value = 'upload'
  importResult.value = null
  selectedFile.value = null
  pollMessage.value = ''
  if (uploadRef.value) {
    uploadRef.value.clearFiles()
  }
}

watch(() => props.modelValue, (newVal) => {
  if (newVal) {
    resetState()
  }
})

function goBackToUpload() {
  resetState()
}

async function handleDownloadTemplate(format: string) {
  if (!props.templateUrl) {
    proxy.$message.warning('未配置模板下载地址')
    return
  }

  await exportFile({
    url: `${props.templateUrl}?format=${format}`,
    params: {},
    loading: true,
    onSuccess: (fileName) => {
      proxy.$message.success(`模板下载成功：${fileName}`)
    },
    api: proxy.$api,
  })
}

function handleFileChange(file: UploadFile) {
  selectedFile.value = file.raw ?? null
}

function handleExceed() {
  proxy.$message.warning('只能选择一个文件')
}

function validateFile(): boolean {
  if (!selectedFile.value) {
    proxy.$message.warning('请先选择要导入的文件')
    return false
  }

  const fileName = selectedFile.value.name
  const ext = fileName.substring(fileName.lastIndexOf('.')).toLowerCase()
  const acceptExts = props.accept.split(',').map(e => e.trim())

  if (!acceptExts.includes(ext)) {
    proxy.$message.error(`只支持 ${acceptText.value} 格式的文件`)
    return false
  }

  if (selectedFile.value.size > props.maxSize) {
    proxy.$message.error(`文件大小不能超过 ${maxSizeText.value}`)
    return false
  }

  return true
}

async function handleImport() {
  if (!validateFile()) {
    return
  }

  await importFile({
    url: props.importUrl,
    // validateFile 已确保非空
    file: selectedFile.value!,
    fileFieldName: props.fileFieldName,
    extraData: props.extraData,
    onBefore: () => { importing.value = true },
    onSuccess: (result) => {
      // 实时模式：上传接口返回 { [jobIdField]: jobId }，订阅 job.* 事件等待结果（无轮询）
      if (realtimeMode.value) {
        const body = result as Record<string, unknown>
        const jobId = body?.[props.jobIdField]
        if (!jobId) {
          proxy.$message.error('导入任务未创建成功，请重试')
          return
        }
        subscribeRealtime(String(jobId))
        return
      }
      // 异步作业导入：上传接口返回 { taskId }，需继续轮询 pollUrl 直到 done/failed
      if (props.pollUrl) {
        const body = result as { taskId?: string }
        if (!body?.taskId) {
          proxy.$message.error('导入任务未创建成功，请重试')
          return
        }
        startPolling(body.taskId)
        return
      }
      // 同步导入：直接渲染结果视图
      // importFile 的回调参数声明为 unknown，此处按约定的导入结果结构收窄（运行期不变）
      importResult.value = result as ImportResult
      view.value = 'result'
      emit('success', result as ImportResult)
      // 不再在这里显示全局消息，因为结果视图已经足够清晰
    },
    onError: (error) => {
      console.error('导入失败:', error)
      emit('error', error)
    },
    onFinally: () => { importing.value = false },
    api: proxy.$api,
  })
}

function handleClose() {
  stopPolling()
  unsubscribeRealtime()
  visible.value = false
}

// 页面卸载时兜底清理轮询与实时订阅（防泄漏）
onUnmounted(() => {
  stopPolling()
  unsubscribeRealtime()
})
</script>

<template>
  <el-dialog
    v-model="visible"
    :title="title"
    :width="width"
    :close-on-click-modal="false"
    append-to-body
    @close="handleClose"
  >
    <!-- 视图容器 -->
    <div class="import-dialog-container">
      <!-- 上传视图 -->
      <div v-if="view === 'upload'" class="view-upload">
        <!-- 提示信息 -->
        <el-alert type="info" :closable="false" style="margin-bottom: 20px;">
          <template #title>
            <div>
              <p v-if="templateUrl" style="margin-bottom: 4px; display: flex; align-items: center;">
                <span>1. 请先下载导入模板，按照模板格式填写数据</span>
                <el-button-group size="small" style="margin-left: 10px;">
                  <el-button
                    v-for="format in templateFormats"
                    :key="format"
                    type="primary"
                    link
                    @click="handleDownloadTemplate(format)"
                  >
                    下载 {{ format.toUpperCase() }} 模板
                  </el-button>
                </el-button-group>
              </p>
              <!-- 无模板来源（如 JSON 数据导入）时省略下载步骤 -->
              <p v-else style="margin-bottom: 4px;">
                1. 选择要导入的文件，点击「开始导入」上传处理
              </p>
              <p style="margin-bottom: 4px;">
                2. 支持 {{ acceptText }} 格式的文件
              </p>
              <p style="margin-bottom: 4px;">
                3. 文件大小不超过 {{ maxSizeText }}
              </p>
              <p>4. 导入完成后会显示成功和失败的详细信息</p>
            </div>
          </template>
        </el-alert>

        <!-- 文件选择 -->
        <el-upload
          ref="uploadRef"
          :auto-upload="false"
          :show-file-list="true"
          :limit="1"
          :on-change="handleFileChange"
          :on-exceed="handleExceed"
          :accept="accept"
          drag
        >
          <el-icon class="el-icon--upload">
            <UploadFilled />
          </el-icon>
          <div class="el-upload__text">
            将文件拖到此处，或<em>点击选择文件</em>
          </div>
          <template #tip>
            <div class="el-upload__tip">
              只能上传 {{ acceptText }} 文件，且不超过 {{ maxSizeText }}
            </div>
          </template>
        </el-upload>

        <!-- 异步导入进度（实时模式已提交，或配了 pollUrl 且已提交） -->
        <div v-if="polling || realtimeWaiting" style="margin-top: 15px;">
          <el-progress
            :percentage="realtimeWaiting ? (realtimeProgressValue || 0) : 50"
            :indeterminate="realtimeWaiting ? realtimeProgressValue === 0 : true"
            :duration="2"
            :show-text="false"
          />
          <el-alert
            type="info"
            :closable="false"
            show-icon
            :title="realtimeWaiting ? '已提交后台执行，等待实时结果…' : (pollMessage || '正在导入，请稍候…')"
            style="margin-top: 10px;"
          />
        </div>
      </div>

      <!-- 结果视图 -->
      <div v-else-if="view === 'result' && importResult" class="view-result">
        <el-alert :type="importResult.hasErrors ? 'warning' : 'success'" :closable="false">
          <template #title>
            <div>
              <p style="font-weight: bold; margin-bottom: 8px;">
                {{ importResult.message }}
              </p>
              <p>总计：{{ importResult.totalCount }} 条</p>
              <p>成功：{{ importResult.successCount }} 条</p>
              <p v-if="importResult.failureCount > 0" style="color: #E6A23C;">
                失败：{{ importResult.failureCount }} 条
              </p>
            </div>
          </template>
        </el-alert>

        <!-- 错误详情 -->
        <div v-if="importResult.hasErrors && importResult.errors && importResult.errors.length > 0" style="margin-top: 15px;">
          <el-divider content-position="left">
            错误详情（最多显示前 {{ maxErrorDisplay }} 条）
          </el-divider>
          <el-table :data="importResult.errors.slice(0, maxErrorDisplay)" border size="small" max-height="300">
            <el-table-column prop="rowNumber" label="行号" width="80" align="center" />
            <el-table-column prop="fieldName" label="字段" width="120" />
            <el-table-column prop="errorMessage" label="错误信息" show-overflow-tooltip />
          </el-table>
        </div>
      </div>
    </div>

    <template #footer>
      <div class="dialog-footer">
        <!-- 上传视图的按钮 -->
        <template v-if="view === 'upload'">
          <el-button @click="handleClose">
            取消
          </el-button>
          <el-button type="primary" :loading="importing" :disabled="polling || realtimeWaiting" @click="handleImport">
            {{ polling ? '导入中…' : (realtimeWaiting ? '等待结果…' : '开始导入') }}
          </el-button>
        </template>
        <!-- 结果视图的按钮 -->
        <template v-else-if="view === 'result'">
          <el-button @click="goBackToUpload">
            返回重新上传
          </el-button>
          <el-button type="primary" @click="handleClose">
            关闭
          </el-button>
        </template>
      </div>
    </template>
  </el-dialog>
</template>

<style scoped>
.import-dialog-container {
  min-height: 380px; /* 给一个最小高度，防止视图切换时对话框大小跳动 */
}

.el-upload__text em {
  color: var(--el-color-primary);
  font-style: normal;
}

:deep(.el-alert__title) {
  line-height: 1.6;
}
</style>
