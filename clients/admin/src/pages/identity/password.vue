<script setup>
import { ElMessage } from 'element-plus'
import { reactive, ref } from 'vue'
import { createApi } from '@/api/client-factory'
import { IdentityUserApi } from '@/api/generated/system'
import PageContainer from '@/components/layout/PageContainer.vue'
import PageForm from '@/components/layout/PageForm.vue'
import { useUserStore } from '@/stores/user'
import { Validators } from '@/utils/shared'

const identityUserApi = createApi(IdentityUserApi)
const userStore = useUserStore()
// Ref对象
const editFormRef = ref(null)

const model = reactive({
  password: null,
  newPassword: null,
  confirmPassword: null,
})

// 自定义表单验证，必须放在datas之前
function validatePass(rule, value, callback) {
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
// 定义页面属性
const datas = reactive({
  loading: false,
  model,
  rules: {
    password: [
      { required: true, message: '请输入当前登录密码', trigger: 'blur' },
      { min: 6, max: 128, message: '密码长度在至少6位', trigger: 'blur' },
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

// 提交表单
function submitForm() {
  // 调用组件验证表单
  editFormRef.value.validate(async (valid) => {
    if (!valid)
      return
    datas.loading = true
    try {
      await identityUserApi.apiAdminIdentityAccountPasswordPut({
        password: datas.model.password,
        newPassword: datas.model.newPassword,
        confirmPassword: datas.model.confirmPassword,
      })
      ElMessage.success('修改密码成功，请使用新密码重新登录')
      // 后端改密后会写踢出时间戳使旧令牌失效，前端配合登出
      userStore.logout()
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
  <PageContainer :breadcrumbs="[{ title: '账户管理' }, { title: '修改密码' }]">
    <PageForm title="修改密码">
      <el-form
        ref="editFormRef"
        :model="datas.model"
        :rules="datas.rules"
        label-width="120px"
        @submit.prevent
      >
        <el-form-item prop="password" label="当前密码">
          <el-input v-model="datas.model.password" show-password placeholder="必填，至少8位含字母和数字" />
        </el-form-item>
        <el-form-item prop="newPassword" label="新 密 码">
          <el-input v-model="datas.model.newPassword" show-password placeholder="必填，至少8位含字母和数字" />
        </el-form-item>
        <el-form-item prop="confirmPassword" label="确认密码">
          <el-input v-model="datas.model.confirmPassword" show-password placeholder="必填，至少8位含字母和数字" />
        </el-form-item>
      </el-form>

      <template #footer>
        <el-button type="primary" :loading="datas.loading" @click="submitForm">
          确认保存
        </el-button>
        <el-button plain @click="$common.back()">
          返回上一页
        </el-button>
      </template>
    </PageForm>
  </PageContainer>
</template>
