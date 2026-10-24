<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { EmailConfig } from '@/api/generated/system'
import { QuestionFilled } from '@element-plus/icons-vue'
import { reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { ConfigApi } from '@/api/generated/system'

/** 邮箱设置配置子表单：自包含 model/rules/load/save，由父容器统一编排加载与保存 */
defineOptions({ name: 'EmailForm' })

const configApi = createApi(ConfigApi)
const formRef = ref<FormInstance | null>(null)

const rules: FormRules = {
  emailSmtp: [{ required: true, message: '请填写SMTP服务器', trigger: 'blur' }],
  emailPort: [{ required: true, message: '请填写SMTP端口', trigger: 'blur' }],
  emailFrom: [{ required: true, message: '请填写发件人地址', trigger: 'blur' }],
  emailUserName: [{ required: true, message: '请填写邮箱账号', trigger: 'blur' }],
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
    throw new Error('表单校验未通过')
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
  <el-form ref="formRef" :model="model" :rules="rules" label-width="150px">
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>邮箱服务</span>
      </template>
      <el-row :gutter="16">
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>SSL加密连接</span>
                <el-tooltip content="开启后使用 SSL/TLS 加密与邮件服务器通信（常见于 465 端口）" placement="top" effect="dark">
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
                <span>SMTP端口</span>
                <el-tooltip content="与服务器地址对应的 SMTP 端口，常用 25/465(SSL)/587" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.emailPort" placeholder="SMTP服务器端口，一般是25" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="emailSmtp">
            <template #label>
              <span class="label-help">
                <span>SMTP服务器</span>
                <el-tooltip content="发送邮件的服务器地址，如 smtp.qq.com、smtp.163.com" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.emailSmtp" placeholder="发送邮件的SMTP服务器地址" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="emailUserName">
            <template #label>
              <span class="label-help">
                <span>邮箱账号</span>
                <el-tooltip content="发件邮箱账号，通常为完整邮箱地址" placement="top" effect="dark">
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
                <span>发件人地址</span>
                <el-tooltip content="收件人看到的发件邮箱地址，一般与账号一致" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.emailFrom" placeholder="发件人邮箱地址" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="emailNickname">
            <template #label>
              <span class="label-help">
                <span>发件人昵称</span>
                <el-tooltip content="收件人看到的发件人名称，可空" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.emailNickname" placeholder="邮件里显示的昵称" />
          </el-form-item>
        </el-col>
        <el-col :span="24">
          <el-form-item label="邮箱密码">
            <el-tag v-if="model.emailHasPassword" type="success">
              ✅ 密码已通过环境变量配置
            </el-tag>
            <el-tag v-else type="danger">
              ❌ 未检测到环境变量密码
            </el-tag>
            <div class="form-tip">
              请在环境变量中配置 EmailSettings:Password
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
