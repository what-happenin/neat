<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import { ElMessage } from 'element-plus'
import { reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { IdentityUserApi } from '@/api/generated/system'
import { useUserStore } from '@/stores/user'
import { Validators } from '@/utils/validate'

/**
 * PasswordForm —— 修改密码表单（个人资料「安全设置」Tab；后续可复用给强制改密 / 忘记密码）
 *
 * 自含校验与提交：内容由 profile.vue 改密段等价迁出，无 props / 无事件。
 * 提交成功后后端会写踢出时间戳使旧令牌失效，配合前端自动登出。
 */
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

// 提交修改密码：成功后后端会写踢出时间戳使旧令牌失效，配合前端登出
async function submitPassword() {
  const valid = await pwdFormRef.value!.validate().catch(() => false)
  if (!valid)
    return
  pwdSaving.value = true
  try {
    await identityUserApi.apiAdminIdentityAccountPasswordPut({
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
</script>

<template>
  <el-form ref="pwdFormRef" :model="pwdModel" :rules="pwdRules" label-width="76px" class="pwd-form">
    <el-row :gutter="24">
      <el-col :xs="24">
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
    <el-form-item class="form-actions">
      <el-button type="primary" :loading="pwdSaving" @click="submitPassword">
        确认修改
      </el-button>
    </el-form-item>
  </el-form>
</template>

<style scoped lang="scss">
// 表单填满右侧卡片（去掉限宽避免右侧留白）
.pwd-form {
  width: 100%;
}

// 操作按钮右对齐
:deep(.form-actions .el-form-item__content) {
  justify-content: flex-end;
}
</style>
