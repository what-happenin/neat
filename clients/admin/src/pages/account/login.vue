<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { LoginOAuthDto, Tokens } from '@/api/generated/auth'
import { ElMessage } from 'element-plus'
import { onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute } from 'vue-router'
import { createApi, createAuthApi } from '@/api/client-factory'
import { AuthorizeApi, OAuthApi } from '@/api/generated/auth'
import { VerifyCodeApi } from '@/api/generated/system'
import Footer from '@/components/common/Footer.vue'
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
const { t } = useI18n()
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
/** 回调换令牌进行中：先盖住登录表单，避免“闪现登录页再跳转”
 *  初始值直接按 query 判断（而非 onMounted 再置 true），否则首帧仍会画一次登录表单 */
const oauthCallbackProcessing = ref(typeof route.query.code === 'string')
/** 内置图标的平台（无图标且无 imgUrl 的旧平台暂不展示） */
const OAUTH_BUILTIN_PROVIDERS = ['github', 'google']
/** 回调地址必须与非 hash 静态页一致（平台侧登记同一个地址） */
const oauthCallbackUrl = `${window.location.origin}/oauth-callback.html`

// 模型显式声明类型，允许 codeKey/codeValue 由 null 被验证码接口赋值
// 注册待审核跳回登录页时会带 ?userName=xxx，这里预填用户名（密码不回填）
const model = reactive<LoginModel>({
  userName: typeof route.query.userName === 'string' && route.query.userName ? route.query.userName : 'admin',
  password: 'admin888',
  codeKey: null,
  codeValue: null,
})

const datas = reactive({
  btnLoading: false,
  imgSrc: '',
  model,
  rules: {
    userName: [
      { required: true, message: t('account.auth.loginValidateUserNameRequired'), trigger: 'blur' },
      { min: 3, max: 20, message: t('account.auth.loginValidateUserNameLength'), trigger: 'blur' },
    ],
    password: [
      { required: true, message: t('account.auth.loginValidatePasswordRequired'), trigger: 'blur' },
      { min: 6, max: 128, message: t('account.auth.loginValidatePasswordLength'), trigger: 'blur' },
    ],
    codeValue: [
      { required: true, message: t('account.auth.loginValidateCodeRequired'), trigger: 'blur' },
      { len: 4, message: t('account.auth.loginValidateCodeLength'), trigger: 'blur' },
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
    const list = Array.isArray(res) ? (res as OAuthProviderItem[]) : []
    // 只保留有内置图标或自定义图标的平台（如未对接图标的 qq 先隐藏）
    oauthProviders.value = list.filter(x => x.provider && (OAUTH_BUILTIN_PROVIDERS.includes(x.provider) || !!x.imgUrl))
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
    sessionStorage.setItem('oauth_flow', 'login')
    // 生成客户端（createAuthApi）注入 returnRaw，故此处仍是完整 AxiosResponse
    const res = await oauthApi.apiAuthV1OauthRedirectGet(provider, 'web', oauthCallbackUrl)
    const url = typeof res.data === 'string' ? res.data : ''
    if (!url)
      throw new Error(t('account.auth.loginErrorNoAuthUrl'))
    window.location.href = url
  }
  catch {
    ElMessage.error(t('account.auth.loginErrorOAuthStartFail'))
  }
  finally {
    oauthLoading.value = false
  }
}

/** 回调页把 code/state 交回来后，换本系统令牌 */
async function handleOAuthCallback() {
  const code = route.query.code
  const state = route.query.state
  if (typeof code !== 'string' || typeof state !== 'string') {
    oauthCallbackProcessing.value = false
    return
  }

  const provider = sessionStorage.getItem('oauth_provider') ?? ''
  sessionStorage.removeItem('oauth_provider')
  if (!provider) {
    oauthCallbackProcessing.value = false
    ElMessage.error(t('account.auth.loginErrorContextLost'))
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
    ElMessage.error(t('account.auth.loginErrorOAuthLoginFail'))
  }
  finally {
    // 失败才需要恢复表单；成功时已跳转，无需处理
    oauthCallbackProcessing.value = false
  }
}

onMounted(() => {
  if (typeof route.query.code === 'string') {
    // 授权回调：遮罩已在初始化时生效，换完令牌直接进后台
    handleOAuthCallback()
    return
  }
  loadOAuthProviders()
})
</script>

<template>
  <div class="account-body">
    <div class="bg-blur" />
    <!-- 授权回调遮罩：换令牌期间不展示登录表单，避免“闪现登录页再跳转” -->
    <div v-if="oauthCallbackProcessing" class="oauth-mask">
      <div class="oauth-mask-inner">
        <span class="oauth-spinner" />
        <span class="oauth-mask-text">{{ $t('account.auth.loginProcessing') }}</span>
      </div>
    </div>
    <div class="box">
      <el-card class="login-card">
        <div class="lang-switch-container">
          <LangSwitch color-class="login-lang-switch" />
        </div>

        <div class="title">
          {{ $t('account.auth.loginTitle') }}
        </div>
        <el-form ref="loginForm" :model="datas.model" :rules="datas.rules" @submit.prevent>
          <el-form-item prop="userName">
            <el-input v-model="datas.model.userName" type="text" :placeholder="$t('account.auth.loginUserNamePlaceholder')" prefix-icon="User" />
          </el-form-item>
          <el-form-item prop="password">
            <el-input v-model="datas.model.password" type="password" show-password :placeholder="$t('account.auth.loginPasswordPlaceholder')" prefix-icon="Lock" />
          </el-form-item>
          <el-form-item prop="codeValue">
            <el-input v-model="datas.model.codeValue" type="text" :placeholder="$t('account.auth.loginCodePlaceholder')" prefix-icon="Postcard">
              <template #append>
                <el-image class="code" :src="datas.imgSrc" :alt="$t('account.auth.loginCodeAlt')" @click="toggleCode" />
              </template>
            </el-input>
          </el-form-item>
          <el-form-item>
            <el-button :loading="datas.btnLoading" type="primary" native-type="submit" @click="submitForm">
              {{ $t('account.auth.loginSubmit') }}
            </el-button>
          </el-form-item>
        </el-form>
        <div v-if="oauthProviders.length" class="oauth-providers">
          <el-divider>{{ $t('account.auth.loginOtherWay') }}</el-divider>
          <div class="oauth-buttons">
            <el-tooltip
              v-for="item in oauthProviders"
              :key="item.provider"
              :content="item.title || item.provider"
              placement="top"
            >
              <button
                type="button"
                class="oauth-icon-btn"
                :disabled="oauthLoading"
                :aria-label="item.title || item.provider"
                @click="redirectToProvider(item.provider)"
              >
                <svg
                  v-if="item.provider === 'github'"
                  class="oauth-icon"
                  viewBox="0 0 16 16"
                  width="20"
                  height="20"
                  aria-hidden="true"
                >
                  <path fill="currentColor" d="M8 0C3.58 0 0 3.58 0 8c0 3.54 2.29 6.53 5.47 7.59.4.07.55-.17.55-.38 0-.19-.01-.82-.01-1.49-2.01.37-2.53-.49-2.69-.94-.09-.23-.48-.94-.82-1.13-.28-.15-.68-.52-.01-.53.63-.01 1.08.58 1.23.82.72 1.21 1.87.87 2.33.66.07-.52.28-.87.51-1.07-1.78-.2-3.64-.89-3.64-3.95 0-.87.31-1.59.82-2.15-.08-.2-.36-1.02.08-2.12 0 0 .67-.21 2.2.82.64-.18 1.32-.27 2-.27s1.36.09 2 .27c1.53-1.04 2.2-.82 2.2-.82.44 1.1.16 1.92.08 2.12.51.56.82 1.27.82 2.15 0 3.07-1.87 3.75-3.65 3.95.29.25.54.73.54 1.48 0 1.07-.01 1.93-.01 2.2 0 .21.15.46.55.38A8.01 8.01 0 0 0 16 8c0-4.42-3.58-8-8-8Z" />
                </svg>
                <svg
                  v-else-if="item.provider === 'google'"
                  class="oauth-icon"
                  viewBox="0 0 48 48"
                  width="20"
                  height="20"
                  aria-hidden="true"
                >
                  <path fill="#4285F4" d="M45.12 24.5c0-1.56-.14-3.06-.4-4.5H24v8.51h11.84c-.51 2.75-2.06 5.08-4.39 6.64v5.52h7.11c4.16-3.83 6.56-9.47 6.56-16.17z" />
                  <path fill="#34A853" d="M24 46c5.94 0 10.92-1.97 14.56-5.33l-7.11-5.52c-1.97 1.32-4.49 2.1-7.45 2.1-5.73 0-10.58-3.87-12.31-9.07H4.34v5.7C7.96 41.07 15.4 46 24 46z" />
                  <path fill="#FBBC05" d="M11.69 28.18C11.25 26.86 11 25.45 11 24s.25-2.86.69-4.18v-5.7H4.34C2.85 17.09 2 20.45 2 24s.85 6.91 2.34 9.88l7.35-5.7z" />
                  <path fill="#EA4335" d="M24 10.75c3.23 0 6.13 1.11 8.41 3.29l6.31-6.31C34.91 4.18 29.93 2 24 2 15.4 2 7.96 6.93 4.34 14.12l7.35 5.7c1.73-5.2 6.58-9.07 12.31-9.07z" />
                </svg>
                <img v-else-if="item.imgUrl" class="oauth-icon-img" :src="item.imgUrl" alt="">
                <span v-else class="oauth-icon-text">{{ (item.title || item.provider || '?').slice(0, 1) }}</span>
              </button>
            </el-tooltip>
          </div>
        </div>
        <div class="helper-links">
          <router-link to="/account/register">
            {{ $t('account.auth.loginGoRegister') }}
          </router-link>
          <router-link to="/account/forgot-password">
            {{ $t('account.auth.loginGoForgot') }}
          </router-link>
        </div>
      </el-card>
    </div>
    <!-- 页面底部备案信息（共享组件：公安部 logo + ICP 文字；位于 .box 外，锚定 .account-body 底部铺底） -->
    <div class="account-footer">
      <Footer />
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
  gap: 16px;
  justify-content: center;
}

.oauth-icon-btn {
  box-sizing: border-box;
  flex: 0 0 auto;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 44px;
  height: 44px;
  padding: 0;
  line-height: 0;
  border: 1px solid var(--el-border-color);
  border-radius: 50%;
  background: #fff;
  cursor: pointer;
  transition: border-color 0.2s, box-shadow 0.2s;

  &:hover:not(:disabled) {
    border-color: var(--el-color-primary);
    box-shadow: 0 0 0 3px var(--el-color-primary-light-9);
  }

  &:disabled {
    cursor: not-allowed;
    opacity: 0.6;
  }
}

.oauth-icon {
  display: block;
  flex: none;
  width: 20px;
  height: 20px;
}

.oauth-icon-img {
  width: 20px;
  height: 20px;
  object-fit: contain;
}

.oauth-icon-text {
  font-size: 15px;
  font-weight: 600;
  line-height: 1;
}

/* 回调换令牌遮罩：避免“先看到登录页再跳转”的闪烁 */
.oauth-mask {
  position: fixed;
  inset: 0;
  z-index: 3000;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #fff;
}

.oauth-mask-inner {
  display: flex;
  align-items: center;
  gap: 10px;
  color: #606266;
  font-size: 14px;
}

.oauth-spinner {
  width: 18px;
  height: 18px;
  border: 2px solid var(--el-color-primary-light-7);
  border-top-color: var(--el-color-primary);
  border-radius: 50%;
  animation: oauth-spin 0.8s linear infinite;
}

@keyframes oauth-spin {
  to {
    transform: rotate(360deg);
  }
}
</style>
