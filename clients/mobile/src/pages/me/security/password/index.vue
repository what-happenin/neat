<script lang="ts" setup>
// 修改密码 · 独立子页（从账号安全拆分，渐进披露）：表单可填不落库
definePage({
  style: {
    navigationBarTitleText: '修改密码',
  },
})

const pwdForm = ref({
  oldPassword: '',
  newPassword: '',
  confirmPassword: '',
})

function handleSubmit() {
  if (!pwdForm.value.oldPassword.trim()) {
    uni.showToast({ title: '请输入原密码', icon: 'none' })
    return
  }
  if (!pwdForm.value.newPassword.trim()) {
    uni.showToast({ title: '请输入新密码', icon: 'none' })
    return
  }
  if (pwdForm.value.newPassword.length < 6) {
    uni.showToast({ title: '新密码长度至少 6 位', icon: 'none' })
    return
  }
  if (pwdForm.value.newPassword !== pwdForm.value.confirmPassword) {
    uni.showToast({ title: '两次输入的新密码不一致', icon: 'none' })
    return
  }
  pwdForm.value = { oldPassword: '', newPassword: '', confirmPassword: '' }
  uni.showToast({ title: '密码已修改', icon: 'success' })
  setTimeout(() => {
    uni.navigateBack()
  }, 500)
}
</script>

<template>
  <view class="pwd-page">
    <view class="pwd-group">
      <view class="pwd-field">
        <view class="pwd-label">
          原密码
        </view>
        <wd-input
          v-model="pwdForm.oldPassword"
          placeholder="请输入原密码"
          show-password
          clearable
        />
      </view>

      <view class="pwd-field">
        <view class="pwd-label">
          新密码
        </view>
        <wd-input
          v-model="pwdForm.newPassword"
          placeholder="至少 6 位"
          show-password
          clearable
        />
      </view>

      <view class="pwd-field">
        <view class="pwd-label">
          确认新密码
        </view>
        <wd-input
          v-model="pwdForm.confirmPassword"
          placeholder="请再次输入新密码"
          show-password
          clearable
        />
      </view>
    </view>

    <view class="pwd-rule">
      新密码需至少 6 位，建议同时包含字母与数字
    </view>

    <wd-button
      class="pwd-submit"
      round block
      type="primary"
      size="large"
      @click="handleSubmit"
    >
      确认修改
    </wd-button>
  </view>
</template>

<style lang="scss" scoped>
.pwd-page {
  min-height: 100%;
  padding: 24rpx;
  background-color: var(--t-bg-page, #f7f8fa);
}

.pwd-group {
  border-radius: 24rpx;
  padding: 32rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));

  .pwd-field {
    margin-bottom: 28rpx;

    &:last-child {
      margin-bottom: 0;
    }
  }

  .pwd-label {
    margin-bottom: 12rpx;
    font-size: 26rpx;
    color: var(--t-text-main, #333);
  }
}

.pwd-rule {
  margin-top: 24rpx;
  font-size: 22rpx;
  color: var(--t-text-aux, #999);
  text-align: center;
}

.pwd-submit {
  margin-top: 48rpx;
}
</style>
