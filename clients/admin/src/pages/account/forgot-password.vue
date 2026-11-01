<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import { ElMessage } from 'element-plus'
import { computed, onMounted, reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { createApi } from '@/api/client-factory'
import { IdentityUserApi } from '@/api/generated/system'
import Footer from '@/components/common/Footer.vue'
import { Validators } from '@/utils/validate'

/** 异步验证器回调（与 element-plus / async-validator 兼容） */
type ValidateCallback = (error?: string | Error) => void

const route = useRoute()
const router = useRouter()
const { t } = useI18n()
const identityUserApi = createApi(IdentityUserApi)

const emailFormRef = ref<FormInstance>()
const resetFormRef = ref<FormInstance>()
const sending = ref(false)
const resetting = ref(false)
const showPwd = ref(false)
const showConfirm = ref(false)
const countdown = ref(0)
let timer: ReturnType<typeof setInterval> | null = null

const queryEmail = ref('')
const queryToken = ref('')

const hasToken = computed(() => !!(queryEmail.value && queryToken.value))

// Step 1：发起重置
const emailModel = reactive({ email: '' })
const emailRules = {
  email: [
    { required: true, message: t('account.auth.forgotValidateEmailRequired'), trigger: 'blur' },
    { type: 'email', message: t('account.auth.forgotValidateEmailFormat'), trigger: 'blur' },
  ],
}

function startCountdown(sec = 60) {
  countdown.value = sec
  if (timer)
    clearInterval(timer)
  timer = setInterval(() => {
    countdown.value--
    if (countdown.value <= 0) {
      // 回调执行时 timer 必然已由下方 setInterval 赋值，断言仅为通过类型检查，运行期不变
      clearInterval(timer!)
      timer = null
    }
  }, 1000)
}

function onSend() {
  if (!emailFormRef.value)
    return
  emailFormRef.value.validate((valid) => {
    if (!valid)
      return
    sending.value = true
    identityUserApi.apiAdminIdentityAccountForgotPasswordPost({ email: emailModel.email })
      .then(() => {
        ElMessage.success(t('account.auth.forgotSendSuccess'))
        startCountdown(60)
      })
      .catch(() => {
        // 错误提示由 http.js 统一处理
      })
      .finally(() => {
        sending.value = false
      })
  })
}

// Step 2：重置密码
const resetModel = reactive({ email: '', token: '', newPassword: '', confirmPassword: '' })
const resetRules = {
  newPassword: [
    { required: true, message: t('account.auth.forgotValidateNewPasswordRequired'), trigger: 'blur' },
    Validators.passwordMedium,
  ],
  confirmPassword: [
    { required: true, message: t('account.auth.forgotValidateConfirmPasswordRequired'), trigger: 'blur' },
    { validator: (_rule: unknown, val: unknown, cb: ValidateCallback) => {
      if (val === resetModel.newPassword)
        return cb()
      cb(new Error(t('account.auth.forgotValidateMismatch')))
    }, trigger: 'blur' },
  ],
}

function onReset() {
  if (!resetFormRef.value)
    return
  resetFormRef.value.validate((valid) => {
    if (!valid)
      return
    resetting.value = true
    identityUserApi.apiAdminIdentityAccountResetPasswordPut({
      email: resetModel.email,
      token: resetModel.token,
      newPassword: resetModel.newPassword,
    })
      .then(() => {
        ElMessage.success(t('account.auth.forgotResetSuccess'))
        router.push('/account/login')
      })
      .catch(() => {
        // 错误提示由 http.js 统一处理
      })
      .finally(() => {
        resetting.value = false
      })
  })
}

const goLogin = () => router.push('/account/login')

function hydrateFromQuery() {
  queryEmail.value = (route.query.email || '').toString()
  queryToken.value = (route.query.token || '').toString()
  if (hasToken.value) {
    resetModel.email = queryEmail.value
    resetModel.token = queryToken.value
  }
}

onMounted(() => {
  hydrateFromQuery()
})

watch(() => route.query, () => {
  hydrateFromQuery()
})
</script>

<template>
  <div class="account-body">
    <div class="bg-blur" />
    <div class="box">
      <el-card>
        <div class="title">
          {{ $t('account.auth.forgotTitle') }}
        </div>

        <!-- Step 1：发起重置（无 token 时显示） -->
        <el-form v-if="!hasToken" ref="emailFormRef" :model="emailModel" :rules="emailRules" @submit.prevent>
          <el-form-item prop="email">
            <el-input v-model="emailModel.email" :placeholder="$t('account.auth.forgotEmailPlaceholder')" prefix-icon="Message" />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" :loading="sending" :disabled="countdown > 0" @click="onSend">
              {{ countdown > 0 ? $t('account.auth.forgotSent', { count: countdown }) : $t('account.auth.forgotSend') }}
            </el-button>
            <el-button link type="primary" @click="goLogin">
              {{ $t('account.auth.forgotBackLogin') }}
            </el-button>
          </el-form-item>
          <div class="tips">
            {{ $t('account.auth.forgotTip') }}
          </div>
        </el-form>

        <!-- Step 2：重置密码（当 URL 携带 email+token 时显示） -->
        <el-form v-else ref="resetFormRef" :model="resetModel" :rules="resetRules" @submit.prevent>
          <el-alert
            :closable="false"
            type="info"
            show-icon
            class="mb8"
            :title="$t('account.auth.forgotResetTip')"
          />
          <el-form-item>
            <el-input v-model="resetModel.email" disabled prefix-icon="Message" />
          </el-form-item>
          <el-form-item prop="newPassword">
            <el-input v-model="resetModel.newPassword" :type="showPwd ? 'text' : 'password'" :placeholder="$t('account.auth.forgotNewPasswordPlaceholder')" prefix-icon="Lock">
              <template #suffix>
                <el-icon class="clickable" @click="showPwd = !showPwd">
                  <component :is="showPwd ? 'View' : 'Hide'" />
                </el-icon>
              </template>
            </el-input>
          </el-form-item>
          <el-form-item prop="confirmPassword">
            <el-input v-model="resetModel.confirmPassword" :type="showConfirm ? 'text' : 'password'" :placeholder="$t('account.auth.forgotConfirmPasswordPlaceholder')" prefix-icon="Lock">
              <template #suffix>
                <el-icon class="clickable" @click="showConfirm = !showConfirm">
                  <component :is="showConfirm ? 'View' : 'Hide'" />
                </el-icon>
              </template>
            </el-input>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" :loading="resetting" @click="onReset">
              {{ $t('account.auth.forgotSubmit') }}
            </el-button>
            <el-button link type="primary" @click="goLogin">
              {{ $t('account.auth.forgotBackLogin') }}
            </el-button>
          </el-form-item>
        </el-form>
      </el-card>
    </div>
    <!-- 页面底部备案信息（共享组件：公安部 logo + ICP 文字；位于 .box 外，锚定 .account-body 底部铺底） -->
    <div class="account-footer">
      <Footer />
    </div>
  </div>
</template>

<style lang="scss" scoped>

</style>
