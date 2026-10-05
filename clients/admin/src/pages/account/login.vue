<script setup>
import { reactive, ref } from 'vue'
import { createApi, createAuthApi } from '@/api/client-factory'
import { AuthorizeApi } from '@/api/generated/auth'
import { VerifyCodeApi } from '@/api/generated/system'
import LangSwitch from '../../components/common/LangSwitch.vue'
import { useUserStore } from '../../stores/user.js'

const userStore = useUserStore()
const loginForm = ref(null)
// 认证接口走 auth 分组，验证码接口走 system 分组（均来自 codegen，禁止手写 URL）
const authApi = createAuthApi(AuthorizeApi)
const verifyCodeApi = createApi(VerifyCodeApi)

const datas = reactive({
  btnLoading: false,
  imgSrc: '',
  model: { userName: 'admin', password: 'admin888', codeKey: null, codeValue: null },
  rules: {
    userName: [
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

// 获取图形验证码（返回 { key, data }）
async function initData() {
  const res = await verifyCodeApi.apiAdminSystemVerifyCodesGet()
  datas.model.codeKey = res.data.key
  datas.imgSrc = res.data.data
}

// 提交登录
function submitForm() {
  if (!loginForm.value)
    return
  loginForm.value.validate(async (valid) => {
    if (!valid)
      return
    datas.btnLoading = true
    try {
      const res = await authApi.apiAuthV1AuthLoginPost({
        userName: datas.model.userName,
        password: datas.model.password,
        codeKey: datas.model.codeKey,
        codeValue: datas.model.codeValue,
      })
      const data = res.data || {}
      userStore.login({
        accessToken: data.accessToken,
        refreshToken: data.refreshToken,
        forceChangePassword: data.forceChangePassword,
      })
    }
    catch (e) {
      // 错误提示由 http.js 统一处理（含 423 账号锁定）；失败后刷新验证码
      initData()
    }
    finally {
      datas.btnLoading = false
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
          <el-form-item prop="userName">
            <el-input v-model="datas.model.userName" type="text" placeholder="请输入账户名" prefix-icon="User" />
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
