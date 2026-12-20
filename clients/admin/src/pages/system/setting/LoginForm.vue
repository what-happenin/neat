<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import { QuestionFilled } from '@element-plus/icons-vue'
import { reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import ImageUpload from '@/components/upload/ImageUpload.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import httpClient from '@/request/http'

/** 登录页设置配置子表单：背景图 / 品牌标语 / 登录方式开关 / 验证码开关 */
defineOptions({ name: 'LoginForm' })

/** 与后端 LoginPageConfig 对齐的扁平模型（字段名小驼峰与 JSON 契约一致） */
interface LoginPageSettingDto {
  backgroundImage?: string | null
  brandSlogan?: string | null
  passwordEnabled: boolean
  phoneEnabled: boolean
  oauthEnabled: boolean
  weChatEnabled: boolean
  qqEnabled: boolean
  gitHubEnabled: boolean
  googleEnabled: boolean
  captchaEnabled: boolean
  /** 验证码形态：0=图形验证码（默认） / 1=滑块验证码 */
  captchaType: number
}

/** 新增接口暂未纳入 codegen（ConfigApi 无 login-page 方法），此处复用 axios 实例调用 */
const CONFIG_LOGIN_PAGE_URL = '/api/admin/system/config/login-page'

const formRef = ref<FormInstance | null>(null)
const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()

const saving = ref(false)

/** 默认配置：账号密码 + 图形验证码默认开，其余登录方式默认关（供初始化/回退/恢复默认共用） */
const DEFAULT_MODEL: LoginPageSettingDto = {
  backgroundImage: null,
  brandSlogan: '',
  passwordEnabled: true,
  phoneEnabled: false,
  oauthEnabled: false,
  weChatEnabled: false,
  qqEnabled: false,
  gitHubEnabled: false,
  googleEnabled: false,
  captchaEnabled: true,
  captchaType: 0,
}

const model = reactive<LoginPageSettingDto>({ ...DEFAULT_MODEL })

async function load() {
  try {
    const res = await httpClient.get(CONFIG_LOGIN_PAGE_URL)
    // 兼容后端历史序列化键 oAuthEnabled（A 大写；新后端经 JsonPropertyName 输出 oauthEnabled）
    const data = ((Array.isArray(res) ? {} : res) ?? {}) as Record<string, unknown>
    if (typeof data.oAuthEnabled === 'boolean')
      data.oauthEnabled = data.oAuthEnabled
    Object.assign(model, DEFAULT_MODEL, data as Partial<LoginPageSettingDto>)
  }
  catch {
    // 接口异常保持默认值，不阻塞 Tab 页面
  }
}

async function save() {
  if (saving.value)
    return
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid)
    throw new Error(t('system.setting.login.validate.formInvalid'))
  saving.value = true
  try {
    await httpClient.post(CONFIG_LOGIN_PAGE_URL, { ...model })
  }
  finally {
    saving.value = false
  }
}

/** 恢复默认：清空背景图与标语，登录方式/验证码回到默认档位 */
function resetDefaults() {
  Object.assign(model, DEFAULT_MODEL)
}

defineExpose({ load, save })
</script>

<template>
  <el-form ref="formRef" :model="model" :label-width="formLabelWidth">
    <!-- 背景与文案 -->
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>{{ $t('system.setting.login.appearanceGroup') }}</span>
      </template>
      <el-row :gutter="16">
        <el-col :xs="24" :sm="12">
          <el-form-item prop="backgroundImage" :label="$t('system.setting.login.backgroundImage')">
            <ImageUpload v-model="model.backgroundImage" action="/api/admin/system/uploads" :size="5120" :boxwh="160" deletable />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item :label="$t('system.setting.login.brandSlogan')">
            <el-input v-model="model.brandSlogan" maxlength="128" :placeholder="$t('system.setting.login.placeholder.slogan')" />
          </el-form-item>
          <el-form-item>
            <el-button plain size="small" @click="resetDefaults">
              {{ $t('system.setting.login.resetDefaults') }}
            </el-button>
          </el-form-item>
        </el-col>
      </el-row>
    </el-card>

    <!-- 登录方式开关 -->
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>{{ $t('system.setting.login.methodGroup') }}</span>
      </template>
      <el-row :gutter="16">
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.login.passwordEnabled') }}</span>
                <el-tooltip :content="$t('system.setting.login.tips.password')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-switch v-model="model.passwordEnabled" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.login.phoneEnabled') }}</span>
                <el-tooltip :content="$t('system.setting.login.tips.phone')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-switch v-model="model.phoneEnabled" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.login.oauthEnabled') }}</span>
                <el-tooltip :content="$t('system.setting.login.tips.oauth')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-switch v-model="model.oauthEnabled" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.login.captchaEnabled') }}</span>
                <el-tooltip :content="$t('system.setting.login.tips.captcha')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-switch v-model="model.captchaEnabled" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.login.captchaType') }}</span>
                <el-tooltip :content="$t('system.setting.login.tips.captchaType')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-radio-group v-model="model.captchaType" :disabled="!model.captchaEnabled">
              <el-radio :value="0">
                {{ $t('system.setting.login.captchaTypeGraphic') }}
              </el-radio>
              <el-radio :value="1">
                {{ $t('system.setting.login.captchaTypeSlider') }}
              </el-radio>
            </el-radio-group>
          </el-form-item>
        </el-col>
        <el-col :xs="24">
          <el-divider content-position="left">
            {{ $t('system.setting.login.oauthProvidersGroup') }}
          </el-divider>
        </el-col>
        <el-col :xs="12" :sm="6">
          <el-form-item :label="$t('system.setting.login.weChatEnabled')">
            <el-switch v-model="model.weChatEnabled" :disabled="!model.oauthEnabled" />
          </el-form-item>
        </el-col>
        <el-col :xs="12" :sm="6">
          <el-form-item :label="$t('system.setting.login.qqEnabled')">
            <el-switch v-model="model.qqEnabled" :disabled="!model.oauthEnabled" />
          </el-form-item>
        </el-col>
        <el-col :xs="12" :sm="6">
          <el-form-item :label="$t('system.setting.login.githubEnabled')">
            <el-switch v-model="model.gitHubEnabled" :disabled="!model.oauthEnabled" />
          </el-form-item>
        </el-col>
        <el-col :xs="12" :sm="6">
          <el-form-item :label="$t('system.setting.login.googleEnabled')">
            <el-switch v-model="model.googleEnabled" :disabled="!model.oauthEnabled" />
          </el-form-item>
        </el-col>
      </el-row>
    </el-card>
  </el-form>
</template>

<style scoped>
.label-help {
	display: inline-flex;
	align-items: center;
}
.setting-card {
	margin-bottom: 16px;
}
.setting-card :deep(.el-card__header) {
	font-weight: 600;
}
</style>
