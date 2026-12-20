<script lang="ts" setup>
// 编辑资料 · 原型页：头像卡 + 分组字段 + 必填指示 + 固定底栏保存（T3 改版）
// 数据写回 user store（内存态）；扩展字段经 store 索引签名透传，不对接后端
import type { IUserInfoRes } from '@/api/types/login'
import { reactive, ref } from 'vue'
import UserAvatar from '@/components/UserAvatar.vue'
import { useUserStore } from '@/store/user'

definePage({
  style: {
    navigationBarTitleText: '编辑资料',
  },
})

const userStore = useUserStore()
// pinia 2.0.36 的 $state 在编辑器 tsserver 下会把 state ref 误判为嵌套 ref（vue-tsc 正常），
// 显式断言后作为初始化快照使用；本页无需持续跟踪
const user = userStore.$state.userInfo as unknown as IUserInfoRes

const form = reactive({
  avatar: user.avatar || '',
  nickname: user.nickname || '',
  username: user.username || '',
  gender: (user.gender as string) || '',
  birthday: (user.birthday as string) || '',
  email: (user.email as string) || '',
  phone: (user.phone as string) || '',
  signature: (user.signature as string) || '',
})

function chooseAvatar() {
  uni.chooseImage({
    count: 1,
    success: (res) => {
      const filePath = res.tempFilePaths[0]
      if (filePath) {
        form.avatar = filePath
        uni.showToast({ title: '头像已选择', icon: 'none' })
      }
    },
  })
}

const saving = ref(false)

function handleSave() {
  if (!form.nickname.trim()) {
    uni.showToast({ title: '昵称不能为空', icon: 'none' })
    return
  }
  saving.value = true
  setTimeout(() => {
    userStore.setUserInfo({
      userId: user.userId,
      username: user.username,
      nickname: form.nickname.trim(),
      avatar: form.avatar || user.avatar,
      gender: form.gender,
      birthday: form.birthday,
      email: form.email,
      phone: form.phone,
      signature: form.signature,
    })
    saving.value = false
    uni.showToast({ title: '已保存', icon: 'success' })
    setTimeout(() => {
      uni.navigateBack()
    }, 400)
  }, 600)
}
</script>

<template>
  <view class="profile-page">
    <!-- 头像卡 -->
    <view class="pf-avatar-card">
      <view class="pf-avatar-wrap" @click="chooseAvatar">
        <UserAvatar
          :src="form.avatar"
          :name="form.nickname || form.username"
          :size="120"
          :radius="24"
        />
        <view class="pf-avatar-edit">
          更换头像
        </view>
      </view>
      <view class="pf-avatar-tip">
        点击头像可更换图片
      </view>
    </view>

    <!-- 基本资料 -->
    <view class="pf-group">
      <view class="pf-group-title">
        基本资料
      </view>
      <view class="pf-field">
        <view class="pf-label">
          昵称<text class="pf-required">*</text>
        </view>
        <wd-input
          v-model="form.nickname"
          placeholder="请输入昵称"
          clearable
        />
      </view>

      <view class="pf-field">
        <view class="pf-label">
          用户名
        </view>
        <wd-input
          v-model="form.username"
          placeholder="登录账号"
          disabled
        />
      </view>

      <view class="pf-field">
        <view class="pf-label">
          性别
        </view>
        <wd-radio-group
          v-model="form.gender"
          direction="horizontal"
        >
          <wd-radio value="male">
            男
          </wd-radio>
          <wd-radio value="female">
            女
          </wd-radio>
          <wd-radio value="secret">
            保密
          </wd-radio>
        </wd-radio-group>
      </view>
    </view>

    <!-- 联系方式 -->
    <view class="pf-group">
      <view class="pf-group-title">
        联系方式
      </view>
      <view class="pf-field">
        <view class="pf-label">
          生日
        </view>
        <wd-input
          v-model="form.birthday"
          placeholder="如 1995-06-15"
          clearable
        />
      </view>

      <view class="pf-field">
        <view class="pf-label">
          邮箱
        </view>
        <wd-input
          v-model="form.email"
          placeholder="用于接收通知"
          clearable
        />
      </view>

      <view class="pf-field">
        <view class="pf-label">
          手机号
        </view>
        <wd-input
          v-model="form.phone"
          type="number"
          placeholder="登录/找回密码使用"
          maxlength="11"
          clearable
        />
      </view>
    </view>

    <!-- 个性签名 -->
    <view class="pf-group">
      <view class="pf-group-title">
        个性签名
      </view>
      <wd-textarea
        v-model="form.signature"
        placeholder="一句话介绍自己（可选）"
        :maxlength="60"
        show-word-limit
      />
    </view>

    <!-- 固定底栏保存 -->
    <view class="pf-footer">
      <wd-button
        round block
        type="primary"
        size="large"
        :loading="saving"
        @click="handleSave"
      >
        保存
      </wd-button>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.profile-page {
  min-height: 100%;
  padding: 24rpx 24rpx 180rpx;
  background-color: var(--wot-bg-color-page, #f7f8fa);
}

/* 头像卡 */
.pf-avatar-card {
  display: flex;
  flex-direction: column;
  align-items: center;
  margin-bottom: 24rpx;
  border-radius: 24rpx;
  padding: 48rpx 32rpx 36rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));

  .pf-avatar-wrap {
    display: flex;
    flex-direction: column;
    align-items: center;
    gap: 20rpx;
  }

  .pf-avatar-edit {
    padding: 10rpx 32rpx;
    border: 2rpx solid #dcdfe6;
    border-radius: 999rpx;
    font-size: 24rpx;
    color: #666;
  }

  .pf-avatar-tip {
    margin-top: 16rpx;
    font-size: 20rpx;
    color: #c0c4cc;
  }
}

.pf-group {
  margin-bottom: 24rpx;
  border-radius: 24rpx;
  padding: 32rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));

  .pf-group-title {
    margin-bottom: 28rpx;
    font-size: 24rpx;
    color: #999;
  }
}

.pf-field {
  margin-bottom: 28rpx;

  &:last-child {
    margin-bottom: 0;
  }
}

.pf-label {
  margin-bottom: 14rpx;
  font-size: 26rpx;
  font-weight: 500;
  color: #333;

  .pf-required {
    margin-left: 4rpx;
    color: #f56c6c;
  }
}

/* 固定底栏 */
.pf-footer {
  position: fixed;
  right: 24rpx;
  bottom: 0;
  left: 24rpx;
  padding: 16rpx 0 calc(16rpx + env(safe-area-inset-bottom));
  background-color: var(--wot-bg-color-page, #f7f8fa);
}
</style>
