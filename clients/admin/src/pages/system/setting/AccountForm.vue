<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { AccountRegisterConfig, AccountSettingConfigDto, SecurityPolicyConfig } from '@/api/generated/system'
import { QuestionFilled } from '@element-plus/icons-vue'
import { reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { ConfigApi } from '@/api/generated/system'

/** 账号设置配置子表单：注册/验证码/欢迎消息/注册协议 + 安全策略（保存时并行提交两组配置） */
defineOptions({ name: 'AccountForm' })

const configApi = createApi(ConfigApi)
const formRef = ref<FormInstance | null>(null)

const rules: FormRules = {
  // 与后端 AccountRegisterConfig [Required] 对齐的必填校验
  regStatus: [{ required: true, message: '请选择注册设置', trigger: 'change' }],
  regVerify: [{ required: true, message: '请选择注册审核', trigger: 'change' }],
  regMsgStatus: [{ required: true, message: '请选择欢迎消息发送方式', trigger: 'change' }],
  regKeywords: [{ required: true, message: '请填写用户名保留关键字', trigger: 'blur' }],
  regCtrl: [{ required: true, message: '请填写注册间隔限制', trigger: 'blur' }],
  regCodeCtrl: [{ required: true, message: '请填写验证码发送间隔', trigger: 'blur' }],
  regCodeLength: [{ required: true, message: '请填写验证码位数', trigger: 'blur' }],
  regSmsExpired: [{ required: true, message: '请填写短信有效期', trigger: 'blur' }],
  regEmailExpired: [{ required: true, message: '请填写邮件有效期', trigger: 'blur' }],
  regRules: [{ required: true, message: '请选择是否启用注册协议', trigger: 'change' }],
  // 安全策略必填（对应 SecurityPolicyConfig 默认值语义）
  passwordComplexityLevel: [{ required: true, message: '请选择密码复杂度档位', trigger: 'change' }],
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
    throw new Error('表单校验未通过')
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
    },
  }
  await configApi.apiAdminSystemConfigAccountPost(payload)
}

defineExpose({ load, save })
</script>

<template>
  <el-form ref="formRef" :model="model" :rules="rules" label-width="150px">
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>注册设置</span>
      </template>
      <el-row :gutter="16">
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>注册设置</span>
                <el-tooltip content="开放：访客可自助注册账号；关闭：仅由管理员后台建号" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-radio-group v-model="model.regStatus">
              <el-radio-button :value="0">
                开放注册
              </el-radio-button>
              <el-radio-button :value="1">
                关闭注册
              </el-radio-button>
            </el-radio-group>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>注册审核</span>
                <el-tooltip content="人工审核：新注册账号需管理员审核通过后启用" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-radio-group v-model="model.regVerify">
              <el-radio-button :value="0">
                不需要
              </el-radio-button>
              <el-radio-button :value="1">
                人工审核
              </el-radio-button>
            </el-radio-group>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>默认注册角色</span>
                <el-tooltip content="注册成功的新账号自动加入的角色（如 Member）" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.defaultRole" placeholder="注册用户默认角色名（如 Member）" />
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>注册间隔限制</span>
                <el-tooltip content="同一 IP 每小时允许注册次数，0 表示不限制" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.regCtrl" placeholder="IP注册间隔限制(小时)，0不限制">
              <template #append>
                小时
              </template>
            </el-input>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>保留关键字</span>
                <el-tooltip content="不允许注册为用户名的保留词，逗号分隔" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.regKeywords" placeholder="用户名保留关键字，逗号分隔" />
          </el-form-item>
        </el-col>
        <!-- 注册协议：与注册上下文强相关，紧随注册设置展示 -->
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>启用协议</span>
                <el-tooltip content="开启后注册页面需勾选同意注册协议方可提交" placement="top" effect="dark">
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
                <span>协议内容</span>
                <el-tooltip content="注册页展示的许可协议正文" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.regRulesTxt" type="textarea" :rows="5" placeholder="注册许可协议内容" />
          </el-form-item>
        </el-col>
      </el-row>
    </el-card>

    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>验证码设置</span>
      </template>
      <el-row :gutter="16">
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>验证码位数</span>
                <el-tooltip content="邮箱/短信验证码的数字位数" placement="top" effect="dark">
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
                <span>发送间隔</span>
                <el-tooltip content="同一验证码的重复发送间隔，防止短信轰炸" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.regCodeCtrl" placeholder="验证码发送间隔(分钟)">
              <template #append>
                分钟
              </template>
            </el-input>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>短信有效期</span>
                <el-tooltip content="短信验证码在多少分钟内有效" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.regSmsExpired" placeholder="短信验证码有效期(分钟)">
              <template #append>
                分钟
              </template>
            </el-input>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>邮件有效期</span>
                <el-tooltip content="邮件链接式验证在多少天内有效" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input v-model="model.regEmailExpired" placeholder="邮件链接有效期(天)">
              <template #append>
                天
              </template>
            </el-input>
          </el-form-item>
        </el-col>
      </el-row>
    </el-card>

    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>欢迎消息</span>
      </template>
      <el-row :gutter="16">
        <el-col :xs="24" :sm="12">
          <el-form-item>
            <template #label>
              <span class="label-help">
                <span>发送方式</span>
                <el-tooltip content="注册成功后向新账号发送欢迎消息的渠道" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-radio-group v-model="model.regMsgStatus">
              <el-radio-button :value="0">
                不发送
              </el-radio-button>
              <el-radio-button :value="1">
                站内信
              </el-radio-button>
              <el-radio-button :value="2">
                邮件
              </el-radio-button>
              <el-radio-button :value="3">
                短信
              </el-radio-button>
            </el-radio-group>
          </el-form-item>
        </el-col>
        <!-- 大段文本输入独占一行 -->
        <el-col v-if="(model.regMsgStatus ?? 0) > 0" :span="24">
          <el-form-item label="消息内容">
            <el-input v-model="model.regMsgTxt" type="textarea" :rows="3" placeholder="欢迎消息内容" />
          </el-form-item>
        </el-col>
      </el-row>
    </el-card>

    <!-- 安全策略：与账号强相关，合并到账号设置 Tab 内分组展示 -->
    <el-card shadow="never" class="setting-card">
      <template #header>
        <span>安全策略</span>
      </template>
      <el-row :gutter="16">
        <el-col :xs="24" :sm="12">
          <el-form-item prop="passwordComplexityLevel">
            <template #label>
              <span class="label-help">
                <span>密码复杂度</span>
                <el-tooltip
                  content="NONE 不校验；LOW 长度≥6位；MEDIUM 长度≥8位且含字母数字；HIGH 长度≥10位且同时含大写、小写、数字与特殊字符"
                  placement="top"
                  effect="dark"
                >
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-select v-model="model.passwordComplexityLevel" style="width: 100%;">
              <el-option label="不校验 (NONE)" value="NONE" />
              <el-option label="低 (LOW)" value="LOW" />
              <el-option label="中 (MEDIUM)" value="MEDIUM" />
              <el-option label="高 (HIGH)" value="HIGH" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="maxFailedAttempts">
            <template #label>
              <span class="label-help">
                <span>连续失败锁定次数</span>
                <el-tooltip content="同一账号连续登录失败达到该次数即锁定" placement="top" effect="dark">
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
                <span>锁定时长</span>
                <el-tooltip content="账号锁定后需等待该时长才能再次登录" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input-number v-model="model.lockMinutes" :min="1" :max="1440">
              <template #suffix>
                分钟
              </template>
            </el-input-number>
          </el-form-item>
        </el-col>
        <el-col :xs="24" :sm="12">
          <el-form-item prop="maxSessions">
            <template #label>
              <span class="label-help">
                <span>最大会话数</span>
                <el-tooltip content="同一账号允许同时在线的会话数量，超出后最早登录的设备会被强制下线" placement="top" effect="dark">
                  <el-icon class="qtip"><QuestionFilled /></el-icon>
                </el-tooltip>
              </span>
            </template>
            <el-input-number v-model="model.maxSessions" :min="1" :max="999" />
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
