<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { DateRangeValue } from '@/components/control/DateRangePicker.vue'
import type { DropdownSelectNode } from '@/components/control/DropdownSelect.vue'
import type { ImportResult } from '@/components/import/ImportDialog.vue'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import type { ConfirmDeleteProxy, PaginationMeta, SortChange } from '@/composables/useListHelpers'
import { CircleCheck, CircleClose } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute } from 'vue-router'

import { createApi } from '@/api/client-factory'
import { IdentityUserApi, OrgApi, PositionApi, RoleApi } from '@/api/generated/system'
import DateRangePicker from '@/components/control/DateRangePicker.vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import ImportDialog from '@/components/import/ImportDialog.vue'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import TableActionGroup from '@/components/table/TableActionGroup.vue'
import { useFormLabelWidth } from '@/composables/useFormLabelWidth'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination } from '@/composables/useListHelpers'
import { useListPageReturn } from '@/composables/useListReturn'
import { findEnumI18nKey, findEnumTagType, USER_ACCOUNT_STATUS_META } from '@/constants/enum-i18n'
import { DIALOG_WIDTH } from '@/constants/layout'
import { useEnumStore } from '@/stores/enums'
import { exportFile } from '@/utils/file'
import { formatDateTime } from '@/utils/format'
import UserLockDialog from './components/UserLockDialog.vue'
import UserResetPasswordDialog from './components/UserResetPasswordDialog.vue'

/** 补上 element-plus 的全局属性 $message/$confirm 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: ConfirmDeleteProxy['$confirm']
}

/** 角色下拉选项 */
interface RoleOption {
  id: number
  title?: string
}

/** 岗位下拉选项 */
interface PositionOption {
  id: number
  name?: string
}

/** 账号列表行数据 */
interface UserRow {
  id: number
  avatar?: string | null
  userName: string
  isSuperAdmin?: boolean
  /** 后端手动锁定标记（管理员手动锁，见 SecurityPolicy 手动锁双写） */
  isManualLocked?: boolean
  lockoutEnabled?: boolean
  lockoutEnd?: string | null
  accessFailedCount?: number
  realName?: string | null
  roleTitle?: string | null
  orgName?: string | null
  phone?: string | null
  phoneNumberConfirmed?: boolean
  email?: string | null
  emailConfirmed?: boolean
  positionTitle?: string | null
  status?: number
  lastLoginTime?: string | null
  lastLoginIp?: string | null
  loginCount?: number
  createdTime?: string
  modifiedTime?: string
}

/** 搜索条件模型 */
interface UserSearchParam {
  keyword: string
  roleId: number | null
  orgId: number | null
  positionId: number | null
  status: number | null
  isLocked: boolean | null
  createTimeRange: DateRangeValue
}

/** 列表查询参数 */
interface UserQuery {
  Keyword: string
  RoleId: number | null
  OrgId: number | null
  PositionId: number | null
  Status: number | null
  IsLocked: boolean | null
  OrderBy: string
  CreateTimeStart?: string
  CreateTimeEnd?: string
}

/*
  页面：账号管理（标准列表）
  规范：搜索 6 个条件 → SearchForm 自动走 grid + 折叠；工具栏统一靠右；分页走 ProTable
*/
const proxy = getCurrentInstance()!.proxy as PageProxy
const { t } = useI18n()
const { formLabelWidth } = useFormLabelWidth()
const route = useRoute()
const tableRef = ref<{ clearSelection: () => void }>()
const identityUserApi = createApi(IdentityUserApi)
const roleApi = createApi(RoleApi)
const orgApi = createApi(OrgApi)
const positionApi = createApi(PositionApi)
const enumStore = useEnumStore()

// 用户状态前端映射（P0-2：后端枚举 label 为中文，改用 i18n key 渲染，对齐登录日志标杆）
const statusOptions = computed(() => USER_ACCOUNT_STATUS_META.map(item => ({
  value: item.value,
  label: t(`identity.user.accountStatus.${item.key}`),
  tagType: item.tagType,
})))

// 分页与列表助手
const { p, setFromHeaders } = usePagination()
// 编辑页跳转页码保持：跳转携带页、返回时恢复（见 useListReturn）
const { restorePageFromQuery, editPageQuery } = useListPageReturn(route, p)
const { fetchApiList } = useListHelpers<UserRow>(proxy.$api)
const { confirmDelete } = useConfirmDelete(proxy)

// 定义属性
const datas = reactive<{
  loading: boolean
  loadError: boolean
  exportLoading: boolean
  importDialogVisible: boolean
  batchStatusDialogVisible: boolean
  batchStatus: number
  searchParam: UserSearchParam
  roleList: RoleOption[]
  orgList: DropdownSelectNode[]
  positionList: PositionOption[]
  listData: UserRow[]
  multipleSelection: UserRow[]
  orderBy: string
}>({
  loading: false,
  loadError: false,
  exportLoading: false,
  importDialogVisible: false,
  batchStatusDialogVisible: false,
  batchStatus: 0,
  searchParam: {
    keyword: '',
    roleId: null,
    orgId: null,
    positionId: null,
    status: null,
    isLocked: null,
    createTimeRange: [],
  },
  roleList: [],
  orgList: [],
  positionList: [],
  listData: [],
  multipleSelection: [],
  orderBy: '',
})

// 搜索表单绑定模型：UserSearchParam 为结构化 interface，与 SearchFormModel（Record 索引签名）不直接兼容；
// 此处一次性收窄，模板层不再写 as 断言（避免 Trae 对模板内类型断言的语法高亮异常）
const searchModel = computed<SearchFormModel>(() => datas.searchParam as unknown as SearchFormModel)

// 搜索栏配置：7 个条件 → 自动走 grid + 折叠
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: t('common.keyword'), placeholder: t('identity.user.placeholder.keyword') },

  { prop: 'orgId', label: t('identity.user.org'), slot: 'orgId', placeholder: t('common.placeholder.select'), width: 160 },
  {
    prop: 'positionId',
    label: t('identity.user.position'),
    type: 'select',
    placeholder: t('common.placeholder.select'),
    options: (datas.positionList || []).map(item => ({ label: item.name as string, value: item.id })),
  },
  {
    prop: 'roleId',
    label: t('identity.user.role'),
    type: 'select',
    placeholder: t('common.placeholder.select'),
    options: (datas.roleList || []).map(item => ({ label: item.title as string, value: item.id })),
  },
  { prop: 'status', label: t('identity.user.accountStatusLabel'), type: 'select', placeholder: t('common.placeholder.select'), options: statusOptions.value },
  {
    prop: 'isLocked',
    label: t('identity.user.lockStatus'),
    type: 'select',
    placeholder: t('common.placeholder.select'),
    options: [
      { label: t('identity.user.status.locked'), value: true },
      { label: t('identity.user.status.unlocked'), value: false },
    ],
  },
  { prop: 'createTimeRange', label: t('common.createdTime'), slot: 'createTimeRange' },
])

// 是否锁定
function isLocked(row: UserRow) {
  if (!row.lockoutEnabled || !row.lockoutEnd)
    return false
  return new Date(row.lockoutEnd) > new Date()
}

// 加载筛选用的组织树
async function loadOrgList() {
  try {
    // 生成客户端把返回体标注为 void，运行期实际为列表体，按运行期形状收窄（不改运行期值）
    const res = await orgApi.apiAdminIdentityOrgOptionsGet(undefined, undefined, true)
      .then(r => r.data as unknown as { items?: DropdownSelectNode[] })
    datas.orgList = res.items || []
  }
  catch (e) {
    console.error(e)
  }
}

// 加载角色列表
async function loadRoles() {
  try {
    const res = await roleApi.apiAdminIdentityRolesViewTopGet(500)
      .then(r => r.data as unknown as RoleOption[])
    datas.roleList = res || []
  }
  catch (e) {
    console.error(e)
  }
}

// 加载岗位选项（含启用+禁用，供筛选与展示；仅返回 id/name 轻量数据）
async function loadPositions() {
  try {
    const res = await positionApi.apiAdminIdentityPositionsOptionsGet(1000)
      .then(r => r.data as unknown as { items?: PositionOption[] })
    datas.positionList = res?.items || []
  }
  catch (e) {
    console.error(e)
  }
}

// 排序变化
function onSortChange({ prop, order }: SortChange) {
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: '',
      mapField: {
        // 后端实体 ApplicationUser 无 User 属性，登录时间字段直接叫 LastLoginTime
        lastLoginTime: 'LastLoginTime',
        createdTime: 'CreatedTime',
        modifiedTime: 'ModifiedTime',
      },
    },
  )
  datas.orderBy = orderBy
  p.pageIndex = 1
  initData()
}

// 表格选择
function handleSelectionChange(val: UserRow[]) {
  datas.multipleSelection = val
}

// 构建查询参数
function buildListParams(): UserQuery {
  const s = datas.searchParam
  const query: UserQuery = {
    Keyword: s.keyword,
    RoleId: s.roleId,
    OrgId: s.orgId,
    PositionId: s.positionId,
    Status: s.status,
    IsLocked: s.isLocked,
    OrderBy: datas.orderBy,
  }
  if (s.createTimeRange && s.createTimeRange.length === 2) {
    // DateRangeValue 运行期由 value-format 产出字符串区间，断言为 string 不改运行期值
    query.CreateTimeStart = s.createTimeRange[0] as string
    query.CreateTimeEnd = s.createTimeRange[1] as string
  }
  return query
}

// 初始化数据
async function initData() {
  await fetchApiList({
    apiMethod: params => identityUserApi.apiAdminIdentityIdentityUsersGet(
      params.RoleId as number | undefined,
      params.OrgId as number | undefined,
      params.PositionId as number | undefined,
      params.CreateTimeStart as string | undefined,
      params.CreateTimeEnd as string | undefined,
      params.LoginTimeStart as string | undefined,
      params.LoginTimeEnd as string | undefined,
      params.IsLocked as boolean | undefined,
      undefined,
      params.Keyword as string | undefined,
      params.Status as number | undefined,
      params.OrderBy as string | undefined,
      undefined,
      undefined,
      params.pageIndex as number | undefined,
      params.pageSize as number | undefined,
    ),
    params: { ...buildListParams() },
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true; datas.loadError = false },
    onSuccess: ({ items, headers }) => {
      datas.listData = items || []
      // x-pagination 头运行期既可能是 JSON 字符串也可能是对象，断言交由 setFromHeaders 内部解析
      setFromHeaders(headers['x-pagination'] as string | PaginationMeta | null | undefined)
    },
    onError: () => { datas.listData = []; datas.loadError = true },
    onFinally: () => { datas.loading = false },
  })
}

// 重置搜索
function resetSearch() {
  datas.searchParam = {
    keyword: '',
    roleId: null,
    orgId: null,
    positionId: null,
    status: null,
    isLocked: null,
    createTimeRange: [],
  }
  p.pageIndex = 1
  initData()
}

// 导出
async function handleExport(format = 'xlsx') {
  await exportFile({
    url: '/api/admin/identity/IdentityUsers/export',
    params: { ...buildListParams(), Format: format },
    onBefore: () => { datas.exportLoading = true },
    onSuccess: (fileName) => {
      proxy.$message.success(t('identity.user.tips.exportSuccess', { fileName }))
    },
    onFinally: () => { datas.exportLoading = false },
    api: proxy.$api,
  })
}

// 打开导入对话框
function openImport() {
  datas.importDialogVisible = true
}

// 导入成功回调
function handleImportSuccess(result: ImportResult) {
  if (result.successCount > 0) {
    initData()
  }
}

// 锁定/重置密码弹框组件引用（确认交互封装在 components/ 下，见 UserLockDialog/UserResetPasswordDialog）
const lockDialogRef = ref<InstanceType<typeof UserLockDialog>>()
const resetDialogRef = ref<InstanceType<typeof UserResetPasswordDialog>>()

/**
 * 锁定状态总判定：手动锁（isManualLocked）或自动锁（lockoutEnd 在未来）任一命中即视为「锁定」。
 * 列表展示不区分来源（见需求-14 · 锁定状态列），统一按此判定。
 */
function isManualOrAutoLocked(row: UserRow) {
  return row.isManualLocked === true || isLocked(row)
}

// 踢出用户（强制下线：写踢出时间戳，旧令牌立即失效）
function handleKickout(id: number) {
  proxy.$confirm(t('identity.user.tips.confirmKickout'), t('common.tips'), {
    confirmButtonText: t('common.confirm'),
    cancelButtonText: t('common.cancel'),
    type: 'warning',
  }).then(() => {
    identityUserApi.apiAdminIdentityIdentityUsersIdKickoutPost(id).then(() => {
      proxy.$message.success(t('identity.user.tips.kickoutSuccess'))
    })
  }).catch(() => {})
}

// 删除
async function deleteByIds(ids: number[]) {
  if (!ids?.length) {
    proxy.$message({ type: 'warning', message: t('identity.user.tips.selectDelete') })
    return
  }

  confirmDelete({
    apiMethod: () => identityUserApi.apiAdminIdentityIdentityUsersBatchDelete(ids),
    successMsg: t('identity.user.tips.deleteSuccess'),
    onSuccess: () => {
      tableRef.value?.clearSelection?.()
      initData()
    },
  })
}

const deleteItem = (id: number) => deleteByIds([id])

// 「更多」下拉动作分发：复合操作走弹框组件，踢出/删除沿用现有确认逻辑
// （定义在 deleteItem 之后：onAction 为事件回调，运行期引用均可；此处仅避免 use-before-define）
function onAction(row: UserRow, command: string) {
  if (command === 'reset-password') {
    resetDialogRef.value?.open(row.id)
  }
  else if (command === 'lock' || command === 'unlock') {
    lockDialogRef.value?.open(row.id, command)
  }
  else if (command === 'kickout') {
    handleKickout(row.id)
  }
  else if (command === 'delete') {
    deleteItem(row.id)
  }
}

function deleteCheckAll() {
  const ids = (datas.multipleSelection || []).map(x => x.id)
  deleteByIds(ids)
}

// 打开批量状态对话框
function openBatchStatusDialog() {
  datas.batchStatusDialogVisible = true
}

// 批量修改状态
async function handleBatchStatus() {
  const status = datas.batchStatus
  const ids = (datas.multipleSelection || []).map(x => x.id)
  if (!ids.length)
    return

  await identityUserApi.apiAdminIdentityIdentityUsersStatusBatchPatch({ ids, status }).then(() => {
    proxy.$message.success(t('identity.user.tips.updateSuccess'))
    datas.batchStatusDialogVisible = false
    tableRef.value?.clearSelection?.()
    initData()
  })
}

// 初始加载
onMounted(() => {
  // 编辑保存后回列表会重建页面（分页回第 1 页）；从编辑页带回 ?page=N 时恢复原页码
  restorePageFromQuery()
  Promise.all([
    loadRoles(),
    loadOrgList(),
    loadPositions(),
    enumStore.getEnum('DataScopeMode'),
  ]).then(() => {
    initData()
  })
})

function getStatusLabel(val: number) {
  const key = findEnumI18nKey(USER_ACCOUNT_STATUS_META, val)
  return key ? t(`identity.user.accountStatus.${key}`) : t('identity.user.status.unknown')
}

function getStatusType(val: number) {
  return findEnumTagType(USER_ACCOUNT_STATUS_META, val)
}
</script>

<template>
  <PageContainer>
    <el-card shadow="never" class="search-card">
      <SearchForm
        :model-value="searchModel"
        :columns="searchColumns"
        @search="initData"
        @reset="resetSearch"
      >
        <template #orgId>
          <DropdownSelect
            v-model="datas.searchParam.orgId"
            :data="datas.orgList"
            :props-options="{ label: 'name' }"
            :placeholder="$t('identity.user.org')"
            :clearable="true"
          />
        </template>
        <template #createTimeRange>
          <DateRangePicker
            v-model="datas.searchParam.createTimeRange"
            :start-placeholder="$t('identity.user.placeholder.createStart')"
            :end-placeholder="$t('identity.user.placeholder.createEnd')"
          />
        </template>
      </SearchForm>
    </el-card>

    <!-- 表格区域 -->
    <el-card shadow="never" class="table-card">
      <ProTable
        ref="tableRef"
        v-model:page="p.pageIndex"
        v-model:page-size="p.pageSize"
        :data="datas.listData"
        :loading="datas.loading"
        :error="datas.loadError"
        :total="p.totalCount"
        :header-cell-style="{ background: 'var(--el-fill-color-light)', color: 'var(--el-text-color-primary)' }"
        @refresh="initData"
        @selection-change="handleSelectionChange"
        @sort-change="onSortChange"
      >
        <!-- 工具栏：统一靠右（新增/删除在前，导入导出等次要操作在后） -->
        <template #toolbar-right>
          <el-button v-permission="'identity:user:add'" type="primary" icon="Plus" @click="$nav.linkUrl('/identity/user/edit')">
            {{ $t('common.add') }}
          </el-button>
          <el-button
            v-permission="'identity:user:delete'"
            type="danger"
            plain
            icon="Delete"
            :disabled="!datas.multipleSelection.length"
            @click="deleteCheckAll"
          >
            {{ $t('common.delete') }}
          </el-button>
          <el-button v-permission="'identity:user:edit'" type="warning" plain :disabled="!datas.multipleSelection.length" @click="openBatchStatusDialog">
            {{ $t('identity.user.action.batchStatus') }}
          </el-button>
          <el-button v-permission="'identity:user:add'" type="warning" plain icon="Upload" @click="openImport">
            {{ $t('identity.user.action.import') }}
          </el-button>
          <el-button type="success" :loading="datas.exportLoading" icon="Download" @click="handleExport('xlsx')">
            {{ $t('identity.user.action.export') }}
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column type="selection" width="50" />
        <el-table-column :label="$t('identity.user.avatar')" width="70" align="center">
          <template #default="scope">
            <el-image
              v-if="scope.row.avatar"
              style="width: 40px; height: 40px; border-radius: 4px;"
              :src="$api.loadFile(scope.row.avatar)"
              :preview-src-list="[$api.loadFile(scope.row.avatar)]"
              :preview-teleported="true"
              fit="cover"
            />
            <el-icon v-else :size="30" color="var(--el-text-color-secondary)">
              <UserFilled />
            </el-icon>
          </template>
        </el-table-column>
        <el-table-column :label="$t('identity.user.accountInfo')" min-width="240">
          <template #default="scope">
            <div class="user-info-row">
              <span style="font-weight: bold;">{{ scope.row.userName }}</span>
              <el-icon
                v-copy:click="scope.row.userName"
                class="copy-icon"
                :title="$t('identity.user.tips.copyUsername', { name: scope.row.userName })"
              >
                <CopyDocument />
              </el-icon>
              <el-tag v-if="scope.row.isSuperAdmin" size="small" type="danger" effect="plain" style="margin-left: 5px;">
                {{ $t('identity.user.status.super') }}
              </el-tag>

              <span v-if="scope.row.lockoutEnabled || scope.row.isManualLocked" effect="plain" class="lock-icon">
                <el-tooltip v-if="isManualOrAutoLocked(scope.row)" placement="top">
                  <template #content>
                    <div>{{ $t('identity.user.status.locked') }}</div>
                    <div v-if="isLocked(scope.row)">
                      {{ $t('identity.user.tips.unlockTime', { time: formatDateTime(scope.row.lockoutEnd) || '-' }) }}
                    </div>
                    <div>{{ $t('identity.user.tips.failCount', { count: scope.row.accessFailedCount }) }}</div>
                  </template>
                  <el-icon color="red"><Lock /></el-icon>
                </el-tooltip>
                <!-- accessFailedCount 为 0 即 falsy、正整数为 truthy，与 > 0 等价；属性值内避免出现 > 以防高亮器分词错乱 -->
                <el-tooltip v-else-if="scope.row.accessFailedCount" placement="top">
                  <template #content>
                    <div>{{ $t('identity.user.tips.failCount', { count: scope.row.accessFailedCount }) }}</div>
                  </template>
                  <el-icon color="orange"><Warning /></el-icon>
                </el-tooltip>
              </span>
            </div>
            <div style="font-size: 12px; color: #999;">
              {{ scope.row.realName || '-' }}
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="roleTitle" :label="$t('identity.user.role')" width="120" show-overflow-tooltip>
          <template #default="scope">
            <el-tag v-if="scope.row.roleTitle" type="info" size="small" effect="plain">
              {{ scope.row.roleTitle }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="orgName" :label="$t('identity.user.org')" width="150" show-overflow-tooltip>
          <template #default="scope">
            <span>{{ scope.row.orgName || '-' }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="positionTitle" :label="$t('identity.user.position')" width="120" show-overflow-tooltip>
          <template #default="scope">
            <el-tag v-if="scope.row.positionTitle" type="primary" size="small" effect="plain">
              {{ scope.row.positionTitle }}
            </el-tag>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column :label="$t('identity.user.contact')" width="230" show-overflow-tooltip>
          <template #default="scope">
            <div v-if="scope.row.phone" class="contact-info-row">
              <el-icon><Iphone /></el-icon> {{ scope.row.phone }}
              <el-icon v-if="scope.row.phoneNumberConfirmed" color="#67C23A" :title="$t('identity.user.status.verified')">
                <CircleCheck />
              </el-icon>
              <el-icon v-else :title="$t('identity.user.status.unverified')">
                <CircleClose />
              </el-icon>
            </div>
            <div v-if="scope.row.email" class="contact-info-row">
              <el-icon><Message /></el-icon> {{ scope.row.email }}
              <el-icon v-if="scope.row.emailConfirmed" color="#67C23A" :title="$t('identity.user.status.verified')">
                <CircleCheck />
              </el-icon>
              <el-icon v-else :title="$t('identity.user.status.unverified')">
                <CircleClose />
              </el-icon>
            </div>
          </template>
        </el-table-column>
        <el-table-column :label="$t('identity.user.accountStatusLabel')" width="110" align="center">
          <template #default="scope">
            <el-tag size="small" :type="getStatusType(scope.row.status)" effect="dark">
              {{ getStatusLabel(scope.row.status) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column :label="$t('identity.user.lastLogin')" width="180" sortable="custom" prop="lastLoginTime">
          <template #default="scope">
            <div v-if="scope.row.lastLoginTime">
              {{ formatDateTime(scope.row.lastLoginTime) || '-' }}
            </div>
            <div v-if="scope.row.lastLoginIp" style="font-size: 12px; color: #999;">
              IP: {{ scope.row.lastLoginIp }}
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="createdTime" :label="$t('common.createdTime')" width="160" sortable="custom">
          <template #default="scope">
            {{ formatDateTime(scope.row.createdTime) || '-' }}
          </template>
        </el-table-column>
        <el-table-column prop="modifiedTime" :label="$t('identity.user.modifiedTime')" width="160" sortable="custom">
          <template #default="scope">
            {{ formatDateTime(scope.row.modifiedTime) || '-' }}
          </template>
        </el-table-column>
        <el-table-column fixed="right" :label="$t('common.operator')" width="130" align="center">
          <template #default="scope">
            <TableActionGroup>
              <!-- 高频操作保留行内直达：编辑（带当前页码，保存返回后回原页） -->
              <el-button v-permission="'identity:user:edit'" size="small" icon="Edit" :title="$t('common.edit')" @click="$nav.linkUrl(`/identity/user/edit/${scope.row.id}`, editPageQuery())" />
              <!-- 复合操作收纳进「更多」下拉（重置密码 / 锁定解锁 / 踢出 / 删除） -->
              <el-dropdown trigger="click" @command="(cmd: string) => onAction(scope.row, cmd)">
                <el-button v-permission="`${['identity:user:reset', 'identity:user:edit', 'identity:user:delete'].join(',')}`" size="small" icon="MoreFilled" :title="$t('identity.user.action.more')" />
                <template #dropdown>
                  <el-dropdown-item v-permission="'identity:user:reset'" command="reset-password" icon="Key">
                    {{ $t('identity.user.action.resetPassword') }}
                  </el-dropdown-item>
                  <el-dropdown-item v-if="isManualOrAutoLocked(scope.row)" v-permission="'identity:user:edit'" command="unlock" icon="Unlock">
                    {{ $t('identity.user.action.unlock') }}
                  </el-dropdown-item>
                  <el-dropdown-item v-else v-permission="'identity:user:edit'" command="lock" icon="Lock">
                    {{ $t('identity.user.action.lock') }}
                  </el-dropdown-item>
                  <el-dropdown-item v-permission="'identity:user:edit'" command="kickout" icon="SwitchButton">
                    {{ $t('identity.user.action.kickout') }}
                  </el-dropdown-item>
                  <el-dropdown-item v-permission="'identity:user:delete'" command="delete" divided icon="Delete" style="color: var(--el-color-danger);">
                    {{ $t('common.delete') }}
                  </el-dropdown-item>
                </template>
              </el-dropdown>
            </TableActionGroup>
          </template>
        </el-table-column>
      </ProTable>

      <!-- 锁定 / 重置密码确认弹框（组件化，避免在列表页堆 $confirm） -->
      <UserLockDialog ref="lockDialogRef" @success="initData" />
      <UserResetPasswordDialog ref="resetDialogRef" @success="initData" />
    </el-card>

    <!-- 导入对话框 -->
    <ImportDialog
      v-model="datas.importDialogVisible"
      :title="$t('identity.user.dialog.importTitle')"
      import-url="/api/admin/identity/IdentityUsers/import"
      template-url="/api/admin/identity/IdentityUsers/import/template"
      @success="handleImportSuccess"
    />

    <!-- 批量状态对话框 -->
    <el-dialog v-model="datas.batchStatusDialogVisible" :title="$t('identity.user.dialog.batchStatus')" :width="DIALOG_WIDTH.sm">
      <el-form :label-width="formLabelWidth">
        <el-form-item :label="$t('identity.user.dialog.accountStatus')">
          <el-radio-group v-model="datas.batchStatus">
            <el-radio-button v-for="opt in statusOptions" :key="opt.value" :value="opt.value">
              {{ opt.label }}
            </el-radio-button>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="datas.batchStatusDialogVisible = false">{{ $t('common.cancel') }}</el-button>
          <el-button type="primary" @click="handleBatchStatus">{{ $t('common.confirm') }}</el-button>
        </span>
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

.user-info-row {
  display: flex;
  align-items: center;
  line-height: 1; /* 关键：干掉 el-table 的 line-height 干扰 */
}

/* 联系方式列：手机号/邮箱图标与文字水平对齐（与 .user-info-row 同一套修法） */
.contact-info-row {
  display: flex;
  align-items: center;
  gap: 5px; /* 统一替换散落的内联 margin-left */
  line-height: 1; /* 干掉 el-table 的 line-height 干扰 */
}

/* 手机号/邮箱两行上下留出 6px 间距（只加垂直方向，不影响图标水平对齐） */
.contact-info-row + .contact-info-row {
  margin-top: 10px;
}

/* el-table / el-icon 必须 deep */
:deep(.user-info-row .el-icon) {
  display: flex;
  align-items: center;
  font-size: 16px;
  margin-right: 5px;
}

/* 联系方式列图标同样需要 deep + flex 居中 */
:deep(.contact-info-row .el-icon) {
  display: flex;
  align-items: center;
}

:deep(.user-info-row .el-tag) {
  display: flex;
  align-items: center;
}

/* v-copy 复制按钮：轻微上移对齐文本，hover 给主色反馈 */
.copy-icon {
  font-size: 14px;
  margin-left: 4px;
  cursor: pointer;
  color: var(--el-text-color-secondary);
  &:hover {
    color: var(--el-color-primary);
  }
}
</style>
