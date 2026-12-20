<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { Component } from 'vue'
import type { PaginationMeta } from '@/composables/useListHelpers'
import { Clock, Delete, Key, Link, User } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { computed, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { createApi } from '@/api/client-factory'
import { IdentityUserApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import ImageUpload from '@/components/upload/ImageUpload.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import httpClient from '@/request/http'
import { useUserStore } from '@/stores/user'
import LoginLogs from './components/LoginLogs.vue'
import PasswordForm from './components/PasswordForm.vue'

/** 个人资料模型（服务端按当前登录用户返回，禁止传 userId） */
interface ProfileModel {
  id: number
  userCode: string
  userName: string
  realName: string
  avatar: string
  email: string
  phone: string
  /** 角色显示名（服务端 Title 优先，多角色为多项） */
  roles: string[]
}

/** 最近登录记录行 */
interface LoginLogRow {
  loginTime?: string
  ip?: string
  userAgent?: string
  /** 浏览器（从 User-Agent 解析，旧记录为空） */
  browser?: string
  /** 操作系统（从 User-Agent 解析，旧记录为空） */
  operatingSystem?: string
  isSuccess?: boolean
  failReason?: string
}

const identityUserApi = createApi(IdentityUserApi)
const userStore = useUserStore()
const route = useRoute()
const router = useRouter()
const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()

// 右侧分区导航（activeTab 真切换，替换原滚动锚点）
const activeTab = ref<'basic' | 'security' | 'bindings' | 'logs' | 'cancel'>(
  route.query.tab === 'bindings' ? 'bindings' : 'basic',
)
const tabNav = computed(() => [
  { key: 'basic', label: t('account.profile.tabs.basic') },
  { key: 'security', label: t('account.profile.tabs.security') },
  { key: 'bindings', label: t('account.profile.tabs.bindings') },
  { key: 'logs', label: t('account.profile.tabs.logs') },
  { key: 'cancel', label: t('account.profile.tabs.cancel') },
] as const)

/** 分区导航图标（与 Element Plus 各自分区语义对应的图标组件） */
const NAV_ICONS: Record<string, Component> = {
  basic: User,
  security: Key,
  bindings: Link,
  logs: Clock,
  cancel: Delete,
}

// 个人资料（服务端按当前登录用户返回，禁止传 userId）
const profile = reactive<ProfileModel>({
  id: 0,
  userCode: '',
  userName: '',
  realName: '',
  avatar: '',
  email: '',
  phone: '',
  roles: [],
})

const rules = {
  realName: [{ max: 30, message: t('account.profile.validateName'), trigger: 'blur' }],
}

const formRef = ref<FormInstance>()
const saving = ref(false)
const avatarUploading = ref(false)

// 最近登录（分页）
const logLoading = ref(false)
const recentLogs = ref<LoginLogRow[]>([])
const logPage = reactive({ pageIndex: 1, pageSize: 10, total: 0 })

// 左侧概览卡摘要：最近登录首条（复用分页列表首行）
const firstLog = computed(() => recentLogs.value[0] ?? null)

/** 解析响应头 x-pagination（字符串或对象） */
function parsePagination(header: unknown): PaginationMeta {
  if (!header)
    return {}
  if (typeof header === 'object')
    return header as PaginationMeta
  try {
    return JSON.parse(header as string) as PaginationMeta
  }
  catch {
    return {}
  }
}

// 加载个人资料
async function loadProfile() {
  const res = await identityUserApi.apiAdminIdentityAccountProfileGet()
  // 生成客户端把返回体标注为 void，运行期实际为资料对象，按运行期形状收窄（不改运行期值）
  Object.assign(profile, (res.data as unknown as Partial<ProfileModel> | undefined) || {})
}

// 加载最近登录（分页，服务端返回 x-pagination）
async function loadRecentLogs() {
  logLoading.value = true
  try {
    const res = await identityUserApi.apiAdminIdentityAccountLoginLogsGet(logPage.pageIndex, logPage.pageSize)
    recentLogs.value = (res.data as unknown as LoginLogRow[]) || []
    const meta = parsePagination(res.headers?.['x-pagination'])
    logPage.total = meta.totalCount ?? recentLogs.value.length
  }
  catch {
    recentLogs.value = []
    logPage.total = 0
  }
  finally {
    logLoading.value = false
  }
}

function onLogSizeChange() {
  logPage.pageIndex = 1
  loadRecentLogs()
}

// 保存资料（仅姓名与头像）
async function saveProfile() {
  if (avatarUploading.value) {
    ElMessage.warning(t('account.profile.avatarUploading'))
    return
  }

  await formRef.value!.validate().catch(() => false)
  saving.value = true
  try {
    await identityUserApi.apiAdminIdentityAccountProfilePut({
      realName: profile.realName,
      avatar: profile.avatar || null,
    })
    ElMessage.success(t('account.profile.saveSuccess'))
    await loadProfile()
  }
  catch {
    // 错误提示由 http.js 统一处理
  }
  finally {
    saving.value = false
  }
}

/** 头像上传中状态（ImageUpload 事件驱动，上传中禁用保存） */
function handleAvatarUploading(val: boolean) {
  avatarUploading.value = val
}

// 账号注销
const cancelVisible = ref(false)
const cancelForm = reactive({ password: '', reason: '' })
const canceling = ref(false)

function openCancel() {
  cancelForm.password = ''
  cancelForm.reason = ''
  cancelVisible.value = true
}

async function submitCancel() {
  const confirmed = await ElMessageBox.confirm(
    t('account.profile.cancelConfirmMsg'),
    t('account.profile.cancelDialogTitle'),
    { confirmButtonText: t('account.profile.confirmCancel'), cancelButtonText: t('common.cancel'), type: 'warning' },
  ).then(() => true).catch(() => false)
  if (!confirmed)
    return

  canceling.value = true
  try {
    await identityUserApi.apiAdminIdentityAccountCancelPost({
      password: cancelForm.password || null,
      reason: cancelForm.reason || null,
      confirm: true,
    })
    ElMessage.success(t('account.profile.cancelSuccess'))
    userStore.logout()
  }
  catch {
    // 错误提示由 http.js 统一处理
  }
  finally {
    canceling.value = false
  }
}

// ==================== 第三方账号绑定 ====================
/** 回调地址与非 hash 静态页保持一致（平台侧登记同一地址） */
const oauthCallbackUrl = `${window.location.origin}/oauth-callback.html`
const oauthBindings = ref<{ provider?: string, openId?: string, createdTime?: string }[]>([])
const oauthProviders = ref<{ provider?: string, title?: string }[]>([])
const oauthBinding = ref(false)
/** 内置图标的平台（无图标且无 imgUrl 的旧平台暂不展示） */
const OAUTH_BUILTIN_PROVIDERS = ['github', 'google']

/** 已绑定的平台集合（用于过滤可绑定项） */
const boundProviders = computed(() => new Set(oauthBindings.value.map(x => x.provider || '')))
const availableProviders = computed(() => oauthProviders.value.filter(x => x.provider && !boundProviders.value.has(x.provider)))

/** 加载已绑定列表与可用平台 */
async function loadBindings() {
  try {
    const bindingList = await httpClient.get('/api/auth/v1/oauth/bindings')
    oauthBindings.value = Array.isArray(bindingList) ? bindingList : []
    const providers = await httpClient.get('/api/auth/v1/oauth/providers')
    const providerList = Array.isArray(providers) ? (providers as { provider?: string, title?: string, imgUrl?: string }[]) : []
    // 与登录页同口径：无图标且无自定义图标的平台暂不展示
    oauthProviders.value = providerList.filter(x => x.provider && (OAUTH_BUILTIN_PROVIDERS.includes(x.provider) || !!x.imgUrl))
  }
  catch {
    oauthBindings.value = []
    oauthProviders.value = []
  }
}

/** 发起绑定：拿授权地址并跳转（flow=bind 供回调页回跳到本页） */
async function bindProvider(provider?: string) {
  if (!provider)
    return
  oauthBinding.value = true
  try {
    sessionStorage.setItem('oauth_provider', provider)
    sessionStorage.setItem('oauth_flow', 'bind')
    const url = await httpClient.get('/api/auth/v1/oauth/redirect', {
      params: { provider, type: 'web', redirectUri: oauthCallbackUrl },
    })
    if (typeof url === 'string' && url)
      window.location.href = url
    else
      ElMessage.error(t('account.profile.bindFailUrl'))
  }
  catch {
    ElMessage.error(t('account.profile.bindFailRetry'))
  }
  finally {
    oauthBinding.value = false
  }
}

/** 回调页回跳后完成绑定 */
async function handleBindCallback() {
  const code = route.query.code
  const state = route.query.state
  if (typeof code !== 'string' || typeof state !== 'string')
    return
  if (sessionStorage.getItem('oauth_flow') !== 'bind')
    return

  const provider = sessionStorage.getItem('oauth_provider') ?? ''
  sessionStorage.removeItem('oauth_provider')
  sessionStorage.removeItem('oauth_flow')
  if (!provider)
    return

  try {
    await httpClient.post('/api/auth/v1/oauth/bind', { provider, type: 'web', code, state, redirectUri: oauthCallbackUrl })
    ElMessage.success(t('account.profile.bindSuccess'))
  }
  catch {
    // 错误提示由请求拦截器统一处理
  }
  finally {
    router.replace({ path: '/account/profile', query: { tab: 'bindings' } })
    loadBindings()
  }
}

onMounted(() => {
  loadProfile()
  loadRecentLogs()
  loadBindings()
  handleBindCallback()
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: $t('account.crumbAccount') }, { title: $t('account.profile.crumbTitle') }]">
    <div class="profile-layout">
      <!-- 左侧：资料概览卡（纵向填满，不再留白） -->
      <el-card shadow="never" class="profile-aside">
        <!-- T2 身份识别主视觉：浅底光晕卡片 + 头像 + 姓名/角色/编号层级 -->
        <div class="profile-aside__identity">
          <div class="profile-aside__avatar">
            <ImageUpload
              v-model="profile.avatar"
              action="/api/admin/system/uploads"
              :boxwh="96"
              @uploading="handleAvatarUploading"
            />
          </div>
          <div class="profile-aside__info">
            <div class="profile-aside__name">
              {{ profile.realName || profile.userName || $t('account.profile.unnamed') }}
            </div>
            <div class="profile-aside__sub">
              <el-tag size="small" effect="plain">
                {{ profile.userName }}
              </el-tag>
              <el-tag
                v-for="role in profile.roles"
                :key="role"
                size="small"
                type="info"
                effect="plain"
              >
                {{ role }}
              </el-tag>
            </div>
            <div v-if="profile.userCode" class="profile-aside__code">
              {{ $t('account.profile.userCodeLabel') }}{{ profile.userCode }}
            </div>
          </div>
        </div>

        <div class="profile-aside__meta">
          <div class="profile-aside__meta-item">
            <el-icon><Iphone /></el-icon>
            <span>{{ profile.phone || $t('account.profile.phoneUnbound') }}</span>
          </div>
          <div class="profile-aside__meta-item">
            <el-icon><Message /></el-icon>
            <span>{{ profile.email || $t('account.profile.emailUnbound') }}</span>
          </div>
        </div>

        <div class="profile-aside__status">
          <div class="profile-aside__status-title">
            {{ $t('account.profile.recentLogin') }}
          </div>
          <div v-if="firstLog" class="profile-aside__status-line">
            <span>{{ firstLog.loginTime || '-' }}</span>
            <span class="muted">{{ firstLog.ip || $t('account.profile.unknownIp') }}</span>
          </div>
          <div v-else class="profile-aside__status-line muted">
            {{ $t('account.profile.noRecords') }}
          </div>
        </div>

        <el-divider class="profile-aside__divider" />

        <!-- T3 分区导航：图标 + 成熟选中态（左侧指示条 + 主色底），键盘可达 -->
        <div class="profile-aside__nav">
          <div
            v-for="item in tabNav"
            :key="item.key"
            class="profile-aside__nav-item"
            :class="{ 'is-active': activeTab === item.key }"
            role="button"
            tabindex="0"
            @click="activeTab = item.key"
            @keydown.enter="activeTab = item.key"
          >
            <el-icon class="profile-aside__nav-icon">
              <component :is="NAV_ICONS[item.key]" />
            </el-icon>
            <span>{{ item.label }}</span>
            <el-icon v-if="activeTab === item.key" class="profile-aside__nav-check">
              <Check />
            </el-icon>
          </div>
        </div>
      </el-card>

      <!-- 右侧：单张分区内容，随 activeTab 切换（v-show 保留表单/表格状态） -->
      <div class="profile-main">
        <section v-show="activeTab === 'basic'">
          <el-card shadow="never" class="card">
            <template #header>
              <span class="card-title">{{ $t('account.profile.tabs.basic') }}</span>
            </template>

            <el-form ref="formRef" :model="profile" :rules="rules" :label-width="formLabelWidth" class="profile-form">
              <el-row :gutter="24">
                <el-col :xs="24">
                  <el-form-item :label="$t('account.profile.realName')" prop="realName">
                    <el-input v-model="profile.realName" :placeholder="$t('account.profile.placeholderName')" maxlength="30" clearable />
                  </el-form-item>
                </el-col>
                <!-- T1 布局修复：邮箱/手机号改全宽单列（避免窄内容区下 md=12 被 146px label 挤压成横向溢出/畸形输入框） -->
                <el-col :xs="24">
                  <el-form-item :label="$t('account.profile.email')">
                    <el-input v-model="profile.email" disabled :placeholder="$t('account.profile.placeholderUnbound')" />
                  </el-form-item>
                </el-col>
                <el-col :xs="24">
                  <el-form-item :label="$t('account.profile.phone')">
                    <el-input v-model="profile.phone" disabled :placeholder="$t('account.profile.placeholderUnbound')" />
                  </el-form-item>
                </el-col>
              </el-row>
              <el-form-item class="form-actions">
                <el-button type="primary" :loading="saving" :disabled="avatarUploading" @click="saveProfile">
                  {{ $t('account.profile.saveProfile') }}
                </el-button>
              </el-form-item>
            </el-form>
          </el-card>
        </section>

        <section v-show="activeTab === 'security'">
          <el-card shadow="never" class="card">
            <template #header>
              <span class="card-title">{{ $t('account.profile.tabs.security') }}</span>
            </template>
            <PasswordForm />
          </el-card>
        </section>

        <section v-show="activeTab === 'bindings'">
          <el-card shadow="never" class="card">
            <template #header>
              <span class="card-title">{{ $t('account.profile.tabs.bindings') }}</span>
            </template>
            <el-alert
              type="info"
              :closable="false"
              show-icon
              :title="$t('account.profile.bindingTip')"
              class="oauth-tip"
            />
            <el-table :data="oauthBindings">
              <el-table-column prop="provider" :label="$t('account.profile.colProvider')" min-width="120" />
              <el-table-column prop="openId" :label="$t('account.profile.colOpenId')" min-width="200" show-overflow-tooltip />
              <el-table-column prop="createdTime" :label="$t('account.profile.colBindTime')" min-width="170" />
              <template #empty>
                <span class="bind-empty">{{ $t('account.profile.noBindings') }}</span>
              </template>
            </el-table>
            <div class="bind-actions">
              <span class="bind-actions-label">{{ $t('account.profile.availablePrefix') }}</span>
              <el-button
                v-for="item in availableProviders"
                :key="item.provider"
                :loading="oauthBinding"
                @click="bindProvider(item.provider)"
              >
                {{ item.title || item.provider }}
              </el-button>
              <span v-if="!availableProviders.length" class="bind-empty">{{ $t('account.profile.noMoreProviders') }}</span>
            </div>
          </el-card>
        </section>

        <section v-show="activeTab === 'logs'">
          <el-card shadow="never" class="card">
            <template #header>
              <span class="card-title">{{ $t('account.profile.tabs.logs') }}</span>
            </template>
            <LoginLogs
              :rows="recentLogs"
              :loading="logLoading"
              :current-page="logPage.pageIndex"
              :page-size="logPage.pageSize"
              :total="logPage.total"
              @page-change="logPage.pageIndex = $event; loadRecentLogs()"
              @size-change="onLogSizeChange"
            />
          </el-card>
        </section>

        <section v-show="activeTab === 'cancel'">
          <el-card shadow="never" class="card danger-card">
            <template #header>
              <span class="card-title">{{ $t('account.profile.tabs.cancel') }}</span>
            </template>
            <div class="danger-body">
              <div class="danger-text">
                <div class="danger-text__title">
                  {{ $t('account.profile.cancelTitle') }}
                </div>
                <div class="danger-text__desc">
                  {{ $t('account.profile.cancelDesc') }}
                </div>
              </div>
              <el-button type="danger" plain @click="openCancel">
                {{ $t('account.profile.cancelBtn') }}
              </el-button>
            </div>
          </el-card>
        </section>
      </div>
    </div>

    <el-dialog v-model="cancelVisible" :title="$t('account.profile.cancelDialogTitle')" width="460px">
      <el-alert
        :closable="false"
        type="warning"
        show-icon
        class="mb10"
        :title="$t('account.profile.cancelDialogTip')"
      />
      <el-form :label-width="formLabelWidth">
        <el-form-item :label="$t('account.profile.loginPassword')">
          <el-input v-model="cancelForm.password" type="password" show-password :placeholder="$t('account.profile.placeholderPassword')" />
        </el-form-item>
        <el-form-item :label="$t('account.profile.cancelReason')">
          <el-input v-model="cancelForm.reason" type="textarea" :rows="3" maxlength="200" :placeholder="$t('account.profile.placeholderReason')" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="cancelVisible = false">
          {{ $t('common.cancel') }}
        </el-button>
        <el-button type="danger" :loading="canceling" @click="submitCancel">
          {{ $t('account.profile.confirmCancel') }}
        </el-button>
      </template>
    </el-dialog>
  </PageContainer>
</template>

<style scoped lang="scss">
.card {
  margin-bottom: var(--app-margin);
  // T4/T5 壳层质感：统一圆角 + 轻边框 + 低阴影，标题区带底部分隔
  border-radius: 10px;
  border-color: var(--el-border-color-lighter);

  :deep(.el-card__header) {
    padding: 14px 18px;
  }

  :deep(.el-card__body) {
    padding: 18px;
  }
}

// 卡片标题：与左侧概览卡同一语气（小节标题 + 次级说明统一用 caption 感）
.card-title {
  font-weight: 600;
  font-size: 15px;
  color: var(--el-text-color-primary);
}

.oauth-tip {
  margin-bottom: 12px;
}

.bind-actions {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 12px;
  margin-top: 16px;
}

.bind-actions-label {
  color: var(--el-text-color-secondary);
  font-size: 13px;
}

.bind-empty {
  color: var(--el-text-color-secondary);
  font-size: 13px;
}

.profile-layout {
  display: grid;
  // T1 布局修复：左栏固定 400px 在常见后台内容宽度下会挤压右栏导致表单横向滚动；
  // 改为 300-340px 弹性区间（≤992px 时整列堆叠见文末 media），右栏始终 minmax(0,1fr) 兜底不溢出。
  grid-template-columns: minmax(300px, 340px) minmax(0, 1fr);
  gap: 16px;
  align-items: start;
}

// 左侧资料概览卡（sticky 纵向填满）
.profile-aside {
  position: sticky;
  top: 16px;
  border-radius: 10px;

  // T2 身份识别区：浅底光晕卡片，让头像成为视觉焦点
  &__identity {
    display: flex;
    flex-direction: column;
    align-items: center;
    padding: 18px 14px 16px;
    margin: -14px -14px 0;
    border-radius: 10px 10px 0 0;
    background:
      radial-gradient(120% 90% at 50% 0%, var(--el-color-primary-light-9) 0%, transparent 62%),
      linear-gradient(180deg, var(--el-fill-color-lighter) 0%, var(--el-bg-color) 100%);
  }

  &__avatar {
    position: relative;
    display: flex;
    justify-content: center;
    margin-bottom: 12px;

    // ImageUpload 落成圆形大头像：点击换图、hover 右上角叉叉删除
    :deep(.image-upload .image-box) {
      width: 96px;
      height: 96px;
      border-radius: 50%;
      overflow: hidden;
      box-shadow: 0 6px 16px -6px rgba(0, 0, 0, 0.18);
    }

    :deep(.image-upload .plus-icon) {
      font-size: 26px;
    }
  }

  &__info {
    text-align: center;
    padding-bottom: 2px;
  }

  &__name {
    font-size: 18px;
    font-weight: 600;
    color: var(--el-text-color-primary);
    word-break: break-all;
  }

  &__sub {
    display: flex;
    justify-content: center;
    align-items: center;
    gap: 8px;
    margin-top: 8px;
    color: var(--el-text-color-secondary);
    font-size: 13px;
  }

  // 用户编号独立一行，与姓名/角色形成完整层级
  &__code {
    margin-top: 6px;
    font-size: 12px;
    color: var(--el-text-color-secondary);
  }

  // 手机 / 邮箱摘要：两列卡片并排，撑满左栏减少右空白
  &__meta {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 10px;
    padding: 12px 0;
    font-size: 13px;
    color: var(--el-text-color-regular);

    &-item {
      display: flex;
      align-items: center;
      gap: 6px;
      min-width: 0;
      padding: 8px 10px;
      border-radius: 6px;
      background: var(--el-fill-color-light);
      color: var(--el-text-color-regular);

      .el-icon {
        flex-shrink: 0;
        color: var(--el-text-color-secondary);
      }

      span {
        overflow: hidden;
        white-space: nowrap;
        text-overflow: ellipsis;
      }
    }
  }

  // 最近登录摘要块
  &__status {
    padding: 12px 14px;
    border-radius: var(--el-border-radius-base);
    background: var(--el-fill-color-light);
    font-size: 13px;

    &-title {
      font-weight: 600;
      color: var(--el-text-color-primary);
      margin-bottom: 6px;
    }

    &-line {
      display: flex;
      justify-content: space-between;
      gap: 8px;
      color: var(--el-text-color-primary);
    }
  }

  &__divider {
    margin: 16px 0 12px;
  }

  // T3 导航：图标 + 选中态（左侧指示条 + 主色柔底 + 对勾），键盘可达
  &__nav {
    display: flex;
    flex-direction: column;
    gap: 2px;
  }

  &__nav-item {
    position: relative;
    display: flex;
    align-items: center;
    gap: 10px;
    width: 100%;
    padding: 9px 12px;
    border-radius: 8px;
    color: var(--el-text-color-regular);
    cursor: pointer;
    transition: background-color .2s ease, color .2s ease;
    box-sizing: border-box;

    &:hover {
      background: var(--el-fill-color-light);
    }

    &:focus-visible {
      outline: 2px solid var(--el-color-primary);
      outline-offset: -2px;
    }

    &.is-active {
      color: var(--el-color-primary);
      background: var(--el-color-primary-light-9);
      font-weight: 600;

      // 左侧指示条：仅在激活项的圆角内侧出现
      &::before {
        content: '';
        position: absolute;
        left: 0;
        top: 50%;
        transform: translateY(-50%);
        width: 3px;
        height: 16px;
        border-radius: 2px;
        background: var(--el-color-primary);
      }
    }
  }

  &__nav-icon {
    flex-shrink: 0;
    font-size: 16px;
  }

  &__nav-check {
    margin-left: auto;
    font-size: 14px;
  }
}

.profile-main {
  min-width: 0;
}

// 表单宽度填满右侧卡片（去掉限宽避免右侧留白）
.profile-form {
  width: 100%;
  box-sizing: border-box;
  // 抵消 el-row gutter(24) 的负 margin，避免窄内容区下横向溢出 12px（对齐 edit.vue .form-wrapper 惯例）
  padding: 0 12px;
}

// 操作按钮右对齐（保存资料/确认修改统一右侧）
:deep(.form-actions .el-form-item__content) {
  justify-content: flex-end;
}

.danger-card {
  border-color: var(--el-color-danger-light-5);
}

.danger-body {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
}

.danger-text__title {
  font-weight: 600;
  color: var(--el-text-color-primary);
}

.danger-text__desc {
  margin-top: 4px;
  font-size: 13px;
  color: var(--el-text-color-secondary);
}

.mb10 {
  margin-bottom: 16px;
}

// 响应式：<992px 左侧概览卡置顶、导航转横向 Tab 条
@media (max-width: 992px) {
  .profile-layout {
    grid-template-columns: 1fr;
  }

  .profile-aside {
    position: static;

    &__nav {
      flex-direction: row;
      flex-wrap: wrap;
      gap: 6px;
    }

    &__nav-item {
      flex: 1 1 auto;
      justify-content: center;
      padding: 6px 12px;
    }
  }
}
</style>
