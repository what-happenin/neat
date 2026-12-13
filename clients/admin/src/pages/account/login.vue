<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { LoginOAuthDto, Tokens } from '@/api/generated/auth'
import { ElMessage } from 'element-plus'
import { computed, onBeforeUnmount, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute } from 'vue-router'
import { createApi, createAuthApi } from '@/api/client-factory'
import { AuthorizeApi, OAuthApi } from '@/api/generated/auth'
import { VerifyCodeApi } from '@/api/generated/system'
import brandLogo from '@/assets/images/logo.png'
import Footer from '@/components/common/Footer.vue'
import httpClient from '@/request/http'
import { loadFile } from '@/utils/url/file-url'
import LangSwitch from '../../components/common/LangSwitch.vue'
import { useUserStore } from '../../stores/user'

/** 图形验证码接口返回体（运行期实际为 { key, data }，与生成 DTO 字段名不同） */
interface CaptchaResult {
  key: string
  data: string
}

/** 手机号短信验证码接口返回体（运行期实际为 { codeKey }） */
interface SmsCodeResult {
  codeKey?: string
}

/** 登录页公开配置（login-page-public 匿名接口返回；字段名与生成模型不一致时按契约收窄） */
export interface LoginPagePublicConfig {
  backgroundImage?: string | null
  brandSlogan?: string | null
  passwordEnabled?: boolean
  phoneEnabled?: boolean
  oauthEnabled?: boolean
  weChatEnabled?: boolean
  qqEnabled?: boolean
  gitHubEnabled?: boolean
  googleEnabled?: boolean
  captchaEnabled?: boolean
}

/** 登录页第三方平台（匿名 providers 接口返回项） */
interface OAuthProviderItem {
  provider?: string
  title?: string
  imgUrl?: string
}

/** 可切换的登录方式 */
type LoginMethod = 'password' | 'phone'

const userStore = useUserStore()
const route = useRoute()
const { t } = useI18n()
const passwordFormRef = ref<FormInstance>()
const phoneFormRef = ref<FormInstance>()
// 认证接口走 auth 分组，验证码接口走 system 分组（均来自 codegen，禁止手写 URL）
const authApi = createAuthApi(AuthorizeApi)
const oauthApi = createAuthApi(OAuthApi)
const verifyCodeApi = createApi(VerifyCodeApi)

/** 当前登录方式（默认账号密码；若配置禁用了账号密码则切到手机号） */
const method = ref<LoginMethod>('password')

/** 登录页配置（匿名接口下发；接口不可用时回退默认值） */
const pageConfig = ref<LoginPagePublicConfig>({
  passwordEnabled: true,
  phoneEnabled: false,
  oauthEnabled: false,
  weChatEnabled: false,
  qqEnabled: false,
  gitHubEnabled: false,
  googleEnabled: false,
  captchaEnabled: true,
})

/** 本地登录方式切换器可见性：开启了 >1 种本地方式时才显示 */
const methodTabsVisible = computed(() => {
  const localCount = [pageConfig.value.passwordEnabled, pageConfig.value.phoneEnabled].filter(Boolean).length
  return localCount > 1
})

const oauthProviders = ref<OAuthProviderItem[]>([])
const oauthLoading = ref(false)
/** 回调换令牌进行中：先盖住登录表单，避免"闪现登录页再跳转"
 *  初始值直接按 query 判断（而非 onMounted 再置 true），否则首帧仍会画一次登录表单 */
const oauthCallbackProcessing = ref(typeof route.query.code === 'string')
/** 内置图标的平台（无图标且无 imgUrl 的旧平台暂不展示） */
const OAUTH_BUILTIN_PROVIDERS = ['github', 'google', 'wechat', 'qq']
/** 回调地址必须与非 hash 静态页一致（平台侧登记同一个地址） */
const oauthCallbackUrl = `${window.location.origin}/oauth-callback.html`

// 密码表单：允许 codeKey/codeValue 由 null 被验证码接口赋值
// 注册待审核跳回登录页时会带 ?userName=xxx，这里预填用户名（密码按既有演示习惯预填 admin888）
const passwordModel = reactive({
  userName: typeof route.query.userName === 'string' && route.query.userName ? route.query.userName : 'admin',
  password: 'admin888',
  codeKey: null as string | null,
  codeValue: null as string | null,
})

// 手机号表单
const phoneModel = reactive({
  phone: '',
  codeKey: null as string | null,
  codeValue: null as string | null,
})

/** 图形验证码图片地址（base64 data 或空） */
const captchaSrc = ref('')

/** 短信验证码倒计时（秒），为 0 表示可发送 */
const smsCountdown = ref(0)
let smsTimer: ReturnType<typeof setInterval> | null = null

/** 密码表单校验规则（验证码必填与否跟随配置） */
const passwordRules = computed<FormRules>(() => {
  const rules: FormRules = {
    userName: [
      { required: true, message: t('account.auth.loginValidateUserNameRequired'), trigger: 'blur' },
      { min: 3, max: 20, message: t('account.auth.loginValidateUserNameLength'), trigger: 'blur' },
    ],
    password: [
      { required: true, message: t('account.auth.loginValidatePasswordRequired'), trigger: 'blur' },
      { min: 6, max: 128, message: t('account.auth.loginValidatePasswordLength'), trigger: 'blur' },
    ],
  }
  if (pageConfig.value.captchaEnabled !== false) {
    rules.codeValue = [
      { required: true, message: t('account.auth.loginValidateCodeRequired'), trigger: 'blur' },
      { len: 4, message: t('account.auth.loginValidateCodeLength'), trigger: 'blur' },
    ]
  }
  return rules
})

/** 手机号校验正则（与后端 LoginPhoneDto 号段约束一致，避免"能发短信但登录被拒"；模块作用域避免每次重编译） */
const PHONE_RE = /^(13|14|15|16|17|18|19)\d{9}$/

/** 登录方式切换：切走后清理原表单校验态，避免红字残留到下次切回 */
function handleMethodChange() {
  if (method.value === 'password')
    phoneFormRef.value?.clearValidate()
  else
    passwordFormRef.value?.clearValidate()
}

/** 手机号表单校验规则 */
const phoneRules = computed<FormRules>(() => ({
  phone: [
    { required: true, message: t('account.auth.loginValidatePhoneRequired'), trigger: 'blur' },
    { pattern: PHONE_RE, message: t('account.auth.loginValidatePhoneFormat'), trigger: 'blur' },
  ],
  codeValue: [
    { required: true, message: t('account.auth.loginValidateSmsCodeRequired'), trigger: 'blur' },
    { min: 4, max: 6, message: t('account.auth.loginValidateSmsCodeLength'), trigger: 'blur' },
  ],
}))

/** 登录页左侧背景图（配置优先，未配置回退 CSS 渐变） */
const backgroundImage = computed(() => loadFile(pageConfig.value.backgroundImage || ''))

/** 品牌标语：配置优先，未配置用站点默认口号 */
const brandSlogan = computed(() => pageConfig.value.brandSlogan || t('account.auth.loginBrandSloganDefault'))

/** 表单提交中状态（两种方式共用，避免双重点击） */
const btnLoading = ref(false)

// 获取图形验证码（返回 { key, data }）
async function loadCaptcha() {
  const res = await verifyCodeApi.apiAdminSystemVerifyCodesGet()
  // 生成客户端把返回体标注为 void，运行期实际为验证码对象，此处按运行期形状收窄（不改运行期值）
  const body = res.data as unknown as CaptchaResult
  passwordModel.codeKey = body.key
  captchaSrc.value = body.data
}

/** 提交登录（账号密码） */
function submitPassword() {
  if (!passwordFormRef.value)
    return
  passwordFormRef.value.validate(async (valid) => {
    if (!valid)
      return
    btnLoading.value = true
    try {
      const res = await authApi.apiAuthV1AuthLoginPost({
        userName: passwordModel.userName,
        password: passwordModel.password,
        // 进入提交前已回填验证码，断言为 string；运行期不变
        codeKey: passwordModel.codeKey as string,
        codeValue: passwordModel.codeValue as string,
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
      loadCaptcha()
    }
    finally {
      btnLoading.value = false
    }
  })
}

/** 提交登录（手机号） */
function submitPhone() {
  if (!phoneFormRef.value)
    return
  phoneFormRef.value.validate(async (valid) => {
    if (!valid)
      return
    btnLoading.value = true
    try {
      const res = await authApi.apiAuthV1AuthLoginPhonePost({
        phone: phoneModel.phone,
        codeKey: phoneModel.codeKey as string,
        codeValue: phoneModel.codeValue as string,
      })
      const data = (res.data as unknown as Tokens) || {}
      userStore.login({
        accessToken: data.accessToken,
        refreshToken: data.refreshToken,
        forceChangePassword: data.forceChangePassword,
      })
    }
    catch {
      // 错误提示由 http.js 统一处理（含 423 账号锁定）；失败后清空旧验证码
      phoneModel.codeKey = null
      phoneModel.codeValue = null
    }
    finally {
      btnLoading.value = false
    }
  })
}

/** 发送短信验证码（倒计时 60s；节流由后端 SmsPolicy 兜底） */
async function sendSmsCode() {
  if (!phoneFormRef.value || smsCountdown.value > 0)
    return
  const valid = await phoneFormRef.value.validateField('phone').catch(() => false)
  if (!valid)
    return
  try {
    // check=1：要求手机号已注册（登录语义）；返回 { codeKey }
    const res = await verifyCodeApi.apiAdminSystemVerifyCodesMobileMobileGet(phoneModel.phone, 1)
    const body = res.data as unknown as SmsCodeResult
    if (!body.codeKey) {
      ElMessage.error(t('account.auth.loginErrorSmsSendFail'))
      return
    }
    phoneModel.codeKey = body.codeKey
    ElMessage.success(t('account.auth.loginSmsSent'))
    startSmsCountdown()
  }
  catch {
    // 错误提示由 http.js 统一处理（含"请求过频"），保持按钮可重新点击
  }
}

/** 启动短信倒计时 */
function startSmsCountdown() {
  smsCountdown.value = 60
  if (smsTimer) {
    clearInterval(smsTimer)
    smsTimer = null
  }
  smsTimer = setInterval(() => {
    smsCountdown.value -= 1
    if (smsCountdown.value <= 0 && smsTimer) {
      clearInterval(smsTimer)
      smsTimer = null
    }
  }, 1000)
}

/** 加载登录页可用的第三方平台（受总开关控制，关闭时返回空数组） */
async function loadOAuthProviders() {
  try {
    // 匿名 providers 接口为新增接口，暂未纳入 codegen，此处复用 axios 实例
    // 注意：http.ts 的响应拦截器已直接返回 response.data（裸数组），不能再取 .data
    const res = await httpClient.get('/api/auth/v1/oauth/providers')
    const list = Array.isArray(res) ? (res as OAuthProviderItem[]) : []
    // 只保留：开启总开关 + 该平台在登录设置中启用 + 有内置图标或自定义图标
    oauthProviders.value = list.filter((x) => {
      if (!x.provider)
        return false
      const enabled = providerEnabled(x.provider)
      return !!pageConfig.value.oauthEnabled && enabled
        && (OAUTH_BUILTIN_PROVIDERS.includes(x.provider) || !!x.imgUrl)
    })
  }
  catch {
    oauthProviders.value = []
  }
}

/** 按登录设置判断某平台是否启用 */
function providerEnabled(provider: string): boolean {
  switch (provider) {
    case 'wechat':
      return pageConfig.value.weChatEnabled === true
    case 'qq':
      return pageConfig.value.qqEnabled === true
    case 'github':
      return pageConfig.value.gitHubEnabled === true
    case 'google':
      return pageConfig.value.googleEnabled === true
    default:
      return false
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

/** 读取登录页公开配置（匿名接口；失败按默认值静默降级，保证登录页始终可用） */
async function loadPageConfig() {
  try {
    const res = await httpClient.get('/api/admin/system/config/login-page-public')
    const data = ((Array.isArray(res) ? {} : res) ?? {}) as LoginPagePublicConfig
    pageConfig.value = { ...pageConfig.value, ...data }
    // 账号密码被关闭时自动切到手机号
    if (!pageConfig.value.passwordEnabled && pageConfig.value.phoneEnabled)
      method.value = 'phone'
  }
  catch {
    // 接口不可用时保持默认值（账号密码 + 图形验证码）
  }
}

onMounted(async () => {
  if (typeof route.query.code === 'string') {
    // 授权回调：遮罩已在初始化时生效，换完令牌直接进后台
    handleOAuthCallback()
    return
  }
  await loadPageConfig()
  // 配置允许图形验证码时再拉图
  if (pageConfig.value.captchaEnabled !== false)
    loadCaptcha()
  loadOAuthProviders()
})

onBeforeUnmount(() => {
  if (smsTimer) {
    clearInterval(smsTimer)
    smsTimer = null
  }
})
</script>

<template>
  <div class="account-body login-page">
    <div class="bg-blur" />
    <!-- 授权回调遮罩：换令牌期间不展示登录表单，避免"闪现登录页再跳转" -->
    <div v-if="oauthCallbackProcessing" class="oauth-mask">
      <div class="oauth-mask-inner">
        <span class="oauth-spinner" />
        <span class="oauth-mask-text">{{ $t('account.auth.loginProcessing') }}</span>
      </div>
    </div>

    <!-- 左图右表单：桌面端左右分栏，窄屏上下堆叠 -->
    <div class="login-split">
      <!-- 左：品牌图区 -->
      <section
        class="login-brand"
        :class="{ 'is-image': !!backgroundImage }"
        :style="backgroundImage ? { backgroundImage: `url(${backgroundImage})` } : {}"
      >
        <div class="brand-overlay" />
        <div class="brand-inner">
          <div class="brand-logo">
            <img :src="brandLogo" alt="logo" class="brand-logo-img">
          </div>
          <div class="brand-slogan">
            {{ brandSlogan }}
          </div>
        </div>
      </section>

      <!-- 右：登录卡片 -->
      <main class="login-panel">
        <div class="lang-switch-container">
          <LangSwitch color-class="login-lang-switch" />
        </div>

        <div class="login-card">
          <div class="title">
            {{ $t('account.auth.loginTitle') }}
          </div>

          <!-- 登录方式切换：仅当开启了不止一种本地方式时显示 -->
          <el-tabs v-if="methodTabsVisible" v-model="method" class="method-tabs" stretch @tab-change="handleMethodChange">
            <el-tab-pane v-if="pageConfig.passwordEnabled !== false" name="password">
              <template #label>
                {{ $t('account.auth.loginMethodPassword') }}
              </template>
            </el-tab-pane>
            <el-tab-pane v-if="pageConfig.phoneEnabled === true" name="phone">
              <template #label>
                {{ $t('account.auth.loginMethodPhone') }}
              </template>
            </el-tab-pane>
          </el-tabs>

          <!-- 账号密码方式 -->
          <el-form
            v-show="method === 'password' && pageConfig.passwordEnabled !== false"
            ref="passwordFormRef"
            :model="passwordModel"
            :rules="passwordRules"
            @submit.prevent="submitPassword"
          >
            <el-form-item prop="userName">
              <el-input v-model="passwordModel.userName" type="text" :placeholder="$t('account.auth.loginUserNamePlaceholder')" prefix-icon="User" />
            </el-form-item>
            <el-form-item prop="password">
              <el-input v-model="passwordModel.password" type="password" show-password :placeholder="$t('account.auth.loginPasswordPlaceholder')" prefix-icon="Lock" />
            </el-form-item>
            <el-form-item v-if="pageConfig.captchaEnabled !== false" prop="codeValue">
              <el-input v-model="passwordModel.codeValue" type="text" :placeholder="$t('account.auth.loginCodePlaceholder')" prefix-icon="Postcard">
                <template #append>
                  <el-image class="code" :src="captchaSrc" :alt="$t('account.auth.loginCodeAlt')" @click="loadCaptcha" />
                </template>
              </el-input>
            </el-form-item>
            <el-form-item>
              <el-button :loading="btnLoading" type="primary" native-type="submit" class="submit-btn">
                {{ $t('account.auth.loginSubmit') }}
              </el-button>
            </el-form-item>
          </el-form>

          <!-- 手机号方式 -->
          <el-form
            v-show="method === 'phone' && pageConfig.phoneEnabled === true"
            ref="phoneFormRef"
            :model="phoneModel"
            :rules="phoneRules"
            @submit.prevent="submitPhone"
          >
            <el-form-item prop="phone">
              <el-input v-model="phoneModel.phone" type="text" :placeholder="$t('account.auth.loginPhonePlaceholder')" prefix-icon="Iphone" />
            </el-form-item>
            <el-form-item prop="codeValue">
              <el-input v-model="phoneModel.codeValue" type="text" :placeholder="$t('account.auth.loginSmsCodePlaceholder')" prefix-icon="Message">
                <template #append>
                  <el-button class="sms-btn" :disabled="smsCountdown > 0" @click="sendSmsCode">
                    {{ smsCountdown > 0 ? $t('account.auth.loginSmsCountdown', { count: smsCountdown }) : $t('account.auth.loginSmsSend') }}
                  </el-button>
                </template>
              </el-input>
            </el-form-item>
            <el-form-item>
              <el-button :loading="btnLoading" type="primary" native-type="submit" class="submit-btn">
                {{ $t('account.auth.loginSubmit') }}
              </el-button>
            </el-form-item>
          </el-form>

          <!-- 第三方登录区：总开关 + 平台开关双重控制，随配置显隐 -->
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
                  <svg
                    v-else-if="item.provider === 'wechat'"
                    class="oauth-icon"
                    viewBox="0 0 24 24"
                    width="20"
                    height="20"
                    aria-hidden="true"
                  >
                    <path fill="#07C160" d="M9.04 4.5C4.93 4.5 1.58 7.17 1.58 10.47c0 1.88 1.05 3.55 2.7 4.66l-.71 2.4a.3.3 0 0 0 .45.33l2.68-1.57c.74.2 1.53.31 2.34.31 4.11 0 7.46-2.67 7.46-5.97S13.15 4.5 9.04 4.5z" />
                    <path fill="#07C160" d="M22.42 12.53c0-2.6-2.78-4.7-6.22-4.7s-6.22 2.1-6.22 4.7 2.78 4.7 6.22 4.7c.7 0 1.37-.1 1.99-.28l2.24 1.37a.26.26 0 0 0 .39-.3l-.63-2.02c1.43-1.02 2.23-2.37 2.23-3.87z" />
                    <path fill="#fff" d="M14.06 10.57c.6 0 1.09.5 1.09 1.11 0 .61-.49 1.1-1.09 1.1s-1.09-.49-1.09-1.1c0-.61.49-1.11 1.09-1.11zm3.1 2.21c.6 0 1.09-.49 1.09-1.1s-.49-1.11-1.09-1.11-1.09.5-1.09 1.11.49 1.1 1.09 1.1z" />
                  </svg>
                  <svg
                    v-else-if="item.provider === 'qq'"
                    class="oauth-icon"
                    viewBox="0 0 24 24"
                    width="20"
                    height="20"
                    aria-hidden="true"
                  >
                    <path fill="#12B7F5" d="M12 2c3.1 0 5.4 2.4 5.4 5.9v1.6c0 .4.1.8.2 1.2l1.2 2.6a.9.9 0 0 1-.8 1.3h-1l1.2 3.5c.2.6-.4 1.1-.9.8l-4.2-2a9.4 9.4 0 0 1-1.8.1c-.6 0-1.2-.1-1.8-.1l-4.2 2c-.5.3-1.1-.2-.9-.8l1.2-3.5h-1a.9.9 0 0 1-.8-1.3l1.2-2.6c.1-.4.2-.8.2-1.2V7.9C6.6 4.4 8.9 2 12 2z" />
                    <circle cx="9" cy="9.2" r="1" fill="#fff" />
                    <circle cx="15" cy="9.2" r="1" fill="#fff" />
                    <path fill="#fff" d="M12 12.6c1 0 1.7.7 1.7 1.6 0 1-.7 1.7-1.7 1.7s-1.7-.7-1.7-1.7c0-.9.7-1.6 1.7-1.6z" />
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
        </div>
      </main>
    </div>

    <!-- 页面底部备案信息（共享组件：公安部 logo + ICP 文字；锚定 .account-body 底部铺底） -->
    <div class="account-footer">
      <Footer />
    </div>
  </div>
</template>

<style lang="scss" scoped>
@use '@/assets/scss/utils/variables' as *;

.login-page {
  // 覆盖登录页缺席的居中盒（左右分栏布局），文本左对齐
  text-align: left;

  .bg-blur {
    // 弱化柔光占位：背景图/渐变已经承担氛围
    opacity: 0.28;
  }

  // ============ 左右分栏 ============
  .login-split {
    position: relative;
    z-index: 1;
    display: flex;
    width: min(1080px, 92vw);
    min-height: 560px;
    margin: 0 auto;
    border-radius: 16px;
    overflow: hidden;
    background: #fff;
    box-shadow: 0 18px 50px rgba(31, 41, 55, 0.12), 0 2px 8px rgba(31, 41, 55, 0.06);
  }

  // ---- 左：品牌图区 ----
  .login-brand {
    position: relative;
    flex: 0 0 46%;
    display: flex;
    align-items: center;
    background:
      radial-gradient(120% 90% at 20% 10%, rgba(255, 255, 255, 0.16) 0%, rgba(255, 255, 255, 0) 55%),
      linear-gradient(135deg, $login-bg-start 0%, $login-bg-mid 60%, $login-bg-end 100%);
    background-size: cover;
    background-position: center;
    padding: 40px 36px;

    &.is-image {
      // 有配置背景图时用图片铺底，兼顾深色遮罩保证文案可读
      background-position: center;

      .brand-overlay {
        content: '';
        position: absolute;
        inset: 0;
        background: rgba(15, 23, 42, 0.38);
      }
    }

    .brand-inner {
      position: relative;
      z-index: 1;
      color: #fff;
    }

    .brand-logo {
      display: flex;
      align-items: center;
      margin-bottom: 22px;
    }

    .brand-logo-img {
      height: 34px;
      object-fit: contain;
      filter: drop-shadow(0 2px 6px rgba(0, 0, 0, 0.25));
    }

    .brand-slogan {
      font-size: 18px;
      line-height: 1.6;
      letter-spacing: 0.5px;
      opacity: 0.96;
      text-shadow: 0 1px 6px rgba(0, 0, 0, 0.22);
    }
  }

  // ---- 右：登录卡片区 ----
  .login-panel {
    position: relative;
    flex: 1;
    display: flex;
    align-items: center;
    justify-content: center;
    padding: 56px 44px 40px;
    background: #fbfdff;
  }

  .lang-switch-container {
    position: absolute;
    top: 20px;
    right: 24px;
    z-index: 10;
  }

  :deep(.login-lang-switch) {
    color: #000000;
    font-size: 14px;

    &:hover {
      color: var(--el-color-primary);
    }
  }

  .login-card {
    width: 100%;
    max-width: 380px;
  }

  .title {
    margin: 0 0 18px;
    height: auto;
    line-height: inherit;
    color: $title-color;
    font-size: 22px;
    font-weight: 600;
    letter-spacing: 0.5px;
    text-align: center;
    background: transparent;
    box-shadow: none;
    border: none;
  }

  .method-tabs {
    margin-bottom: 6px;

    :deep(.el-tabs__header) {
      margin-bottom: 18px;
    }

    :deep(.el-tabs__nav-wrap::after) {
      height: 1px;
    }
  }

  .el-input {
    height: $input-height;
    font-size: 14px;
  }

  .el-form-item {
    margin-bottom: $item-gap;
  }

  .el-button.submit-btn {
    width: 100%;
    height: $input-height;
    font-size: 15px;
    letter-spacing: 1px;
  }

  .code {
    width: 96px;
    height: 34px;
    vertical-align: middle;
    cursor: pointer;
  }

  .sms-btn {
    min-width: 96px;
  }

  // ---- 第三方区 ----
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

  // ---- 辅助链接区 ----
  .helper-links {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-top: 14px;
    font-size: 13px;
    gap: 12px;

    a {
      color: $title-color;
      text-decoration: none;
      padding: 0 4px;
      transition: color 0.2s ease, text-decoration-color 0.2s ease;

      &:hover {
        color: $login-bg-mid;
        text-decoration: underline;
        text-underline-offset: 2px;
      }
    }
  }
}

/* 回调换令牌遮罩：避免"先看到登录页再跳转"的闪烁 */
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

// ============ 窄屏堆叠（<992px） ============
@media (max-width: 991px) {
  .login-page {
    align-items: flex-start;
    overflow-y: auto;

    .login-split {
      flex-direction: column;
      width: min(480px, 94vw);
      min-height: 0;
      margin-top: 24px;
      margin-bottom: 24px;
    }

    .login-brand {
      flex: none;
      min-height: 140px;
      padding: 26px 24px;
      align-items: flex-end;
    }

    .login-panel {
      padding: 44px 28px 36px;
    }

    .lang-switch-container {
      top: 12px;
      right: 16px;
    }
  }
}
</style>
