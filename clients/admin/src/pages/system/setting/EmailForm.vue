<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { EmailConfig } from '@/api/generated/system'
import { QuestionFilled } from '@element-plus/icons-vue'
import { reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { ConfigApi } from '@/api/generated/system'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'

/** 邮箱设置配置子表单：自包含 model/rules/load/save，由父容器统一编排加载与保存 */
defineOptions({ name: 'EmailForm' })

const configApi = createApi(ConfigApi)
const formRef = ref<FormInstance | null>(null)
const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()

const rules: FormRules = {
  emailSmtp: [{ required: true, message: t('system.setting.email.validate.enterSmtp'), trigger: 'blur' }],
  emailPort: [{ required: true, message: t('system.setting.email.validate.enterPort'), trigger: 'blur' }],
  emailFrom: [{ required: true, message: t('system.setting.email.validate.enterFrom'), trigger: 'blur' }],
  emailUserName: [{ required: true, message: t('system.setting.email.validate.enterUserName'), trigger: 'blur' }],
}

const model = reactive<Partial<EmailConfig & { emailHasPassword?: boolean }>>({
  emailSSL: 0,
  emailHasPassword: false,
})

async function load() {
  const res = await configApi.apiAdminSystemConfigEmailGet()
  const data = (res.data as unknown as EmailConfig) || {}
  Object.assign(model, data)
  model.emailHasPassword = data.hasPassword
}

async function save() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) {
    throw new Error(t('system.setting.email.validate.formInvalid'))
  }
  const payload = {
    emailSmtp: model.emailSmtp ?? '',
    emailSSL: model.emailSSL ?? 0,
    emailPort: model.emailPort ?? 25,
    emailFrom: model.emailFrom ?? '',
    emailUserName: model.emailUserName ?? '',
    emailNickname: model.emailNickname ?? '',
  }
  await configApi.apiAdminSystemConfigEmailPost(payload)
}

defineExpose({ load, save })
</script>

<template>
  <el-form ref="formRef" :model="model" :rules="rules" :label-width="formLabelWidth">
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>{{ $t('system.setting.email.service') }}</span>
      </template>
      <el-row :gutter="16">
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.email.ssl') }}</span>
                <el-tooltip :content="$t('system.setting.email.tips.ssl')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-switch v-model="model.emailSSL" :active-value="1" :inactive-value="0" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="emailPort">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.email.port') }}</span>
                <el-tooltip :content="$t('system.setting.email.tips.port')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.emailPort" :placeholder="$t('system.setting.email.placeholder.port')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="emailSmtp">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.email.smtp') }}</span>
                <el-tooltip :content="$t('system.setting.email.tips.smtp')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.emailSmtp" :placeholder="$t('system.setting.email.placeholder.smtp')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="emailUserName">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.email.userName') }}</span>
                <el-tooltip :content="$t('system.setting.email.tips.userName')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.emailUserName" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="emailFrom">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.email.from') }}</span>
                <el-tooltip :content="$t('system.setting.email.tips.from')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.emailFrom" :placeholder="$t('system.setting.email.placeholder.from')" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="emailNickname">
            <template #label>
              <span class="label-help">
                <span>{{ $t('system.setting.email.nickname') }}</span>
                <el-tooltip :content="$t('system.setting.email.tips.nickname')" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.emailNickname" :placeholder="$t('system.setting.email.placeholder.nickname')" />
          </el-form-item>
        </el-col>
        <el-col :span="24">
          <el-form-item :label="$t('system.setting.email.password')">
            <el-tag v-if="model.emailHasPassword" type="success">
              {{ $t('system.setting.email.passwordConfigured') }}
            </el-tag>
            <el-tag v-else type="danger">
              {{ $t('system.setting.email.passwordNotConfigured') }}
            </el-tag>
            <div class="form-tip">
              {{ $t('system.setting.email.passwordEnvTip') }}
            </div>
          </el-form-item>
        </el-col>
      </el-row>
    </el-card>
  </el-form>
</template>

<style scoped>
.form-tip {
	font-size: 12px;
	color: #999;
	margin-top: 5px;
	line-height: 1.4;
}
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
