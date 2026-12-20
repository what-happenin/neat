<script lang="ts" setup>
// 表单与组件验证页 · 原型：wot-ui 表单族组件可用度实战（数据可填不落库，不对接后端）
import SliderCaptcha from '@/components/SliderCaptcha.vue'
import type { IOption } from './data'
import { channelOptions, dateOptions, hobbyOptions, priorityOptions } from './data'

definePage({
  style: {
    navigationBarTitleText: '组件示例',
  },
})

// ---- 基础输入 ----
const form = ref({
  name: '',
  password: '',
  remark: '',
})

// ---- 选择（自绘弹层 + 选项列表，演示移动端常用选择交互） ----
const showPicker = ref(false)
const pickerMode = ref<'channel' | 'date'>('channel')
const selectedChannel = ref<IOption>(channelOptions[0])
const selectedDate = ref<IOption>(dateOptions[0])

function openChannelPicker() {
  pickerMode.value = 'channel'
  showPicker.value = true
}

function openDatePicker() {
  pickerMode.value = 'date'
  showPicker.value = true
}

function confirmPicker(item: IOption) {
  if (pickerMode.value === 'channel')
    selectedChannel.value = item
  else
    selectedDate.value = item
  showPicker.value = false
}

const pickerOptions = computed(() => (pickerMode.value === 'channel' ? channelOptions : dateOptions))
/** 当前弹层模式下已选中的值（高亮用） */
const activePickValue = computed(() => (pickerMode.value === 'channel' ? selectedChannel.value.value : selectedDate.value.value))

// ---- 偏好 ----
const hobbies = ref<string[]>(['站内通知'])
const priority = ref<string>('a')
const notifySwitch = ref(true)

// ---- 数值 ----
const count = ref(3)
const rate = ref(4)
const threshold = ref(60)

// ---- 图片上传（本地临时预览演示，不上传服务器） ----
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
        images.value.push({ name: `图片-${images.value.length + 1}`, path })
      })
    },
  })
}

function removeImage(index: number) {
  images.value.splice(index, 1)
}

// ---- 提交（手动校验关键字段，演示 toast） ----
function handleSubmit() {
  if (!form.value.name.trim()) {
    uni.showToast({ title: '请输入姓名', icon: 'none' })
    return
  }
  if (!form.value.password.trim()) {
    uni.showToast({ title: '请输入密码', icon: 'none' })
    return
  }
  uni.showToast({ title: '提交成功（原型演示）', icon: 'success' })
}

// ---- T4 滑块验证码演示 ----
function onCaptchaSuccess() {
  uni.showToast({ title: '验证通过', icon: 'success' })
}
</script>

<template>
  <view class="form-page">
    <!-- 基础信息 -->
    <view class="form-group">
      <view class="form-group-title">
        基础信息
      </view>
      <view class="form-group-body">
        <view class="form-field">
          <view class="form-label">
            姓名
          </view>
          <wd-input
            v-model="form.name"
            placeholder="请输入姓名"
            clearable
          />
        </view>
        <view class="form-field">
          <view class="form-label">
            密码
          </view>
          <wd-input
            v-model="form.password"
            placeholder="请输入密码"
            show-password
            clearable
          />
        </view>
        <view class="form-field">
          <view class="form-label">
            简介
          </view>
          <wd-textarea
            v-model="form.remark"
            placeholder="请输入补充说明（可选）"
          />
        </view>
      </view>
    </view>

    <!-- 选择 -->
    <view class="form-group">
      <view class="form-group-title">
        选择
      </view>
      <view class="form-group-body">
        <view class="form-cell" @click="openChannelPicker">
          <view class="form-label">
            来源渠道
          </view>
          <view class="form-cell-value">
            {{ selectedChannel.label }}
          </view>
          <text class="form-arrow">›</text>
        </view>
        <view class="form-cell" @click="openDatePicker">
          <view class="form-label">
            预约日期
          </view>
          <view class="form-cell-value">
            {{ selectedDate.value }}
          </view>
          <text class="form-arrow">›</text>
        </view>
      </view>
    </view>

    <!-- 偏好 -->
    <view class="form-group">
      <view class="form-group-title">
        偏好
      </view>
      <view class="form-group-body">
        <view class="form-field">
          <view class="form-label">
            通知类型（复选）
          </view>
          <wd-checkbox-group v-model="hobbies">
            <view class="form-checkbox-row">
              <wd-checkbox
                v-for="item in hobbyOptions"
                :key="item"
                :name="item"
              >
                {{ item }}
              </wd-checkbox>
            </view>
          </wd-checkbox-group>
        </view>
        <view class="form-field">
          <view class="form-label">
            优先级（单选）
          </view>
          <wd-radio-group v-model="priority">
            <view class="form-radio-row">
              <wd-radio
                v-for="item in priorityOptions"
                :key="item.value"
                :value="item.value"
              >
                {{ item.label }}
              </wd-radio>
            </view>
          </wd-radio-group>
        </view>
        <view class="form-cell">
          <view class="form-label">
            消息通知
          </view>
          <wd-switch v-model="notifySwitch" />
        </view>
      </view>
    </view>

    <!-- 数值 -->
    <view class="form-group">
      <view class="form-group-title">
        数值
      </view>
      <view class="form-group-body">
        <view class="form-cell">
          <view class="form-label">
            数量（步进器）
          </view>
          <wd-input-number
            v-model="count"
            :min="1"
            :max="20"
          />
        </view>
        <view class="form-cell">
          <view class="form-label">
            评分
          </view>
          <wd-rate v-model="rate" />
        </view>
        <view class="form-field">
          <view class="form-label-row">
            <text>阈值（{{ threshold }}%）</text>
          </view>
          <wd-slider
            v-model="threshold"
            :min="0"
            :max="100"
            :step="5"
          />
        </view>
      </view>
    </view>

    <!-- 图片上传 -->
    <view class="form-group">
      <view class="form-group-title">
        图片（本地预览，不上传）
      </view>
      <view class="form-group-body">
        <view class="form-img-row">
          <view
            v-for="(img, i) in images"
            :key="i"
            class="form-img-item"
          >
            <image :src="img.path" class="form-img" mode="aspectFill" />
            <view class="form-img-del" @click="removeImage(i)">
              ×
            </view>
          </view>
          <view v-if="images.length < 3" class="form-img-add" @click="chooseImages">
            +
          </view>
        </view>
      </view>
    </view>

    <!-- 滑块验证码（T4 自绘，零依赖） -->
    <view class="form-group">
      <view class="form-group-title">
        滑块验证码（拖到缺口通过）
      </view>
      <view class="form-group-body">
        <SliderCaptcha @success="onCaptchaSuccess" />
      </view>
    </view>

    <wd-button
      class="form-submit"

      round block
      type="primary"
      size="large"
      @click="handleSubmit"
    >
      提交
    </wd-button>

    <view class="form-tip">
      组件可用度结论记录于 T10 原型说明文档
    </view>

    <!-- 选择弹层（来源渠道 / 预约日期） -->
    <wd-popup
      v-model="showPicker"
      position="bottom"
      round
      safe-area-inset-bottom
      custom-style="padding: 40rpx 40rpx 24rpx;"
    >
      <view class="form-picker-title">
        选择{{ pickerMode === 'channel' ? '来源渠道' : '预约日期' }}
      </view>
      <view
        v-for="item in pickerOptions"
        :key="item.value"
        class="form-picker-item"
        :class="{ 'is-active': activePickValue === item.value }"
        @click="confirmPicker(item)"
      >
        <text>{{ item.label }}</text>
        <text v-if="activePickValue === item.value" class="form-picker-check">
          ✓
        </text>
      </view>
    </wd-popup>
  </view>
</template>

<style lang="scss" scoped>
.form-page {
  min-height: 100%;
  padding: 24rpx;
  background-color: var(--wot-bg-color-page, #f7f8fa);
}

.form-group {
  margin-bottom: 24rpx;
  border-radius: 24rpx;
  padding: 32rpx;
  background-color: var(--t-bg-card, #fff);
  box-shadow: var(--t-shadow-card, 0 4rpx 24rpx rgb(0 0 0 / 4%));

  .form-group-title {
    margin-bottom: 20rpx;
    font-size: 30rpx;
    font-weight: 600;
    color: var(--t-text-main, #1c1c1c);
  }
}

.form-field {
  margin-top: 24rpx;

  &:first-child {
    margin-top: 0;
  }

  .form-label {
    margin-bottom: 12rpx;
    font-size: 26rpx;
    color: var(--t-text-sub, #666);
  }

  .form-label-row {
    margin-bottom: 12rpx;
    font-size: 26rpx;
    color: var(--t-text-sub, #666);
  }
}

.form-cell {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 20rpx 0;
  border-bottom: 1rpx solid var(--t-border, #f2f3f5);

  &:last-child {
    border-bottom: none;
  }

  .form-label {
    font-size: 26rpx;
    color: var(--t-text-sub, #666);
  }

  .form-cell-value {
    flex: 1;
    margin-left: 24rpx;
    font-size: 26rpx;
    color: var(--t-text-main, #333);
    text-align: right;
  }
}

.form-arrow {
  margin-left: 12rpx;
  font-size: 34rpx;
  color: var(--t-text-light, #c8c9cc);
}

.form-checkbox-row,
.form-radio-row {
  display: flex;
  flex-wrap: wrap;
  gap: 8rpx 32rpx;
}

.form-img-row {
  display: flex;
  flex-wrap: wrap;
  gap: 20rpx;
}

.form-img-item {
  position: relative;
  width: 140rpx;
  height: 140rpx;
}

.form-img {
  width: 100%;
  height: 100%;
  border-radius: 16rpx;
}

.form-img-del {
  position: absolute;
  top: -14rpx;
  right: -14rpx;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 44rpx;
  height: 44rpx;
  border-radius: 50%;
  background-color: var(--t-danger, #f56c6c);
  font-size: 32rpx;
  color: var(--t-text-invert, #fff);
}

.form-img-add {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 140rpx;
  height: 140rpx;
  border: 2rpx dashed var(--t-border-strong, #dcdfe6);
  border-radius: 16rpx;
  font-size: 56rpx;
  color: var(--t-text-light, #c0c4cc);
}

.form-submit {
  margin-top: 8rpx;
}

.form-tip {
  margin-top: 24rpx;
  margin-bottom: calc(24rpx + env(safe-area-inset-bottom));
  font-size: 22rpx;
  color: var(--t-text-light, #c0c4cc);
  text-align: center;
}

/* 选择弹层 */
.form-picker-title {
  margin-bottom: 24rpx;
  font-size: 32rpx;
  font-weight: 600;
  color: var(--t-text-main, #1c1c1c);
  text-align: center;
}

.form-picker-item {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 28rpx 24rpx;
  border-radius: 16rpx;
  font-size: 28rpx;
  color: var(--t-text-main, #333);

  &.is-active {
    background-color: var(--t-bg-fill, #f7f8fa);
    color: var(--t-brand, #1c1c1c);
    font-weight: 500;
  }
}

.form-picker-check {
  color: var(--t-brand, #1c1c1c);
}
</style>
