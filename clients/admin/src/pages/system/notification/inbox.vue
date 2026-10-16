<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { UserMessageType } from '@/api/generated/system'
import { getCurrentInstance, onMounted, reactive } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { UserMessageApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import { useListHelpers, usePagination } from '@/composables/useListHelpers'
import service from '@/request/http'

/** 补上 element-plus 的全局属性 $message 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & { $message: typeof import('element-plus')['ElMessage'] }

/** 我的消息行（与后端 UserMessageDto 契约对齐） */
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
const userMessageApi = createApi(UserMessageApi)
const { p, setFromHeaders } = usePagination(10)
const { fetchApiList } = useListHelpers<InboxItem>(proxy.$api)

const datas = reactive<{
  loading: boolean
  items: InboxItem[]
  /** 未读筛选：'' 全部 / 'unread' 未读 / 'read' 已读 */
  readFilter: string
  /** 类型筛选：'' 全部类型 / 1 通知 / 2 提醒 / 3 私信 */
  typeFilter: number | ''
  detailVisible: boolean
  detail: InboxItem | null
}>({
  loading: false,
  items: [],
  readFilter: '',
  typeFilter: '',
  detailVisible: false,
  detail: null,
})

/** 拉取我的消息列表（mine 接口已支持分页与 IsRead/Type 筛选） */
async function initData() {
  const isReadParam = datas.readFilter === '' ? undefined : datas.readFilter === 'read'
  // 类型筛选为下拉选择的数字，这里对齐生成枚举类型（UserMessageType 字面量联合）
  const typeParam = datas.typeFilter === '' ? undefined : (datas.typeFilter as unknown as UserMessageType)

  await fetchApiList({
    apiMethod: params => userMessageApi.apiAdminNotificationUserMessagesMineGet(
      undefined,
      typeParam,
      isReadParam,
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      '-CreatedTime',
      undefined,
      undefined,
      params.pageIndex as number | undefined,
      params.pageSize as number | undefined,
    ),
    params: {},
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.items = items
      setFromHeaders(headers['x-pagination'] as string | Record<string, unknown> | null | undefined)
    },
    onFinally: () => { datas.loading = false },
  })
}

/** 标记单条已读并刷新（角标在铃铛组件内通过 realtime 事件刷新） */
async function openDetail(item: InboxItem) {
  datas.detail = item
  datas.detailVisible = true
  if (!item.isRead) {
    try {
      await userMessageApi.apiAdminNotificationUserMessagesMineIdReadPut(item.id)
      item.isRead = true
      item.readTime = new Date().toISOString()
    }
    catch {
      // 错误由全局拦截器统一处理
    }
  }
}

/** 一键全部已读 */
async function readAll() {
  try {
    await service({
      url: '/api/admin/notification/user-messages/mine/read-all',
      method: 'put',
      returnRaw: true,
    })
    proxy.$message.success(t('notification.inbox.readAllSuccess'))
    initData()
  }
  catch {
    // 错误由全局拦截器统一处理
  }
}

/** 发送人展示：SenderId 为 0 或空视为系统通知 */
function formatSender(item: InboxItem) {
  if (item.senderId === 0 || item.senderId == null)
    return t('notification.bell.system')
  return item.senderName || t('notification.bell.user', { id: item.senderId })
}

/** 时间展示：完整年月日 + 时分（YYYY-MM-DD HH:mm），与铃铛抽屉一致 */
function formatTime(iso?: string): string {
  if (!iso)
    return ''
  const d = new Date(iso)
  if (Number.isNaN(d.getTime()))
    return iso
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')} ${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`
}

/** 优先级 tag 类型：0 普通(info)、1 高(danger)、2 低(primary) */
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

/** 业务类型标签：目前仅公告联动消息有 BizType=ANNOUNCEMENT */
function bizTypeLabel(bizType?: string | null) {
  if (bizType === 'ANNOUNCEMENT')
    return t('notification.inbox.announcement')
  return bizType || ''
}

/** 业务跳转：公告消息 → 公告管理列表（详情页后续随业务域建设补充） */
function goRelated() {
  const item = datas.detail
  if (!item)
    return
  if (item.bizType === 'ANNOUNCEMENT') {
    datas.detailVisible = false
    proxy.$router.push('/system/notification/announcement')
  }
}

onMounted(() => {
  initData()
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: $t('notification.bell.title') }, { title: $t('notification.inbox.title') }]">
    <!-- 消息中心工具栏：已读 Tab + 类型筛选 + 全部已读 -->
    <el-card shadow="never" class="filter-card">
      <div class="inbox-toolbar">
        <el-radio-group v-model="datas.readFilter" @change="initData">
          <el-radio-button value="">
            {{ $t('notification.inbox.tabsAll') }}
          </el-radio-button>
          <el-radio-button value="unread">
            {{ $t('notification.inbox.tabsUnread') }}
          </el-radio-button>
          <el-radio-button value="read">
            {{ $t('notification.inbox.tabsRead') }}
          </el-radio-button>
        </el-radio-group>

        <el-select
          v-model="datas.typeFilter"
          style="width: 160px"
          :placeholder="$t('notification.inbox.typeAll')"
          clearable
          @change="initData"
        >
          <el-option
            v-for="item in [
              { value: 1, label: $t('notification.inbox.typeNotification') },
              { value: 2, label: $t('notification.inbox.typeRemind') },
              { value: 3, label: $t('notification.inbox.typeChat') },
            ]"
            :key="item.value"
            :value="item.value"
            :label="item.label"
          />
        </el-select>

        <el-button class="read-all-btn" type="primary" plain icon="Check" @click="readAll">
          {{ $t('notification.inbox.readAll') }}
        </el-button>
      </div>
    </el-card>

    <!-- 消息列表 -->
    <el-card shadow="never" class="list-card">
      <div v-loading="datas.loading" class="inbox-list">
        <div v-if="datas.items.length > 0">
          <div
            v-for="item in datas.items"
            :key="item.id"
            class="inbox-item"
            :class="{ 'is-unread': !item.isRead }"
            @click="openDetail(item)"
          >
            <div class="inbox-item-main">
              <!-- 未读圆点始终占位：未读红色、已读透明，保证标题对齐 -->
              <span class="unread-dot" :class="{ 'is-hidden': item.isRead }" :title="item.isRead ? '' : $t('notification.inbox.unreadDot')" />
              <span class="inbox-item-title">{{ item.title }}</span>
              <el-tag :type="priorityType(item.priority)" size="small">
                {{ priorityLabel(item.priority) }}
              </el-tag>
              <el-tag v-if="item.bizType" type="warning" size="small" effect="plain">
                {{ bizTypeLabel(item.bizType) }}
              </el-tag>
            </div>
            <div class="inbox-item-content">
              {{ item.content }}
            </div>
            <div class="inbox-item-meta">
              <span>{{ formatSender(item) }}</span>
              <span>{{ formatTime(item.createdTime) }}</span>
            </div>
          </div>
        </div>
        <el-empty v-else :description="$t('notification.inbox.empty')" :image-size="90" />

        <!-- 分页 -->
        <div class="inbox-pagination">
          <el-pagination
            v-model:current-page="p.pageIndex"
            v-model:page-size="p.pageSize"
            :total="p.totalCount"
            :page-sizes="[10, 20, 50]"
            layout="total, sizes, prev, pager, next, jumper"
            background
            @current-change="initData"
            @size-change="initData"
          />
        </div>
      </div>
    </el-card>

    <!-- 消息详情抽屉：标题/优先级/内容/发送人/时间/业务跳转 -->
    <el-drawer v-model="datas.detailVisible" :title="$t('notification.bell.detail')" size="420px" append-to-body>
      <template v-if="datas.detail">
        <div class="detail-head">
          <h3 class="detail-title">
            {{ datas.detail.title }}
          </h3>
          <div class="detail-meta">
            <span>{{ formatSender(datas.detail) }}</span>
            <span>{{ formatTime(datas.detail.createdTime) }}</span>
          </div>
        </div>
        <div class="detail-content">
          {{ datas.detail.content }}
        </div>
        <el-button v-if="datas.detail.bizType" class="detail-related" icon="Link" @click="goRelated">
          {{ $t('notification.inbox.relatedBusiness') }}（{{ bizTypeLabel(datas.detail.bizType) }}）
        </el-button>
      </template>
    </el-drawer>
  </PageContainer>
</template>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.filter-card {
  margin-bottom: var(--app-margin);
}

.inbox-toolbar {
  display: flex;
  align-items: center;
  gap: 12px;

  .read-all-btn {
    margin-left: auto;
  }
}

.inbox-list {
  min-height: 200px;
}

.inbox-item {
  padding: 14px 4px;
  border-bottom: 1px solid var(--el-border-color-lighter);
  cursor: pointer;

  &:hover {
    background: var(--el-fill-color-light);
  }

  &.is-unread {
    background: var(--el-color-primary-light-9);
  }
}

.inbox-item-main {
  display: flex;
  align-items: center;
  gap: 8px;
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

.inbox-item-title {
  flex: 1;
  font-weight: 600;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.inbox-item-content {
  margin-top: 6px;
  padding-left: 16px;
  font-size: 13px;
  color: var(--el-text-color-regular);
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.inbox-item-meta {
  display: flex;
  justify-content: space-between;
  margin-top: 6px;
  padding-left: 16px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}

.inbox-pagination {
  display: flex;
  justify-content: flex-end;
  margin-top: 16px;
}

.detail-head {
  margin-bottom: 16px;
}

.detail-title {
  margin: 0 0 8px;
  font-size: 16px;
}

.detail-meta {
  display: flex;
  justify-content: space-between;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}

.detail-content {
  white-space: pre-wrap;
  line-height: 1.7;
}

.detail-related {
  margin-top: 16px;
}
</style>
