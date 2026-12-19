<script lang="ts" setup>
// 首页 · 原型占位
// 完整功能（问候 + 公告头条 + 快捷入口宫格 + 动态列表）见任务清单 T6，本轮 T3 只做 neat 品牌占位
defineOptions({
  name: 'Home',
})
definePage({
  // type: "home" 置为首屏页面，其他页面不需要设置，默认为 page
  type: 'home',
  style: {
    // 'custom' 表示开启自定义导航栏，默认 'default'
    navigationStyle: 'custom',
    navigationBarTitleText: '首页',
  },
})

// 原型期静态信息（写死数据，正式功能见 T6）
const brand = ref('简序 Neat')
const slogan = ref('高效 · 有序 · 简而不凡')
const modules = ref([
  { text: '消息中心', desc: '公告与站内信', page: '/pages/message/index' },
  { text: '个人中心', desc: '资料与设置', page: '/pages/me/me' },
])

function goTo(page: string) {
  uni.switchTab({ url: page })
}
</script>

<template>
  <view class="home-page">
    <!-- 品牌区（自定义导航下自带安全区） -->
    <view class="home-hero px-6 pb-8 pt-safe">
      <view class="pt-10">
        <view class="text-2xl text-white font-semibold">
          {{ brand }}
        </view>
        <view class="mt-2 text-sm text-white opacity-80">
          {{ slogan }}
        </view>
      </view>
    </view>

    <!-- 内容区 -->
    <view class="home-body px-4">
      <view class="home-card">
        <view class="home-card-title">
          原型首页
        </view>
        <view class="home-card-desc">
          本轮已完成脚手架清理与 tab 骨架（首页 / 消息 / 我的），完整首页功能（公告头条、快捷入口、动态列表）见 T6。
        </view>

        <view class="grid grid-cols-2 mt-5 gap-3">
          <view
            v-for="mod in modules"
            :key="mod.page"
            class="home-module"
            @click="goTo(mod.page)"
          >
            <view class="text-4">
              {{ mod.text }}
            </view>
            <view class="mt-1 text-2xs text-$uni-text-color-grey">
              {{ mod.desc }}
            </view>
          </view>
        </view>
      </view>

      <PageEmpty
        title="敬请期待"
        description="更多首页内容将在原型迭代中呈现"
      />
    </view>
  </view>
</template>

<style lang="scss" scoped>
.home-page {
  min-height: 100vh;
  background-color: var(--wot-bg-color-page, #f7f8fa);
}

.home-hero {
  background: var(--wot-color-theme, #1c1c1c);
}

.home-body {
  margin-top: -24rpx;
}

.home-card {
  border-radius: 24rpx;
  padding: 32rpx;
  background-color: #fff;
  box-shadow: 0 4rpx 24rpx rgb(0 0 0 / 4%);
}

.home-card-title {
  font-size: 34rpx;
  font-weight: 600;
  color: #1c1c1c;
}

.home-card-desc {
  margin-top: 12rpx;
  font-size: 26rpx;
  line-height: 1.7;
  color: #666;
}

.home-module {
  border-radius: 16rpx;
  padding: 24rpx;
  background-color: #f7f8fa;
}
</style>
