<script setup>
// 获取当前站点信息
const siteConfig = await useSite('site')
// 页面SEO设置
useSeoMeta({
  title: `修改密码 - ${siteConfig.seoKeyword}`,
  ogTitle: siteConfig.seoKeyword,
  description: siteConfig.seoDescription,
  ogDescription: siteConfig.seoDescription,
})
// Ref对象
const editFormRef = ref(null)
// 自定义表单验证，必须放在datas之前
function validatePass(rule, value, callback) {
  if (value == null || value == '') {
    callback(new Error('请输入确认密码'))
  }
  // eslint-disable-next-line ts/no-use-before-define
  else if (value !== datas.model.newPassword) {
    callback(new Error('两次输入密码不一致'))
  }
  else {
    callback()
  }
}
// 定义页面属性
const datas = reactive({
  btnLoading: false,
  model: {
    password: null,
    newPassword: null,
    confirmPassword: null,
  },
  rules: {
    password: [
      { required: true, message: '请输入当前登录密码', trigger: 'blur' },
      { min: 6, max: 128, message: '密码长度在至少6位', trigger: 'blur' },
      { pattern: /^(?!\d+$)(?![a-z]+$)[0-9A-Z]{6,20}$/i, message: '必须英文字母数字组合', trigger: 'blur' },
    ],
    newPassword: [
      { required: true, message: '请输入新密码', trigger: 'blur' },
      { min: 6, max: 128, message: '密码长度在至少6位', trigger: 'blur' },
      { pattern: /^(?!\d+$)(?![a-z]+$)[0-9A-Z]{6,20}$/i, message: '必须英文字母数字组合', trigger: 'blur' },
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
      useHttp({
        method: 'put',
        url: `/account/member/password`,
        data: datas.model,
        successMsg: '密码修改成功',
        beforeSend() {
          datas.btnLoading = true
        },
        success(res) {
          editFormRef.value.form.resetFields()
        },
        complete() {
          datas.btnLoading = false
        },
      })
    }
  })
}
</script>

<template>
  <page-container :breadcrumbs="['会员中心', '修改密码']">
    <common-form-box ref="editFormRef" v-model="datas.model" :rules="datas.rules" active-name="info">
      <el-tab-pane label="修改密码" name="info">
        <el-row :gutter="40">
          <el-col :xs="24" :sm="24" :md="24">
            <el-form-item prop="password" label="当前密码">
              <el-input v-model="datas.model.password" show-password placeholder="必填，最少6位英文字母" />
            </el-form-item>
          </el-col>

          <el-col :xs="24" :sm="24" :md="24">
            <el-form-item prop="newPassword" label="新 密 码">
              <el-input v-model="datas.model.newPassword" show-password placeholder="必填，最少6位英文字母" />
            </el-form-item>
          </el-col>

          <el-col :xs="24" :sm="24" :md="24">
            <el-form-item prop="confirmPassword" label="确认密码">
              <el-input v-model="datas.model.confirmPassword" show-password placeholder="必填，最少6位英文字母" />
            </el-form-item>
          </el-col>

          <el-col :span="24">
            <el-form-item label-width="0">
              <div style="display: flex; justify-content: center; width: 100%; margin-top: 20px;">
                <el-button type="primary" :loading="datas.btnLoading" @click="submitForm">
                  确认修改
                </el-button>
                <el-button @click="common.back(-1)">
                  返回上一页
                </el-button>
              </div>
            </el-form-item>
          </el-col>
        </el-row>
      </el-tab-pane>
    </common-form-box>
  </page-container>
</template>
