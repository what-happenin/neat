<script lang="ts" setup>
// 详情页协议化模板（T5）：头部信息卡 + 分组信息 + 底部操作栏
// 数据写死见 data.ts，不对接后端；新业务详情页复制本页并替换数据源即可
import { actionFeedback, detailData } from './data'

definePage({
  style: {
    navigationBarTitleText: '详情示例',
  },
})

const detail = ref(detailData)

function onAction(key: string) {
  const msg = actionFeedback[key] ?? '功能开发中'
  uni.showToast({ title: msg, icon: 'none' })
}

function onBack() {
  uni.navigateBack()
}
</script>

<template>
  <view class="detail-page">
    <!-- 头部信息卡 -->
    <view class="de-header">
      <view class="de-header-top">
        <view class="de-header-title">
          {{ detail.header.title }}
        </view>
        <view class="de-header-status" :class="`is-${detail.header.statusType}`">
          {{ detail.header.status }}
        </view>
      </view>
      <view class="de-header-summary">
        {{ detail.header.summary }}
      </view>
    </view>

    <!-- 分组信息 -->
    <view
      v-for="group in detail.groups"
      :key="group.key"
      class="de-group"
    >
      <view class="de-group-title">
        {{ group.title }}
      </view>
      <view class="de-group-body">
        <view
          v-for="field in group.fields"
          :key="field.label"
          class="de-field"
        >
          <text class="de-field-label">{{ field.label }}</text>
          <text class="de-field-value">{{ field.value }}</text>
        </view>
      </view>
    </view>

    <!-- 底部操作栏（贴合安全区） -->
    <view class="de-footer">
      <wd-button
        class="de-footer-btn"
        round
        variant="plain"
        @click="onBack"
      >
        返回
      </wd-button>
      <wd-button
        v-for="action in detail.actions"
        :key="action.key"
        class="de-footer-btn"
        round
        :type="action.type === 'danger' ? 'danger' : 'primary'"
        :variant="action.type === 'danger' ? 'plain' : 'solid'"
        @click="onAction(action.key)"
      >
        {{ action.title }}
      </wd-button>
    </view>
  </view>
</template>

<style lang="scss" scoped>
.detail-page {
  min-height: 100%;
  padding: 24rpx 24rpx 160rpx;
  background-color: var(--t-bg-page, #f7f8fa);
}

/* 头部信息卡 */
.de-header {
  border-radius: var(--t-radius-lg, 24rpx);
  padding: 40rpx 32rpx;
  background: var(--t-gradient-brand, linear-gradient(160deg, #1c1c1c 0%, #3d3d3d 100%));

  .de-header-top {
    display: flex;
    align-items: flex-start;
    justify-content: space-between;
    gap: 20rpx;
  }

  .de-header-title {
    font-size: 34rpx;
    font-weight: 600;
    line-height: 1.5;
    color: #fff;
  }

  .de-header-status {
    flex-shrink: 0;
    padding: 6rpx 18rpx;
    border-radius: 999rpx;
    font-size: 22rpx;

    &.is-success {
      background-color: rgb(103 194 58 / 20%);
      color: #85ce61;
    }

    &.is-warning {
      background-color: rgb(230 162 60 / 20%);
      color: #ffd04b;
    }

    &.is-danger {
      background-color: rgb(245 108 108 / 20%);
      color: #f78989;
    }

    &.is-info {
      background-color: rgb(255 255 255 / 15%);
      color: #fff;
    }
  }

  .de-header-summary {
    margin-top: 16rpx;
    font-size: 24rpx;
    line-height: 1.7;
    color: #ffffffb3;
  }
}

/* 分组信息 */
.de-group {
  margin-top: 24rpx;
  border-radius: var(--t-radius-lg, 24rpx);
  padding: 32rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));

  .de-group-title {
    margin-bottom: 20rpx;
    font-size: 30rpx;
    font-weight: 600;
    color: var(--t-text-main, #1c1c1c);
  }

  .de-group-body {
    .de-field {
      display: flex;
      justify-content: space-between;
      padding: 14rpx 0;
      border-bottom: 1rpx solid var(--t-border, #f2f3f5);

      &:last-child {
        border-bottom: none;
      }

      .de-field-label {
        flex-shrink: 0;
        font-size: 26rpx;
        color: var(--t-text-aux, #999);
      }

      .de-field-value {
        margin-left: 32rpx;
        font-size: 26rpx;
        color: var(--t-text-main, #333);
        text-align: right;
        word-break: break-all;
      }
    }
  }
}

/* 底部操作栏 */
.de-footer {
  position: fixed;
  right: 0;
  bottom: 0;
  left: 0;
  z-index: 10;
  display: flex;
  gap: 20rpx;
  padding: 20rpx 32rpx calc(20rpx + env(safe-area-inset-bottom));
  background-color: var(--t-bg-card, #fff);
  box-shadow: 0 -4rpx 24rpx rgb(0 0 0 / 6%);

  .de-footer-btn {
    flex: 1;
  }
}
</style>
