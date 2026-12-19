<script lang="ts" setup>
// 我的 · 原型页：资料卡 + 编辑弹窗 + 菜单 + 退出登录，写死数据见 data.ts，不对接后端
import { storeToRefs } from 'pinia'
import { LOGIN_PAGE } from '@/router/config'
import { useUserStore } from '@/store/user'
import { useTokenStore } from '@/store/token'
import type { IMeMenu } from './data'
import { menuList } from './data'

definePage({
  style: {
    navigationBarTitleText: '我的',
  },
})

const userStore = useUserStore()
const tokenStore = useTokenStore()
const { userInfo } = storeToRefs(userStore)
const isLogin = computed(() => tokenStore.hasLogin)

// ---- 资料编辑弹窗 ----
const showEdit = ref(false)
const editNickname = ref('')
const editAvatar = ref('')

function openEdit() {
  editNickname.value = userInfo.value.nickname || ''
  editAvatar.value = userInfo.value.avatar || ''
  showEdit.value = true
}

function handleChooseAvatar() {
  uni.chooseImage({
    count: 1,
    success: (res) => {
      const filePath = res.tempFilePaths[0]
      if (filePath) {
        editAvatar.value = filePath
        uni.showToast({ title: '头像已选择（内存态）', icon: 'none' })
      }
    },
  })
}

function handleSaveProfile() {
  if (!editNickname.value.trim()) {
    uni.showToast({ title: '昵称不能为空', icon: 'none' })
    return
  }
  userStore.setUserInfo({
    ...userInfo.value,
    nickname: editNickname.value.trim(),
    avatar: editAvatar.value || userStore.$state.userInfo.avatar,
  })
  showEdit.value = false
  uni.showToast({ title: '已保存（原型演示）', icon: 'success' })
}

function handleAvatarTap() {
  if (!isLogin.value) {
    uni.navigateTo({ url: LOGIN_PAGE })
    return
  }
  openEdit()
}

// ---- 菜单跳转 ----
function goMenu(item: IMeMenu) {
  if (item.isTab) {
    uni.switchTab({ url: item.target })
  }
  else {
    uni.navigateTo({ url: item.target })
  }
}

// ---- 退出登录（原型：仅清本地模拟态，不调后端接口） ----
function handleLogout() {
  uni.showModal({
    title: '提示',
    content: '确定要退出登录吗？',
    success: (res) => {
      if (!res.confirm)
        return
      // 清空模拟登录态：token 置空 + 过期时间清除 + 用户信息还原
      tokenStore.tokenInfo = { token: '', expiresIn: 0 }
      uni.removeStorageSync('accessTokenExpireTime')
      uni.removeStorageSync('refreshTokenExpireTime')
      userStore.clearUserInfo()
      uni.showToast({ title: '已退出登录', icon: 'success' })
      setTimeout(() => {
        uni.reLaunch({ url: LOGIN_PAGE })
      }, 300)
    },
  })
}
</script>

<template>
  <view class="me-page">
    <!-- 资料卡 -->
    <view class="me-header" @click="handleAvatarTap">
      <wd-avatar
        :src="userInfo.avatar"
        :size="96"
        round
      />
      <view class="me-info">
        <view class="me-nickname">
          <text v-if="isLogin">{{ userInfo.nickname || '未命名用户' }}</text>
          <text v-else>未登录</text>
          <text v-if="isLogin" class="me-role">
            原型用户
          </text>
        </view>
        <view class="me-account">
          {{ isLogin ? `账号：${userInfo.username}` : '点击登录后体验完整原型' }}
        </view>
        <view class="me-edit-tip">
          {{ isLogin ? '点击编辑资料' : '点击去登录' }}
        </view>
      </view>
      <text class="me-arrow">›</text>
    </view>

    <!-- 菜单 -->
    <view class="me-group">
      <view
        v-for="item in menuList"
        :key="item.key"
        class="me-cell"
        @click="goMenu(item)"
      >
        <view class="me-cell-icon" :class="item.icon" />
        <view class="me-cell-body">
          <view class="me-cell-title">
            {{ item.title }}
          </view>
          <view class="me-cell-desc">
            {{ item.desc }}
          </view>
        </view>
        <text class="me-cell-arrow">›</text>
      </view>
    </view>

    <view v-if="isLogin" class="me-logout">
      <wd-button

        round block
        variant="plain"
        type="danger"
        @click="handleLogout"
      >
        退出登录
      </wd-button>
    </view>

    <!-- 资料编辑弹窗 -->
    <wd-popup
      v-model="showEdit"
      position="bottom"
      round
      safe-area-inset-bottom
      custom-style="padding: 40rpx 40rpx 24rpx;"
    >
      <view class="edit-title">
        编辑资料
      </view>

      <view class="edit-field">
        <view class="edit-label">
          头像
        </view>
        <view class="edit-avatar-row">
          <wd-avatar
            :src="editAvatar || ''"
            :size="72"
            round
          />
          <wd-button
            size="small"
            variant="plain"
            round
            @click="handleChooseAvatar"
          >
            更换头像
          </wd-button>
        </view>
      </view>

      <view class="edit-field">
        <view class="edit-label">
          昵称
        </view>
        <wd-input
          v-model="editNickname"
          placeholder="请输入昵称"
          clearable
        />
      </view>

      <wd-button
        class="edit-save"

        round block
        type="primary"
        @click="handleSaveProfile"
      >
        保存
      </wd-button>
    </wd-popup>
  </view>
</template>

<style lang="scss" scoped>
.me-page {
  /* T9：H5 高度链下用 100%（见 style/index.scss），避免内容不足时多余滚动条 */
  min-height: 100%;
  background-color: var(--wot-bg-color-page, #f7f8fa);
}

/* 资料卡 */
.me-header {
  display: flex;
  align-items: center;
  padding: 64rpx 40rpx;
  background: linear-gradient(160deg, #1c1c1c 0%, #3d3d3d 100%);
}

.me-info {
  flex: 1;
  min-width: 0;
  margin-left: 28rpx;

  .me-nickname {
    display: flex;
    align-items: center;
    font-size: 38rpx;
    font-weight: 600;
    color: #fff;
  }

  .me-role {
    margin-left: 16rpx;
    padding: 4rpx 14rpx;
    border-radius: 8rpx;
    background-color: rgb(255 255 255 / 16%);
    font-size: 20rpx;
    font-weight: 400;
    color: #ffffffd9;
  }

  .me-account {
    margin-top: 10rpx;
    font-size: 24rpx;
    color: #ffffffb3;
  }

  .me-edit-tip {
    margin-top: 8rpx;
    font-size: 20rpx;
    color: #ffffff80;
  }
}

.me-arrow {
  font-size: 40rpx;
  color: #ffffff59;
}

/* 菜单 */
.me-group {
  margin: 24rpx 24rpx 0;
  border-radius: 24rpx;
  background-color: #fff;
  box-shadow: 0 4rpx 24rpx rgb(0 0 0 / 4%);
  overflow: hidden;
}

.me-cell {
  display: flex;
  align-items: center;
  padding: 30rpx 32rpx;
  border-bottom: 1rpx solid #f2f3f5;

  &:last-child {
    border-bottom: none;
  }

  .me-cell-icon {
    font-size: 40rpx;
    color: var(--wot-color-theme, #1c1c1c);
  }

  .me-cell-body {
    flex: 1;
    min-width: 0;
    margin-left: 24rpx;
  }

  .me-cell-title {
    font-size: 28rpx;
    color: #333;
  }

  .me-cell-desc {
    margin-top: 6rpx;
    font-size: 22rpx;
    color: #999;
  }

  .me-cell-arrow {
    font-size: 36rpx;
    color: #c8c9cc;
  }
}

.me-logout {
  margin: 48rpx 48rpx 0;
}

/* 编辑弹窗 */
.edit-title {
  font-size: 34rpx;
  font-weight: 600;
  color: #1c1c1c;
  text-align: center;
}

.edit-field {
  margin-top: 32rpx;

  .edit-label {
    margin-bottom: 12rpx;
    font-size: 26rpx;
    color: #666;
  }

  .edit-avatar-row {
    display: flex;
    align-items: center;
    gap: 32rpx;
  }
}

.edit-save {
  margin-top: 48rpx;
}
</style>
