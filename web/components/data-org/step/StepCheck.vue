<template>
  <div class="step-layout-container">
    <!-- 步骤统一骨架：主内容区 -->
    <div class="step-content">
      <div class="check-list-container">
        <!-- 系统检测结果列表 -->
        <div class="check-list" v-if="checkResult">
          <div v-for="(file, index) in checkResult.files" :key="index" class="check-item">
            <div class="file-info-left">
              <el-icon class="file-icon"><ElIconDocument /></el-icon>
              <div class="file-details">
                  <span class="file-name">{{ file.name }}</span>
                  <span class="file-meta">{{ (file.size / 1024).toFixed(1) }} KB | {{ file.pages }} 页</span>
              </div>
            </div>
            
            <div class="check-status-right">
              <!-- 明确区分系统只读状态 -->
              <el-tag type="success" v-if="file.valid" effect="light" round>
                <el-icon><ElIconCheck /></el-icon> 系统检测通过
              </el-tag>
              <el-tag type="danger" v-else effect="light" round>不可用</el-tag>
            </div>
          </div>
        </div>
        
        <!-- 警告信息区域 -->
        <div class="check-warnings" v-if="checkResult && checkResult.warnings.length > 0">
          <el-alert 
            v-for="(warn, idx) in checkResult.warnings" 
            :key="idx"
            :title="warn"
            type="warning"
            show-icon
            style="margin-bottom: 10px;"
          />
        </div>
      </div>
    </div>

    <!-- 步骤统一骨架：底部操作区 -->
    <div class="step-footer">
      <el-button @click="$emit('cancel')">取消</el-button>
      <el-button type="primary" @click="$emit('next')">下一步：确认任务</el-button>
    </div>
  </div>
</template>

<script setup>
defineProps({
  checkResult: Object
})

defineEmits(['next', 'cancel'])
</script>

<style scoped lang="scss">
// 通用样式已抽离
.step-layout-container {
    max-width: 1000px;
}

.check-list-container {
    width: 100%;
    max-width: 900px; /* 增加列表宽度 */
    margin: 0 auto;

    .check-list {
        border: 1px solid #EBEEF5;
        border-radius: 8px;
        margin-bottom: 20px;
        background: #fff;
        
        .check-item {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 20px;
            border-bottom: 1px solid #EBEEF5;
            transition: background-color 0.2s;
            
            &:last-child { border-bottom: none; }
            &:hover { background-color: #fafafa; }

            .file-info-left {
                display: flex;
                align-items: center;
                gap: 15px;
                .file-icon { font-size: 2rem; color: #409EFF; }
                
                .file-details {
                    display: flex;
                    flex-direction: column;
                    .file-name { font-weight: 500; font-size: 1rem; color: #303133; }
                    .file-meta { color: #909399; font-size: 0.85rem; margin-top: 4px; }
                }
            }
        }
    }
}
</style>
