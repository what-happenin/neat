<script setup>
import StepBaseLayout from './StepBaseLayout.vue'

defineProps({
  fileList: {
    type: Array,
    default: () => [],
  },
  estimatedPoints: {
    type: Number,
    default: 0,
  },
  insufficientBalance: {
    type: Boolean,
    default: false,
  },
})

defineEmits(['start', 'back'])
</script>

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
        <!-- 积分预估 -->
        <div v-if="estimatedPoints > 0" class="summary-item highlight">
          <span class="label">预计消耗积分</span>
          <span class="value">{{ estimatedPoints }} 分</span>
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
        <!-- 余额不足提示 -->
        <el-alert
          v-if="insufficientBalance"
          class="mart-10"
          title="余额不足"
          type="error"
          show-icon
          :closable="false"
          description="您的积分余额不足以支付本次任务，请充值或减少文件数量。"
        />
      </div>
    </div>

    <template #footer>
      <el-button @click="$emit('back')">
        返回修改
      </el-button>
      <el-button type="primary" size="large" :disabled="insufficientBalance" @click="$emit('start')">
        开始整理
      </el-button>
    </template>
  </StepBaseLayout>
</template>

<style scoped lang="scss">
.step-confirm {
  max-width: 600px;
  margin: auto;
  width: 100%;
  display: flex;
  flex-direction: column;
  justify-content: center;

  &__summary {
    background: #f8f9fa;
    padding: 25px;
    border-radius: 8px;
    margin-bottom: 20px;
    border: 1px solid #eee;

    .summary-item {
      display: flex;
      justify-content: space-between;
      margin-bottom: 15px;
      padding-bottom: 15px;
      border-bottom: 1px dashed #e0e0e0;

      &:last-child {
        margin-bottom: 0;
        padding-bottom: 0;
        border-bottom: none;
      }

      .label { color: var(--el-text-color-regular); }
      .value { font-weight: 500; color: var(--el-text-color-primary); }

      &.highlight .value {
        color: var(--el-color-primary);
        font-weight: bold;
      }
    }
  }
}
</style>
