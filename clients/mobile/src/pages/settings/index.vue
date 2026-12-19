<script lang="ts" setup>
// 设置 · 原型页：通知偏好等写死开关（内存态），不对接后端
import { storeToRefs } from 'pinia'
import { useUserStore } from '@/store/user'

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
  </view>
</template>

<style lang="scss" scoped>
.settings-page {
  min-height: 100vh;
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
</style>
