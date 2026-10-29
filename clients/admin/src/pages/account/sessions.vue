<script setup lang="ts">
import { ElMessage, ElMessageBox } from 'element-plus'
import { onMounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { IdentityUserApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'

/** 在线会话（登录设备）行数据 */
interface SessionRow {
  sessionId: string
  ip?: string
  userAgent?: string
  loginTime?: string
  expiredTime?: string
  isCurrent?: boolean
  browser?: string
  os?: string
  deviceSummary?: string
}

const identityUserApi = createApi(IdentityUserApi)
const { t } = useI18n()
const loading = ref(false)
const sessions = ref<SessionRow[]>([])

// 加载当前用户在线会话（登录设备）列表
async function loadSessions() {
  loading.value = true
  try {
    const res = await identityUserApi.apiAdminIdentityAccountSessionsGet()
    // 生成客户端把返回体标注为 void，运行期实际为会话数组，按运行期形状收窄（不改运行期值）
    sessions.value = ((res.data as unknown as SessionRow[]) || []).map(session => ({
      ...session,
      ...parseUserAgent(session.userAgent),
    }))
  }
  catch {
    sessions.value = []
  }
  finally {
    loading.value = false
  }
}

// 踢出指定设备（当前会话不可踢出）
async function revokeSession(row: SessionRow) {
  const confirmed = await ElMessageBox.confirm(
    t('account.sessions.confirmMsg', { ip: row.ip || t('account.profile.unknownIp') }),
    t('account.sessions.confirmTitle'),
    { confirmButtonText: t('account.sessions.confirmOk'), cancelButtonText: t('common.cancel'), type: 'warning' },
  ).then(() => true).catch(() => false)
  if (!confirmed)
    return

  try {
    await identityUserApi.apiAdminIdentityAccountSessionsSessionIdDelete(row.sessionId)
    ElMessage.success(t('account.sessions.kickoutSuccess'))
    loadSessions()
  }
  catch {
    // 错误提示由 http.js 统一处理
  }
}

function parseUserAgent(userAgent?: string): Pick<SessionRow, 'browser' | 'os' | 'deviceSummary'> {
  if (!userAgent) {
    return {
      browser: t('account.sessions.unknownBrowser'),
      os: t('account.sessions.unknownOs'),
      deviceSummary: t('account.sessions.unknownDevice'),
    }
  }

  const browser = detectBrowser(userAgent)
  const os = detectOs(userAgent)
  return {
    browser,
    os,
    deviceSummary: `${browser} / ${os}`,
  }
}

// UA 解析正则集中提到模块作用域，避免每次调用重复编译
const RE_EDG = /Edg\//i
const RE_CHROME = /Chrome\//i
const RE_FIREFOX = /Firefox\//i
const RE_SAFARI = /Safari\//i
const RE_IE = /MSIE|Trident/i
const RE_IOS = /iPhone|iPad|iPod/i
const RE_WIN10 = /Windows NT 10\.0/i
const RE_WIN = /Windows/i
const RE_MAC = /Mac OS X/i
const RE_ANDROID = /Android/i
const RE_LINUX = /Linux/i

function detectBrowser(userAgent: string): string {
  if (RE_EDG.test(userAgent))
    return 'Edge'
  if (RE_CHROME.test(userAgent) && !RE_EDG.test(userAgent))
    return 'Chrome'
  if (RE_FIREFOX.test(userAgent))
    return 'Firefox'
  if (RE_SAFARI.test(userAgent) && !RE_CHROME.test(userAgent))
    return 'Safari'
  if (RE_IE.test(userAgent))
    return 'IE'
  return t('account.sessions.unknownBrowser')
}

function detectOs(userAgent: string): string {
  if (RE_IOS.test(userAgent))
    return 'iOS'
  if (RE_WIN10.test(userAgent))
    return 'Windows 10/11'
  if (RE_WIN.test(userAgent))
    return 'Windows'
  if (RE_MAC.test(userAgent))
    return 'macOS'
  if (RE_ANDROID.test(userAgent))
    return 'Android'
  if (RE_LINUX.test(userAgent))
    return 'Linux'
  return t('account.sessions.unknownOs')
}

onMounted(() => {
  loadSessions()
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: $t('account.crumbAccount') }, { title: $t('account.sessions.crumbTitle') }]">
    <el-card shadow="never">
      <template #header>
        <div class="card-header">
          <span>{{ $t('account.sessions.crumbTitle') }}</span>
          <el-button icon="Refresh" size="small" @click="loadSessions">
            {{ $t('account.sessions.refresh') }}
          </el-button>
        </div>
      </template>
      <el-table v-loading="loading" :data="sessions" :empty-text="$t('account.sessions.empty')">
        <el-table-column prop="ip" :label="$t('account.sessions.colIp')" width="160" />
        <el-table-column prop="browser" :label="$t('account.sessions.colBrowser')" width="140" />
        <el-table-column prop="os" :label="$t('account.sessions.colOs')" width="150" />
        <el-table-column :label="$t('account.sessions.colDevice')" min-width="220" show-overflow-tooltip>
          <template #default="{ row }">
            <div class="device-summary">
              <div>{{ row.deviceSummary }}</div>
              <div class="device-ua">
                {{ row.userAgent || $t('account.sessions.unknownUa') }}
              </div>
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="loginTime" :label="$t('account.sessions.colLoginTime')" width="180" />
        <el-table-column prop="expiredTime" :label="$t('account.sessions.colExpiredTime')" width="180" />
        <el-table-column :label="$t('account.sessions.colStatus')" width="110" align="center">
          <template #default="scope">
            <el-tag v-if="scope.row.isCurrent" size="small" type="success" effect="dark">
              {{ $t('account.sessions.statusCurrent') }}
            </el-tag>
            <el-tag v-else size="small" type="info" effect="plain">
              {{ $t('account.sessions.statusOnline') }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column :label="$t('account.sessions.colAction')" width="110" fixed="right" align="center">
          <template #default="scope">
            <el-button
              link
              type="danger"
              :disabled="scope.row.isCurrent"
              @click="revokeSession(scope.row)"
            >
              {{ $t('account.sessions.kickout') }}
            </el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>
  </PageContainer>
</template>

<style scoped lang="scss">
.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
.device-summary {
  line-height: 1.45;
}
.device-ua {
  color: var(--el-text-color-secondary);
  font-size: 12px;
}
</style>
