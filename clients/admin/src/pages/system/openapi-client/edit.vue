<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { OpenApiClientReqDto } from '@/api/generated/system'
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onMounted, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { OpenApiClientApi } from '@/api/generated/system'
import PageForm from '@/components/layout/PageForm.vue'

/** 补上 element-plus 的全局属性 $message 类型（项目未引入 element-plus/global，运行期由 ElementPlus 安装注入） */
type ProxyWithMessage = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 客户端表单模型：生成 DTO + 页面既有的 id / callbackUrl / description 字段 */
type ClientFormModel = OpenApiClientReqDto & {
  id: number
  callbackUrl: string
  description: string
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

const openApiClientApi = createApi(OpenApiClientApi)

/*
  页面：开放平台客户端 - 编辑/新增 (OpenApi Client Edit)
  功能：
  1. 提供客户端的创建和修改表单。
  2. 支持弹窗模式 (asDialog=true) 和页面模式 (预留)。
  3. 表单验证、数据加载、提交保存。
*/

const { t } = useI18n()
const proxy = getCurrentInstance()!.proxy! as ProxyWithMessage
const editFormRef = ref<FormInstance | null>(null) // 表单引用
const activeTab = ref('info')// 弹窗可见性控制 (双向绑定)
const dialogVisible = computed({
  get: () => props.modelValue,
  set: val => emits('update:modelValue', val),
})

// 创建默认数据模型 (工厂方法)
function createDefaultModel(id = 0): ClientFormModel {
  return {
    id,
    name: '',
    appKey: '',
    appSecret: '',
    permissions: '',
    callbackUrl: '',
    rateLimitPerMinute: 0,
    description: '',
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

  datas.loading = true
  try {
    if (isEdit) {
      await openApiClientApi.apiAdminSystemOpenapiClientsIdPut(targetId, payload)
    }
    else {
      const res = await openApiClientApi.apiAdminSystemOpenapiClientsPost(payload)
      datas.model = res.data as unknown as ClientFormModel // 更新为返回的新数据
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

// 关闭弹窗
function closeDialog() {
  emits('update:modelValue', false)
}

// 弹窗完全关闭后的回调
function handleClosed() {
  emits('closed')
}

// 监听 ID 或 可见性变化，重新加载数据
watch(() => [props.id, props.modelValue] as [number, boolean], async ([nid, vis]) => {
  if (props.asDialog && vis) {
    activeTab.value = 'info' // 重置 Tab 到第一项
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
        <el-form ref="editFormRef" :model="datas.model" :rules="datas.rules" label-width="120px" @submit.prevent>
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

                  <!-- 2. AppKey 和 AppSecret 同一行，并防止自动填充 -->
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
                          :placeholder="$t('system.app.placeholder.inputAppKey')"
                          autocomplete="off"
                        />
                      </el-form-item>
                    </el-col>
                    <el-col :span="12">
                      <el-form-item prop="appSecret">
                        <template #label>
                          <span>
                            {{ $t('system.app.appSecret') }}
                            <el-tooltip :content="$t('system.app.placeholder.inputAppSecret')">
                              <el-icon class="qtip"><QuestionFilled /></el-icon>
                            </el-tooltip>
                          </span>
                        </template>
                        <el-input
                          v-model="datas.model.appSecret"
                          show-password
                          :placeholder="$t('system.app.placeholder.inputAppSecret')"
                          autocomplete="new-password"
                        />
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
                      <el-form-item prop="callbackUrl" :label="$t('system.app.callbackUrl')">
                        <el-input v-model="datas.model.callbackUrl" :placeholder="$t('common.placeholder.input')" />
                      </el-form-item>
                    </el-col>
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

                  <el-form-item prop="description" :label="$t('system.app.description')">
                    <el-input
                      v-model="datas.model.description"
                      type="textarea"
                      :placeholder="$t('system.app.placeholder.inputDesc')"
                      :rows="3"
                    />
                  </el-form-item>
                </div>
              </div>
            </el-tab-pane>
          </el-tabs>
        </el-form>
      </PageForm>

      <template #footer>
        <div class="dialog-footer">
          <el-button @click="closeDialog">
            {{ $t('common.cancel') }}
          </el-button>
          <el-button type="primary" :loading="datas.loading" @click="submitForm">
            {{ $t('common.confirm') }}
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
</style>
