<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import { Bell } from '@element-plus/icons-vue'
import { getCurrentInstance, onMounted, onUnmounted, ref } from 'vue'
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

const proxy = getCurrentInstance()!.proxy as PageProxy
const { t } = useI18n()
const router = useRouter()
const userMessageApi = createApi(UserMessageApi)

const unreadCount = ref(0)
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

/** 拉取最近 10 条我的消息（抽屉展示） */
async function loadLatest() {
  loading.value = true
  try {
    const res = await userMessageApi.apiAdminNotificationUserMessagesMineGet(
      undefined, 
undefined, 
undefined, 
undefined, 
undefined, 
10,
    )
    items.value = (res.data as unknown as InboxItem[]) || []
  }
  catch {
    proxy.$message.error(t('notification.inbox.loadFailed'))
  }
  finally {
    loading.value = false
  }
}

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
  return item.senderName || t('notification.bell.user', { 0: item.senderId })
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
  <!-- 顶栏铃铛：el-badge 悬浮未读数，点击打开最近消息抽屉 -->
  <el-tooltip :content="t('notification.bell.title')" placement="bottom">
    <el-badge :value="unreadCount" :max="99" :hidden="unreadCount === 0" class="bell-badge">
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

  <el-drawer
    v-model="drawerVisible"
    :title="t('notification.bell.title')"
    direction="rtl"
    size="360px"
    append-to-body
  >
    <div v-loading="loading" class="bell-drawer-body">
      <!-- 最近消息列表 -->
      <template v-if="items.length > 0">
        <div
          v-for="item in items"
          :key="item.id"
          class="bell-item"
          :class="{ 'is-unread': !item.isRead }"
          @click="markRead(item)"
        >
          <div class="bell-item-head">
            <span v-if="!item.isRead" class="unread-dot" :title="t('notification.inbox.unreadDot')" />
            <span class="bell-item-title">{{ item.title }}</span>
            <el-tag :type="priorityType(item.priority)" size="small" class="bell-item-tag">
              {{ priorityLabel(item.priority) }}
            </el-tag>
          </div>
          <div class="bell-item-meta">
            <span>{{ formatSender(item) }}</span>
            <span>{{ item.createdTime }}</span>
          </div>
        </div>
      </template>
      <el-empty v-else :description="t('notification.bell.empty')" :image-size="72" />
    </div>

    <template #footer>
      <div class="bell-drawer-footer">
        <el-button text @click="goInbox">
          {{ t('notification.bell.viewAll') }}
        </el-button>
      </div>
    </template>
  </el-drawer>
</template>

<style scoped lang="scss">
/* 铃铛触发按钮：悬浮未读数角标，点击区域与头像布局保持同高 */
.bell-trigger {
  width: 50px;
  height: 50px;
  color: var(--el-text-color-primary);

  &:hover {
    color: var(--el-color-primary);
    background: transparent;
  }
}

.bell-drawer-body {
  min-height: 200px;
}

.bell-item {
  padding: 12px 4px;
  border-bottom: 1px solid var(--el-border-color-lighter);
  cursor: pointer;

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
}

.bell-item-title {
  flex: 1;
  font-weight: 500;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.bell-item-meta {
  display: flex;
  justify-content: space-between;
  margin-top: 6px;
  padding-left: 14px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}

.bell-drawer-footer {
  display: flex;
  justify-content: center;
}
</style>
