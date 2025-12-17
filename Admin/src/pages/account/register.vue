<template>
  <div class="account-body">
    <div class="bg-blur"></div>
    <div class="box">
      <el-card>
        <div class="title">教师账号注册</div>
        <el-form ref="formRef" :model="model" :rules="rules" @submit.native.prevent>
          <el-form-item prop="userName">
            <el-input v-model="model.userName" placeholder="请输入用户名" prefix-icon="User" />
          </el-form-item>
          <el-form-item prop="password">
            <el-input v-model="model.password" type="password" placeholder="请设置密码（至少8位，含大小写、数字和符号）" prefix-icon="Lock" />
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
const model = reactive({
  userName: '',
  password: ''
})

// 与服务端一致的密码复杂度校验
const passwordComplexity = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$/

const rules = {
  userName: [
    { required: true, message: '请输入用户名', trigger: 'blur' },
    { min: 3, max: 20, message: '长度在 3 到 20 个字符', trigger: 'blur' }
  ],
  password: [
    { required: true, message: '请输入密码', trigger: 'blur' },
    { validator: (rule, val, cb) => {
        if (!val || passwordComplexity.test(val)) return cb()
        cb(new Error('密码需包含大写、小写、数字和符号，且长度≥8'))
      }, trigger: 'blur' }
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
      success(res){
        proxy.$message.success('注册成功，请登录')
        proxy.$router.push('/account/login')
      },
      complete(){ loading.value = false }
    })
  })
}
</script>

<style lang="scss" scoped>
.account-body{min-height:100vh;background:linear-gradient(135deg,#0e73dc 0%,#0f78e5 60%,#0a58b5 100%);display:flex;align-items:center;justify-content:center;position:relative;text-align:center;overflow:hidden;}
.bg-blur{position:absolute;left:10%;top:18%;width:360px;height:360px;border-radius:50%;filter:blur(140px);opacity:.5;background:#fff;}
.box{width:420px;max-width:92vw;opacity:.98;}
.title{margin:-20px -20px 20px;height:56px;line-height:56px;color:#136fbe;font-size:20px;font-weight:600;letter-spacing:.5px;text-shadow:0 1px #fff;background:#f8fbff;box-shadow:0 1px 4px rgba(0,0,0,.06),0 0 60px rgba(0,0,0,.01) inset;border-bottom:1px solid #eef3f9;}
.helper-links{display:flex;justify-content:flex-end;margin-top:10px;font-size:13px;}
</style>

