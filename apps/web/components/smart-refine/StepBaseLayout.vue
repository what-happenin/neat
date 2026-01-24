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
.step-base-layout {
  display: flex;
  flex-direction: column;
  width: 100%;
  height: 100%;
  overflow: hidden;

  &__content {
    flex: 1;
    overflow-y: auto;
    padding: 40px;
    width: 100%;

    // 滚动条样式
    &::-webkit-scrollbar { width: 6px; }
    &::-webkit-scrollbar-thumb { background: #e4e7ed; border-radius: 3px; }
  }

  &__footer {
    padding: 20px 40px;
    border-top: 1px solid #ebeef5;
    background-color: #fff;
    display: flex;
    justify-content: flex-end;
    align-items: center;
    gap: 15px;
    flex-shrink: 0; // 防止被压缩
  }
}

// Mobile Adaptation
@media only screen and (max-width: 768px) {
  .step-base-layout {
    height: auto;
    overflow: visible;

    &__content {
      padding: 20px;
      overflow: visible;
    }

    &__footer {
      padding: 15px 20px;
      flex-direction: column-reverse;
      gap: 10px;

      .el-button {
        width: 100%;
        margin-left: 0 !important;
      }
    }
  }
}
</style>
