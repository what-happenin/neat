<template>
  <div class="account-body">
    <div class="bg-blur"></div>
    <div class="box">
      <el-card>
        <div class="title">找回密码</div>

        <!-- Step 1：发起重置（无 token 时显示） -->
        <el-form v-if="!hasToken" ref="emailFormRef" :model="emailModel" :rules="emailRules" @submit.native.prevent>
          <el-form-item prop="email">
            <el-input v-model="emailModel.email" placeholder="请输入绑定邮箱" prefix-icon="Message" />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" :loading="sending" :disabled="countdown>0" @click="onSend">
              {{ countdown>0 ? `已发送(${countdown}s)` : '发送重置邮件' }}
            </el-button>
            <el-button link type="primary" @click="goLogin">返回登录</el-button>
          </el-form-item>
          <div class="tips">
            我们会向邮箱发送重置链接，请在有效期内完成操作。若长时间未收到邮件，请检查垃圾箱或稍后重试。
          </div>
        </el-form>

        <!-- Step 2：重置密码（当 URL 携带 email+token 时显示） -->
        <el-form v-else ref="resetFormRef" :model="resetModel" :rules="resetRules" @submit.native.prevent>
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
                <el-icon class="clickable" @click="showPwd=!showPwd">
                  <component :is="showPwd?'View':'Hide'" />
                </el-icon>
              </template>
            </el-input>
          </el-form-item>
          <el-form-item prop="confirmPassword">
            <el-input v-model="resetModel.confirmPassword" :type="showConfirm ? 'text' : 'password'" placeholder="请再次输入新密码" prefix-icon="Lock">
              <template #suffix>
                <el-icon class="clickable" @click="showConfirm=!showConfirm">
                  <component :is="showConfirm?'View':'Hide'" />
                </el-icon>
              </template>
            </el-input>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" :loading="resetting" @click="onReset">重 置 密 码</el-button>
            <el-button link type="primary" @click="goLogin">返回登录</el-button>
          </el-form-item>
        </el-form>

      </el-card>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, computed, getCurrentInstance, onMounted, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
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
    { type: 'email', message: '邮箱格式不正确', trigger: 'blur' }
  ]
}

const startCountdown = (sec=60) => {
  countdown.value = sec
  if (timer) clearInterval(timer)
  timer = setInterval(() => {
    countdown.value--
    if (countdown.value <= 0) {
      clearInterval(timer)
      timer = null
    }
  }, 1000)
}

const onSend = () => {
  if (!emailFormRef.value) return
  emailFormRef.value.validate((valid) => {
    if (!valid) return
    sending.value = true
    proxy.$api.request({
      method: 'post',
      url: '/account/manager/forgot-password',
      data: { email: emailModel.email },
      success() {
        proxy.$message.success('如果邮箱存在，将发送重置邮件，请注意查收')
        startCountdown(60)
      },
      complete(){ sending.value = false }
    })
  })
}

// Step 2：重置密码
const resetModel = reactive({ email: '', token: '', newPassword: '', confirmPassword: '' })
const resetRules = {
  newPassword: [
    { required: true, message: '请输入新密码', trigger: 'blur' },
    { validator: (rule, val, cb) => { if (!val || passwordComplexity.test(val)) return cb(); cb(new Error('密码需包含大写、小写、数字和符号，且长度≥8')) }, trigger: 'blur' }
  ],
  confirmPassword: [
    { required: true, message: '请再次输入新密码', trigger: 'blur' },
    { validator: (rule, val, cb) => { if (val === resetModel.newPassword) return cb(); cb(new Error('两次输入的密码不一致')) }, trigger: 'blur' }
  ]
}

const onReset = () => {
  if (!resetFormRef.value) return
  resetFormRef.value.validate((valid) => {
    if (!valid) return
    resetting.value = true
    proxy.$api.request({
      method: 'put',
      url: '/account/manager/reset-password',
      data: { email: resetModel.email, token: resetModel.token, newPassword: resetModel.newPassword },
      success() {
        proxy.$message.success('密码重置成功，请登录')
        router.push('/account/login')
      },
      complete(){ resetting.value = false }
    })
  })
}

const goLogin = () => router.push('/account/login')

const hydrateFromQuery = () => {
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

watch(() => route.query, () => { hydrateFromQuery() })

</script>

<style lang="scss" scoped>
.account-body{min-height:100vh;background:linear-gradient(135deg,#0e73dc 0%,#0f78e5 60%,#0a58b5 100%);display:flex;align-items:center;justify-content:center;position:relative;text-align:center;overflow:hidden;}
.bg-blur{position:absolute;left:10%;top:18%;width:360px;height:360px;border-radius:50%;filter:blur(140px);opacity:.5;background:#fff;}
.box{width:420px;max-width:92vw;opacity:.98;}
.title{margin:-20px -20px 20px;height:56px;line-height:56px;color:#136fbe;font-size:20px;font-weight:600;letter-spacing:.5px;text-shadow:0 1px #fff;background:#f8fbff;box-shadow:0 1px 4px rgba(0,0,0,.06),0 0 60px rgba(0,0,0,.01) inset;border-bottom:1px solid #eef3f9;}
.tips{font-size:12px;color:#666;text-align:left;margin-top:-8px;}
.mb8{margin-bottom:8px;}
.clickable{cursor:pointer;}
</style>

