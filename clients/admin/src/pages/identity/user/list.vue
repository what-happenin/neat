<script setup lang="ts">
import type { ComponentPublicInstance } from 'vue'
import type { DateRangeValue } from '@/components/control/DateRangePicker.vue'
import type { DropdownSelectNode } from '@/components/control/DropdownSelect.vue'
import type { ImportResult } from '@/components/import/ImportDialog.vue'
import type { SearchFormColumn, SearchFormModel } from '@/components/search/SearchForm.vue'
import type { ConfirmDeleteProxy, PaginationMeta, SortChange } from '@/composables/useListHelpers'
import type { EnumItem } from '@/stores/enums'
import { CircleCheck, CircleClose } from '@element-plus/icons-vue'
import { computed, getCurrentInstance, onMounted, reactive, ref } from 'vue'

import { createApi } from '@/api/client-factory'
import { IdentityUserApi, OrgApi, RoleApi } from '@/api/generated/system'
import DateRangePicker from '@/components/control/DateRangePicker.vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import ImportDialog from '@/components/import/ImportDialog.vue'
import PageContainer from '@/components/layout/PageContainer.vue'
import SearchForm from '@/components/search/SearchForm.vue'
import ProTable from '@/components/table/ProTable.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination } from '@/composables/useListHelpers'
import { DIALOG_WIDTH } from '@/constants/layout'
import { useEnumStore } from '@/stores/enums'
import { exportFile } from '@/utils/file'

/** 补上 element-plus 的全局属性 $message/$confirm 类型（运行期由 ElementPlus 安装注入） */
type PageProxy = ComponentPublicInstance & {
  $message: typeof import('element-plus')['ElMessage']
  $confirm: ConfirmDeleteProxy['$confirm']
}

/** 枚举项（后端可能额外返回 tagType） */
type EnumOption = EnumItem & { tagType?: string }

/** 角色下拉选项 */
interface RoleOption {
  id: number
  title?: string
}

/** 账号列表行数据 */
interface UserRow {
  id: number
  avatar?: string | null
  userName: string
  isSuperAdmin?: boolean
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
  status: number | null
  isLocked: boolean | null
  createTimeRange: DateRangeValue
}

/** 列表查询参数 */
interface UserQuery {
  Keyword: string
  RoleId: number | null
  OrgId: number | null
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
const tableRef = ref<{ clearSelection: () => void }>()
const statusOptions = ref<EnumOption[]>([])
const enumStore = useEnumStore()
const identityUserApi = createApi(IdentityUserApi)
const roleApi = createApi(RoleApi)
const orgApi = createApi(OrgApi)

// 分页与列表助手
const { p, setFromHeaders } = usePagination()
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
    status: null,
    isLocked: null,
    createTimeRange: [],
  },
  roleList: [],
  orgList: [],
  listData: [],
  multipleSelection: [],
  orderBy: '',
})

// 搜索栏配置：6 个条件 → 自动走 grid + 折叠
const searchColumns = computed<SearchFormColumn[]>(() => [
  { prop: 'keyword', label: '关键字', placeholder: '用户名/姓名/手机/邮箱' },

  { prop: 'orgId', label: '归属组织', slot: 'orgId', placeholder: '请选择', width: 160 },
  {
    prop: 'roleId',
    label: '角色',
    type: 'select',
    placeholder: '请选择',
    options: (datas.roleList || []).map(item => ({ label: item.title as string, value: item.id })),
  },
  { prop: 'status', label: '账号状态', type: 'select', placeholder: '请选择', options: statusOptions.value },
  {
    prop: 'isLocked',
    label: '锁定状态',
    type: 'select',
    placeholder: '请选择',
    options: [
      { label: '已锁定', value: true },
      { label: '未锁定', value: false },
    ],
  },
  { prop: 'createTimeRange', label: '创建时间', slot: 'createTimeRange' },
])

// 格式化时间
function formatTime(time?: string | null) {
  return time || '-'
}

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
      proxy.$message.success(`导出成功：${fileName}`)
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

// 解锁账号
function handleUnlock(id: number) {
  proxy.$confirm('确认要解锁该账号吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(() => {
    identityUserApi.apiAdminIdentityIdentityUsersIdUnlockPost(id).then(() => {
      proxy.$message.success('解锁成功')
      initData()
    })
  }).catch(() => {})
}

// 踢出用户（强制下线：写踢出时间戳，旧令牌立即失效）
function handleKickout(id: number) {
  proxy.$confirm('确认要将该用户踢出登录吗？其当前所有访问令牌将立即失效。', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(() => {
    identityUserApi.apiAdminIdentityIdentityUsersIdKickoutPost(id).then(() => {
      proxy.$message.success('已踢出该用户')
    })
  }).catch(() => {})
}

// 删除
async function deleteByIds(ids: number[]) {
  if (!ids?.length) {
    proxy.$message({ type: 'warning', message: '请选择要删除的记录' })
    return
  }

  confirmDelete({
    apiMethod: () => identityUserApi.apiAdminIdentityIdentityUsersBatchDelete(ids),
    successMsg: '删除成功',
    onSuccess: () => {
      tableRef.value?.clearSelection?.()
      initData()
    },
  })
}

const deleteItem = (id: number) => deleteByIds([id])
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
    proxy.$message.success('更新成功')
    datas.batchStatusDialogVisible = false
    tableRef.value?.clearSelection?.()
    initData()
  })
}

// 初始加载
onMounted(() => {
  Promise.all([
    loadRoles(),
    loadOrgList(),
    enumStore.getEnum('DataScopeMode'),
    enumStore.getEnum('UserAccountStatus').then(res => statusOptions.value = res),
  ]).then(() => {
    initData()
  })
})

function getStatusLabel(val: number) {
  const opt = statusOptions.value.find(x => x.value === val)
  return opt ? opt.label : '未知'
}

function getStatusType(val: number) {
  const opt = statusOptions.value.find(x => x.value === val)
  return opt ? (opt.tagType || 'info') : 'info'
}
</script>

<template>
  <PageContainer>
    <!-- 搜索区域（6 个条件 → grid + 折叠） -->
    <el-card shadow="never" class="search-card">
      <!-- SearchForm 仅在内部就地修改 modelValue 且不会 emit update:modelValue，
           这里用单向绑定 + 断言兼容含 boolean/日期区间的搜索模型（运行期行为与 v-model 一致） -->
      <SearchForm
        :model-value="datas.searchParam as unknown as SearchFormModel"
        :columns="searchColumns"
        @search="initData"
        @reset="resetSearch"
      >
        <template #orgId>
          <DropdownSelect
            v-model="datas.searchParam.orgId"
            :data="datas.orgList"
            :props-options="{ label: 'name' }"
            placeholder="归属组织"
            :clearable="true"
          />
        </template>
        <template #createTimeRange>
          <DateRangePicker
            v-model="datas.searchParam.createTimeRange"
            start-placeholder="创建开始"
            end-placeholder="创建结束"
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
          <el-button type="primary" icon="Plus" @click="$nav.linkUrl('/identity/user/edit')">
            新增
          </el-button>
          <el-button type="danger" plain icon="Delete" :disabled="!datas.multipleSelection.length" @click="deleteCheckAll">
            删除
          </el-button>
          <el-button type="warning" plain :disabled="!datas.multipleSelection.length" @click="openBatchStatusDialog">
            批量状态
          </el-button>
          <el-button type="warning" plain icon="Upload" @click="openImport">
            导入
          </el-button>
          <el-button type="success" :loading="datas.exportLoading" icon="Download" @click="handleExport('xlsx')">
            导出
          </el-button>
        </template>

        <!-- 列定义 -->
        <el-table-column type="selection" width="50" />
        <el-table-column label="头像" width="70" align="center">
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
        <el-table-column label="账号信息" min-width="160">
          <template #default="scope">
            <div class="user-info-row">
              <span style="font-weight: bold;">{{ scope.row.userName }}</span>
              <el-icon
                v-copy:click="scope.row.userName"
                class="copy-icon"
                :title="`复制 ${scope.row.userName}`"
              >
                <CopyDocument />
              </el-icon>
              <el-tag v-if="scope.row.isSuperAdmin" size="small" type="danger" effect="plain" style="margin-left: 5px;">
                超级
              </el-tag>

              <span v-if="scope.row.lockoutEnabled" effect="plain" class="lock-icon">
                <el-tooltip v-if="isLocked(scope.row)" placement="top">
                  <template #content>
                    <div>已锁定</div>
                    <div>解锁时间: {{ formatTime(scope.row.lockoutEnd) }}</div>
                    <div>失败次数: {{ scope.row.accessFailedCount }}</div>
                  </template>
                  <el-icon color="red"><Lock /></el-icon>
                </el-tooltip>
                <el-tooltip v-else-if="scope.row.accessFailedCount > 0" placement="top">
                  <template #content>
                    <div>失败次数: {{ scope.row.accessFailedCount }}</div>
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
        <el-table-column prop="roleTitle" label="角色" width="120" show-overflow-tooltip>
          <template #default="scope">
            <el-tag v-if="scope.row.roleTitle" type="info" size="small" effect="plain">
              {{ scope.row.roleTitle }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="orgName" label="归属组织" width="150" show-overflow-tooltip>
          <template #default="scope">
            <span>{{ scope.row.orgName || '-' }}</span>
          </template>
        </el-table-column>
        <el-table-column label="联系方式" width="230" show-overflow-tooltip>
          <template #default="scope">
            <div v-if="scope.row.phone" class="contact-info-row">
              <el-icon><Iphone /></el-icon> {{ scope.row.phone }}
              <el-icon v-if="scope.row.phoneNumberConfirmed" color="#67C23A" title="已验证">
                <CircleCheck />
              </el-icon>
              <el-icon v-else title="未验证">
                <CircleClose />
              </el-icon>
            </div>
            <div v-if="scope.row.email" class="contact-info-row">
              <el-icon><Message /></el-icon> {{ scope.row.email }}
              <el-icon v-if="scope.row.emailConfirmed" color="#67C23A" title="已验证">
                <CircleCheck />
              </el-icon>
              <el-icon v-else title="未验证">
                <CircleClose />
              </el-icon>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="120" align="center">
          <template #default="scope">
            <div style="display: flex; align-items: center; justify-content: center; gap: 5px;">
              <el-tag size="small" :type="getStatusType(scope.row.status)" effect="dark">
                {{ getStatusLabel(scope.row.status) }}
              </el-tag>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="最后登录" width="180" sortable="custom" prop="lastLoginTime">
          <template #default="scope">
            <div v-if="scope.row.lastLoginTime">
              {{ formatTime(scope.row.lastLoginTime) }}
            </div>
            <div v-if="scope.row.lastLoginIp" style="font-size: 12px; color: #999;">
              IP: {{ scope.row.lastLoginIp }}
            </div>
            <div v-if="scope.row.loginCount" style="font-size: 12px; color: #999;">
              次数: {{ scope.row.loginCount }}
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="createdTime" label="创建时间" width="160" sortable="custom">
          <template #default="scope">
            {{ formatTime(scope.row.createdTime) }}
          </template>
        </el-table-column>
        <el-table-column prop="modifiedTime" label="修改时间" width="160" sortable="custom">
          <template #default="scope">
            {{ formatTime(scope.row.modifiedTime) }}
          </template>
        </el-table-column>
        <el-table-column fixed="right" label="操作" width="200" align="center">
          <template #default="scope">
            <el-button size="small" icon="Edit" title="编辑" @click="$nav.linkUrl(`/identity/user/edit/${scope.row.id}`)" />
            <el-button
              v-if="isLocked(scope.row)"
              size="small"
              type="warning"
              icon="Unlock"
              title="解锁"
              @click="handleUnlock(scope.row.id)"
            />
            <el-button
              size="small"
              type="info"
              plain
              icon="SwitchButton"
              title="踢出登录"
              @click="handleKickout(scope.row.id)"
            />
            <el-button
              size="small"
              type="danger"
              plain
              icon="Delete"
              title="删除"
              @click="deleteItem(scope.row.id)"
            />
          </template>
        </el-table-column>
      </ProTable>
    </el-card>

    <!-- 导入对话框 -->
    <ImportDialog
      v-model="datas.importDialogVisible"
      title="导入账号"
      import-url="/api/admin/identity/IdentityUsers/import"
      template-url="/api/admin/identity/IdentityUsers/import/template"
      @success="handleImportSuccess"
    />

    <!-- 批量状态对话框 -->
    <el-dialog v-model="datas.batchStatusDialogVisible" title="批量修改状态" :width="DIALOG_WIDTH.sm">
      <el-form label-width="80px">
        <el-form-item label="账户状态">
          <el-radio-group v-model="datas.batchStatus">
            <el-radio-button v-for="opt in statusOptions" :key="opt.value" :value="opt.value">
              {{ opt.label }}
            </el-radio-button>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="datas.batchStatusDialogVisible = false">取消</el-button>
          <el-button type="primary" @click="handleBatchStatus">确定</el-button>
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
