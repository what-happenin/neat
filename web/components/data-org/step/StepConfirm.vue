<template>
  <div class="step-layout-container">
    <!-- 步骤统一骨架：主内容区 -->
    <div class="step-content">
      <div class="confirm-card">
        <div class="task-summary">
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
    </div>

    <!-- 步骤统一骨架：底部操作区 -->
    <div class="step-footer">
      <el-button @click="$emit('back')">返回修改</el-button>
      <el-button type="primary" size="large" @click="$emit('start')">开始整理</el-button>
    </div>
  </div>
</template>

<script setup>
defineProps({
  fileList: Array
})

defineEmits(['start', 'back'])
</script>

<style scoped lang="scss">
// 通用样式已抽离
.step-layout-container {
    max-width: 1000px;
}

.confirm-card {
    max-width: 600px; /* 略微增加卡片宽度 */
    margin: 0 auto;
    
    .task-summary {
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
            
            .label { color: #606266; }
            .value { font-weight: 500; color: #303133; }
            
            &.highlight .value {
                color: #409EFF;
                font-weight: bold;
            }
        }
    }
}
</style>
