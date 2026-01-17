<template>
  <div class="account-body">
    <div class="bg-blur"></div>
    <div class="box">
      <el-card class="login-card">
        <div class="title">强制修改密码</div>
        <el-alert
            :closable="false"
            type="warning"
            show-icon
            class="mb10"
            title="为了您的账号安全，首次登录或被管理员重置后，必须修改初始密码。"
          />
        <el-form ref="editFormRef" :model="datas.model" :rules="datas.rules" @submit.native.prevent>
          <el-form-item prop="password">
            <el-input type="password" show-password v-model="datas.model.password" placeholder="当前密码" prefix-icon="Lock"></el-input>
          </el-form-item>
          <el-form-item prop="newPassword">
            <el-input type="password" show-password v-model="datas.model.newPassword" placeholder="新密码（8位以上含大小写字母数字及符号）" prefix-icon="Lock"></el-input>
          </el-form-item>
          <el-form-item prop="confirmPassword">
            <el-input type="password" show-password v-model="datas.model.confirmPassword" placeholder="确认新密码" prefix-icon="Lock"></el-input>
          </el-form-item>
          <el-form-item>
            <el-button :loading="datas.loading" type="primary" native-type="submit" @click="submitForm">确认修改并重新登录</el-button>
          </el-form-item>
        </el-form>
        <div class="helper-links">
            <el-button link @click="logout">返回登录页</el-button>
        </div>
      </el-card>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, getCurrentInstance } from 'vue'
import { useRouter } from 'vue-router'
import { useUserStore } from '../../stores/userStore.js'
import { Validators } from '../../utils/validator.js'

const { proxy } = getCurrentInstance()
const router = useRouter()
const userStore = useUserStore()
const editFormRef = ref(null)

//自定义表单验证，必须放在datas之前
const validatePass = (rule, value, callback) => {
    if (value == null || value == '') {
        callback(new Error('请输入确认密码'))
    } else if (value !== datas.model.newPassword) {
        callback(new Error("两次输入密码不一致"))
    } else {
        callback()
    }
}

const datas = reactive({
    loading: false,
    model: {
        password: null,
        newPassword: null,
        confirmPassword: null
    },
    rules: {
        password: [
            { required: true, message: '请输入当前登录密码', trigger: 'blur' },
            { min: 6, max: 128, message: '密码长度至少6位', trigger: 'blur' }
        ],
        newPassword: [
            { required: true, message: '请输入新密码', trigger: 'blur' },
            Validators.passwordComplexity
        ],
        confirmPassword: [
            { required: true, validator: validatePass, trigger: 'blur' }
        ]
    }
})

const logout = () => {
    userStore.logout()
}

const submitForm = () => {
    editFormRef.value.validate((valid) => {
        if(valid) {
            proxy.$api.request({
                method: 'put',
                url: '/account/manager/password',
                data: datas.model,
                successMsg: '修改密码成功，请使用新密码登录',
                beforeSend() {
                    datas.loading = true
                },
                success(res) {
                    // 修改成功后，由于后端会强制下线（SecurityStamp更新），前端需配合执行登出
                    logout()
                },
                complete() {
                    datas.loading = false
                }
            })
        }
    })
}
</script>

<style lang="scss" scoped>
@use '../../assets/scss/modules/account.scss' as *;
.mb10 {
    margin-bottom: 20px;
}
</style>