<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import LangSwitch from '../../components/common/LangSwitch.vue'
import { useUserStore } from '../../stores/user.js'

const { proxy } = getCurrentInstance()
const userStore = useUserStore()
const loginForm = ref(null)

const datas = reactive({
  btnLoading: false,
  imgSrc: '',
  model: { username: 'admin', password: 'admin888', codeKey: null, codeValue: null },
  rules: {
    username: [
      { required: true, message: '请输入登录用户名', trigger: 'blur' },
      { min: 3, max: 20, message: '长度在 3 到 20 个字符', trigger: 'blur' },
    ],
    password: [
      { required: true, message: '请输入登录密码', trigger: 'blur' },
      { min: 6, max: 128, message: '长度在 6 到 128 个字符', trigger: 'blur' },
    ],
    codeValue: [
      { required: true, message: '请输入验证码', trigger: 'blur' },
      { len: 4, message: '请输入 4 位的验证码', trigger: 'blur' },
    ],
  },
})
function initData() {
  proxy.$api.request({
    url: `/api/admin/system/verify-codes?t=${new Date().getTime()}`,
    success(res) { datas.model.codeKey = res.data.key; datas.imgSrc = res.data.data },
  })
}
function submitForm() {
  if (!loginForm.value)
    return
  loginForm.value.validate((valid) => {
    if (valid) {
      proxy.$api.request({
        method: 'post',
        url: '/api/client/v1/auth/login',
        data: datas.model,
        beforeSend() { datas.btnLoading = true },
        success(res) {
          const tokenObj = {
            accessToken: res.data.accessToken,
            refreshToken: res.data.refreshToken,
            forceChangePassword: res.data.forceChangePassword,
          }
          userStore.login(tokenObj)
        },
        complete() { datas.btnLoading = false },
      })
    }
  })
}
const toggleCode = () => initData()
initData()
</script>

<template>
  <div class="account-body">
    <div class="bg-blur" />
    <div class="box">
      <el-card class="login-card">
        <div class="lang-switch-container">
          <LangSwitch color-class="login-lang-switch" />
        </div>

        <div class="title">
          管理员登录
        </div>
        <el-form ref="loginForm" :model="datas.model" :rules="datas.rules" @submit.native.prevent>
          <el-form-item prop="username">
            <el-input v-model="datas.model.username" type="text" placeholder="请输入账户名" prefix-icon="User" />
          </el-form-item>
          <el-form-item prop="password">
            <el-input v-model="datas.model.password" type="password" show-password placeholder="请输入密码" prefix-icon="Lock" />
          </el-form-item>
          <el-form-item prop="codeValue">
            <el-input v-model="datas.model.codeValue" type="text" placeholder="请输入验证码" prefix-icon="Postcard">
              <template #append>
                <el-image class="code" :src="datas.imgSrc" alt="点击切换验证码" @click="toggleCode" />
              </template>
            </el-input>
          </el-form-item>
          <el-form-item>
            <el-button :loading="datas.btnLoading" type="primary" native-type="submit" @click="submitForm">
              登 录
            </el-button>
          </el-form-item>
        </el-form>
        <div class="helper-links">
          <router-link to="/account/register">
            没有账号？去注册
          </router-link>
          <router-link to="/account/forgot-password">
            忘记密码？
          </router-link>
        </div>
      </el-card>
    </div>
  </div>
</template>

<style lang="scss" scoped>
.account-body .box {
  position: relative;
}

.lang-switch-container {
  position: absolute;
  top: -24px;
  right: 15px;
  z-index: 10;
}

:deep(.login-lang-switch) {
  color: #000000;
  font-size: 14px;
  &:hover {
    color: var(--el-color-primary);
  }
}
</style>
