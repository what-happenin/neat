<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { LoginOAuthDto, Tokens } from '@/api/generated/auth'
import { ElMessage } from 'element-plus'
import { onMounted, reactive, ref } from 'vue'
import { useRoute } from 'vue-router'
import { createApi, createAuthApi } from '@/api/client-factory'
import { AuthorizeApi, OAuthApi } from '@/api/generated/auth'
import { VerifyCodeApi } from '@/api/generated/system'
import httpClient from '@/request/http'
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
const route = useRoute()
const loginForm = ref<FormInstance>()
// 认证接口走 auth 分组，验证码接口走 system 分组（均来自 codegen，禁止手写 URL）
const authApi = createAuthApi(AuthorizeApi)
const oauthApi = createAuthApi(OAuthApi)
const verifyCodeApi = createApi(VerifyCodeApi)

/** 登录页第三方平台（匿名 providers 接口返回项） */
interface OAuthProviderItem {
  provider?: string
  title?: string
  imgUrl?: string
}

const oauthProviders = ref<OAuthProviderItem[]>([])
const oauthLoading = ref(false)
/** 回调地址必须与非 hash 静态页一致（平台侧登记同一个地址） */
const oauthCallbackUrl = `${window.location.origin}/oauth-callback.html`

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
    catch {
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

/** 加载登录页可用的第三方平台（受总开关控制，关闭时返回空数组） */
async function loadOAuthProviders() {
  try {
    // 匿名 providers 接口为新增接口，暂未纳入 codegen，此处复用 axios 实例
    // 注意：http.ts 的响应拦截器已直接返回 response.data（裸数组），不能再取 .data
    const res = await httpClient.get('/api/auth/v1/oauth/providers')
    oauthProviders.value = Array.isArray(res) ? (res as OAuthProviderItem[]) : []
  }
  catch {
    oauthProviders.value = []
  }
}

/** 点击第三方登录：拿授权地址并跳转，provider 记在 sessionStorage 供回调页回传 */
async function redirectToProvider(provider?: string) {
  if (!provider)
    return
  oauthLoading.value = true
  try {
    sessionStorage.setItem('oauth_provider', provider)
    // 生成客户端（createAuthApi）注入 returnRaw，故此处仍是完整 AxiosResponse
    const res = await oauthApi.apiAuthV1OauthRedirectGet(provider, 'web', oauthCallbackUrl)
    const url = typeof res.data === 'string' ? res.data : ''
    if (!url)
      throw new Error('未返回授权地址')
    window.location.href = url
  }
  catch {
    ElMessage.error('发起第三方登录失败，请稍后重试')
  }
  finally {
    oauthLoading.value = false
  }
}

/** 回调页把 code/state 交回来后，换本系统令牌 */
async function handleOAuthCallback() {
  const code = route.query.code
  const state = route.query.state
  if (typeof code !== 'string' || typeof state !== 'string')
    return

  const provider = sessionStorage.getItem('oauth_provider') ?? ''
  sessionStorage.removeItem('oauth_provider')
  if (!provider) {
    ElMessage.error('授权上下文丢失，请重新登录')
    return
  }

  try {
    // state 为新增字段，生成模型尚未包含，这里按契约补齐
    const payload = { provider, type: 'web', code, state, redirectUri: oauthCallbackUrl } as unknown as LoginOAuthDto
    const res = await oauthApi.apiAuthV1OauthLoginPost(payload)
    const data = (res.data as unknown as Tokens) || {}
    userStore.login({
      accessToken: data.accessToken,
      refreshToken: data.refreshToken,
      forceChangePassword: data.forceChangePassword,
    })
  }
  catch {
    ElMessage.error('第三方登录失败，请改用账号密码登录')
  }
}

onMounted(() => {
  if (typeof route.query.code === 'string') {
    handleOAuthCallback()
    return
  }
  loadOAuthProviders()
})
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
        <el-form ref="loginForm" :model="datas.model" :rules="datas.rules" @submit.prevent>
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
        <div v-if="oauthProviders.length" class="oauth-providers">
          <el-divider>其他登录方式</el-divider>
          <div class="oauth-buttons">
            <el-button
              v-for="item in oauthProviders"
              :key="item.provider"
              :loading="oauthLoading"
              @click="redirectToProvider(item.provider)"
            >
              {{ item.title || item.provider }}
            </el-button>
          </div>
        </div>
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

.oauth-providers {
  margin-top: 8px;
}

.oauth-buttons {
  display: flex;
  gap: 12px;
  justify-content: center;
}
</style>
