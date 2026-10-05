<script setup>
import { ElMessage, ElMessageBox } from 'element-plus'
import { onMounted, reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { IdentityUserApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import UploadImage from '@/components/upload/UploadImage.vue'
import { useUserStore } from '@/stores/user.js'

const identityUserApi = createApi(IdentityUserApi)
const userStore = useUserStore()

const formRef = ref(null)
const saving = ref(false)
const logLoading = ref(false)

// 个人资料（服务端按当前登录用户返回，禁止传 userId）
const profile = reactive({
  id: 0,
  userCode: '',
  userName: '',
  realName: '',
  avatar: '',
  email: '',
  phone: '',
})

// 最近登录记录
const recentLogs = ref([])

const rules = {
  realName: [{ max: 30, message: '姓名最多 30 位字符', trigger: 'blur' }],
}

// 加载个人资料
async function loadProfile() {
  const res = await identityUserApi.apiAdminIdentityAccountProfileGet()
  Object.assign(profile, res.data || {})
}

// 加载最近登录（个人中心展示最近 N 次）
async function loadRecentLogs() {
  logLoading.value = true
  try {
    const res = await identityUserApi.apiAdminIdentityAccountLoginLogsGet(10)
    recentLogs.value = res.data || []
  }
  catch (e) {
    recentLogs.value = []
  }
  finally {
    logLoading.value = false
  }
}

// 保存资料（仅姓名与头像）
async function saveProfile() {
  await formRef.value.validate().catch(() => false)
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
  catch (e) {
    // 错误提示由 http.js 统一处理
  }
  finally {
    saving.value = false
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
  catch (e) {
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
    <el-card shadow="never" class="mb">
      <template #header>
        <span>基本资料</span>
      </template>
      <el-form ref="formRef" :model="profile" :rules="rules" label-width="90px" class="profile-form">
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label="用户名">
              <el-input v-model="profile.userName" disabled />
            </el-form-item>
            <el-form-item label="用户编码">
              <el-input v-model="profile.userCode" disabled />
            </el-form-item>
            <el-form-item label="姓名" prop="realName">
              <el-input v-model="profile.realName" placeholder="请输入姓名" maxlength="30" />
            </el-form-item>
            <el-form-item label="邮箱">
              <el-input v-model="profile.email" disabled placeholder="未绑定" />
            </el-form-item>
            <el-form-item label="手机号">
              <el-input v-model="profile.phone" disabled placeholder="未绑定" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="头像">
              <UploadImage v-model="profile.avatar" action="/api/admin/system/uploads" />
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-button type="primary" :loading="saving" @click="saveProfile">
            保存资料
          </el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card shadow="never" class="mb">
      <template #header>
        <span>最近登录</span>
      </template>
      <el-table v-loading="logLoading" :data="recentLogs" size="small" empty-text="暂无登录记录">
        <el-table-column prop="loginTime" label="登录时间" width="180" />
        <el-table-column prop="ip" label="IP" width="150" />
        <el-table-column prop="userAgent" label="登录设备" min-width="200" show-overflow-tooltip />
        <el-table-column label="结果" width="90" align="center">
          <template #default="scope">
            <el-tag v-if="scope.row.isSuccess" size="small" type="success" effect="plain">
              成功
            </el-tag>
            <el-tag v-else size="small" type="danger" effect="plain">
              失败
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="failReason" label="失败原因" min-width="140" show-overflow-tooltip />
      </el-table>
    </el-card>

    <el-card shadow="never">
      <template #header>
        <span>账号注销</span>
      </template>
      <el-alert
        :closable="false"
        type="warning"
        show-icon
        class="mb10"
        title="注销为不可逆操作：账号将被停用、无法再登录，请谨慎操作。"
      />
      <el-button type="danger" plain @click="openCancel">
        注销当前账号
      </el-button>
    </el-card>

    <el-dialog v-model="cancelVisible" title="注销账号" width="460px">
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
.mb {
  margin-bottom: var(--app-margin);
}

.mb10 {
  margin-bottom: 16px;
}

.profile-form {
  max-width: 900px;
}
</style>
