<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import { Bell } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onMounted, onUnmounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { createApi } from '@/api/client-factory'
import { UserMessageApi } from '@/api/generated/system'
import realtime from '@/utils/realtime'

/** 补上 element-plus 的全局属性 $message 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 我的消息（消息中心列表行，与后端 UserMessageDto 契约对齐） */
interface InboxItem {
  id: number
  title?: string
  content?: string
  type?: number
  priority?: number
  senderId?: number | null
  senderName?: string | null
  isRead?: boolean
  readTime?: string | null
  createdTime?: string
  bizType?: string | null
  bizId?: string | null
}

/** 抽屉内按时间分组的一段 */
interface InboxGroup {
  label: string
  items: InboxItem[]
}

const proxy = getCurrentInstance()!.proxy as PageProxy
const { t } = useI18n()
const router = useRouter()
const userMessageApi = createApi(UserMessageApi)

const unreadCount = ref(0)
/** 未读之外的真实消息总数（来自 x-pagination 头，抽屉只展示最近 10 条） */
const totalCount = ref(0)
const drawerVisible = ref(false)
const loading = ref(false)
const items = ref<InboxItem[]>([])

/** 拉取未读数（SSE 收到新消息 / 已读操作后调用） */
async function refreshUnreadCount() {
  try {
    const res = await userMessageApi.apiAdminNotificationUserMessagesMineUnreadCountGet()
    // 生成客户端把返回体标注为 void，运行期实际为 number，按运行期形状收窄
    unreadCount.value = (res.data as unknown as number) ?? 0
  }
  catch {
    // 错误由全局拦截器统一处理，这里静默即可
  }
}

/** 拉取最近 10 条我的消息（抽屉展示，非全量；总数从分页头取） */
async function loadLatest() {
  loading.value = true
  try {
    const res = await userMessageApi.apiAdminNotificationUserMessagesMineGet(
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      10,
    )
    items.value = (res.data as unknown as InboxItem[]) || []

    // 从 x-pagination 头解析真实总数（抽屉只展示最近 10 条；解析失败仅影响总数展示）
    let total = 0
    const header = res.headers?.['x-pagination']
    if (header) {
      try {
        const meta = typeof header === 'string' ? JSON.parse(header) : header
        if (meta && typeof meta.totalCount === 'number')
          total = meta.totalCount
      }
      catch {
        // header 解析失败时总数保持 0（不影响列表渲染）
      }
    }
    totalCount.value = total
  }
  catch {
    proxy.$message.error(t('notification.inbox.loadFailed'))
  }
  finally {
    loading.value = false
  }
}

/** 时间分组标签：今天 / 昨天 / 具体日期 */
function groupLabel(date: Date): string {
  const now = new Date()
  const startOfToday = new Date(now.getFullYear(), now.getMonth(), now.getDate()).getTime()
  const startOfItem = new Date(date.getFullYear(), date.getMonth(), date.getDate()).getTime()
  const dayDiff = Math.floor((startOfToday - startOfItem) / 86_400_000)
  if (dayDiff <= 0)
    return t('notification.bell.today')
  if (dayDiff === 1)
    return t('notification.bell.yesterday')
  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`
}

/** 时间展示：完整年月日 + 时分（YYYY-MM-DD HH:mm），与消息中心一致 */
function formatTime(iso?: string): string {
  if (!iso)
    return ''
  const d = new Date(iso)
  if (Number.isNaN(d.getTime()))
    return iso
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')} ${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`
}

/** 按时间分组的最近消息（保持创建时间倒序） */
const groups = computed<InboxGroup[]>(() => {
  const map = new Map<string, InboxGroup>()
  for (const item of items.value) {
    const d = item.createdTime ? new Date(item.createdTime) : new Date(0)
    const key = Number.isNaN(d.getTime()) ? '1970-01-01' : groupLabel(d)
    if (!map.has(key)) {
      map.set(key, { label: key, items: [] })
    }
    map.get(key)!.items.push(item)
  }
  return [...map.values()]
})

/** SSE 新消息事件：刷新角标；抽屉开着时同步刷新最近列表 */
function handleNotificationNew() {
  refreshUnreadCount()
  if (drawerVisible.value) {
    loadLatest()
  }
}

/** 打开抽屉：先刷新未读数再加载列表 */
function openDrawer() {
  drawerVisible.value = true
  refreshUnreadCount()
  loadLatest()
}

/** 单条标记已读（角标即时减量） */
async function markRead(item: InboxItem) {
  if (item.isRead)
    return
  try {
    await userMessageApi.apiAdminNotificationUserMessagesMineIdReadPut(item.id)
    item.isRead = true
    item.readTime = new Date().toISOString()
    refreshUnreadCount()
  }
  catch {
    // 错误由全局拦截器统一处理
  }
}

/** 跳转消息中心 */
function goInbox() {
  drawerVisible.value = false
  router.push('/system/notification/inbox')
}

/** 发送人展示：SenderId 为 0 或空视为系统通知 */
function formatSender(item: InboxItem) {
  if (item.senderId === 0 || item.senderId == null)
    return t('notification.bell.system')
  return item.senderName || t('notification.bell.user', { id: item.senderId })
}

/** 优先级标签类型：0 普通(info)、1 高(danger)、2 低(primary) */
function priorityType(val?: number) {
  if (val === 1)
    return 'danger'
  if (val === 2)
    return 'primary'
  return 'info'
}

/** 优先级文案 */
function priorityLabel(val?: number) {
  return val === 1
    ? t('notification.inbox.priorityHigh')
    : val === 2
      ? t('notification.inbox.priorityLow')
      : t('notification.inbox.priorityNormal')
}

onMounted(() => {
  refreshUnreadCount()
  // 建立 SSE 长连接并监听新消息事件（与后端 SseChannel/公告联动推送事件名保持一致）
  realtime.connect()
  realtime.on('notification.new', handleNotificationNew)
})

onUnmounted(() => {
  realtime.off('notification.new', handleNotificationNew)
})
</script>

<template>
  <!-- 顶栏铃铛：外层 span 建立定位上下文，保证未读角标完整显示（不受顶栏高度裁剪） -->
  <span class="bell-wrap">
    <el-tooltip :content="t('notification.bell.title')" placement="bottom">
      <el-badge
        :value="unreadCount"
        :max="99"
        :hidden="unreadCount === 0"
        :offset="[6, 4]"
        class="bell-badge"
      >
        <el-button
          class="bell-trigger"
          text
          circle
          aria-label="通知"
          @click="openDrawer"
        >
          <el-icon :size="18">
            <Bell />
          </el-icon>
        </el-button>
      </el-badge>
    </el-tooltip>
  </span>

  <el-drawer
    v-model="drawerVisible"
    :title="t('notification.bell.title')"
    direction="rtl"
    size="360px"
    append-to-body
  >
    <div v-loading="loading" class="bell-drawer-body">
      <!-- 未读统计行：明确"抽屉只看最近 10 条" -->
      <div class="bell-summary">
        {{ t('notification.bell.unreadBrief', { count: unreadCount }) }}
        <span class="bell-summary-more">{{ t('notification.bell.latestLimit', { count: items.length }) }}</span>
      </div>

      <!-- 最近消息列表（按时间分组） -->
      <template v-if="items.length > 0 && groups.length > 0">
        <template v-for="group in groups" :key="group.label">
          <div class="bell-group-title">
            {{ group.label }}
          </div>
          <div
            v-for="item in group.items"
            :key="item.id"
            class="bell-item"
            :class="{ 'is-unread': !item.isRead }"
            @click="markRead(item)"
          >
            <div class="bell-item-head">
              <!-- 未读圆点始终占位：未读红色、已读透明，保证有/无圆点时标题对齐 -->
              <span class="unread-dot" :class="{ 'is-hidden': item.isRead }" :title="item.isRead ? '' : $t('notification.inbox.unreadDot')" />
              <span class="bell-item-title">{{ item.title }}</span>
              <el-tag :type="priorityType(item.priority)" size="small" class="bell-item-tag">
                {{ priorityLabel(item.priority) }}
              </el-tag>
            </div>
            <div v-if="item.content" class="bell-item-content">
              {{ item.content }}
            </div>
            <div class="bell-item-meta">
              <span>{{ formatSender(item) }}</span>
              <span>{{ formatTime(item.createdTime) }}</span>
            </div>
          </div>
        </template>
      </template>
      <el-empty v-else-if="!loading" :description="t('notification.bell.empty')" :image-size="72" />
    </div>

    <template #footer>
      <div class="bell-drawer-footer">
        <span class="bell-total">{{ t('notification.bell.total', { count: totalCount }) }}</span>
        <el-button text icon="ArrowRight" @click="goInbox">
          {{ t('notification.bell.viewAll') }}
        </el-button>
      </div>
    </template>
  </el-drawer>
</template>

<style scoped lang="scss">
/* 铃铛定位上下文：顶栏 li 宽度与按钮一致时，角标不再被相邻元素/容器裁掉 */
/* 左右留白与语言切换（padding 0 10px）一致，避免与头像贴合 */
.bell-wrap {
  position: relative;
  display: inline-flex;
  align-items: center;
  height: 46px;
  z-index: 5;
  margin: 0 10px;
}

/* 铃铛触发按钮：点击区域与头像布局保持同高 */
.bell-trigger {
  width: 50px;
  height: 50px;
  color: var(--el-text-color-primary);

  &:hover {
    color: var(--el-color-primary);
    background: transparent;
  }
}

/* 数字角标：透传样式保证完整显示在顶栏范围内（scoped 下需 :deep）；尺寸收紧使提醒点更小巧 */
.bell-badge {
  :deep(.el-badge__content) {
    top: 10px;
    right: 20px;
    font-size: 11px;
    height: 16px;
    min-width: 16px;
    line-height: 16px;
    padding: 0 5px;
  }
}

.bell-drawer-body {
  min-height: 200px;
}

/* 未读统计行 */
.bell-summary {
  display: flex;
  align-items: baseline;
  gap: 8px;
  margin-bottom: 8px;
  padding: 0 4px;
  font-size: 12px;
  color: var(--el-text-color-primary);
  font-weight: 600;

  .bell-summary-more {
    font-weight: 400;
    color: var(--el-text-color-secondary);
  }
}

/* 时间分组标题 */
.bell-group-title {
  margin: 12px 0 4px;
  padding: 0 4px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}

.bell-item {
  padding: 12px 4px;
  border-bottom: 1px solid var(--el-border-color-lighter);
  cursor: pointer;
  border-radius: 4px;

  &:hover {
    background: var(--el-fill-color-light);
  }

  &.is-unread {
    background: var(--el-color-primary-light-9);
  }
}

.bell-item-head {
  display: flex;
  align-items: center;
  gap: 6px;
}

.unread-dot {
  flex-shrink: 0;
  width: 8px;
  height: 8px;
  border-radius: 50%;
  background: var(--el-color-danger);
  transition: background-color 0.2s;

  /* 已读时保持占位、透明（保证标题对齐） */
  &.is-hidden {
    background: transparent;
  }
}

.bell-item-title {
  flex: 1;
  font-weight: 500;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

/* 内容摘要：最多两行省略，一二行高度一致 */
.bell-item-content {
  margin-top: 4px;
  padding-left: 14px;
  font-size: 12px;
  line-height: 1.5;
  color: var(--el-text-color-regular);
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.bell-item-meta {
  display: flex;
  justify-content: space-between;
  margin-top: 4px;
  padding-left: 14px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}

.bell-drawer-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;

  .bell-total {
    font-size: 12px;
    color: var(--el-text-color-secondary);
  }
}
</style>
