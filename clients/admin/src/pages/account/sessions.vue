<script setup lang="ts">
import { ElMessage, ElMessageBox } from 'element-plus'
import { onMounted, ref } from 'vue'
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
    `确认踢出该设备（${row.ip || '未知 IP'}）吗？踢出后该设备需重新登录。`,
    '踢出设备',
    { confirmButtonText: '确认踢出', cancelButtonText: '取消', type: 'warning' },
  ).then(() => true).catch(() => false)
  if (!confirmed)
    return

  try {
    await identityUserApi.apiAdminIdentityAccountSessionsSessionIdDelete(row.sessionId)
    ElMessage.success('已踢出该设备')
    loadSessions()
  }
  catch {
    // 错误提示由 http.js 统一处理
  }
}

function parseUserAgent(userAgent?: string): Pick<SessionRow, 'browser' | 'os' | 'deviceSummary'> {
  if (!userAgent) {
    return {
      browser: '未知浏览器',
      os: '未知系统',
      deviceSummary: '未知设备',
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
  return '未知浏览器'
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
  return '未知系统'
}

onMounted(() => {
  loadSessions()
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: '账户管理' }, { title: '在线设备' }]">
    <el-card shadow="never">
      <template #header>
        <div class="card-header">
          <span>在线设备</span>
          <el-button icon="Refresh" size="small" @click="loadSessions">
            刷新
          </el-button>
        </div>
      </template>
      <el-table v-loading="loading" :data="sessions" empty-text="暂无在线设备">
        <el-table-column prop="ip" label="登录 IP" width="160" />
        <el-table-column prop="browser" label="浏览器" width="140" />
        <el-table-column prop="os" label="操作系统" width="150" />
        <el-table-column label="设备信息" min-width="220" show-overflow-tooltip>
          <template #default="{ row }">
            <div class="device-summary">
              <div>{{ row.deviceSummary }}</div>
              <div class="device-ua">
                {{ row.userAgent || '未知 User-Agent' }}
              </div>
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="loginTime" label="登录时间" width="180" />
        <el-table-column prop="expiredTime" label="过期时间" width="180" />
        <el-table-column label="状态" width="110" align="center">
          <template #default="scope">
            <el-tag v-if="scope.row.isCurrent" size="small" type="success" effect="dark">
              当前设备
            </el-tag>
            <el-tag v-else size="small" type="info" effect="plain">
              在线
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="110" fixed="right" align="center">
          <template #default="scope">
            <el-button
              link
              type="danger"
              :disabled="scope.row.isCurrent"
              @click="revokeSession(scope.row)"
            >
              踢出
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
