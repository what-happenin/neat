<script lang="ts" setup>
// 意见反馈 · 原型页：类型/主题/描述/截图/联系方式，可填不落库，不对接后端
import { feedbackTypes } from './data'
import type { IFeedbackType } from './data'

definePage({
  style: {
    navigationBarTitleText: '意见反馈',
  },
})

const feedback = ref({
  type: '' as string,
  title: '',
  description: '',
  contact: '',
})

function pickType(item: IFeedbackType) {
  feedback.value.type = item.value
}

// ---- 截图预览（本地临时，上限 3 张） ----
interface ILocalFile {
  name: string
  path: string
}

const images = ref<ILocalFile[]>([])

function chooseImages() {
  if (images.value.length >= 3) {
    uni.showToast({ title: '最多 3 张（演示）', icon: 'none' })
    return
  }
  uni.chooseImage({
    count: 3 - images.value.length,
    success: (res) => {
      const paths = Array.isArray(res.tempFilePaths) ? res.tempFilePaths : [res.tempFilePaths]
      paths.forEach((path) => {
        images.value.push({ name: `截图-${images.value.length + 1}`, path })
      })
    },
  })
}

function removeImage(index: number) {
  images.value.splice(index, 1)
}

// ---- 提交 ----
function handleSubmit() {
  if (!feedback.value.type) {
    uni.showToast({ title: '请选择反馈类型', icon: 'none' })
    return
  }
  if (!feedback.value.title.trim()) {
    uni.showToast({ title: '请输入反馈主题', icon: 'none' })
    return
  }
  if (!feedback.value.description.trim()) {
    uni.showToast({ title: '请填写反馈描述', icon: 'none' })
    return
  }
  uni.showToast({ title: '提交成功（原型演示）', icon: 'success' })
  setTimeout(() => {
    uni.navigateBack()
  }, 500)
}
</script>

<template>
  <view class="feedback-page">
    <view class="fb-group">
      <view class="fb-label">
        反馈类型
      </view>
      <view class="fb-types">
        <view
          v-for="item in feedbackTypes"
          :key="item.value"
          class="fb-type"
          :class="{ 'is-active': feedback.type === item.value }"
          @click="pickType(item)"
        >
          {{ item.label }}
        </view>
      </view>
    </view>

    <view class="fb-group">
      <view class="fb-label">
        主题
      </view>
      <wd-input
        v-model="feedback.title"
        placeholder="一句话概括你的反馈"
        clearable
      />
    </view>

    <view class="fb-group">
      <view class="fb-label">
        反馈描述
      </view>
      <wd-textarea
        v-model="feedback.description"
        placeholder="请详细描述遇到的问题或建议（必填）"
      />
    </view>

    <view class="fb-group">
      <view class="fb-label">
        附图（可选，最多 3 张）
      </view>
      <view class="fb-img-row">
        <view
          v-for="(img, i) in images"
          :key="i"
          class="fb-img-item"
        >
          <image :src="img.path" class="fb-img" mode="aspectFill" />
          <view class="fb-img-del" @click="removeImage(i)">
            ×
          </view>
        </view>
        <view v-if="images.length < 3" class="fb-img-add" @click="chooseImages">
          +
        </view>
      </view>
    </view>

    <view class="fb-group">
      <view class="fb-label">
        联系方式（可选）
      </view>
      <wd-input
        v-model="feedback.contact"
        placeholder="手机号 / 邮箱，便于我们跟进"
        clearable
      />
    </view>

    <wd-button
      class="fb-submit"

      round block
      type="primary"
      size="large"
      @click="handleSubmit"
    >
      提交反馈
    </wd-button>

    <view class="fb-tip">
      所有反馈仅作原型演示，不对接后端
    </view>
  </view>
</template>

<style lang="scss" scoped>
.feedback-page {
  min-height: 100%;
  padding: 24rpx;
  background-color: var(--wot-bg-color-page, #f7f8fa);
}

.fb-group {
  margin-bottom: 24rpx;
  border-radius: 24rpx;
  padding: 32rpx;
  background-color: #fff;
  box-shadow: 0 4rpx 24rpx rgb(0 0 0 / 4%);

  .fb-label {
    margin-bottom: 20rpx;
    font-size: 28rpx;
    font-weight: 500;
    color: #333;
  }
}

.fb-types {
  display: flex;
  flex-wrap: wrap;
  gap: 20rpx;

  .fb-type {
    padding: 14rpx 32rpx;
    border: 2rpx solid #e4e7ed;
    border-radius: 40rpx;
    font-size: 26rpx;
    color: #666;

    &.is-active {
      border-color: var(--wot-color-theme, #1c1c1c);
      background-color: #f7f8fa;
      color: var(--wot-color-theme, #1c1c1c);
      font-weight: 500;
    }
  }
}

.fb-img-row {
  display: flex;
  flex-wrap: wrap;
  gap: 20rpx;
}

.fb-img-item {
  position: relative;
  width: 140rpx;
  height: 140rpx;
}

.fb-img {
  width: 100%;
  height: 100%;
  border-radius: 16rpx;
}

.fb-img-del {
  position: absolute;
  top: -14rpx;
  right: -14rpx;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 44rpx;
  height: 44rpx;
  border-radius: 50%;
  background-color: #f56c6c;
  font-size: 32rpx;
  color: #fff;
}

.fb-img-add {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 140rpx;
  height: 140rpx;
  border: 2rpx dashed #dcdfe6;
  border-radius: 16rpx;
  font-size: 56rpx;
  color: #c0c4cc;
}

.fb-submit {
  margin-top: 8rpx;
}

.fb-tip {
  margin-top: 24rpx;
  margin-bottom: calc(24rpx + env(safe-area-inset-bottom));
  font-size: 22rpx;
  color: #c0c4cc;
  text-align: center;
}
</style>
