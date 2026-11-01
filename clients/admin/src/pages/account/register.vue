<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import { ElMessage } from 'element-plus'
import { reactive, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { createAuthApi } from '@/api/client-factory'
import { AuthorizeApi } from '@/api/generated/auth'
import Footer from '@/components/common/Footer.vue'
import { useUserStore } from '@/stores/user'
import { Validators } from '@/utils/validate'

/** 注册返回体：审核关闭时带 tokens（注册即登录），审核开启时仅返回待审核标记 */
interface RegisterResult {
  pendingReview?: boolean
  tokens?: {
    accessToken?: string | null
    refreshToken?: string | null
    forceChangePassword?: boolean
  } | null
}

const router = useRouter()
const userStore = useUserStore()
const { t } = useI18n()
// 公开注册走 auth 分组（原 /api/admin/identity/account/register 已废弃）
const authApi = createAuthApi(AuthorizeApi)
const formRef = ref<FormInstance>()
const loading = ref(false)
const model = reactive({ userName: '', password: '' })
const rules = {
  userName: [
    { required: true, message: t('account.auth.registerValidateUserNameRequired'), trigger: 'blur' },
    { min: 3, max: 20, message: t('account.auth.registerValidateUserNameLength'), trigger: 'blur' },
  ],
  password: [
    { required: true, message: t('account.auth.registerValidatePasswordRequired'), trigger: 'blur' },
    // 复杂度以后端配置为准（IdentitySettings:Password:ComplexityLevel，默认 MEDIUM），前端按同档预校验
    Validators.passwordMedium,
  ],
}

async function onSubmit() {
  if (!formRef.value)
    return
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid)
    return
  loading.value = true
  try {
    // 注册开关/保留关键字/同 IP 间隔/审核均以后端校验为准，失败消息由 http.js 统一提示
    const res = await authApi.apiAuthV1AuthRegisterPost({ userName: model.userName, password: model.password })
    const data = (res.data as unknown as RegisterResult | undefined) || {}
    const tokens = data.tokens

    // 审核关闭：后端已签发令牌 → 直接进系统（store 内部会处理"需改密则跳改密页"）
    if (tokens?.accessToken) {
      ElMessage.success(t('account.auth.registerSuccessAutoLogin'))
      userStore.login({
        accessToken: tokens.accessToken,
        refreshToken: tokens.refreshToken,
        forceChangePassword: tokens.forceChangePassword,
      })
      return
    }

    // 审核开启：账号待审核，不带令牌；跳登录页并预填用户名
    ElMessage.success(t('account.auth.registerPending'))
    router.push({ path: '/account/login', query: { userName: model.userName } })
  }
  catch {
    // 错误提示已由 http.js 统一处理
  }
  finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="account-body">
    <div class="bg-blur" />
    <div class="box">
      <el-card>
        <div class="title">
          {{ $t('account.auth.registerTitle') }}
        </div>
        <el-form ref="formRef" :model="model" :rules="rules" autocomplete="off" @submit.prevent>
          <el-form-item prop="userName">
            <el-input v-model="model.userName" :placeholder="$t('account.auth.registerUserNamePlaceholder')" prefix-icon="User" autocomplete="off" />
          </el-form-item>
          <el-form-item prop="password">
            <el-input
              v-model="model.password"
              show-password
              type="password"
              :placeholder="$t('account.auth.registerPasswordPlaceholder')"
              prefix-icon="Lock"
              autocomplete="new-password"
            />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" :loading="loading" @click="onSubmit">
              {{ $t('account.auth.registerSubmit') }}
            </el-button>
          </el-form-item>
        </el-form>
        <div class="helper-links">
          <router-link to="/account/login">
            {{ $t('account.auth.registerGoLogin') }}
          </router-link>
        </div>
      </el-card>
    </div>
    <!-- 页面底部备案信息（共享组件：公安部 logo + ICP 文字；位于 .box 外，锚定 .account-body 底部铺底） -->
    <div class="account-footer">
      <Footer />
    </div>
  </div>
</template>

<style lang="scss" scoped>
</style>
