<template>
  <div class="step-base-layout" v-loading="loading" :element-loading-text="elementLoadingText">
    <div class="step-base-layout__content">
      <slot></slot>
    </div>
    <div class="step-base-layout__footer" v-if="$slots.footer">
      <slot name="footer"></slot>
    </div>
  </div>
</template>

<script setup>
defineProps({
  loading: Boolean,
  elementLoadingText: String
})
</script>

<style scoped lang="scss">
// 样式已抽离至 _smart-refine.scss
</style>
