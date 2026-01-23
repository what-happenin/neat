<script setup>
import { getCurrentInstance, reactive, ref } from 'vue'
import FormBox from '../../components/layout/FormBox.vue'
import { useUserStore } from '../../stores/user.js'
import { Validators } from '../../utils/validator.js'

// 获取全局属性
const { proxy } = getCurrentInstance()
const userStore = useUserStore()
// Ref对象
const editFormRef = ref(null)

// 自定义表单验证，必须放在datas之前
function validatePass(rule, value, callback) {
  if (value == null || value == '') {
    callback(new Error('请输入确认密码'))
  }
  else if (value !== datas.model.newPassword) {
    callback(new Error('两次输入密码不一致'))
  }
  else {
    callback()
  }
}
// 定义页面属性
const datas = reactive({
  loading: false,
  model: {
    password: null,
    newPassword: null,
    confirmPassword: null,
  },
  rules: {
    password: [
      { required: true, message: '请输入当前登录密码', trigger: 'blur' },
      { min: 6, max: 128, message: '密码长度在至少6位', trigger: 'blur' },
    ],
    newPassword: [
      { required: true, message: '请输入新密码', trigger: 'blur' },
      Validators.passwordComplexity,
    ],
    confirmPassword: [
      { required: true, validator: validatePass, trigger: 'blur' },
    ],
  },
})

// 提交表单
function submitForm() {
  // 调用组件验证表单
  editFormRef.value.form.validate((valid) => {
    if (valid) {
      proxy.$api.request({
        method: 'put',
        url: '/account/manager/password',
        data: datas.model,
        successMsg: '修改密码已成功',
        beforeSend() {
          datas.loading = true
        },
        success(res) {
          editFormRef.value.form.resetFields()
          // Update store to remove force flag if it exists
          if (userStore.token.forceChangePassword) {
            const newToken = { ...userStore.token, forceChangePassword: false }
            userStore.login(newToken)
          }
        },
        complete() {
          datas.loading = false
        },
      })
    }
  })
}
</script>

<template>
  <div class="mainbody">
    <location-bar :data="[{ title: '账户管理' }, { title: '修改密码' }]" />
    <div class="content-box">
      <FormBox ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="info">
        <el-tab-pane label="修改密码" name="info">
          <div class="tab-content">
            <el-form-item prop="password" label="当前密码">
              <el-input v-model="datas.model.password" show-password placeholder="必填，8位以上含大小写字母数字及符号" />
            </el-form-item>
            <el-form-item prop="newPassword" label="新 密 码">
              <el-input v-model="datas.model.newPassword" show-password placeholder="必填，8位以上含大小写字母数字及符号" />
            </el-form-item>
            <el-form-item prop="confirmPassword" label="确认密码">
              <el-input v-model="datas.model.confirmPassword" show-password placeholder="必填，8位以上含大小写字母数字及符号" />
            </el-form-item>
          </div>
        </el-tab-pane>
      </FormBox>
    </div>

    <div class="footer-box">
      <div class="footer-btn">
        <el-button type="primary" :loading="datas.loading" @click="submitForm">
          确认保存
        </el-button>
        <el-button plain @click="$common.back()">
          返回上一页
        </el-button>
      </div>
    </div>
  </div>
</template>
