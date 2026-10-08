<script setup lang="ts">
import type { FormInstance } from 'element-plus'
import { ElMessage } from 'element-plus'
import { reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { IdentityUserApi } from '@/api/generated/system'
import { Validators } from '@/utils/validate'
import { useUserStore } from '../../stores/user'

/** 异步验证器回调（与 element-plus / async-validator 兼容） */
type ValidateCallback = (error?: string | Error) => void

/** 改密表单模型 */
interface PasswordModel {
  password: string | null
  newPassword: string | null
  confirmPassword: string | null
}

const identityUserApi = createApi(IdentityUserApi)
const userStore = useUserStore()
const editFormRef = ref<FormInstance>()

const model = reactive<PasswordModel>({
  password: null,
  newPassword: null,
  confirmPassword: null,
})

// 自定义表单验证，必须放在datas之前
function validatePass(_rule: unknown, value: unknown, callback: ValidateCallback) {
  if (!value) {
    callback(new Error('请输入确认密码'))
  }
  else if (value !== model.newPassword) {
    callback(new Error('两次输入密码不一致'))
  }
  else {
    callback()
  }
}

const datas = reactive({
  loading: false,
  model,
  rules: {
    password: [
      { required: true, message: '请输入当前登录密码', trigger: 'blur' },
      { min: 6, max: 128, message: '密码长度至少6位', trigger: 'blur' },
    ],
    newPassword: [
      { required: true, message: '请输入新密码', trigger: 'blur' },
      Validators.passwordMedium,
    ],
    confirmPassword: [
      { required: true, validator: validatePass, trigger: 'blur' },
    ],
  },
})

function logout() {
  userStore.logout()
}

function submitForm() {
  // setup 阶段组件实例必然存在，断言仅为通过类型检查，运行期不变
  editFormRef.value!.validate(async (valid) => {
    if (!valid)
      return
    datas.loading = true
    try {
      await identityUserApi.apiAdminIdentityAccountPasswordPut({
        // PasswordDto 三个字段为必填 string，运行期进入提交前已完成表单必填校验，断言不改运行期值
        password: datas.model.password as string,
        newPassword: datas.model.newPassword as string,
        confirmPassword: datas.model.confirmPassword as string,
      })
      ElMessage.success('修改密码成功，请使用新密码登录')
      // 修改成功后后端强制下线（踢出时间戳），前端配合执行登出
      logout()
    }
    catch (e) {
      // 错误提示由 http.js 统一处理
    }
    finally {
      datas.loading = false
    }
  })
}
</script>

<template>
  <div class="account-body">
    <div class="bg-blur" />
    <div class="box">
      <el-card class="login-card">
        <div class="title">
          强制修改密码
        </div>
        <el-alert
          :closable="false"
          type="warning"
          show-icon
          class="mb10"
          title="为了您的账号安全，首次登录或被管理员重置后，必须修改初始密码。"
        />
        <el-form ref="editFormRef" :model="datas.model" :rules="datas.rules" @submit.prevent>
          <el-form-item prop="password">
            <el-input v-model="datas.model.password" type="password" show-password placeholder="当前密码" prefix-icon="Lock" />
          </el-form-item>
          <el-form-item prop="newPassword">
            <el-input v-model="datas.model.newPassword" type="password" show-password placeholder="新密码（至少8位，含字母和数字）" prefix-icon="Lock" />
          </el-form-item>
          <el-form-item prop="confirmPassword">
            <el-input v-model="datas.model.confirmPassword" type="password" show-password placeholder="确认新密码" prefix-icon="Lock" />
          </el-form-item>
          <el-form-item>
            <el-button :loading="datas.loading" type="primary" native-type="submit" @click="submitForm">
              确认修改并重新登录
            </el-button>
          </el-form-item>
        </el-form>
        <div class="helper-links">
          <el-button link @click="logout">
            返回登录页
          </el-button>
        </div>
      </el-card>
    </div>
  </div>
</template>

<style lang="scss" scoped>
.mb10 {
    margin-bottom: 20px;
}
</style>
