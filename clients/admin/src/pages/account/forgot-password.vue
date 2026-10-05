<script setup>
import { computed, getCurrentInstance, onMounted, reactive, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { Validators } from '@/utils/shared'

const route = useRoute()
const router = useRouter()
const { proxy } = getCurrentInstance()

// 与服务端一致的密码复杂度
const passwordComplexity = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$/

const emailFormRef = ref(null)
const resetFormRef = ref(null)
const sending = ref(false)
const resetting = ref(false)
const showPwd = ref(false)
const showConfirm = ref(false)
const countdown = ref(0)
let timer = null

const queryEmail = ref('')
const queryToken = ref('')

const hasToken = computed(() => !!(queryEmail.value && queryToken.value))

// Step 1：发起重置
const emailModel = reactive({ email: '' })
const emailRules = {
  email: [
    { required: true, message: '请输入邮箱地址', trigger: 'blur' },
    { type: 'email', message: '邮箱格式不正确', trigger: 'blur' },
  ],
}

function startCountdown(sec = 60) {
  countdown.value = sec
  if (timer)
    clearInterval(timer)
  timer = setInterval(() => {
    countdown.value--
    if (countdown.value <= 0) {
      clearInterval(timer)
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
    proxy.$api.request({
      method: 'post',
      url: '/api/admin/identity/account/forgot-password',
      data: { email: emailModel.email },
      success() {
        proxy.$message.success('重置密码邮件已发送，请查收。')
        startCountdown(60)
      },
      complete() { sending.value = false },
    })
  })
}

// Step 2：重置密码
const resetModel = reactive({ email: '', token: '', newPassword: '', confirmPassword: '' })
const resetRules = {
  newPassword: [
    { required: true, message: '请输入新密码', trigger: 'blur' },
    Validators.passwordComplexity,
  ],
  confirmPassword: [
    { required: true, message: '请再次输入新密码', trigger: 'blur' },
    { validator: (rule, val, cb) => {
      if (val === resetModel.newPassword)
        return cb()
      cb(new Error('两次输入的密码不一致'))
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
    proxy.$api.request({
      method: 'put',
      url: '/api/admin/identity/account/reset-password',
      data: { email: resetModel.email, token: resetModel.token, newPassword: resetModel.newPassword },
      success() {
        proxy.$message.success('密码重置成功，请登录')
        router.push('/account/login')
      },
      complete() { resetting.value = false },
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
          找回密码
        </div>

        <!-- Step 1：发起重置（无 token 时显示） -->
        <el-form v-if="!hasToken" ref="emailFormRef" :model="emailModel" :rules="emailRules" @submit.prevent>
          <el-form-item prop="email">
            <el-input v-model="emailModel.email" placeholder="请输入绑定邮箱" prefix-icon="Message" />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" :loading="sending" :disabled="countdown > 0" @click="onSend">
              {{ countdown > 0 ? `已发送(${countdown}s)` : '发送重置邮件' }}
            </el-button>
            <el-button link type="primary" @click="goLogin">
              返回登录
            </el-button>
          </el-form-item>
          <div class="tips">
            我们会向邮箱发送重置链接，请在有效期内完成操作。若长时间未收到邮件，请检查垃圾箱或稍后重试。
          </div>
        </el-form>

        <!-- Step 2：重置密码（当 URL 携带 email+token 时显示） -->
        <el-form v-else ref="resetFormRef" :model="resetModel" :rules="resetRules" @submit.prevent>
          <el-alert
            :closable="false"
            type="info"
            show-icon
            class="mb8"
            title="请设置新密码：需包含大写/小写/数字/符号，且长度≥8"
          />
          <el-form-item>
            <el-input v-model="resetModel.email" disabled prefix-icon="Message" />
          </el-form-item>
          <el-form-item prop="newPassword">
            <el-input v-model="resetModel.newPassword" :type="showPwd ? 'text' : 'password'" placeholder="请输入新密码" prefix-icon="Lock">
              <template #suffix>
                <el-icon class="clickable" @click="showPwd = !showPwd">
                  <component :is="showPwd ? 'View' : 'Hide'" />
                </el-icon>
              </template>
            </el-input>
          </el-form-item>
          <el-form-item prop="confirmPassword">
            <el-input v-model="resetModel.confirmPassword" :type="showConfirm ? 'text' : 'password'" placeholder="请再次输入新密码" prefix-icon="Lock">
              <template #suffix>
                <el-icon class="clickable" @click="showConfirm = !showConfirm">
                  <component :is="showConfirm ? 'View' : 'Hide'" />
                </el-icon>
              </template>
            </el-input>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" :loading="resetting" @click="onReset">
              重 置 密 码
            </el-button>
            <el-button link type="primary" @click="goLogin">
              返回登录
            </el-button>
          </el-form-item>
        </el-form>
      </el-card>
    </div>
  </div>
</template>

<style lang="scss" scoped>

</style>
