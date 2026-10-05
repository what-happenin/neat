<script setup>
import { CircleCheck, CircleClose } from '@element-plus/icons-vue'
import { getCurrentInstance, onMounted, reactive, ref } from 'vue'

import { createApi } from '@/api/client-factory'
import { IdentityUserApi, OrgApi, RoleApi } from '@/api/generated/system'
import DateRangePicker from '@/components/control/DateRangePicker.vue'
import DropdownSelect from '@/components/control/DropdownSelect.vue'
import ImportDialog from '@/components/import/ImportDialog.vue'

import ToolbarBox from '@/components/layout/ToolbarBox.vue'
import Pager from '@/components/table/Pager.vue'
import { buildOrderByFromSort, useConfirmDelete, useListHelpers, usePagination } from '@/composables/useListHelpers'
import { useEnumStore } from '@/stores/enums'
import { exportFile } from '@/utils/file'

// 获取全局属性
const { proxy } = getCurrentInstance()
const tableRef = ref(null)
const statusOptions = ref([])
const enumStore = useEnumStore()
const identityUserApi = createApi(IdentityUserApi)
const roleApi = createApi(RoleApi)
const orgApi = createApi(OrgApi)

// 分页与列表助手
const { p, setFromHeaders, onSizeChange, onCurrentChange } = usePagination()
const { fetchApiList } = useListHelpers(proxy.$api)
const { confirmDelete } = useConfirmDelete(proxy)

// 定义属性
const datas = reactive({
  loading: false,
  exportLoading: false,
  importDialogVisible: false,
  batchStatusDialogVisible: false,
  dialogVisible: false,
  editId: 0,
  batchStatus: 0,
  keyword: '',
  roleId: null,
  orgId: null,
  status: null,
  createTimeRange: [],
  loginTimeRange: [],
  roleList: [], // 角色列表
  orgList: [], // 组织列表
  listData: [],
  multipleSelection: [],
  orderBy: '',
})

// 格式化时间
function formatTime(time) {
  return time || '-'
}

// 是否锁定
function isLocked(row) {
  if (!row.lockoutEnabled || !row.lockoutEnd)
    return false
  return new Date(row.lockoutEnd) > new Date()
}

// 加载筛选用的组织树
async function loadOrgList() {
  try {
    const res = await orgApi.apiAdminIdentityOrgOptionsGet(undefined, undefined, true).then(res => res.data)
    datas.orgList = res.items || []
  }
  catch (e) {
    console.error(e)
  }
}

// 加载角色列表
async function loadRoles() {
  try {
    const res = await roleApi.apiAdminIdentityRolesViewTopGet(500).then(res => res.data)
    datas.roleList = res || []
  }
  catch (e) {
    console.error(e)
  }
}

// 排序变化
function onSortChange({ prop, order }) {
  const orderBy = buildOrderByFromSort(
    { prop, order },
    {
      defaultOrderBy: '',
      mapField: {
        lastLoginTime: 'User.LastLoginTime',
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
function handleSelectionChange(val) {
  datas.multipleSelection = val
}

// 分页事件
const handleSizeChange = val => onSizeChange(val, initData)
const handleCurrentChange = val => onCurrentChange(val, initData)

// 构建查询参数
function buildListParams() {
  const query = {
    Keyword: datas.keyword,
    RoleId: datas.roleId,
    OrgId: datas.orgId,
    Status: datas.status,
    IsLocked: datas.isLocked,
    OrderBy: datas.orderBy,
  }
  if (datas.createTimeRange && datas.createTimeRange.length === 2) {
    query.CreateTimeStart = datas.createTimeRange[0]
    query.CreateTimeEnd = datas.createTimeRange[1]
  }
  if (datas.loginTimeRange && datas.loginTimeRange.length === 2) {
    query.LoginTimeStart = datas.loginTimeRange[0]
    query.LoginTimeEnd = datas.loginTimeRange[1]
  }
  return query
}

// 初始化数据
async function initData() {
  await fetchApiList({
    apiMethod: params => identityUserApi.apiAdminIdentityIdentityUsersGet(params.RoleId, params.OrgId, params.CreateTimeStart, params.CreateTimeEnd, params.LoginTimeStart, params.LoginTimeEnd, params.IsLocked, undefined, params.Keyword, params.Status, params.OrderBy, undefined, undefined, params.pageIndex, params.pageSize),
    params: buildListParams(),
    makeBaseParams: () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }),
    onBefore: () => { datas.loading = true },
    onSuccess: ({ items, headers }) => {
      datas.listData = items || []
      setFromHeaders(headers['x-pagination'])
    },
    onError: () => { datas.listData = [] },
    onFinally: () => { datas.loading = false },
  })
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
function handleImportSuccess(result) {
  if (result.successCount > 0) {
    initData()
  }
}

// 解锁账号
function handleUnlock(id) {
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
function handleKickout(id) {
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
async function deleteByIds(ids) {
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

const deleteItem = id => deleteByIds([id])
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
  // 并行加载
  Promise.all([
    loadRoles(),
    loadOrgList(),
    enumStore.getEnum('DataScopeMode'),
    enumStore.getEnum('UserAccountStatus').then(res => statusOptions.value = res),
  ]).then(() => {
    initData()
  })
})

function getStatusLabel(val) {
  const opt = statusOptions.value.find(x => x.value === val)
  return opt ? opt.label : '未知'
}

function getStatusType(val) {
  const opt = statusOptions.value.find(x => x.value === val)
  return opt ? (opt.tagType || 'info') : 'info'
}
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '系统管理' }, { title: '账号管理' }]" />
    <ToolbarBox>
      <template #default>
        <div class="lc-toolbar">
          <div class="filters-row">
            <el-input
              v-model="datas.keyword"
              class="w-240"
              placeholder="用户名/姓名/手机/邮箱"
              clearable
              @clear="initData"
              @keyup.enter.native="initData"
            />

            <!-- 角色筛选 -->
            <el-select v-model="datas.roleId" class="w-160" placeholder="角色" clearable @change="initData">
              <el-option v-for="item in datas.roleList" :key="item.id" :label="item.title" :value="item.id" />
            </el-select>

            <!-- 组织筛选 -->
            <DropdownSelect
              v-model="datas.orgId"
              :data="datas.orgList"
              :props-options="{ label: 'name' }"
              placeholder="归属组织"
              :clearable="true"
              @change="initData"
            />

            <!-- 状态筛选 -->
            <el-select v-model="datas.status" class="w-160" placeholder="账号状态" clearable @change="initData">
              <el-option v-for="item in statusOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>

            <!-- 锁定筛选 -->
            <el-select v-model="datas.isLocked" class="w-160" placeholder="锁定状态" clearable @change="initData">
              <el-option label="已锁定" :value="true" />
              <el-option label="未锁定" :value="false" />
            </el-select>

            <!-- 创建时间范围 -->
            <div class="ctrl">
              <DateRangePicker
                v-model="datas.createTimeRange"
                start-placeholder="创建开始"
                end-placeholder="创建结束"
                @change="initData"
              />
            </div>

            <el-button type="primary" icon="Search" @click="initData">
              搜索
            </el-button>
          </div>
          <div class="actions-row">
            <el-button type="primary" icon="Plus" @click="$common.linkUrl('/identity/user/edit')">
              新增
            </el-button>
            <el-button type="danger" plain icon="Delete" @click="deleteCheckAll">
              删除
            </el-button>

            <!-- 批量状态 -->
            <el-button type="warning" plain :disabled="!datas.multipleSelection.length" style="margin-left: 10px; margin-right: 10px;" @click="openBatchStatusDialog">
              批量状态
            </el-button>

            <el-button type="warning" icon="Upload" @click="openImport">
              导入
            </el-button>

            <!-- 导出按钮组 -->
            <el-button-group>
              <el-button type="success" :loading="datas.exportLoading" @click="handleExport('xlsx')">
                <el-icon class="el-icon--left">
                  <Download />
                </el-icon>导出
              </el-button>
              <el-dropdown type="success" @command="(format) => handleExport(format)">
                <el-button type="success" class="el-dropdown__caret-button">
                  <el-icon class="el-icon--right">
                    <arrow-down />
                  </el-icon>
                </el-button>
                <template #dropdown>
                  <el-dropdown-menu>
                    <el-dropdown-item command="csv">
                      CSV (.csv)
                    </el-dropdown-item>
                  </el-dropdown-menu>
                </template>
              </el-dropdown>
            </el-button-group>
          </div>
        </div>
      </template>
    </ToolbarBox>

    <div class="content-box">
      <el-card class="table-card">
        <el-table
          ref="tableRef"
          v-loading="datas.loading"
          :data="datas.listData"
          stripe
          class="table-list"
          @selection-change="handleSelectionChange"
          @sort-change="onSortChange"
        >
          <el-table-column type="selection" width="45" />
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
              <!-- <div style="font-size: 12px; color: #999;" v-if="scope.row.managerCode">编码: {{ scope.row.managerCode }}</div> -->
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
                <el-icon v-if="scope.row.phoneNumberConfirmed" color="#67C23A" title="已验证" style="margin-left: 5px;">
                  <CircleCheck />
                </el-icon>
                <el-icon v-else title="未验证" style="margin-left: 5px;">
                  <CircleClose />
                </el-icon>
              </div>
              <div v-if="scope.row.email" class="contact-info-row">
                <el-icon><Message /></el-icon> {{ scope.row.email }}
                <el-icon v-if="scope.row.emailConfirmed" color="#67C23A" title="已验证" style="margin-left: 5px;">
                  <CircleCheck />
                </el-icon>
                <el-icon v-else title="未验证" style="margin-left: 5px;">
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
              <el-button size="small" icon="Edit" title="编辑" @click="$common.linkUrl(`/identity/user/edit/${scope.row.id}`)" />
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
        </el-table>
      </el-card>

      <Pager
        :page-index="p.pageIndex"
        :page-size="p.pageSize"
        :total-count="p.totalCount"
        @update:page-size="val => handleSizeChange(val)"
        @update:page-index="val => handleCurrentChange(val)"
      />
    </div>

    <!-- 导入对话框 -->
    <ImportDialog
      v-model="datas.importDialogVisible"
      title="导入账号"
      import-url="/api/admin/identity/IdentityUsers/import"
      template-url="/api/admin/identity/IdentityUsers/import/template"
      @success="handleImportSuccess"
    />

    <!-- 批量状态对话框 -->
    <el-dialog v-model="datas.batchStatusDialogVisible" title="批量修改状态" width="400px">
      <el-form label-width="80px">
        <el-form-item label="账户状态">
          <el-radio-group v-model="datas.batchStatus">
            <el-radio-button v-for="opt in statusOptions" :key="opt.value" :label="opt.value">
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
  </div>
</template>

<style scoped>
.user-info-row {
  display: flex;
  align-items: center;
  line-height: 1; /* 关键：干掉 el-table 的 line-height 干扰 */
}

/* el-table / el-icon 必须 deep */
:deep(.user-info-row .el-icon) {
  display: flex;
  align-items: center;
  font-size: 16px;
  margin-right: 5px;
}

:deep(.user-info-row .el-tag) {
  display: flex;
  align-items: center;
}
</style>
