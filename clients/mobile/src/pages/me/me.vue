<script lang="ts" setup>
// 我的 · 原型页：资料卡（二维码名片/编辑）+ 分组菜单 + 退出登录，写死数据见 data.ts，不对接后端
// 账号安全入口已收敛到设置页（第三批决策）
import type { IUserInfoRes } from '@/api/types/login'
import { shareInfo } from '@/pages/settings/data'
import { LOGIN_PAGE } from '@/router/config'
import { useUserStore } from '@/store/user'
import { useTokenStore } from '@/store/token'
import UserAvatar from '@/components/UserAvatar.vue'
import type { IMeMenu } from './data'
import { menuGroups } from './data'

definePage({
  style: {
    navigationBarTitleText: '我的',
  },
})

const userStore = useUserStore()
const tokenStore = useTokenStore()

// 资料展示用本地 reactive 镜像：pinia 2.0.36 的 state ref 在编辑器 tsserver 下
// 会被误判成"嵌套 ref"（vue-tsc 正常），本地镜像可让两端类型解析一致，避免误报。
const profile = reactive<{ userId: number, username: string, nickname: string, avatar: string, phone: string }>({
  userId: -1,
  username: '',
  nickname: '',
  avatar: '',
  phone: '',
})
watch(() => userStore.$state.userInfo as unknown as IUserInfoRes, (u) => {
  profile.userId = u.userId
  profile.username = u.username
  profile.nickname = u.nickname
  profile.avatar = u.avatar || ''
  profile.phone = u.phone || ''
}, { immediate: true })

const isLogin = computed(() => tokenStore.hasLogin)

function maskPhone(phone: string) {
  if (phone.length < 7)
    return phone
  return `${phone.slice(0, 3)}****${phone.slice(-4)}`
}

const phoneMask = computed(() => (profile.phone ? maskPhone(profile.phone) : ''))

// ---- 资料卡片 -> 编辑资料页 ----
function handleHeaderTap() {
  if (!isLogin.value) {
    uni.navigateTo({ url: LOGIN_PAGE })
    return
  }
  uni.navigateTo({ url: '/pages/me/profile/index' })
}

// ---- 二维码名片（微信式弹层） ----
const showQr = ref(false)

function openQr() {
  showQr.value = true
}

function saveQr() {
  uni.showToast({ title: '功能开发中', icon: 'none' })
}

// ---- 菜单跳转 ----
function goMenu(item: IMeMenu) {
  if (item.isTab)
    uni.switchTab({ url: item.target })
  else
    uni.navigateTo({ url: item.target })
}
</script>

<template>
  <view class="me-page">
    <!-- 资料卡 -->
    <view class="me-header" @click="handleHeaderTap">
      <UserAvatar
        :src="profile.avatar"
        :name="profile.nickname || profile.username"
        :size="112"
        :radius="22"
        class="me-avatar"
      />
      <view class="me-info">
        <view class="me-nickname">
          <text v-if="isLogin">{{ profile.nickname || '未命名用户' }}</text>
          <text v-else>未登录</text>
        </view>
        <view class="me-account">
          {{ isLogin ? `账号：${profile.username}` : '登录后同步你的工作数据' }}
        </view>
        <view v-if="phoneMask" class="me-phone">
          手机 {{ phoneMask }}
        </view>
      </view>
      <view class="me-controls">
        <view class="me-qr-icon" @click.stop="openQr">
          <view class="i-carbon-qr-code" />
        </view>
        <view class="me-edit-btn" @click.stop="handleHeaderTap">
          编辑资料
        </view>
      </view>
    </view>

    <!-- 分组菜单 -->
    <view
      v-for="group in menuGroups"
      :key="group.title"
      class="me-group"
    >
      <view v-if="group.title" class="me-group-title">
        {{ group.title }}
      </view>
      <view
        v-for="item in group.items"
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

    <!-- 二维码名片弹层 -->
    <wd-popup
      v-model="showQr"
      position="center"
      round
      custom-style="width: 560rpx; padding: 48rpx 40rpx;"
    >
      <view class="qr-title">
        我的二维码
      </view>
      <view class="qr-avatar-row">
        <UserAvatar
          :src="profile.avatar"
          :name="profile.nickname || profile.username"
          :size="88"
          :radius="18"
        />
        <view class="qr-name">
          {{ isLogin ? profile.nickname || '未命名用户' : '未登录' }}
        </view>
      </view>
      <view class="qr-img">
        <wd-qr-code
          :text="shareInfo.link"
          :size="220"
          color-dark="#1c1c1c"
        />
      </view>
      <view class="qr-tip">
        扫一扫，认识「{{ profile.nickname || '简序用户' }}」
      </view>
      <view class="qr-btns">
        <wd-button

          round block
          variant="plain"
          @click="saveQr"
        >
          保存到相册
        </wd-button>
      </view>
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
  padding: 72rpx 40rpx 68rpx;
  background: var(--t-gradient-brand, linear-gradient(160deg, #1c1c1c 0%, #3d3d3d 100%));
}

.me-avatar {
  flex-shrink: 0;
  border: 4rpx solid rgb(255 255 255 / 22%);
  box-sizing: border-box;
}

.me-info {
  flex: 1;
  min-width: 0;
  margin-left: 32rpx;

  .me-nickname {
    display: flex;
    align-items: center;
    font-size: 40rpx;
    font-weight: 600;
    color: #fff;
  }

  .me-account {
    margin-top: 14rpx;
    font-size: 24rpx;
    color: #ffffffb3;
  }

  .me-phone {
    margin-top: 8rpx;
    font-size: 22rpx;
    color: #ffffff80;
  }
}

.me-controls {
  flex-shrink: 0;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 24rpx;

  .me-qr-icon {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 56rpx;
    height: 56rpx;
    border-radius: 50%;
    background-color: rgb(255 255 255 / 14%);
    font-size: 40rpx;
    color: #fff;
  }

  .me-edit-btn {
    padding: 10rpx 26rpx;
    border: 2rpx solid rgb(255 255 255 / 35%);
    border-radius: 999rpx;
    font-size: 22rpx;
    color: #fff;
  }
}

/* 分组菜单 */
.me-group {
  margin: 24rpx 24rpx 0;
  border-radius: var(--t-radius-lg, 24rpx);
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));
  overflow: hidden;

  .me-group-title {
    padding: 24rpx 32rpx 0;
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }
}

.me-cell {
  display: flex;
  align-items: center;
  padding: 30rpx 32rpx;
  border-bottom: 1rpx solid var(--t-border, #f2f3f5);

  &:last-child {
    border-bottom: none;
  }

  .me-cell-icon {
    font-size: 40rpx;
    color: var(--t-brand, #1c1c1c);
  }

  .me-cell-body {
    flex: 1;
    min-width: 0;
    margin-left: 24rpx;
  }

  .me-cell-title {
    font-size: 28rpx;
    color: var(--t-text-main, #333);
  }

  .me-cell-desc {
    margin-top: 6rpx;
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }

  .me-cell-arrow {
    font-size: 36rpx;
    color: var(--t-text-light, #c8c9cc);
  }
}

/* 二维码名片 */
.qr-title {
  font-size: 34rpx;
  font-weight: 600;
  color: var(--t-text-main, #1c1c1c);
  text-align: center;
}

.qr-avatar-row {
  margin-top: 36rpx;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 16rpx;
}

.qr-name {
  font-size: 28rpx;
  font-weight: 500;
  color: var(--t-text-main, #333);
}

.qr-img {
  margin-top: 32rpx;
  display: flex;
  justify-content: center;
  padding: 24rpx;
  background-color: var(--t-bg-card, #fff);
  border: 2rpx solid var(--t-border, #f0f2f5);
  border-radius: var(--t-radius-md, 16rpx);
}

.qr-tip {
  margin-top: 20rpx;
  font-size: 24rpx;
  color: var(--t-text-aux, #999);
  text-align: center;
}

.qr-btns {
  margin-top: 36rpx;
}
</style>
