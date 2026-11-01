<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { AccountRegisterConfig, AccountSettingConfigDto, SecurityPolicyConfig } from '@/api/generated/system'
import { QuestionFilled } from '@element-plus/icons-vue'
import { onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { ConfigApi, RoleApi } from '@/api/generated/system'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'

/** 账号设置配置子表单：注册/验证码/欢迎消息/注册协议 + 安全策略（保存时并行提交两组配置） */
defineOptions({ name: 'AccountForm' })

const configApi = createApi(ConfigApi)
const roleApi = createApi(RoleApi)
const formRef = ref<FormInstance | null>(null)
const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()

/** 角色下拉项（label 用 Title，value 用 Name —— 后端存角色标识 Name） */
interface RoleOption {
  name?: string
  title?: string
}

const roleOptions = ref<RoleOption[]>([])

/**
 * 加载角色下拉选项（一次性取前 200 条，足够选择；失败不阻塞页面，留空即由注册逻辑回退 Member）。
 */
async function loadRoleOptions() {
  try {
    const res = await roleApi.apiAdminIdentityRolesGet(
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      1,
      200,
    )
    const list = (res.data as unknown as RoleOption[] | undefined) || []
    roleOptions.value = list.filter(r => !!r.name)
  }
  catch {
    // 角色列表加载失败：保持空下拉，留空即回退默认角色（Member）
    roleOptions.value = []
  }
}

onMounted(loadRoleOptions)

const rules: FormRules = {
  // 与后端 AccountRegisterConfig [Required] 对齐的必填校验
  regStatus: [{ required: true, message: t('system.setting.account.validate.selectRegStatus'), trigger: 'change' }],
  regVerify: [{ required: true, message: t('system.setting.account.validate.selectRegVerify'), trigger: 'change' }],
  regMsgStatus: [{ required: true, message: t('system.setting.account.validate.selectMsgStatus'), trigger: 'change' }],
  regKeywords: [{ required: true, message: t('system.setting.account.validate.enterKeywords'), trigger: 'blur' }],
  regCtrl: [{ required: true, message: t('system.setting.account.validate.enterRegCtrl'), trigger: 'blur' }],
  regCodeCtrl: [{ required: true, message: t('system.setting.account.validate.enterCodeCtrl'), trigger: 'blur' }],
  regCodeLength: [{ required: true, message: t('system.setting.account.validate.enterCodeLength'), trigger: 'blur' }],
  regSmsExpired: [{ required: true, message: t('system.setting.account.validate.enterSmsExpired'), trigger: 'blur' }],
  regEmailExpired: [{ required: true, message: t('system.setting.account.validate.enterEmailExpired'), trigger: 'blur' }],
  regRules: [{ required: true, message: t('system.setting.account.validate.selectRegRules'), trigger: 'change' }],
  // 安全策略必填（对应 SecurityPolicyConfig 默认值语义）
  passwordComplexityLevel: [{ required: true, message: t('system.setting.account.validate.selectComplexity'), trigger: 'change' }],
}

const model = reactive<Partial<AccountRegisterConfig & SecurityPolicyConfig>>({
  // 注册/验证码/欢迎消息默认值
  regStatus: 0,
  regVerify: 0,
  regMsgStatus: 0,
  regCodeLength: 4,
  regCtrl: 0,
  regRules: 0,
  // 安全策略默认档位（后端亦有兜底，此处仅为让下拉可显）
  passwordComplexityLevel: 'MEDIUM',
  maxFailedAttempts: 5,
  lockMinutes: 15,
  maxSessions: 20,
  // 账号改密策略（D-3：默认密码 + 强制首次改密开关，后端三同步）
  defaultPassword: '',
  enableForcePasswordChange: true,
})

async function load() {
  // 账号设置聚合接口：注册设置 + 安全策略一次读取
  const res = await configApi.apiAdminSystemConfigAccountGet()
  const data = (res.data as unknown as AccountSettingConfigDto) || {}
  Object.assign(model, (data.register as AccountRegisterConfig) || {})
  Object.assign(model, (data.securityPolicy as SecurityPolicyConfig) || {})
}

async function save() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) {
    throw new Error(t('system.setting.account.validate.formInvalid'))
  }
  // 按聚合 DTO 组装：注册设置 + 安全策略一次提交（后端分别落库）
  const payload: AccountSettingConfigDto = {
    register: {
      regStatus: model.regStatus ?? 0,
      regVerify: model.regVerify ?? 0,
      regMsgStatus: model.regMsgStatus ?? 0,
      regMsgTxt: model.regMsgTxt,
      regKeywords: model.regKeywords ?? 'admin,administrator,test',
      regCtrl: model.regCtrl ?? 0,
      regCodeCtrl: model.regCodeCtrl ?? 2,
      regCodeLength: model.regCodeLength ?? 4,
      regSmsExpired: model.regSmsExpired ?? 10,
      regEmailExpired: model.regEmailExpired ?? 1,
      regRules: model.regRules ?? 0,
      regRulesTxt: model.regRulesTxt,
      defaultRole: model.defaultRole,
    },
    securityPolicy: {
      passwordComplexityLevel: model.passwordComplexityLevel ?? 'MEDIUM',
      maxFailedAttempts: model.maxFailedAttempts ?? 5,
      lockMinutes: model.lockMinutes ?? 15,
      maxSessions: model.maxSessions ?? 20,
      // 账号改密策略（D-3）：默认密码 + 强制首次改密开关随安全策略一起落库
      defaultPassword: model.defaultPassword,
      enableForcePasswordChange: model.enableForcePasswordChange ?? true,
    },
  }
  await configApi.apiAdminSystemConfigAccountPost(payload)
}

defineExpose({ load, save })
</script>

<template>
  <el-form ref="formRef" :model="model" :rules="rules" :label-width="formLabelWidth">
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>{{ $t('system.setting.account.regSettings') }}</span>
      </template>
      <el-row :gutter="16">
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.regSettings') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.regStatus')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-radio-group v-model="model.regStatus">
              <el-radio-button :value="0">
                {{ $t('system.setting.account.openRegister') }}
              </el-radio-button>
              <el-radio-button :value="1">
                {{ $t('system.setting.account.closeRegister') }}
              </el-radio-button>
            </el-radio-group>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.regVerify') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.regVerify')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-radio-group v-model="model.regVerify">
              <el-radio-button :value="0">
                {{ $t('system.setting.account.notRequired') }}
              </el-radio-button>
              <el-radio-button :value="1">
                {{ $t('system.setting.account.manualReview') }}
              </el-radio-button>
            </el-radio-group>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.defaultRole') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.defaultRole')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-select
              v-model="model.defaultRole"
              :placeholder="$t('system.setting.account.placeholder.defaultRole')"
              clearable
              filterable
              style="width: 100%"
            >
              <el-option
                v-for="role in roleOptions"
                :key="role.name"
                :label="role.title || role.name"
                :value="role.name"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.regInterval') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.regInterval')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.regCtrl" :placeholder="$t('system.setting.account.placeholder.regInterval')">
              <template #append>
                {{ $t('system.setting.account.hourUnit') }}
              </template>
            </el-input>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.reservedKeywords') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.reservedKeywords')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.regKeywords" :placeholder="$t('system.setting.account.placeholder.reservedKeywords')" />
          </el-form-item>
        </el-col>
        <!-- 注册协议：与注册上下文强相关，紧随注册设置展示 -->
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.enableAgreement') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.enableAgreement')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-switch v-model="model.regRules" :active-value="1" :inactive-value="0" />
          </el-form-item>
        </el-col>
        <!-- 大段文本输入独占一行 -->
        <el-col v-if="model.regRules === 1" :span="24">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.agreementContent') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.agreementContent')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.regRulesTxt" type="textarea" :rows="5" :placeholder="$t('system.setting.account.placeholder.agreementContent')" />
          </el-form-item>
        </el-col>
      </el-row>
    </el-card>

    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>{{ $t('system.setting.account.codeSettings') }}</span>
      </template>
      <el-row :gutter="16">
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.codeLength') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.codeLength')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input-number v-model="model.regCodeLength" :min="4" :max="8" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.sendInterval') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.sendInterval')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.regCodeCtrl" :placeholder="$t('system.setting.account.placeholder.sendInterval')">
              <template #append>
                {{ $t('system.setting.account.minuteUnit') }}
              </template>
            </el-input>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.smsExpired') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.smsExpired')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.regSmsExpired" :placeholder="$t('system.setting.account.placeholder.smsExpired')">
              <template #append>
                {{ $t('system.setting.account.minuteUnit') }}
              </template>
            </el-input>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.emailExpired') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.emailExpired')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.regEmailExpired" :placeholder="$t('system.setting.account.placeholder.emailExpired')">
              <template #append>
                {{ $t('system.setting.account.dayUnit') }}
              </template>
            </el-input>
          </el-form-item>
        </el-col>
      </el-row>
    </el-card>

    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>{{ $t('system.setting.account.welcomeMessage') }}</span>
      </template>
      <el-row :gutter="16">
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.sendMethod') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.sendMethod')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-radio-group v-model="model.regMsgStatus">
              <el-radio-button :value="0">
                {{ $t('system.setting.account.notSend') }}
              </el-radio-button>
              <el-radio-button :value="1">
                {{ $t('system.setting.account.siteMessage') }}
              </el-radio-button>
              <el-radio-button :value="2">
                {{ $t('system.setting.account.email') }}
              </el-radio-button>
              <el-radio-button :value="3">
                {{ $t('system.setting.account.sms') }}
              </el-radio-button>
            </el-radio-group>
          </el-form-item>
        </el-col>
        <!-- 大段文本输入独占一行 -->
        <el-col v-if="(model.regMsgStatus ?? 0) > 0" :span="24">
          <el-form-item :label="$t('system.setting.account.messageContent')">
            <el-input v-model="model.regMsgTxt" type="textarea" :rows="3" :placeholder="$t('system.setting.account.placeholder.messageContent')" />
          </el-form-item>
        </el-col>
      </el-row>
    </el-card>

    <!-- 安全策略：与账号强相关，合并到账号设置 Tab 内分组展示 -->
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>{{ $t('system.setting.account.securityPolicy') }}</span>
      </template>
      <el-row :gutter="16">
        <el-col :xs="24" :sm="12">
          <el-form-item prop="passwordComplexityLevel">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.passwordComplexity') }}</span>
                <el-tooltip
                  :content="$t('system.setting.account.tips.passwordComplexity')"
                  placement="top"
                  effect="dark"
                >
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-select v-model="model.passwordComplexityLevel" style="width: 100%;">
              <el-option :label="t('system.setting.account.complexity.none')" value="NONE" />
              <el-option :label="t('system.setting.account.complexity.low')" value="LOW" />
              <el-option :label="t('system.setting.account.complexity.medium')" value="MEDIUM" />
              <el-option :label="t('system.setting.account.complexity.high')" value="HIGH" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="maxFailedAttempts">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.maxFailedAttempts') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.maxFailedAttempts')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input-number v-model="model.maxFailedAttempts" :min="1" :max="99" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="lockMinutes">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.lockMinutes') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.lockMinutes')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input-number v-model="model.lockMinutes" :min="1" :max="1440">
              <template #suffix>
                {{ $t('system.setting.account.minuteUnit') }}
              </template>
            </el-input-number>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="maxSessions">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.maxSessions') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.maxSessions')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input-number v-model="model.maxSessions" :min="1" :max="999" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="defaultPassword">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.defaultPassword') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.defaultPassword')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.defaultPassword" show-password :placeholder="$t('system.setting.account.placeholder.defaultPassword')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="enableForcePasswordChange">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.account.enableForcePasswordChange') }}</span>
                <el-tooltip :content="$t('system.setting.account.tips.enableForcePasswordChange')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-switch v-model="model.enableForcePasswordChange" />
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
