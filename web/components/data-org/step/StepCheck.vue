<template>
  <div class="step-layout-container">
    <!-- 步骤统一骨架：主内容区 -->
    <div class="step-content">
      <div class="check-list-container">
        
        <!-- 模板分析结果 -->
        <div class="template-analysis" v-if="checkResult && checkResult.fields && checkResult.fields.length > 0">
            <div class="analysis-header">
                <span class="title">目标格式分析</span>
                <el-tag size="small" type="success" effect="plain">识别成功</el-tag>
                <span class="count">共 {{ checkResult.fields.length }} 个字段</span>
            </div>
            <div class="fields-grid">
                <div class="field-item" v-for="field in checkResult.fields" :key="field.name">
                    <el-tooltip :content="field.description || '无描述'" placement="top" :disabled="!field.description">
                        <span class="field-name">{{ field.name }}</span>
                    </el-tooltip>
                    <span class="field-type">{{ field.dataType }}</span>
                </div>
            </div>
        </div>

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
      <el-button @click="$emit('back')">上一步</el-button>
      <el-button type="primary" @click="$emit('next')">下一步：确认任务</el-button>
    </div>
  </div>
</template>

<script setup>
defineProps({
  checkResult: Object
})

defineEmits(['next', 'back', 'cancel'])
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

    .template-analysis {
        background: #f8f9fa;
        border: 1px solid #EBEEF5;
        border-radius: 8px;
        padding: 20px;
        margin-bottom: 20px;

        .analysis-header {
            display: flex;
            align-items: center;
            gap: 10px;
            margin-bottom: 15px;
            
            .title { font-weight: bold; color: #303133; }
            .count { color: #909399; font-size: 0.9rem; }
        }

        .fields-grid {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(180px, 1fr));
            gap: 10px;

            .field-item {
                background: #fff;
                border: 1px solid #e4e7ed;
                border-radius: 4px;
                padding: 8px 12px;
                display: flex;
                justify-content: space-between;
                align-items: center;
                font-size: 0.9rem;

                .field-name { 
                    font-weight: 500; 
                    color: #303133; 
                    overflow: hidden;
                    text-overflow: ellipsis;
                    white-space: nowrap;
                    margin-right: 8px;
                }
                .field-type { 
                    color: #909399; 
                    font-size: 0.8rem; 
                    background: #f0f2f5;
                    padding: 2px 6px;
                    border-radius: 4px;
                }
            }
        }
    }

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
