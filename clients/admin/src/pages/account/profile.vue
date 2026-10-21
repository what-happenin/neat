<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import type { PaginationMeta } from '@/composables/useListHelpers'
import { ElMessage, ElMessageBox } from 'element-plus'
import { onMounted, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { IdentityUserApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import UploadImage from '@/components/upload/UploadImage.vue'
import { useUserStore } from '@/stores/user'
import { Validators } from '@/utils/validate'

/** 个人资料模型（服务端按当前登录用户返回，禁止传 userId） */
interface ProfileModel {
  id: number
  userCode: string
  userName: string
  realName: string
  avatar: string
  email: string
  phone: string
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

/** 修改密码表单模型 */
interface PasswordModel {
  password: string | null
  newPassword: string | null
  confirmPassword: string | null
}

// 修改密码表单模型实例（声明在 validateConfirm 之前，避免 use-before-define）
const pwdModel = reactive<PasswordModel>({
  password: null,
  newPassword: null,
  confirmPassword: null,
})

/**
 * 确认密码校验器（async-validator 兼容签名）
 * 校验两次输入的新密码是否一致
 */
type ValidateCallback = (error?: string | Error) => void
function validateConfirm(_rule: unknown, value: unknown, callback: ValidateCallback) {
  if (!value) {
    callback(new Error('请输入确认密码'))
  }
  else if (value !== pwdModel.newPassword) {
    callback(new Error('两次输入密码不一致'))
  }
  else {
    callback()
  }
}

const identityUserApi = createApi(IdentityUserApi)
const userStore = useUserStore()

const formRef = ref<FormInstance>()
const saving = ref(false)

// 修改密码
const pwdFormRef = ref<FormInstance>()
const pwdSaving = ref(false)
const pwdRules = {
  password: [
    { required: true, message: '请输入当前登录密码', trigger: 'blur' },
    { min: 6, max: 128, message: '密码长度至少 6 位', trigger: 'blur' },
  ],
  newPassword: [
    { required: true, message: '请输入新密码', trigger: 'blur' },
    Validators.passwordMedium,
  ],
  confirmPassword: [
    { required: true, validator: validateConfirm, trigger: 'blur' },
  ],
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
})

const rules = {
  realName: [{ max: 30, message: '姓名最多 30 位字符', trigger: 'blur' }],
}

// 最近登录（分页）
const logLoading = ref(false)
const recentLogs = ref<LoginLogRow[]>([])
const logPage = reactive({ pageIndex: 1, pageSize: 10, total: 0 })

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
  // setup 阶段组件实例必然存在，断言仅为通过类型检查，运行期不变
  await formRef.value!.validate().catch(() => false)
  saving.value = true
  try {
    // 安全红线：入参仅 RealName / Avatar，严禁携带 userId
    await identityUserApi.apiAdminIdentityAccountProfilePut({
      realName: profile.realName,
      avatar: profile.avatar || null,
    })
    ElMessage.success('保存成功')
    await loadProfile()
  }
  catch {
    // 错误提示由 http.js 统一处理
  }
  finally {
    saving.value = false
  }
}

// 提交修改密码：成功后后端会写踢出时间戳使旧令牌失效，配合前端登出
async function submitPassword() {
  const valid = await pwdFormRef.value!.validate().catch(() => false)
  if (!valid)
    return
  pwdSaving.value = true
  try {
    await identityUserApi.apiAdminIdentityAccountPasswordPut({
      // PasswordDto 三个字段为必填 string，运行期进入提交前已完成表单必填校验，断言不改运行期值
      password: pwdModel.password as string,
      newPassword: pwdModel.newPassword as string,
      confirmPassword: pwdModel.confirmPassword as string,
    })
    ElMessage.success('修改密码成功，请使用新密码重新登录')
    userStore.logout()
  }
  catch {
    // 错误提示由 http.js 统一处理
  }
  finally {
    pwdSaving.value = false
  }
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
    '注销后账号将被停用且无法再登录，历史数据按合规要求保留。确认注销当前账号吗？',
    '注销账号',
    { confirmButtonText: '确认注销', cancelButtonText: '取消', type: 'warning' },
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
    ElMessage.success('账号已注销，即将退出登录')
    userStore.logout()
  }
  catch {
    // 错误提示由 http.js 统一处理
  }
  finally {
    canceling.value = false
  }
}

onMounted(() => {
  loadProfile()
  loadRecentLogs()
})
</script>

<template>
  <PageContainer :breadcrumbs="[{ title: '账户管理' }, { title: '个人资料' }]">
    <!-- 基本资料 -->
    <el-card shadow="never" class="card">
      <template #header>
        <span class="card-title">基本资料</span>
      </template>

      <div class="profile-head">
        <UploadImage v-model="profile.avatar" action="/api/admin/system/uploads" :boxwh="96" />
        <div class="profile-head__meta">
          <div class="profile-head__name">
            {{ profile.realName || profile.userName || '未命名' }}
          </div>
          <div class="profile-head__sub">
            <el-tag size="small" effect="plain">
              {{ profile.userName }}
            </el-tag>
            <span v-if="profile.userCode" class="profile-head__code">{{ profile.userCode }}</span>
          </div>
        </div>
      </div>

      <el-form ref="formRef" :model="profile" :rules="rules" label-width="76px" class="profile-form">
        <el-row :gutter="24">
          <el-col :xs="24" :md="12">
            <el-form-item label="姓名" prop="realName">
              <el-input v-model="profile.realName" placeholder="请输入姓名" maxlength="30" clearable />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :md="12">
            <el-form-item label="邮箱">
              <el-input v-model="profile.email" disabled placeholder="未绑定" />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :md="12">
            <el-form-item label="手机号">
              <el-input v-model="profile.phone" disabled placeholder="未绑定" />
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-button type="primary" :loading="saving" @click="saveProfile">
            保存资料
          </el-button>
        </el-form-item>
      </el-form>

      <!-- 修改密码（原独立页面 /identity/password 入口，现并入基本资料） -->
      <el-divider content-position="left">
        修改密码
      </el-divider>
      <el-form ref="pwdFormRef" :model="pwdModel" :rules="pwdRules" label-width="76px" class="profile-form pwd-form">
        <el-row :gutter="24">
          <el-col :xs="24" :md="12">
            <el-form-item label="当前密码" prop="password">
              <el-input v-model="pwdModel.password" type="password" show-password placeholder="请输入当前登录密码" />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :md="12">
            <el-form-item label="新密码" prop="newPassword">
              <el-input v-model="pwdModel.newPassword" type="password" show-password placeholder="至少 8 位含字母和数字" />
            </el-form-item>
          </el-col>
          <el-col :xs="24" :md="12">
            <el-form-item label="确认密码" prop="confirmPassword">
              <el-input v-model="pwdModel.confirmPassword" type="password" show-password placeholder="再次输入新密码" />
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-button type="primary" :loading="pwdSaving" @click="submitPassword">
            确认修改
          </el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- 最近登录 -->
    <el-card shadow="never" class="card">
      <template #header>
        <span class="card-title">最近登录</span>
      </template>
      <el-table v-loading="logLoading" :data="recentLogs" size="default" empty-text="暂无登录记录">
        <el-table-column type="index" label="#" width="56" align="center" />
        <el-table-column prop="loginTime" label="登录时间" min-width="170" />
        <el-table-column prop="ip" label="IP" width="140" />
        <el-table-column prop="browser" label="浏览器" width="130" align="center">
          <template #default="scope">
            {{ scope.row.browser || '-' }}
          </template>
        </el-table-column>
        <el-table-column prop="operatingSystem" label="操作系统" width="120" align="center">
          <template #default="scope">
            {{ scope.row.operatingSystem || '-' }}
          </template>
        </el-table-column>
        <el-table-column label="结果" width="90" align="center">
          <template #default="scope">
            <el-tag v-if="scope.row.isSuccess" size="small" type="success" effect="light">
              成功
            </el-tag>
            <el-tag v-else size="small" type="danger" effect="light">
              失败
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="failReason" label="失败原因" min-width="140" show-overflow-tooltip />
      </el-table>

      <div class="pager">
        <el-pagination
          v-model:current-page="logPage.pageIndex"
          v-model:page-size="logPage.pageSize"
          :total="logPage.total"
          :page-sizes="[10, 20, 50]"
          layout="total, sizes, prev, pager, next"
          background
          @current-change="loadRecentLogs"
          @size-change="onLogSizeChange"
        />
      </div>
    </el-card>

    <!-- 账号注销（危险操作） -->
    <el-card shadow="never" class="card danger-card">
      <template #header>
        <span class="card-title">账号注销</span>
      </template>
      <div class="danger-body">
        <div class="danger-text">
          <div class="danger-text__title">
            注销当前账号
          </div>
          <div class="danger-text__desc">
            注销为不可逆操作：账号将被停用、无法再登录，请谨慎操作。
          </div>
        </div>
        <el-button type="danger" plain @click="openCancel">
          注销账号
        </el-button>
      </div>
    </el-card>

    <el-dialog v-model="cancelVisible" title="注销账号" width="460px">
      <el-alert
        :closable="false"
        type="warning"
        show-icon
        class="mb10"
        title="注销后账号将立即下线且无法再登录，请确认。"
      />
      <el-form label-width="90px">
        <el-form-item label="登录密码">
          <el-input v-model="cancelForm.password" type="password" show-password placeholder="账号已设密码时必填" />
        </el-form-item>
        <el-form-item label="注销原因">
          <el-input v-model="cancelForm.reason" type="textarea" :rows="3" maxlength="200" placeholder="选填" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="cancelVisible = false">
          取消
        </el-button>
        <el-button type="danger" :loading="canceling" @click="submitCancel">
          确认注销
        </el-button>
      </template>
    </el-dialog>
  </PageContainer>
</template>

<style scoped lang="scss">
.card {
  margin-bottom: var(--app-margin);
}

.card-title {
  font-weight: 600;
}

.profile-head {
  display: flex;
  align-items: center;
  gap: 20px;
  padding-bottom: 20px;
  margin-bottom: 20px;
  border-bottom: 1px solid var(--el-border-color-lighter);

  &__name {
    font-size: 18px;
    font-weight: 600;
    color: var(--el-text-color-primary);
    line-height: 1.4;
  }

  &__sub {
    display: flex;
    align-items: center;
    gap: 8px;
    margin-top: 8px;
    color: var(--el-text-color-secondary);
    font-size: 13px;
  }
}

.profile-form {
  max-width: 820px;
}

/* 修改密码表单：分割线后留出间距，与上方基本资料表单视觉分隔 */
.pwd-form {
  margin-top: 8px;
}

.pager {
  display: flex;
  justify-content: flex-end;
  margin-top: 16px;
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
</style>
