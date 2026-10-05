<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { Tokens } from '@/api/generated/auth'
import { reactive, ref } from 'vue'
import { createApi, createAuthApi } from '@/api/client-factory'
import { AuthorizeApi } from '@/api/generated/auth'
import { VerifyCodeApi } from '@/api/generated/system'
import LangSwitch from '../../components/common/LangSwitch.vue'
import { useUserStore } from '../../stores/user'

/** 图形验证码接口返回体（运行期实际为 { key, data }，与生成 DTO 字段名不同） */
interface CaptchaResult {
  key: string
  data: string
}

/** 登录表单模型 */
interface LoginModel {
  userName: string
  password: string
  codeKey: string | null
  codeValue: string | null
}

const userStore = useUserStore()
const loginForm = ref<FormInstance>()
// 认证接口走 auth 分组，验证码接口走 system 分组（均来自 codegen，禁止手写 URL）
const authApi = createAuthApi(AuthorizeApi)
const verifyCodeApi = createApi(VerifyCodeApi)

// 模型显式声明类型，允许 codeKey/codeValue 由 null 被验证码接口赋值
const model = reactive<LoginModel>({ userName: 'admin', password: 'admin888', codeKey: null, codeValue: null })

const datas = reactive({
  btnLoading: false,
  imgSrc: '',
  model,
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
  // 生成客户端把返回体标注为 void，运行期实际为验证码对象，此处按运行期形状收窄（不改运行期值）
  const body = res.data as unknown as CaptchaResult
  datas.model.codeKey = body.key
  datas.imgSrc = body.data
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
        // 进入提交前 initData 已回填验证码，断言为 string；运行期不变
        codeKey: datas.model.codeKey as string,
        codeValue: datas.model.codeValue as string,
      })
      const data = (res.data as unknown as Tokens) || {}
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
