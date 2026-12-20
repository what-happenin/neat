<script setup lang="ts">
import type { FormInstance, FormRules } from 'element-plus'
import type { LoginOAuthDto, Tokens } from '@/api/generated/auth'
import type { SlideTrackPayload } from '@/components/common/SlideCaptcha.vue'
import { ElMessage } from 'element-plus'
import { computed, onBeforeUnmount, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute } from 'vue-router'
import { createApi, createAuthApi } from '@/api/client-factory'
import { AuthorizeApi, OAuthApi } from '@/api/generated/auth'
import { VerifyCodeApi } from '@/api/generated/system'
import AuthSplitLayout from '@/components/common/AuthSplitLayout.vue'
import SlideCaptcha from '@/components/common/SlideCaptcha.vue'
import httpClient from '@/request/http'
import { shouldRequireCaptcha } from '@/utils/auth'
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
  /** 验证码形态：0=图形验证码（默认） / 1=滑块验证码 */
  captchaType?: number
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
  captchaType: 0,
})

/** 当前验证码形态是否为滑块（captchaType=1；未配置按图形验证码） */
const isSliderCaptcha = computed(() => pageConfig.value.captchaType === 1)

/**
 * 验证码是否必须展示/校验：登录设置开启 && 非本地开发模式。
 * 后端在 Development/Local/Test 环境已豁免验证码校验，dev 前端不再强制滑块/图形码交互，
 * 否则本地开发会被滑块拖拽卡住（shouldRequireCaptcha 见 src/utils/auth.ts）。
 */
const captchaRequired = computed(() =>
  shouldRequireCaptcha(pageConfig.value.captchaEnabled !== false, import.meta.env.DEV),
)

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
/** 内置平台清单（key 即显示标题；登录设置开关开启即渲染对应图标，未配置凭据时点击由后端提示） */
const OAUTH_BUILTIN_TITLES: Record<string, string> = {
  github: 'GitHub',
  google: 'Google',
  wechat: '微信',
  qq: 'QQ',
}
/** 内置平台名（由标题清单派生，避免新增平台漏同步） */
const OAUTH_BUILTIN_PROVIDERS = Object.keys(OAUTH_BUILTIN_TITLES)
/** 回调地址必须与非 hash 静态页一致（平台侧登记同一个地址） */
const oauthCallbackUrl = `${window.location.origin}/oauth-callback.html`

// 密码表单：允许 codeKey/codeValue 由 null 被验证码接口赋值
// 注册待审核跳回登录页时会带 ?userName=xxx，这里预填用户名；无则保持空表单（演示账号不自动填入）
const passwordModel = reactive({
  userName: typeof route.query.userName === 'string' && route.query.userName ? route.query.userName : '',
  password: '',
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

/** 密码表单校验规则（验证码必填与否跟随配置与形态） */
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
  if (captchaRequired.value && !isSliderCaptcha.value) {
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

/** 滑块验证组件实例（调用其状态机方法） */
const slideCaptchaRef = ref<InstanceType<typeof SlideCaptcha>>()

/** 滑块题面 id（拖动校验时随轨迹提交） */
const slideId = ref('')
/** 滑块校验通过后签发的一次性登录令牌（存入 codeKey 随登录提交） */
const slideToken = ref('')

/** 滑块题面接口返回体（运行期实际为 { id, backgroundImage, sliderImage }） */
interface SlideCaptchaResult {
  id: string
  backgroundImage: string
  sliderImage: string
}

/**
 * 生成滑块验证码题面（匿名接口为新增端点，暂未纳入 codegen，复用 axios 实例）
 * 失败时提示并可重试；题面拿不到则复用代码降级提示，不阻塞页面。
 */
async function loadSlideCaptcha() {
  slideCaptchaRef.value?.startRequestGenerate()
  try {
    const res = await httpClient.get('/api/admin/system/verify-codes/slide')
    const body = (Array.isArray(res) ? {} : (res ?? {})) as SlideCaptchaResult
    slideId.value = body.id || ''
    slideCaptchaRef.value?.endRequestGenerate(body.backgroundImage || null, body.sliderImage || null)
    slideToken.value = ''
  }
  catch {
    // 失败提示由 http.js 统一处理；降级：复位组件避免白屏，允许再次尝试
    slideCaptchaRef.value?.endRequestGenerate(null, null)
  }
}

/**
 * 滑块拖动完成：校验轨迹；通过后签发一次性令牌（凭据随登录提交）
 * 失败时展示失败浮层约 1.2s 后自动刷新题面，允许再次拖动
 */
async function handleSlideFinish(track: SlideTrackPayload) {
  if (!slideId.value || !track.tracks.length)
    return
  slideCaptchaRef.value?.startRequestVerify()
  let passed = false
  try {
    const res = await httpClient.post('/api/admin/system/verify-codes/slide/check', {
      id: slideId.value,
      ...track,
    })
    const body = (Array.isArray(res) ? {} : (res ?? {})) as { token?: string }
    if (!body.token) {
      ElMessage.error(t('account.auth.loginErrorSlideCheck'))
    }
    else {
      slideToken.value = body.token
      passed = true
    }
  }
  catch {
    // 错误提示由 http.js 统一处理；按未通过处理，延迟刷新题面
  }
  if (passed) {
    slideCaptchaRef.value?.endRequestVerify(true)
    return
  }
  slideCaptchaRef.value?.endRequestVerify(false)
  slideToken.value = ''
  window.setTimeout(loadSlideCaptcha, 1200)
}

/** 提交登录（账号密码） */
function submitPassword() {
  // 滑块形态：必须已通过滑块验证并持有一次性令牌，否则引导打开弹层完成验证（本地开发模式豁免）
  if (captchaRequired.value && isSliderCaptcha.value && !slideToken.value) {
    ElMessage.warning(t('account.auth.loginSlideNotVerified'))
    slideCaptchaRef.value?.openDialog()
    return
  }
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
        // 图形形态：codeKey/codeValue 为图形验证码；滑块形态：codeKey 为滑块通过令牌，codeValue 置空
        codeKey: isSliderCaptcha.value && captchaRequired.value ? slideToken.value : (passwordModel.codeKey as string),
        codeValue: isSliderCaptcha.value || !captchaRequired.value ? '' : (passwordModel.codeValue as string),
      })
      const data = (res.data as unknown as Tokens) || {}
      userStore.login({
        accessToken: data.accessToken,
        refreshToken: data.refreshToken,
        forceChangePassword: data.forceChangePassword,
      })
    }
    catch {
      // 错误提示由 http.js 统一处理（含 423 账号锁定）；失败后刷新验证码（按当前形态）
      if (isSliderCaptcha.value) {
        slideToken.value = ''
        loadSlideCaptcha()
      }
      else {
        loadCaptcha()
      }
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

/** 加载登录页可用的第三方平台
 *  <p>以「登录设置」开关为准：总开关未开则全部隐藏；某平台开关开启即展示内置图标，
 *  保证「开了开关就能看到效果」，不再依赖后端是否已配置 ClientId/Secret。
 *  <p>后端 providers 接口仅用于补全标题/自定义图标，以及追加已配置凭据的自定义平台。
 */
async function loadOAuthProviders() {
  if (pageConfig.value.oauthEnabled !== true) {
    oauthProviders.value = []
    return
  }

  // 1. 内置平台：按登录设置开关构建候选列表
  const providers: OAuthProviderItem[] = []
  for (const provider of OAUTH_BUILTIN_PROVIDERS) {
    if (providerEnabled(provider))
      providers.push({ provider, title: OAUTH_BUILTIN_TITLES[provider] ?? provider })
  }

  // 2. 后端 providers 列表合并：内置平台补标题/图标，自定义平台（含开关）直接追加
  try {
    // 匿名 providers 接口为新增接口，暂未纳入 codegen，此处复用 axios 实例
    // 注意：http.ts 的响应拦截器已直接返回 response.data（裸数组），不能再取 .data
    const res = await httpClient.get('/api/auth/v1/oauth/providers')
    const list = Array.isArray(res) ? (res as OAuthProviderItem[]) : []
    for (const item of list) {
      if (!item.provider)
        continue
      const existing = providers.find(x => x.provider === item.provider)
      if (existing) {
        // 内置平台：仅当开关仍开启时，用后端数据覆盖默认标题/图标（不可变写法）
        if (providerEnabled(item.provider)) {
          providers[providers.indexOf(existing)] = {
            provider: existing.provider,
            title: item.title || existing.title,
            imgUrl: item.imgUrl || existing.imgUrl,
          }
        }
      }
      else if (item.imgUrl && providerEnabled(item.provider)) {
        providers.push(item)
      }
    }
  }
  catch {
    // 接口异常不影响内置列表展示
  }

  oauthProviders.value = providers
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
    // 兼容后端历史序列化键 oAuthEnabled（A 大写；新后端经 JsonPropertyName 输出 oauthEnabled）
    const data = ((Array.isArray(res) ? {} : res) ?? {}) as Record<string, unknown>
    if (typeof data.oAuthEnabled === 'boolean')
      data.oauthEnabled = data.oAuthEnabled
    pageConfig.value = { ...pageConfig.value, ...data } as LoginPagePublicConfig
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
  // 验证码开启（且非本地开发模式）时按形态加载：滑块形态懒加载（点击入口时生成题面），图形形态立即拉图
  if (captchaRequired.value) {
    if (!isSliderCaptcha.value)
      loadCaptcha()
  }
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
  <AuthSplitLayout
    :title="$t('account.auth.loginTitle')"
    :brand-slogan="brandSlogan"
    :background-image="pageConfig.backgroundImage"
  >
    <!-- 授权回调遮罩：换令牌期间不展示登录表单，避免"闪现登录页再跳转" -->
    <div v-if="oauthCallbackProcessing" class="oauth-mask">
      <div class="oauth-mask-inner">
        <span class="oauth-spinner" />
        <span class="oauth-mask-text">{{ $t('account.auth.loginProcessing') }}</span>
      </div>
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
      <el-form-item v-if="captchaRequired" prop="codeValue">
        <!-- 滑块形态：整块嵌入（拖动完成 → 校验 → 签发令牌随登录提交），无独立输入字段 -->
        <SlideCaptcha
          v-if="isSliderCaptcha"
          ref="slideCaptchaRef"
          :text="$t('account.auth.loginSlideDragTip')"
          :entry-text="$t('account.auth.loginSlideEntryTip')"
          :success-tip="$t('account.auth.loginSlideSuccessTip')"
          :fail-tip="$t('account.auth.loginSlideFailTip')"
          :show-refresh="true"
          @finish="handleSlideFinish"
          @refresh="loadSlideCaptcha"
        />
        <!-- 图形形态：输入框 + 图 -->
        <div v-else class="code-row">
          <el-input v-model="passwordModel.codeValue" type="text" :placeholder="$t('account.auth.loginCodePlaceholder')" prefix-icon="Postcard" />
          <el-image class="code" :src="captchaSrc" :alt="$t('account.auth.loginCodeAlt')" @click="loadCaptcha" />
        </div>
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
        <div class="code-row">
          <el-input v-model="phoneModel.codeValue" type="text" :placeholder="$t('account.auth.loginSmsCodePlaceholder')" prefix-icon="Message" />
          <el-button class="sms-btn" :disabled="smsCountdown > 0" @click="sendSmsCode">
            {{ smsCountdown > 0 ? $t('account.auth.loginSmsCountdown', { count: smsCountdown }) : $t('account.auth.loginSmsSend') }}
          </el-button>
        </div>
      </el-form-item>
      <el-form-item>
        <el-button :loading="btnLoading" type="primary" native-type="submit" class="submit-btn">
          {{ $t('account.auth.loginSubmit') }}
        </el-button>
      </el-form-item>
    </el-form>

    <!-- 演示账号提示（开源演示站公开只读体验账号，置于登录按钮下方、左对齐，仅展示不自动填入） -->
    <div class="demo-login-tip">
      <span class="demo-login-label">{{ $t('account.auth.demoAccount') }}：</span>
      <code class="demo-login-value">{{ $t('account.auth.demoAccountValue') }}</code>
      <span class="demo-login-sep">/</span>
      <span class="demo-login-label">{{ $t('account.auth.demoPassword') }}：</span>
      <code class="demo-login-value">{{ $t('account.auth.demoPasswordValue') }}</code>
    </div>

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
              <!-- 官方品牌图标路径（Simple Icons wechat，MIT） -->
              <path fill="#07C160" d="M8.691 2.188C3.891 2.188 0 5.476 0 9.53c0 2.212 1.17 4.203 3.002 5.55a.59.59 0 0 1 .213.665l-.39 1.48c-.019.07-.048.141-.048.213 0 .163.13.295.29.295a.326.326 0 0 0 .167-.054l1.903-1.114a.864.864 0 0 1 .717-.098 10.16 10.16 0 0 0 2.837.403c.276 0 .543-.027.811-.05-.857-2.578.157-4.972 1.932-6.446 1.703-1.415 3.882-1.98 5.853-1.838-.576-3.583-4.196-6.348-8.596-6.348zM5.785 5.991c.642 0 1.162.529 1.162 1.18a1.17 1.17 0 0 1-1.162 1.178A1.17 1.17 0 0 1 4.623 7.17c0-.651.52-1.18 1.162-1.18zm5.813 0c.642 0 1.162.529 1.162 1.18a1.17 1.17 0 0 1-1.162 1.178 1.17 1.17 0 0 1-1.162-1.178c0-.651.52-1.18 1.162-1.18zm5.34 2.867c-1.797-.052-3.746.512-5.28 1.786-1.72 1.428-2.687 3.72-1.78 6.22.942 2.453 3.666 4.229 6.884 4.229.826 0 1.622-.12 2.361-.336a.722.722 0 0 1 .598.082l1.584.926a.272.272 0 0 0 .14.047c.134 0 .24-.111.24-.247 0-.06-.023-.12-.038-.177l-.327-1.233a.582.582 0 0 1-.023-.156.49.49 0 0 1 .201-.398C23.024 18.48 24 16.82 24 14.98c0-3.21-2.931-5.837-6.656-6.088V8.89c-.135-.01-.27-.027-.407-.03zm-2.53 3.274c.535 0 .969.44.969.982a.976.976 0 0 1-.969.983.976.976 0 0 1-.969-.983c0-.542.434-.982.97-.982zm4.844 0c.535 0 .969.44.969.982a.976.976 0 0 1-.969.983.976.976 0 0 1-.969-.983c0-.542.434-.982.969-.982z" />
            </svg>
            <svg
              v-else-if="item.provider === 'qq'"
              class="oauth-icon"
              viewBox="0 0 24 24"
              width="20"
              height="20"
              aria-hidden="true"
            >
              <!-- 官方品牌图标路径（Simple Icons qq，MIT）；填充保留 QQ 品牌蓝 #12B7F5（企鹅主色） -->
              <path fill="#12B7F5" d="M21.395 15.035a40 40 0 0 0-.803-2.264l-1.079-2.695c.001-.032.014-.562.014-.836C19.526 4.632 17.351 0 12 0S4.474 4.632 4.474 9.241c0 .274.013.804.014.836l-1.08 2.695a39 39 0 0 0-.802 2.264c-1.021 3.283-.69 4.643-.438 4.673.54.065 2.103-2.472 2.103-2.472 0 1.469.756 3.387 2.394 4.771-.612.188-1.363.479-1.845.835-.434.32-.379.646-.301.778.343.578 5.883.369 7.482.189 1.6.18 7.14.389 7.483-.189.078-.132.132-.458-.301-.778-.483-.356-1.233-.646-1.846-.836 1.637-1.384 2.393-3.302 2.393-4.771 0 0 1.563 2.537 2.103 2.472.251-.03.581-1.39-.438-4.673" />
            </svg>
            <img v-else-if="item.imgUrl" class="oauth-icon-img" :src="item.imgUrl" alt="">
            <span v-else class="oauth-icon-text">{{ (item.title || item.provider || '?').slice(0, 1) }}</span>
          </button>
        </el-tooltip>
      </div>
    </div>

    <div class="helper-links">
      <router-link to="/auth/register">
        {{ $t('account.auth.loginGoRegister') }}
      </router-link>
      <router-link to="/auth/forgot-password">
        {{ $t('account.auth.loginGoForgot') }}
      </router-link>
    </div>
  </AuthSplitLayout>
</template>

<style lang="scss" scoped>
@use '@/assets/scss/utils/variables' as *;

.login-page {
  // 登录页特有皮肤：布局/左侧品牌/面板/标题由 AuthSplitLayout 组件接管，
  // 这里只保留登录独有的表单交互皮肤（tabs / 验证码 / 短信 / 三方图标 / 遮罩）。

  // 账号密码与手机号两种方式表单高度对齐：切换 tab 时容器不跳动。
  // 300px 依据密码方式最大高度推导（3 输入行 ×78px + 按钮行 48px ≈ 282px，留余量），
  // 若未来新增字段超过此高度需同步上调。
  :deep(.el-form) {
    min-height: 300px;
  }

  // ---- 登录方式 tabs（胶囊式：激活主色实底白字，对比更强） ----
  :deep(.method-tabs) {
    margin-bottom: 14px;

    .el-tabs__header {
      margin-bottom: 16px;
    }

    .el-tabs__nav {
      gap: 8px;
    }

    .el-tabs__item {
      height: 38px;
      padding: 0 18px;
      border-radius: 999px;
      color: rgba(28, 28, 28, 0.6);
      background: #f2f2f2;
      font-size: 14px;
      font-weight: 500;
      letter-spacing: 0.02em;
      transition: background-color 0.2s ease, color 0.2s ease;
    }

    .el-tabs__item:hover {
      color: var(--el-color-primary);
    }

    .el-tabs__item.is-active {
      color: #fff;
      background: var(--el-color-primary);
      font-weight: 600;
      box-shadow: 0 6px 14px color-mix(in srgb, var(--el-color-primary) 22%, transparent);
    }

    .el-tabs__active-bar,
    .el-tabs__nav-wrap::after {
      display: none;
    }
  }

  // ---- 第三方登录区 ----
  :deep(.oauth-providers) {
    margin-top: 18px;
  }

  :deep(.oauth-buttons) {
    display: flex;
    gap: 12px;
    justify-content: center;
  }

  :deep(.oauth-icon-btn) {
    box-sizing: border-box;
    flex: 0 0 auto;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    width: 44px;
    height: 44px;
    padding: 0;
    line-height: 0;
    border: 1px solid rgba(28, 28, 28, 0.08);
    border-radius: 14px;
    background: #f7f7f7;
    cursor: pointer;
    transition: border-color 0.2s, box-shadow 0.2s;

    &:hover:not(:disabled) {
      border-color: rgba(28, 28, 28, 0.14);
      box-shadow: 0 0 0 3px rgba(28, 28, 28, 0.04);
    }

    &:disabled {
      cursor: not-allowed;
      opacity: 0.6;
    }
  }

  :deep(.oauth-icon) {
    display: block;
    flex: none;
    width: 20px;
    height: 20px;
  }

  :deep(.oauth-icon-img) {
    width: 20px;
    height: 20px;
    object-fit: contain;
  }

  :deep(.oauth-icon-text) {
    font-size: 15px;
    font-weight: 600;
    line-height: 1;
  }

  // ---- 演示账号提示（开源演示站公开只读体验账号，置于登录按钮下方、左对齐） ----
  // 设计：无背景块、无主题高亮，纯文本等宽值 + 灰分隔符，与 helper-links 同为弱化辅助信息，
  // 避免在灰阶白底表单上形成突兀色块（遵循 Minimalism & Swiss：克制、留白、功能性）。
  .demo-login-tip {
    display: flex;
    align-items: center;
    justify-content: flex-start;
    flex-wrap: wrap;
    gap: 4px 8px;
    margin-top: 12px;
    padding-left: 2px;
    line-height: 1.4;
    color: var(--el-text-color-secondary);
    font-size: 12px;

    .demo-login-label {
      color: inherit;
    }

    .demo-login-value {
      padding: 1px 2px;
      font-family: ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, monospace;
      font-size: 12px;
      font-variant-numeric: tabular-nums;
      font-weight: 600;
      color: #1c1c1c;
    }

    .demo-login-sep {
      padding: 0 2px;
      color: var(--el-border-color);
    }
  }
}

@media (max-width: 640px) {
  .login-page {
    :deep(.oauth-buttons) {
      flex-wrap: wrap;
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
  background: rgba(255, 255, 255, 0.92);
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
