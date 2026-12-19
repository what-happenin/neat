<script lang="ts" setup>
// 设置 · 原型页：通知偏好 + 通用能力入口（组件示例/意见反馈/检查更新/应用分享）
// 数据写死见 data.ts，不对接后端
import { storeToRefs } from 'pinia'
import { useUserStore } from '@/store/user'
import { shareInfo, updateNotes, versionInfo } from './data'

definePage({
  style: {
    navigationBarTitleText: '设置',
  },
})

const { userInfo } = storeToRefs(useUserStore())

// 内存态开关（原型演示，不持久化）
const notifySwitch = ref(true)
const darkMode = ref(false)

function clearCache() {
  uni.showToast({ title: '缓存已清理（原型演示）', icon: 'success' })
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

// ---- 检查更新（T5：手动触发弹窗，内容写死） ----
const showUpdate = ref(false)

function checkUpdate() {
  showUpdate.value = true
}

function handleUpdateNow() {
  showUpdate.value = false
  uni.showToast({ title: '正在跳转更新…（原型占位）', icon: 'none' })
}

// ---- 应用分享（T7：底部面板，复制链接 + 渠道占位 + 二维码） ----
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
    success: () => uni.showToast({ title: `已复制，等待分享至${channel}（原型占位）`, icon: 'none' }),
  })
}
</script>

<template>
  <view class="settings-page">
    <view class="settings-group">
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

      <view class="settings-cell">
        <view class="settings-body">
          <view class="settings-title">
            深色模式
          </view>
          <view class="settings-desc">
            原型演示，暂不生效
          </view>
        </view>
        <wd-switch
          v-model="darkMode"
          size="24px"
        />
      </view>
    </view>

    <view class="settings-group">
      <view class="settings-cell" @click="goExample">
        <view class="settings-body">
          <view class="settings-title">
            组件示例
          </view>
          <view class="settings-desc">
            wot-ui 表单族组件演示
          </view>
        </view>
        <text class="settings-arrow">›</text>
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

      <view class="settings-cell" @click="clearCache">
        <view class="settings-body">
          <view class="settings-title">
            清除缓存
          </view>
          <view class="settings-desc">
            清理原型本地演示数据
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
          扫码打开演示链接
        </view>
      </view>
    </wd-popup>
  </view>
</template>

<style lang="scss" scoped>
.settings-page {
  min-height: 100%;
  padding: 24rpx;
  background-color: var(--wot-bg-color-page, #f7f8fa);
}

.settings-group {
  margin-bottom: 24rpx;
  border-radius: 24rpx;
  background-color: #fff;
  box-shadow: 0 4rpx 24rpx rgb(0 0 0 / 4%);
  overflow: hidden;
}

.settings-cell {
  display: flex;
  align-items: center;
  padding: 30rpx 32rpx;
  border-bottom: 1rpx solid #f2f3f5;

  &:last-child {
    border-bottom: none;
  }
}

.settings-body {
  flex: 1;
  min-width: 0;
}

.settings-title {
  font-size: 28rpx;
  color: #333;
}

.settings-desc {
  margin-top: 6rpx;
  font-size: 22rpx;
  color: #999;
}

.settings-arrow {
  font-size: 36rpx;
  color: #c8c9cc;
}

.settings-tip {
  padding-top: 8rpx;
  font-size: 24rpx;
  color: #b0b3b8;
  text-align: center;
}

/* 检查更新弹窗 */
.update-title {
  font-size: 34rpx;
  font-weight: 600;
  color: #1c1c1c;
  text-align: center;
}

.update-version {
  margin-top: 12rpx;
  font-size: 24rpx;
  color: #999;
  text-align: center;
}

.update-notes {
  margin-top: 32rpx;

  .update-note {
    padding: 12rpx 0;
    font-size: 26rpx;
    color: #333;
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
  color: #1c1c1c;
  text-align: center;
}

.share-link {
  margin-top: 16rpx;
  font-size: 22rpx;
  color: #999;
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
  color: #666;

  .share-icon {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 96rpx;
    height: 96rpx;
    border-radius: 50%;
    font-size: 36rpx;
    color: #fff;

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
    border: 2rpx solid #f0f2f5;
    border-radius: 16rpx;
  }

  .share-qr-tip {
    margin-top: 12rpx;
    font-size: 22rpx;
    color: #999;
  }
}
</style>
