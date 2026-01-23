<script setup>
defineProps({
  loading: Boolean,
  elementLoadingText: String,
})
</script>

<template>
  <div v-loading="loading" class="step-base-layout" :element-loading-text="elementLoadingText">
    <div class="step-base-layout__content">
      <slot />
    </div>
    <div v-if="$slots.footer" class="step-base-layout__footer">
      <slot name="footer" />
    </div>
  </div>
</template>

<style scoped lang="scss">
// 样式已抽离至 _smart-refine.scss
</style>
