<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { OpenApiClientReqDto } from '@/api/generated/system'
import { QuestionFilled } from '@element-plus/icons-vue'
import { ElMessageBox } from 'element-plus'
import { computed, getCurrentInstance, onMounted, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { OpenApiClientApi } from '@/api/generated/system'
import PageForm from '@/components/layout/PageForm.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'

/** 补上 element-plus 的全局属性 $message 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 客户端表单模型：生成 DTO + 页面既有的 id 字段 */
type ClientFormModel = OpenApiClientReqDto & {
  id: number
  createdSecret?: string | null
}

// 当前激活的 Tab

const props = withDefaults(defineProps<{
  modelValue?: boolean
  asDialog?: boolean
  id?: number
}>(), {
  modelValue: false,
  asDialog: true,
  id: 0,
})

const emits = defineEmits<{
  'update:modelValue': [val: boolean]
  'saved': [payload: ClientFormModel]
  'closed': []
}>()

/** CSV 单元格转义：双引号翻倍（模块级常量，避免每次调用重新编译正则） */
const CSV_QUOTE_RE = /"/g

const openApiClientApi = createApi(OpenApiClientApi)

/*
  页面：开放平台客户端 - 编辑/新增 (OpenApi Client Edit)
  功能：
  1. 提供客户端的创建和修改表单。
  2. 支持弹窗模式 (asDialog=true) 和页面模式 (预留)。
  3. 表单验证、数据加载、提交保存。
*/

const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const editFormRef = ref<FormInstance | null>(null) // 表单引用
const activeTab = ref('info')// 弹窗可见性控制 (双向绑定)
const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

// 新增/重置后一次性展示的明文密钥（仅当次创建或重置有效，关闭后清空）
const createdSecret = ref<string>('')
const secretVisible = computed(() => Boolean(createdSecret.value))

// 独立「新密钥」弹框（重置流程专用）：edit 弹框关闭后仍存活，专门展示一次性密钥
const newSecretVisible = ref(false)
// 是否已复制（防丢失：勾选「我已妥善保存」或点过复制后才放行关闭）
const copyConfirmed = ref(false)

// 创建默认数据模型 (工厂方法)
function createDefaultModel(id = 0): ClientFormModel {
  return {
    id,
    name: '',
    appKey: '',
    appSecret: '',
    permissions: '',
    rateLimitPerMinute: 0,
    isActive: true,
    sortOrder: 100,
  }
}

const datas = reactive<{
  loading: boolean
  model: ClientFormModel
  rules: FormRules
}>({
  loading: false, // 提交/加载 Loading
  model: createDefaultModel(props.id), // 表单数据模型
  rules: { // 表单验证规则
    name: [
      { required: true, message: t('system.app.validate.nameRequired'), trigger: 'blur' },
      { max: 200, message: t('system.app.validate.nameMax'), trigger: 'blur' },
    ],
    appKey: [
      { required: true, message: t('system.app.validate.appKeyRequired'), trigger: 'blur' },
      { max: 200, message: t('system.app.validate.appKeyMax'), trigger: 'blur' },
    ],
    sortOrder: [
      { required: true, message: t('system.app.validate.sortRequired'), trigger: 'blur' },
      { pattern: /^\+?(\d+)$/, message: t('system.app.validate.sortPattern'), trigger: 'blur' },
    ],
    rateLimitPerMinute: [
      { pattern: /^\+?(\d+)$/, message: t('system.app.validate.rateLimitPattern'), trigger: 'blur' },
    ],
  },
})

// 弹窗标题 (根据 ID 判断新增还是编辑)
const dialogTitle = computed(() =>
  datas.model.id > 0 ? t('system.app.dialog.edit') : t('system.app.dialog.add'),
)

const currentId = computed(() => props.id || 0)

// 初始化数据 (加载详情)
async function initData() {
  if (currentId.value) {
    datas.loading = true
    try {
      const res = await openApiClientApi.apiAdminSystemOpenapiClientsIdGet(currentId.value)
      // 生成客户端 returnRaw 模式返回原始 AxiosResponse，这里按响应体形状收窄（运行期不变）
      datas.model = res.data as unknown as ClientFormModel
    }
    finally {
      datas.loading = false
    }
  }
}

// 提交表单
async function submitForm() {
  if (!editFormRef.value)
    return
  const valid = await editFormRef.value.validate().catch(() => false)
  if (!valid)
    return

  const payload = { ...datas.model }
  const isEdit = Boolean(currentId.value || (datas.model.id && datas.model.id > 0))
  const targetId = currentId.value || datas.model.id || 0
  // 凭据字段不允许随编辑提交（后端亦锁定忽略）；创建时留空由服务端自动生成
  delete payload.appSecret

  datas.loading = true
  try {
    if (isEdit) {
      await openApiClientApi.apiAdminSystemOpenapiClientsIdPut(targetId, payload)
    }
    else {
      const res = await openApiClientApi.apiAdminSystemOpenapiClientsPost(payload)
      datas.model = res.data as unknown as ClientFormModel // 更新为返回的新数据
      // 创建成功：服务端仅本次返回明文密钥，一次性展示并提示保存
      if (res.data && res.data.createdSecret) {
        createdSecret.value = res.data.createdSecret
      }
      else {
        proxy.$message.success(t('common.success'))
        closeDialog()
      }
      emits('saved', payload) // 触发保存成功事件
      return // 已保存，等待用户确认密钥后关闭
    }
    proxy.$message.success(t('common.success'))
    emits('saved', payload) // 触发保存成功事件
    closeDialog()
  }
  catch {
    // 错误处理由全局拦截器负责，此处仅需 catch 避免 crash
  }
  finally {
    datas.loading = false
  }
}

// 重置客户端密钥：二次确认 → 重新生成并加密写库，明文仅本次返回
async function resetSecret() {
  const targetId = currentId.value || datas.model.id || 0
  if (!targetId)
    return

  // 二次确认：重置不可恢复且旧密钥立即失效，防误点
  try {
    await ElMessageBox.confirm(t('system.app.resetConfirmMsg'), t('system.app.resetConfirmTitle'), {
      confirmButtonText: t('system.app.resetConfirmOk'),
      cancelButtonText: t('common.cancel'),
      type: 'warning',
    })
  }
  catch {
    return // 用户取消
  }

  datas.loading = true
  try {
    const res = await openApiClientApi.apiAdminSystemOpenapiClientsIdResetSecretPost(targetId)
    datas.model.id = targetId
    if (res.data && res.data.createdSecret) {
      createdSecret.value = res.data.createdSecret
      // 重置成功：关闭编辑弹框 → 打开独立的「新密钥」弹框集中展示
      emitSaved()
      closeDialog()
      newSecretVisible.value = true
      copyConfirmed.value = false
    }
    else {
      proxy.$message.success(t('common.success'))
      emitSaved()
    }
  }
  catch {
    // 错误处理由全局拦截器负责
  }
  finally {
    datas.loading = false
  }
}

// 发出 saved 事件（刷新列表），编辑态与创建态共用
function emitSaved() {
  emits('saved', datas.model)
}

// 复制一次性密钥到剪贴板（复制即视为已妥善保存）
async function copySecret() {
  try {
    await navigator.clipboard.writeText(createdSecret.value)
    proxy.$message.success(t('common.copied'))
    copyConfirmed.value = true
  }
  catch {
    proxy.$message.warning(t('system.app.tips.copySecretFailed'))
  }
}

// 下载新密钥 CSV（应用名称 / AppKey / 新密钥 三列，便于归档到对接文档）
function downloadSecretCsv() {
  const escape = (val: string) => `"${(val || '').replace(CSV_QUOTE_RE, '""')}"`
  const rows = [
    [t('system.app.name'), t('system.app.appKey'), 'AppSecret'],
    [datas.model.name || '', datas.model.appKey || '', createdSecret.value],
  ]
  const csv = `\uFEFF${rows.map(r => r.map(escape).join(',')).join('\r\n')}` // BOM 防 Excel 中文乱码
  const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' })
  const url = URL.createObjectURL(blob)
  const a = document.createElement('a')
  a.href = url
  a.download = `openapi-app-${datas.model.appKey || datas.model.id || 'secret'}.csv`
  a.click()
  URL.revokeObjectURL(url)
  copyConfirmed.value = true
}

// 我已保存：确认后清空一次性密钥并关闭弹窗
function confirmSecretSaved() {
  createdSecret.value = ''
  newSecretVisible.value = false
  copyConfirmed.value = false
  closeDialog()
}

// 关闭弹窗
function closeDialog() {
  emits('update:modelValue', false)
}

// 新密钥弹框关闭（勾选「我已妥善保存」或点过复制才放行；未确认则提示防丢）
function onNewSecretClose(done: () => void) {
  if (copyConfirmed.value) {
    createdSecret.value = ''
    copyConfirmed.value = false
    done()
    return
  }
  proxy.$message.warning(t('system.app.secretCopyFirst'))
}

// 新密钥弹框完全关闭后的兜底清空（防明文残留）
function handleNewSecretClosed() {
  createdSecret.value = ''
  copyConfirmed.value = false
}

// 弹窗完全关闭后的回调
function handleClosed() {
  emits('closed')
}

// 监听 ID 或 可见性变化，重新加载数据
watch(() => [props.id, props.modelValue] as [number, boolean], async ([nid, vis]) => {
  if (props.asDialog && vis) {
    activeTab.value = 'info' // 重置 Tab 到第一项
    createdSecret.value = '' // 清空上一次的一次性密钥
    datas.model = createDefaultModel(nid || 0)
    await initData()
  }
})

// 组件挂载逻辑
onMounted(async () => {
  if (!props.asDialog) {
    await initData()
  }
})
</script>

<template>
  <div class="dialog-box">
    <el-dialog
      v-model="dialogVisible"
      :title="dialogTitle"
      top="15vh"
      width="850px"
      append-to-body
      destroy-on-close
      @closed="handleClosed"
    >
      <PageForm pure>
        <el-form ref="editFormRef" :model="datas.model" :rules="datas.rules" :label-width="formLabelWidth" @submit.prevent>
          <el-tabs v-model="activeTab" class="pure-tabs">
            <el-tab-pane :label="$t('common.tabs.info') || '基本信息'" name="info">
              <div class="tab-content">
                <div class="form-wrapper" style="width:100%">
                  <!-- 1. 应用名称单独一行 -->
                  <el-form-item prop="name">
                    <template #label>
                      <span>
                        {{ $t('system.app.name') }}
                        <el-tooltip :content="$t('system.app.placeholder.inputName')">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-input v-model="datas.model.name" :placeholder="$t('system.app.placeholder.inputName')" />
                  </el-form-item>

                  <!-- 2. AppKey 和 AppSecret（凭据区）同一行；AppKey 创建后锁定置灰 -->
                  <el-row :gutter="20">
                    <el-col :span="12">
                      <el-form-item prop="appKey">
                        <template #label>
                          <span>
                            {{ $t('system.app.appKey') }}
                            <el-tooltip :content="$t('system.app.placeholder.inputAppKey')">
                              <el-icon class="qtip"><QuestionFilled /></el-icon>
                            </el-tooltip>
                          </span>
                        </template>
                        <el-input
                          v-model="datas.model.appKey"
                          :disabled="currentId > 0"
                          :placeholder="$t('system.app.placeholder.inputAppKey')"
                          autocomplete="off"
                        />
                      </el-form-item>
                    </el-col>
                    <el-col :span="12">
                      <el-form-item :label="$t('system.app.appSecret')">
                        <template #label>
                          <span>
                            {{ $t('system.app.appSecret') }}
                            <el-tooltip :content="$t('system.app.tips.appSecret')">
                              <el-icon class="qtip"><QuestionFilled /></el-icon>
                            </el-tooltip>
                          </span>
                        </template>
                        <!-- 创建态：留空自动生成 -->
                        <el-input
                          v-if="!(currentId > 0)"
                          :model-value="$t('system.app.placeholder.inputAppSecret')"
                          disabled
                          :placeholder="$t('system.app.placeholder.inputAppSecret')"
                        />
                        <!-- 编辑态：密钥只展示状态，不支持明文回显，仅可重置 -->
                        <div v-else class="secret-status">
                          <el-tag type="success" size="small">
                            {{ $t('system.app.secretSet') }}
                          </el-tag>
                          <el-button size="small" plain :loading="datas.loading" @click="resetSecret">
                            {{ $t('system.app.resetSecret') }}
                          </el-button>
                        </div>
                      </el-form-item>
                    </el-col>
                  </el-row>

                  <!-- 3. 权限范围单独一行，并优化显示 -->
                  <el-form-item prop="permissions">
                    <template #label>
                      <span>
                        {{ $t('system.app.permissions') }}
                        <el-tooltip :content="$t('system.app.placeholder.inputPermissions')">
                          <el-icon class="qtip"><QuestionFilled /></el-icon>
                        </el-tooltip>
                      </span>
                    </template>
                    <el-input
                      v-model="datas.model.permissions"
                      :placeholder="$t('system.app.placeholder.inputPermissions')"
                    />
                  </el-form-item>

                  <el-row :gutter="20">
                    <el-col :span="12">
                      <el-form-item prop="rateLimitPerMinute">
                        <template #label>
                          <span>
                            {{ $t('system.app.rateLimit') }}
                            <el-tooltip :content="$t('system.app.placeholder.inputRateLimit')">
                              <el-icon class="qtip"><QuestionFilled /></el-icon>
                            </el-tooltip>
                          </span>
                        </template>
                        <el-input-number
                          v-model="datas.model.rateLimitPerMinute"
                          :min="0"
                          :max="99999999"
                          :step="1"
                          :precision="0"
                          :placeholder="$t('system.app.placeholder.inputRateLimit')"
                          style="width:100%"
                        />
                      </el-form-item>
                    </el-col>
                  </el-row>

                  <el-row :gutter="20">
                    <el-col :span="12">
                      <el-form-item prop="sortOrder" :label="$t('system.app.sortOrder')">
                        <el-input-number
                          v-model="datas.model.sortOrder"
                          :min="0"
                          :max="99999999"
                          :step="1"
                          :precision="0"
                          :placeholder="$t('system.app.placeholder.inputSort')"
                          style="width:100%"
                        />
                      </el-form-item>
                    </el-col>
                    <el-col :span="12">
                      <el-form-item prop="isActive" :label="$t('system.app.isActive')">
                        <el-switch v-model="datas.model.isActive" />
                      </el-form-item>
                    </el-col>
                  </el-row>
                </div>
              </div>
            </el-tab-pane>
          </el-tabs>

          <!-- 一次性密钥展示区：仅在创建/重置返回明文后出现，复制并确认保存后关闭 -->
          <el-alert v-if="secretVisible" type="warning" :closable="false" class="secret-alert">
            <template #title>
              {{ $t('system.app.secretNotice') }}
            </template>
            <div class="secret-box">
              <el-input :model-value="createdSecret" readonly :rows="2" type="textarea" class="secret-input" />
              <el-button type="primary" plain icon="CopyDocument" @click="copySecret">
                {{ $t('common.copy') }}
              </el-button>
            </div>
            <span class="secret-tip">{{ $t('system.app.secretTip') }}</span>
          </el-alert>
        </el-form>
      </PageForm>

      <template #footer>
        <div class="dialog-footer">
          <template v-if="secretVisible">
            <el-button type="primary" @click="confirmSecretSaved">
              {{ $t('system.app.secretSaved') }}
            </el-button>
          </template>
          <template v-else>
            <el-button @click="closeDialog">
              {{ $t('common.cancel') }}
            </el-button>
            <el-button type="primary" :loading="datas.loading" @click="submitForm">
              {{ $t('common.confirm') }}
            </el-button>
          </template>
        </div>
      </template>
    </el-dialog>

    <!-- 独立「新密钥」弹框：重置密钥成功后展示（编辑弹框关闭后仍存活），一次性明文，确认保存后才放行关闭 -->
    <el-dialog
      v-model="newSecretVisible"
      :title="$t('system.app.newSecretTitle')"
      width="640px"
      append-to-body
      :close-on-click-modal="false"
      :close-on-press-escape="false"
      :show-close="false"
      :before-close="onNewSecretClose"
      @close="handleNewSecretClosed"
    >
      <!-- 关联应用信息：明确该密钥服务于哪个应用 -->
      <el-descriptions :column="2" border size="small" class="new-secret-app-info">
        <el-descriptions-item :label="$t('system.app.newSecretApp')">
          {{ datas.model.name || '-' }}
        </el-descriptions-item>
        <el-descriptions-item :label="$t('system.app.newSecretAppKey')">
          <span class="new-secret-appkey">{{ datas.model.appKey || '-' }}</span>
        </el-descriptions-item>
      </el-descriptions>

      <el-alert type="warning" :closable="false" class="new-secret-alert">
        <template #title>
          {{ $t('system.app.newSecretNotice') }}
        </template>
      </el-alert>
      <p class="new-secret-old-invalid">
        {{ $t('system.app.newSecretOldInvalid') }}
      </p>
      <div class="secret-box">
        <el-input :model-value="createdSecret" readonly :rows="2" type="textarea" class="secret-input" />
        <div class="new-secret-actions">
          <el-button type="primary" plain icon="CopyDocument" @click="copySecret">
            {{ $t('common.copy') }}
          </el-button>
          <el-button plain icon="Download" @click="downloadSecretCsv">
            {{ $t('system.app.downloadCsv') }}
          </el-button>
        </div>
      </div>
      <el-checkbox v-model="copyConfirmed" class="new-secret-check">
        {{ $t('system.app.secretSavedConfirm') }}
      </el-checkbox>
      <template #footer>
        <div class="dialog-footer">
          <el-button
            type="primary"
            :disabled="!copyConfirmed"
            @click="confirmSecretSaved"
          >
            {{ $t('system.app.secretSaved') }}
          </el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped lang="scss">
/*
  新版布局组件开发规范 (Layout Component Standard)
  ------------------------------------------------
  1. 严禁引用 @/assets/scss/layout/ 下的旧样式文件 (如 _content.scss, _toolbar.scss)。
  2. 严禁使用 .mainbody, .content-box, .toolbar-box 等旧类名。
  3. 仅允许引用 @/assets/scss/utils/tokens (变量)。
*/
@use "@/assets/scss/utils/tokens" as *;

.secret-status {
  display: flex;
  align-items: center;
  gap: 8px;
}

.secret-alert {
  margin-top: 16px;
}

.secret-box {
  display: flex;
  align-items: flex-start;
  gap: 8px;
  margin-top: 8px;

  .secret-input {
    flex: 1;
  }
}

.secret-tip {
  display: block;
  margin-top: 6px;
  font-size: 12px;
  line-height: 1.5;
}

// 重置流程「新密钥」独立弹框样式
.new-secret-app-info {
  margin-bottom: 16px;

  .new-secret-appkey {
    font-family: 'JetBrains Mono', Consolas, Menlo, monospace;
    font-size: 12px;
  }
}

.new-secret-alert {
  margin-bottom: 12px;
}

.new-secret-old-invalid {
  margin: 12px 0;
  font-size: 13px;
  color: var(--el-color-danger);
  line-height: 1.6;
}

// 密钥区：输入框 + 操作按钮（复制 / 下载 CSV）上下排列，聚焦密钥展示
.new-secret-actions {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.new-secret-check {
  display: block;
  margin-top: 14px;
}
</style>
