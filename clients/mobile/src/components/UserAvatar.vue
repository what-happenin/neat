<script lang="ts" setup>
// 通用头像组件（T2）：有头像显示圆形图片；无头像显示昵称首字占位
// 占位样式：品牌深色渐变底 + 圆角偏小（非全圆），跨端一致
import { computed } from 'vue'

const props = withDefaults(defineProps<{
  src?: string
  name?: string
  /** 尺寸，单位 px */
  size?: number
  /** 占位头像圆角，单位 px */
  radius?: number
}>(), {
  src: '',
  name: '',
  size: 48,
  radius: 8,
})

const initial = computed(() => {
  const raw = props.name.trim()
  return raw ? raw.charAt(0) : '简'
})
</script>

<template>
  <wd-avatar
    v-if="src"
    :src="src"
    :size="size"
    round
    class="ua-img"
  />
  <view
    v-else
    class="ua-fallback"
    :style="{
      'width': `${size}px`,
      'height': `${size}px`,
      'border-radius': `${radius}px`,
      'font-size': `${Math.round(size * 0.42)}px`,
    }"
  >
    {{ initial }}
  </view>
</template>

<style lang="scss" scoped>
.ua-fallback {
  display: flex;
  align-items: center;
  justify-content: center;
  box-sizing: border-box;
  font-weight: 600;
  color: #fff;
  background: linear-gradient(135deg, #1c1c1c 0%, #4b4b4b 55%, #6f6f6f 100%);
}
</style>
