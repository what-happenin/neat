<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { ComponentPublicInstance } from 'vue'
import type { MessagePriority, UserMessageType } from '@/api/generated/system'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import type { ConfirmDeleteProxy, PaginationMeta, SortChange } from '@/composables/useListHelpers'
import { QuestionFilled } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { createApi } from '@/api/client-factory'
import { IdentityUserApi, UserMessageApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination } from '@/composables/useListHelpers'
import { DIALOG_WIDTH } from '@/constants/layout'

/** 补上 element-plus 的全局属性 $message/$confirm 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: ConfirmDeleteProxy['$confirm']
}

/** 站内信列表行数据（与后端 UserMessageDto 契约对齐） */
interface UserMessageRow {
  id: number
  userId?: number
  receiverName?: string | null
  title?: string
  type?: number
  priority?: number
  senderId?: number | null
  senderName?: string | null
  sendChannels?: string | null
  smsStatus?: number | null
  isRead?: boolean
  createdTime?: string
}

/** 接收人选项（与后端 IdentityUsersDto 契约对齐） */
interface UserOption {
  id: number
  userName?: string | null
  realName?: string | null
}

/** 发送站内信表单模型（对齐 UserMessageReqDto，userIds 为多选接收人） */
interface SendMessageModel {
  userIds: number[]
  title: string
  content: string
  type: UserMessageType
  priority: MessagePriority
}

const proxy = getCurrentInstance()!.proxy as PageProxy
const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()
const userMessageApi = createApi(UserMessageApi)
const identityUserApi = createApi(IdentityUserApi)
const proTableRef = ref<{ clearSelection: () => void }>()
const sendFormRef = ref<FormInstance>()

// 通用工具
const { confirmDelete } = useConfirmDelete(proxy)
const { p, setFromHeaders } = usePagination()
const { fetchApiList } = useListHelpers<UserMessageRow>(proxy.$api)

const datas = reactive<{
  loading: boolean
  searchParam: { type: number | null, isRead: boolean | null, keyword: string }
  listData: UserMessageRow[]
  multipleSelection: UserMessageRow[]
  orderBy: string
  // 发送弹窗
  sendVisible: boolean
  sendLoading: boolean
  sendModel: SendMessageModel
  userOptions: UserOption[]
  userLoading: boolean
}>({
  loading: false,
  searchParam: {
    type: null,
    isRead: null,
    keyword: '',
  },
  listData: [],
  multipleSelection: [],
  orderBy: '-Id',
  sendVisible: false,
  sendLoading: false,
  sendModel: {
    userIds: [],
    title: '',
    content: '',
    type: 1 as UserMessageType,
    priority: 0 as MessagePriority,
  },
  userOptions: [],
  userLoading: false,
})

/**
 * 发送弹窗校验规则
 * 用 computed 包装，支持语言切换后刷新提示文案（参照编辑页样板 rules 的写法）
 */
const sendRules = computed(() => ({
  userIds: [{ required: true, message: t('notification.userMessage.tips.selectReceiver'), trigger: 'change' }],
  title: [{ required: true, message: t('notification.userMessage.tips.inputTitle'), trigger: 'blur' }],
  content: [{ required: true, message: t('notification.userMessage.tips.inputContent'), trigger: 'blur' }],
}))

// 类型选项（与 UserMessageType 枚举一致：1 通知/2 提醒/3 私信）
const typeOptions = computed(() => [
  { label: t('notification.userMessage.typeNotification'), value: 1 },
  { label: t('notification.userMessage.typeRemind'), value: 2 },
  { label: t('notification.userMessage.typeChat'), value: 3 },
])

// 优先级选项（与 MessagePriority 枚举一致：0 普通/1 高/2 低）
const priorityOptions = computed(() => [
  { label: t('notification.userMessage.priorityNormal'), value: 0 },
  { label: t('notification.userMessage.priorityHigh'), value: 1 },
  { label: t('notification.userMessage.priorityLow'), value: 2 },
])

// 搜索栏配置
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: t('common.keyword'), placeholder: t('common.placeholder.input') },
  {
    prop: 'type',
    label: t('notification.userMessage.type'),
    type: 'select',
    options: typeOptions.value,
    placeholder: t('common.placeholder.select'),
  },
  {
    prop: 'isRead',
    label: t('notification.userMessage.isRead'),
    type: 'select',
    options: [
      { label: t('notification.userMessage.read'), value: true },
      { label: t('notification.userMessage.unread'), value: false },
    ],
    placeholder: t('common.placeholder.select'),
  },
])

// 初始化数据
async function initData() {
  const params: { keyword: string, orderBy: string, type?: number, isRead?: boolean } = {
    keyword: datas.searchParam.keyword,
    orderBy: datas.orderBy,
  }
  if (datas.searchParam.type !== null)
    params.type = datas.searchParam.type
  if (datas.searchParam.isRead !== null)
    params.isRead = datas.searchParam.isRead

  await fetchApiList({
    apiMethod: _p => userMessageApi.apiAdminNotificationUserMessagesGet(
      undefined,
      _p.type as UserMessageType | undefined,
      _p.isRead as boolean | undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      undefined,
      _p.keyword as string | undefined,
      undefined,
      _p.orderBy as string | undefined,
      undefined,
      undefined,
      _p.pageIndex as number | undefined,
      _p.pageSize as number | undefined,
    ),
    params,
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items
      // x-pagination 头运行期既可能是 JSON 字符串也可能是对象，断言交由 setFromHeaders 内部解析
      setFromHeaders(headers['x-pagination'] as string | PaginationMeta | null | undefined)
    },
    onFinally: () => { datas.loading = false },
  })
}

// 重置搜索
function resetSearch() {
  datas.searchParam = {
    type: null,
    isRead: null,
    keyword: '',
  }
  initData()
}

// 打开发送弹窗并预加载可选项
function openSend() {
  datas.sendModel = {
    userIds: [],
    title: '',
    content: '',
    type: 1,
    priority: 0,
  }
  datas.sendVisible = true
  searchUsers('')
}

// 远程搜索用户（el-select remote-method）
async function searchUsers(keyword: string) {
  datas.userLoading = true
  try {
    // 生成客户端把返回体标注为 void，运行期实际为 { items: [...] }，按运行期形状收窄
    const res = await identityUserApi.apiAdminIdentityIdentityUsersGet(
      undefined, // roleId
      undefined, // orgId
      undefined, // positionId
      undefined, // createTimeStart
      undefined, // createTimeEnd
      undefined, // loginTimeStart
      undefined, // loginTimeEnd
      undefined, // isLocked
      20, // limit
      keyword || undefined, // keyword
      undefined, // status
      'UserName', // orderBy
      undefined, // fields
      undefined, // format
      1, // pageIndex
      20, // pageSize
    )
    const body = res.data as unknown as UserOption[] | { items?: UserOption[] } | null
    // 分页接口实际返回纯数组（Ok(page.Items)+x-pagination 头），兼容两种运行期形状
    datas.userOptions = Array.isArray(body) ? body : (body?.items || [])
  }
  catch {
    // Error handled by global interceptor
  }
  finally {
    datas.userLoading = false
  }
}

// 接收人展示名：userName 优先，缺省回退 realName
function userLabel(user: UserOption) {
  return user.userName || user.realName || `#${user.id}`
}

// 发送站内信
async function submitSend() {
  if (!sendFormRef.value)
    return

  const valid = await sendFormRef.value.validate().catch(() => false)
  if (!valid)
    return

  datas.sendLoading = true
  try {
    await userMessageApi.apiAdminNotificationUserMessagesPost(datas.sendModel)
    proxy.$message.success(t('notification.userMessage.sendSuccess'))
    datas.sendVisible = false
    initData()
  }
  catch {
    // Error handled by global interceptor
  }
  finally {
    datas.sendLoading = false
  }
}

// 标记已读
async function markRead(row: UserMessageRow) {
  await userMessageApi.apiAdminNotificationUserMessagesIdReadPut(row.id)
  proxy.$message.success(t('notification.userMessage.readSuccess'))
  initData()
}

// 发送人展示：SenderId 为 0 或空视为系统通知
function formatSender(row: UserMessageRow) {
  if (row.senderId === 0 || row.senderId == null)
    return t('notification.bell.system')
  return row.senderName || t('notification.bell.user', { id: row.senderId })
}

// 类型 tag 类型：1 通知(primary)、2 提醒(warning)、3 私信(info)
function typeTagType(val?: number) {
  if (val === 2)
    return 'warning'
  if (val === 3)
    return 'info'
  return 'primary'
}

// 优先级 tag 类型：0 普通(info)、1 高(danger)、2 低(primary)
function priorityType(val?: number) {
  if (val === 1)
    return 'danger'
  if (val === 2)
    return 'primary'
  return 'info'
}

// 短信状态 tag 类型：0 未使用(info)、1 待发送(warning)、2 成功(success)、3 失败(danger)
function smsStatusType(val?: number | null) {
  if (val === 1)
    return 'warning'
  if (val === 2)
    return 'success'
  if (val === 3)
    return 'danger'
  return 'info'
}

// 短信状态文案
function smsStatusLabel(val?: number | null) {
  if (val === 1)
    return t('notification.userMessage.smsPending')
  if (val === 2)
    return t('notification.userMessage.smsSuccess')
  if (val === 3)
    return t('notification.userMessage.smsFailed')
  return t('notification.userMessage.smsUnused')
}

/** 接收人展示：服务端已联表返回真实姓名/用户名，缺省回退用户 ID */
function formatReceiver(row: UserMessageRow) {
  return row.receiverName || t('notification.bell.user', { id: row.userId })
}

// 单个删除
function deleteItem(id: number) {
  confirmDelete({
    apiMethod: () => userMessageApi.apiAdminNotificationUserMessagesIdDelete(id),
    message: t('common.confirmDelete'),
    onSuccess: initData,
  })
}

// 排序
function onSortChange({ prop, order }: SortChange) {
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: '-Id',
      mapField: {
        id: 'Id',
        createdTime: 'CreatedTime',
      },
    },
  )
  datas.orderBy = orderBy || '-Id'
  p.pageIndex = 1
  initData()
}

// 表格多选
function handleSelectionChange(val: UserMessageRow[]) {
  datas.multipleSelection = val
}

onMounted(() => {
  initData()
})
</script>

<template>
  <PageContainer>
    <!-- 搜索区域 -->
    <el-card shadow="never" class="search-card">
      <!-- SearchForm 仅在内部就地修改 modelValue 且不会 emit update:modelValue，
           这里用单向绑定 + 断言兼容含 boolean 的搜索模型（运行期行为与 v-model 一致） -->
      <SearchForm
        :model-value="datas.searchParam as unknown as SearchFormModel"
        :columns="searchColumns"
        @search="initData"
        @reset="resetSearch"
      />
    </el-card>

    <!-- 表格区域 -->
    <el-card shadow="never" class="table-card">
      <ProTable
        ref="proTableRef"
        v-model:page="p.pageIndex"
        v-model:page-size="p.pageSize"
        :data="datas.listData"
        :loading="datas.loading"
        :total="p.totalCount"
        :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }"
        @refresh="initData"
        @selection-change="handleSelectionChange"
        @sort-change="onSortChange"
      >
        <!-- 工具栏 -->
        <template #toolbar-right>
          <el-button v-permission="'notification:user_message:send'" type="primary" icon="Promotion" @click="openSend">
            {{ $t('notification.userMessage.send') }}
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column type="selection" width="50" />
        <el-table-column type="index" :label="$t('common.index')" width="70" align="center" :index="(i: number) => (p.pageIndex - 1) * p.pageSize + i + 1" />
        <el-table-column prop="receiverName" :label="$t('notification.userMessage.receiver')" min-width="130" show-overflow-tooltip>
          <template #default="scope">
            {{ formatReceiver(scope.row) }}
          </template>
        </el-table-column>
        <el-table-column prop="title" :label="$t('notification.userMessage.titleLabel')" min-width="160" show-overflow-tooltip />
        <el-table-column prop="type" :label="$t('notification.userMessage.type')" width="90" align="center">
          <template #default="scope">
            <el-tag :type="typeTagType(scope.row.type)" effect="plain">
              {{ scope.row.type === 2 ? $t('notification.userMessage.typeRemind') : scope.row.type === 3 ? $t('notification.userMessage.typeChat') : $t('notification.userMessage.typeNotification') }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="priority" :label="$t('notification.userMessage.priority')" width="80" align="center">
          <template #default="scope">
            <el-tag :type="priorityType(scope.row.priority)">
              {{ scope.row.priority === 1 ? $t('notification.userMessage.priorityHigh') : scope.row.priority === 2 ? $t('notification.userMessage.priorityLow') : $t('notification.userMessage.priorityNormal') }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column :label="$t('notification.userMessage.sender')" width="130" show-overflow-tooltip>
          <template #default="scope">
            {{ formatSender(scope.row) }}
          </template>
        </el-table-column>
        <el-table-column prop="sendChannels" :label="$t('notification.userMessage.channel')" width="130" show-overflow-tooltip />
        <el-table-column prop="smsStatus" :label="$t('notification.userMessage.smsStatus')" width="100" align="center">
          <template #default="scope">
            <el-tag v-if="scope.row.smsStatus != null" :type="smsStatusType(scope.row.smsStatus)" effect="plain">
              {{ smsStatusLabel(scope.row.smsStatus) }}
            </el-tag>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column prop="isRead" :label="$t('notification.userMessage.isRead')" width="90" align="center">
          <template #default="scope">
            <el-tag :type="scope.row.isRead ? 'info' : 'danger'" effect="plain">
              {{ scope.row.isRead ? $t('notification.userMessage.read') : $t('notification.userMessage.unread') }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="createdTime" :label="$t('common.createdTime')" width="170" align="center" sortable="custom" />

        <el-table-column fixed="right" :label="$t('common.operator')" width="150" align="right">
          <template #default="scope">
            <el-button
              v-if="!scope.row.isRead"
              size="small"
              icon="Check"
              :title="$t('notification.userMessage.markRead')"
              @click="markRead(scope.row)"
            />
            <el-button
              v-permission="'notification:user_message:delete'"
              size="small"
              type="danger"
              plain
              icon="Delete"
              :title="$t('common.delete')"
              @click="deleteItem(scope.row.id)"
            />
          </template>
        </el-table-column>
      </ProTable>
    </el-card>

    <!-- 发送站内信弹窗 -->
    <el-dialog
      v-model="datas.sendVisible"
      :title="$t('notification.userMessage.sendTitle')"
      :width="DIALOG_WIDTH.md"
      top="15vh"
      append-to-body
      destroy-on-close
    >
      <PageForm pure>
        <el-form ref="sendFormRef" :model="datas.sendModel" :rules="sendRules" :label-width="formLabelWidth" @submit.prevent>
          <div class="form-wrapper">
            <el-form-item prop="userIds" :label="$t('notification.userMessage.receiver')">
              <el-select
                v-model="datas.sendModel.userIds"
                multiple
                filterable
                remote
                reserve-keyword
                :remote-method="searchUsers"
                :loading="datas.userLoading"
                :placeholder="$t('notification.userMessage.receiverPlaceholder')"
                style="width: 100%"
              >
                <el-option
                  v-for="user in datas.userOptions"
                  :key="user.id"
                  :label="userLabel(user)"
                  :value="user.id"
                />
              </el-select>
            </el-form-item>

            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item prop="type">
                  <template #label>
                    <span class="label-help">
                      <span>{{ $t('notification.userMessage.type') }}</span>
                      <el-tooltip placement="top" effect="dark" :content="$t('notification.userMessage.help.type')">
                        <el-icon class="qtip"><QuestionFilled /></el-icon>
                      </el-tooltip>
                    </span>
                  </template>
                  <el-select v-model="datas.sendModel.type" style="width: 100%">
                    <el-option
                      v-for="item in typeOptions"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item prop="priority">
                  <template #label>
                    <span class="label-help">
                      <span>{{ $t('notification.userMessage.priority') }}</span>
                      <el-tooltip placement="top" effect="dark" :content="$t('notification.userMessage.help.priority')">
                        <el-icon class="qtip"><QuestionFilled /></el-icon>
                      </el-tooltip>
                    </span>
                  </template>
                  <el-select v-model="datas.sendModel.priority" style="width: 100%">
                    <el-option
                      v-for="item in priorityOptions"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item prop="title" :label="$t('notification.userMessage.titleLabel')">
              <el-input v-model="datas.sendModel.title" maxlength="200" :placeholder="$t('notification.userMessage.tips.inputTitle')" />
            </el-form-item>

            <el-form-item prop="content" :label="$t('notification.userMessage.content')">
              <el-input v-model="datas.sendModel.content" type="textarea" :rows="5" :placeholder="$t('notification.userMessage.tips.inputContent')" />
            </el-form-item>
          </div>
        </el-form>
      </PageForm>

      <template #footer>
        <div class="dialog-footer">
          <el-button @click="datas.sendVisible = false">
            {{ $t('common.cancel') }}
          </el-button>
          <el-button type="primary" :loading="datas.sendLoading" @click="submitSend">
            {{ $t('common.save') }}
          </el-button>
        </div>
      </template>
    </el-dialog>
  </PageContainer>
</template>

<style scoped lang="scss">
@use "@/assets/scss/utils/tokens" as *;

.search-card {
  margin-bottom: var(--app-margin);
}

.table-card {
  border: none;
}

/* 抵消 el-row gutter 的负外边距，避免弹窗内出现横向滚动条（弹窗 body 无内边距） */
.form-wrapper {
  padding: 0 10px;
  box-sizing: border-box;
}
</style>
