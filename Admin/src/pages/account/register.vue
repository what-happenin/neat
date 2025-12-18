<template>
  <div class="account-body">
    <div class="bg-blur"></div>
    <div class="box">
      <el-card>
        <div class="title">账号注册</div>
        <el-form ref="formRef" :model="model" :rules="rules" @submit.native.prevent autocomplete="off">
          <el-form-item prop="userName">
            <el-input v-model="model.userName" placeholder="请输入用户名" prefix-icon="User" autocomplete="off" />
          </el-form-item>
          <el-form-item prop="password">
            <el-input v-model="model.password" show-password type="password" placeholder="请设置密码（至少8位，含大小写、数字和符号）" prefix-icon="Lock" autocomplete="new-password" />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" :loading="loading" @click="onSubmit">注 册</el-button>
          </el-form-item>
        </el-form>
        <div class="helper-links">
          <router-link to="/account/login">已有账号？去登录</router-link>
        </div>
      </el-card>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, getCurrentInstance } from 'vue'
const { proxy } = getCurrentInstance()
const formRef = ref(null)
const loading = ref(false)
const model = reactive({ userName: '', password: '' })
const passwordComplexity = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$/
const rules = {
  userName: [
    { required: true, message: '请输入用户名', trigger: 'blur' },
    { min: 3, max: 20, message: '长度在 3 到 20 个字符', trigger: 'blur' }
  ],
  password: [
    { required: true, message: '请输入密码', trigger: 'blur' },
    { validator: (rule, val, cb) => { if (!val || passwordComplexity.test(val)) return cb(); cb(new Error('密码需包含大写、小写、数字和符号，且长度≥8')) }, trigger: 'blur' }
  ]
}
const onSubmit = () => {
  if (!formRef.value) return
  formRef.value.validate((valid) => {
    if (!valid) return
    loading.value = true
    proxy.$api.request({
      method: 'post',
      url: '/account/manager/register',
      data: { userName: model.userName, password: model.password },
      success(){ proxy.$message.success('注册成功，请登录'); proxy.$router.push('/account/login') },
      complete(){ loading.value = false }
    })
  })
}
</script>

<style lang="scss" scoped>
@use '../../styles/modules/account.scss' as *;
</style>