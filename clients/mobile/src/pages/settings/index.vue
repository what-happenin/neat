<script lang="ts" setup>
// 设置 · 原型页：四组分组（账号与安全 / 通知 / 通用 / 关于与帮助）对齐成熟 App 范式
// 数据写死见 data.ts；账号安全入口统一收敛到本页（T1）
import type { IUserInfoRes } from '@/api/types/login'
import { bindItems } from '@/pages/me/security/data'
import { LOGIN_PAGE } from '@/router/config'
import { useThemeStore } from '@/store/theme'
import { useTokenStore } from '@/store/token'
import { useUserStore } from '@/store/user'
import { themeModeLabel } from '@/theme/tokens'
import type { ThemeMode } from '@/theme/tokens'
import { shareInfo, updateNotes, versionInfo } from './data'

definePage({
  style: {
    navigationBarTitleText: '设置',
  },
})

const userStore = useUserStore()
const tokenStore = useTokenStore()
// pinia 2.0.36 的 $state 在编辑器 tsserver 下会把 state ref 误判为嵌套 ref（vue-tsc 正常），
// 显式断言为 IUserInfoRes 让两端类型一致；模板里 computed 会自动解包
const userInfo = computed(() => userStore.$state.userInfo as unknown as IUserInfoRes)

// 内存态开关（不持久化）
const notifySwitch = ref(true)

// T2 深色模式三态：跟随系统 / 浅色 / 深色（themeStore 持久化 + 全局 class 生效）
const themeStore = useThemeStore()
const themeModeList: ThemeMode[] = ['system', 'light', 'dark']
// pinia 2.0.36 的 $state 在编辑器 tsserver 下会把 state ref 误判为嵌套 ref（vue-tsc 正常）
const themeMode = computed(() => themeStore.$state.mode as unknown as ThemeMode)

function setThemeMode(val: ThemeMode) {
  themeStore.setMode(val)
}

function clearCache() {
  uni.showToast({ title: '缓存已清理', icon: 'success' })
}

function goAbout() {
  uni.navigateTo({ url: '/pages/about/index' })
}

function goExample() {
  uni.navigateTo({ url: '/pages/example/form/index' })
}

function goFeedback() {
  uni.navigateTo({ url: '/pages/feedback/index' })
}

function goSecurity() {
  uni.navigateTo({ url: '/pages/me/security/index' })
}

function goPassword() {
  uni.navigateTo({ url: '/pages/me/security/password/index' })
}

function goPolicy(_kind: 'user' | 'privacy') {
  uni.showToast({ title: '功能开发中', icon: 'none' })
}

// ---- 退出登录（T1：收敛到设置页底部，二次确认后退出，仅清本地模拟态） ----
function handleLogout() {
  uni.showModal({
    title: '提示',
    content: '确定要退出登录吗？',
    confirmColor: '#f56c6c',
    success: (res) => {
      if (!res.confirm)
        return
      tokenStore.setTokenInfo({ token: '', expiresIn: 0 })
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

// ---- 检查更新（T5：手动触发弹窗，内容写死） ----
const showUpdate = ref(false)

function checkUpdate() {
  showUpdate.value = true
}

function handleUpdateNow() {
  showUpdate.value = false
  uni.showToast({ title: '正在准备更新…', icon: 'none' })
}

// ---- 应用分享（T7：底部面板，复制链接 + 渠道 + 二维码） ----
const showShare = ref(false)

function openShare() {
  showShare.value = true
}

function copyShareLink() {
  uni.setClipboardData({
    data: shareInfo.link,
    success: () => uni.showToast({ title: '已复制', icon: 'success' }),
  })
}

function shareByChannel(channel: string) {
  uni.setClipboardData({
    data: shareInfo.link,
    success: () => uni.showToast({ title: `链接已复制，可分享至${channel}`, icon: 'none' }),
  })
}
</script>

<template>
  <view class="settings-page">
    <!-- 账号与安全 -->
    <view class="settings-group">
      <view class="settings-group-title">
        账号与安全
      </view>
      <view class="settings-cell" @click="goSecurity">
        <view class="settings-body">
          <view class="settings-title">
            账号安全
          </view>
          <view class="settings-desc">
            安全中心 / 登录设备
          </view>
        </view>
        <text class="settings-arrow">›</text>
      </view>

      <view class="settings-cell" @click="goPassword">
        <view class="settings-body">
          <view class="settings-title">
            修改密码
          </view>
          <view class="settings-desc">
            定期更换更安全
          </view>
        </view>
        <text class="settings-arrow">›</text>
      </view>

      <view
        v-for="item in bindItems"
        :key="item.key"
        class="settings-cell"
        @click="goSecurity"
      >
        <view class="settings-body">
          <view class="settings-title">
            {{ item.label }}
          </view>
          <view class="settings-desc">
            {{ item.value }}
          </view>
        </view>
        <text class="settings-arrow">›</text>
      </view>
    </view>

    <!-- 通知 -->
    <view class="settings-group">
      <view class="settings-group-title">
        通知
      </view>
      <view class="settings-cell">
        <view class="settings-body">
          <view class="settings-title">
            消息通知
          </view>
          <view class="settings-desc">
            公告与站内信提醒
          </view>
        </view>
        <wd-switch
          v-model="notifySwitch"
          size="24px"
        />
      </view>
    </view>

    <!-- 通用 -->
    <view class="settings-group">
      <view class="settings-group-title">
        通用
      </view>
      <view class="settings-cell settings-cell-column">
        <view class="settings-body">
          <view class="settings-title">
            深色模式
          </view>
          <view class="settings-desc">
            适配夜间使用，跟随系统或手动切换
          </view>
        </view>
        <view class="settings-theme-options">
          <view
            v-for="item in themeModeList"
            :key="item"
            class="settings-theme-option"
            :class="{ 'is-active': themeMode === item }"
            @click="setThemeMode(item)"
          >
            {{ themeModeLabel[item] }}
          </view>
        </view>
      </view>

      <view class="settings-cell" @click="clearCache">
        <view class="settings-body">
          <view class="settings-title">
            清除缓存
          </view>
          <view class="settings-desc">
            清理本地缓存数据
          </view>
        </view>
        <text class="settings-arrow">›</text>
      </view>
    </view>

    <!-- 关于与帮助 -->
    <view class="settings-group">
      <view class="settings-group-title">
        关于与帮助
      </view>
      <view class="settings-cell" @click="goFeedback">
        <view class="settings-body">
          <view class="settings-title">
            意见反馈
          </view>
          <view class="settings-desc">
            告诉我们你的建议或问题
          </view>
        </view>
        <text class="settings-arrow">›</text>
      </view>

      <view class="settings-cell" @click="checkUpdate">
        <view class="settings-body">
          <view class="settings-title">
            检查更新
          </view>
          <view class="settings-desc">
            当前 {{ versionInfo.current }}
          </view>
        </view>
        <text class="settings-arrow">›</text>
      </view>

      <view class="settings-cell" @click="openShare">
        <view class="settings-body">
          <view class="settings-title">
            应用分享
          </view>
          <view class="settings-desc">
            邀请朋友使用简序
          </view>
        </view>
        <text class="settings-arrow">›</text>
      </view>

      <view class="settings-cell" @click="goExample">
        <view class="settings-body">
          <view class="settings-title">
            组件示例
          </view>
          <view class="settings-desc">
            表单与常用组件示例
          </view>
        </view>
        <text class="settings-arrow">›</text>
      </view>

      <view class="settings-cell" @click="goPolicy('user')">
        <view class="settings-body">
          <view class="settings-title">
            用户协议
          </view>
          <view class="settings-desc">
            使用条款与约定
          </view>
        </view>
        <text class="settings-arrow">›</text>
      </view>

      <view class="settings-cell" @click="goPolicy('privacy')">
        <view class="settings-body">
          <view class="settings-title">
            隐私政策
          </view>
          <view class="settings-desc">
            数据收集与使用说明
          </view>
        </view>
        <text class="settings-arrow">›</text>
      </view>

      <view class="settings-cell" @click="goAbout">
        <view class="settings-body">
          <view class="settings-title">
            关于简序
          </view>
          <view class="settings-desc">
            版本与说明
          </view>
        </view>
        <text class="settings-arrow">›</text>
      </view>
    </view>

    <view class="settings-tip">
      当前登录账号：{{ userInfo.username || '未登录' }}
    </view>

    <view class="settings-logout">
      <wd-button
        round block
        variant="plain"
        type="danger"
        @click="handleLogout"
      >
        退出登录
      </wd-button>
    </view>

    <!-- 检查更新弹窗 -->
    <wd-popup
      v-model="showUpdate"
      position="center"
      round
      custom-style="width: 620rpx; padding: 48rpx 40rpx;"
    >
      <view class="update-title">
        发现新版本 {{ versionInfo.latest }}
      </view>
      <view class="update-version">
        当前 {{ versionInfo.current }} → 最新 {{ versionInfo.latest }}
      </view>
      <view class="update-notes">
        <view
          v-for="(note, i) in updateNotes"
          :key="i"
          class="update-note"
        >
          · {{ note }}
        </view>
      </view>
      <view class="update-btns">
        <wd-button
          round
          variant="plain"
          @click="showUpdate = false"
        >
          稍后再说
        </wd-button>
        <wd-button
          round
          type="primary"
          @click="handleUpdateNow"
        >
          立即更新
        </wd-button>
      </view>
    </wd-popup>

    <!-- 应用分享面板 -->
    <wd-popup
      v-model="showShare"
      position="bottom"
      round
      safe-area-inset-bottom
      custom-style="padding: 40rpx 40rpx 24rpx;"
    >
      <view class="share-title">
        分享 {{ shareInfo.appName }}
      </view>
      <view class="share-link">
        {{ shareInfo.link }}
      </view>

      <view class="share-channels">
        <view class="share-channel" @click="shareByChannel('微信')">
          <view class="share-icon is-wechat">
            微
          </view>
          <text>微信</text>
        </view>
        <view class="share-channel" @click="shareByChannel('朋友圈')">
          <view class="share-icon is-moments">
            圈
          </view>
          <text>朋友圈</text>
        </view>
        <view class="share-channel" @click="shareByChannel('QQ')">
          <view class="share-icon is-qq">
            Q
          </view>
          <text>QQ</text>
        </view>
      </view>

      <view class="share-copy">
        <wd-button

          round block
          size="medium"
          variant="soft"
          @click="copyShareLink"
        >
          复制链接
        </wd-button>
      </view>

      <view class="share-qr">
        <view class="share-qr-img">
          <wd-qr-code
            :text="shareInfo.link"
            :size="150"
            color-dark="#1c1c1c"
          />
        </view>
        <view class="share-qr-tip">
          扫码打开链接
        </view>
      </view>
    </wd-popup>
  </view>
</template>

<style lang="scss" scoped>
.settings-page {
  min-height: 100%;
  padding: 24rpx;
  background-color: var(--t-bg-page, #f7f8fa);
}

.settings-group {
  margin-bottom: 24rpx;
  border-radius: 24rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));
  overflow: hidden;

  .settings-group-title {
    padding: 28rpx 32rpx 4rpx;
    font-size: 24rpx;
    color: var(--t-text-aux, #999);
  }
}

.settings-cell {
  display: flex;
  align-items: center;
  padding: 30rpx 32rpx;
  border-bottom: 1rpx solid var(--t-border, #f2f3f5);

  &:last-child {
    border-bottom: none;
  }

  // T2 深色模式三态：纵向布局（标题在上，选项在下横排）
  &.settings-cell-column {
    flex-direction: column;
    align-items: stretch;
  }
}

.settings-theme-options {
  margin-top: 24rpx;
  display: flex;
  gap: 16rpx;

  .settings-theme-option {
    flex: 1;
    padding: 16rpx 0;
    border: 2rpx solid var(--t-border-strong, #dcdfe6);
    border-radius: var(--t-radius-md, 16rpx);
    font-size: 24rpx;
    color: var(--t-text-sub, #666);
    text-align: center;

    &.is-active {
      border-color: var(--t-brand, #1c1c1c);
      color: var(--t-brand, #1c1c1c);
      font-weight: 600;
      background-color: rgb(28 28 28 / 6%);
    }
  }
}

.settings-body {
  flex: 1;
  min-width: 0;
}

.settings-title {
  font-size: 28rpx;
  color: var(--t-text-main, #333);
}

.settings-desc {
  margin-top: 6rpx;
  font-size: 22rpx;
  color: var(--t-text-aux, #999);
}

.settings-arrow {
  font-size: 36rpx;
  color: var(--t-text-light, #c8c9cc);
}

.settings-tip {
  padding-top: 8rpx;
  font-size: 24rpx;
  color: var(--t-text-light, #b0b3b8);
  text-align: center;
}

.settings-logout {
  margin: 32rpx 0 calc(24rpx + env(safe-area-inset-bottom));
}

/* 检查更新弹窗 */
.update-title {
  font-size: 34rpx;
  font-weight: 600;
  color: var(--t-text-main, #1c1c1c);
  text-align: center;
}

.update-version {
  margin-top: 12rpx;
  font-size: 24rpx;
  color: var(--t-text-aux, #999);
  text-align: center;
}

.update-notes {
  margin-top: 32rpx;

  .update-note {
    padding: 12rpx 0;
    font-size: 26rpx;
    color: var(--t-text-main, #333);
  }
}

.update-btns {
  margin-top: 40rpx;
  display: flex;
  gap: 24rpx;
  justify-content: space-between;

  .wd-button {
    flex: 1;
  }
}

/* 分享面板 */
.share-title {
  font-size: 32rpx;
  font-weight: 600;
  color: var(--t-text-main, #1c1c1c);
  text-align: center;
}

.share-link {
  margin-top: 16rpx;
  font-size: 22rpx;
  color: var(--t-text-aux, #999);
  text-align: center;
  word-break: break-all;
}

.share-channels {
  margin-top: 36rpx;
  display: flex;
  justify-content: space-around;
}

.share-channel {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 12rpx;
  font-size: 24rpx;
  color: var(--t-text-sub, #666);

  .share-icon {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 96rpx;
    height: 96rpx;
    border-radius: 50%;
    font-size: 36rpx;
    color: var(--t-text-invert, #fff);

    &.is-wechat {
      background-color: #09bb07;
    }

    &.is-moments {
      background-color: #2fbe8e;
    }

    &.is-qq {
      background-color: #12b7f5;
    }
  }
}

.share-copy {
  margin-top: 40rpx;
}

.share-qr {
  margin-top: 32rpx;
  display: flex;
  flex-direction: column;
  align-items: center;

  .share-qr-img {
    padding: 16rpx;
    border: 2rpx solid var(--t-border, #f0f2f5);
    border-radius: 16rpx;
  }

  .share-qr-tip {
    margin-top: 12rpx;
    font-size: 22rpx;
    color: var(--t-text-aux, #999);
  }
}
</style>
