<template>
  <StepBaseLayout>
    <div class="step-confirm">
      <div class="step-confirm__summary">
        <div class="summary-item">
          <span class="label">文件数量</span>
          <span class="value">{{ fileList.length }} 个</span>
        </div>
        <div class="summary-item">
          <span class="label">整理类型</span>
          <span class="value">智能通用整理</span>
        </div>
        <div class="summary-item highlight">
          <span class="label">预计耗时</span>
          <span class="value">约 {{ fileList.length * 30 }} 秒</span>
        </div>
      </div>

      <div class="risk-tip">
        <el-alert 
          title="风险提示" 
          type="info" 
          show-icon 
          :closable="false"
          description="手写体识别准确率可能较低，建议使用打印体文件以获得最佳效果。"
        />
      </div>
    </div>

    <template #footer>
      <el-button @click="$emit('back')">返回修改</el-button>
      <el-button type="primary" size="large" @click="$emit('start')">开始整理</el-button>
    </template>
  </StepBaseLayout>
</template>

<script setup>
import StepBaseLayout from './StepBaseLayout.vue'

defineProps({
  fileList: Array
})

defineEmits(['start', 'back'])
</script>

<style scoped lang="scss">
// 样式已迁移至 assets/scss/_smart-refine.scss
</style>
