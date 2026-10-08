<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import { ElMessage } from 'element-plus'
import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { createAuthApi } from '@/api/client-factory'
import { AuthorizeApi } from '@/api/generated/auth'
import { Validators } from '@/utils/validate'

const router = useRouter()
// 公开注册走 auth 分组（原 /api/admin/identity/account/register 已废弃）
const authApi = createAuthApi(AuthorizeApi)
const formRef = ref<FormInstance>()
const loading = ref(false)
const model = reactive({ userName: '', password: '' })
const rules = {
  userName: [
    { required: true, message: '请输入用户名', trigger: 'blur' },
    { min: 3, max: 20, message: '长度在 3 到 20 个字符', trigger: 'blur' },
  ],
  password: [
    { required: true, message: '请输入密码', trigger: 'blur' },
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
    await authApi.apiAuthV1AuthRegisterPost({ userName: model.userName, password: model.password })
    ElMessage.success('注册成功，请登录（若开启注册审核，需审核通过后方可登录）')
    router.push('/account/login')
  }
  catch (e) {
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
          账号注册
        </div>
        <el-form ref="formRef" :model="model" :rules="rules" autocomplete="off" @submit.prevent>
          <el-form-item prop="userName">
            <el-input v-model="model.userName" placeholder="请输入用户名" prefix-icon="User" autocomplete="off" />
          </el-form-item>
          <el-form-item prop="password">
            <el-input
              v-model="model.password"
              show-password
              type="password"
              placeholder="请设置密码（至少8位，含字母和数字）"
              prefix-icon="Lock"
              autocomplete="new-password"
            />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" :loading="loading" @click="onSubmit">
              注 册
            </el-button>
          </el-form-item>
        </el-form>
        <div class="helper-links">
          <router-link to="/account/login">
            已有账号？去登录
          </router-link>
        </div>
      </el-card>
    </div>
  </div>
</template>

<style lang="scss" scoped>
</style>
