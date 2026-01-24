<script setup>
import {
  Check as ElIconCheck,
  Close as ElIconClose,
  Document as ElIconDocument,
  InfoFilled as ElIconInfoFilled,
  StarFilled,
} from '@element-plus/icons-vue'
import { ref } from 'vue'
import StepBaseLayout from './StepBaseLayout.vue'

defineProps({
  checkResult: Object,
  loading: Boolean,
})

defineEmits(['next', 'back', 'cancel'])

const isFieldExpand = ref(false)

function getDataTypeTag(type) {
  if (!type)
    return 'info'
  const t = type.toLowerCase()
  if (t.includes('date') || t.includes('time'))
    return 'success'
  if (t.includes('number') || t.includes('int') || t.includes('decimal'))
    return 'warning'
  if (t.includes('bool'))
    return 'danger'
  return 'primary' // primary
}
</script>

<template>
  <StepBaseLayout v-loading="loading" element-loading-text="正在智能分析模板，请耐心等待...">
    <div class="step-check">
      <!-- 1. 目标字段定义卡片 (核心校验区域) -->
      <div v-if="checkResult && checkResult.fields && checkResult.fields.length > 0" class="step-check__analysis">
        <div class="analysis-header">
          <div class="header-left">
            <span class="title">目标字段定义</span>
            <el-tag size="small" type="success" effect="plain">
              解析成功
            </el-tag>
            <span class="count">共 {{ checkResult.fields.length }} 个字段</span>
          </div>
          <div class="header-right">
            <el-button type="primary" link size="small" @click="isFieldExpand = !isFieldExpand">
              {{ isFieldExpand ? '收起' : '展开全部' }}
            </el-button>
          </div>
        </div>

        <!-- 字段列表容器：支持滚动 -->
        <div class="fields-container" :class="{ 'is-expanded': isFieldExpand }">
          <div class="table-responsive-wrapper">
            <el-table
              :data="checkResult.fields"
              style="width: 100%;"
              size="small"
              border
              stripe
              :max-height="isFieldExpand ? null : 450"
            >
              <el-table-column prop="name" label="字段名称" min-width="120" show-overflow-tooltip>
                <template #default="scope">
                  <span class="field-name">{{ scope.row.name }}</span>
                </template>
              </el-table-column>

              <el-table-column prop="dataType" label="数据类型" width="100" align="center">
                <template #default="scope">
                  <el-tag size="small" :type="getDataTypeTag(scope.row.dataType)">
                    {{ scope.row.dataType || '文本' }}
                  </el-tag>
                </template>
              </el-table-column>

              <el-table-column label="必填" width="70" align="center">
                <template #default="scope">
                  <el-icon v-if="scope.row.isRequired" color="#F56C6C">
                    <StarFilled />
                  </el-icon>
                  <span v-else style="color: #909399">-</span>
                </template>
              </el-table-column>

              <el-table-column label="校验结果" width="100" align="center">
                <template #default="scope">
                  <el-tag type="success" size="small" effect="plain">
                    <el-icon><ElIconCheck /></el-icon> 校验通过
                  </el-tag>
                </template>
              </el-table-column>

              <el-table-column label="字段说明/示例" min-width="200" show-overflow-tooltip>
                <template #default="scope">
                  <div class="field-desc">
                    <span v-if="scope.row.description">{{ scope.row.description }}</span>
                    <span v-else class="empty-desc">无说明 (AI将根据字段名自动推断)</span>
                  </div>
                </template>
              </el-table-column>
            </el-table>
          </div>
        </div>
        <div class="fields-footer-tip">
          <el-icon><ElIconInfoFilled /></el-icon>
          <span>系统将依据上述字段定义对原始数据进行清洗和提取。如需修改，请调整模板文件后重新上传。</span>
        </div>
      </div>

      <!-- 2. 系统检测结果列表 (次要信息) -->
      <div v-if="checkResult" class="step-check__file-list">
        <div class="smart-section-title">
          原始文件检测
        </div>
        <div v-for="(file, index) in checkResult.files" :key="index" class="check-item" :class="{ 'is-error': !file.valid }">
          <div class="file-info-left">
            <el-icon class="file-icon" :class="{ 'error-icon': !file.valid }">
              <ElIconDocument />
            </el-icon>
            <div class="file-details">
              <span class="file-name">{{ file.name }}</span>
              <span class="file-meta">{{ (file.size / 1024).toFixed(1) }} KB | {{ file.pages }} 页</span>
            </div>
          </div>

          <div class="check-status-right">
            <el-tag v-if="file.valid" type="success" effect="dark" round>
              <el-icon><ElIconCheck /></el-icon> 校验通过
            </el-tag>
            <el-tooltip v-else content="文件格式或内容不符合要求" placement="top">
              <el-tag type="danger" effect="dark" round>
                <el-icon><ElIconClose /></el-icon> 校验不通过
              </el-tag>
            </el-tooltip>
          </div>
        </div>
      </div>

      <!-- 3. 警告信息区域 -->
      <div v-if="checkResult && checkResult.warnings && checkResult.warnings.length > 0" class="check-warnings">
        <el-alert
          v-for="(warn, idx) in checkResult.warnings"
          :key="idx"
          :title="warn"
          type="warning"
          show-icon
          :closable="false"
          style="margin-bottom: 10px;"
        />
      </div>
    </div>

    <template #footer>
      <el-button :disabled="loading" @click="$emit('back')">
        上一步
      </el-button>
      <el-button type="primary" :disabled="loading" @click="$emit('next')">
        下一步：确认任务
      </el-button>
    </template>
  </StepBaseLayout>
</template>

<style scoped lang="scss">
// 通用原子类 (局部)
.smart-section-title {
  font-size: 1.1rem;
  font-weight: 600;
  color: var(--el-text-color-primary);
  margin-bottom: 20px;
  padding-left: 10px;
  border-left: 4px solid var(--el-color-primary);
  line-height: 1.2;
}

.step-check {
  // 目标字段定义卡片
  &__analysis {
    background: #fff;
    border: 1px solid #EBEEF5;
    border-radius: 8px;
    padding: 20px;
    margin-bottom: 25px;
    box-shadow: 0 2px 12px 0 rgba(0,0,0,0.05);

    .analysis-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 15px;
      padding-bottom: 10px;
      border-bottom: 1px solid #f0f2f5;

      .header-left {
        display: flex;
        align-items: center;
        gap: 12px;
        .title { font-weight: bold; font-size: 1.1rem; color: var(--el-text-color-primary); }
        .count { color: var(--el-text-color-secondary); font-size: 0.9rem; }
      }
    }

    .fields-container {
      transition: all 0.3s;

      .field-name { font-weight: 500; color: var(--el-text-color-primary); }
      .field-desc {
        color: var(--el-text-color-regular); font-size: 0.9rem;
        .empty-desc { color: var(--el-text-color-placeholder); font-style: italic; font-size: 0.85rem; }
      }
    }

    .fields-footer-tip {
      margin-top: 15px;
      display: flex;
      align-items: center;
      gap: 8px;
      color: var(--el-text-color-secondary);
      font-size: 0.85rem;
      background: #f4f4f5;
      padding: 8px 12px;
      border-radius: 4px;
    }
  }

  // 系统检测结果列表
  &__file-list {
    margin-bottom: 20px;

    .check-item {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 15px;
      background: #f9fafe;
      border: 1px solid #eef0f6;
      border-radius: 8px;
      margin-bottom: 10px;
      transition: all 0.3s;

      &.is-error {
        background: #fef0f0;
        border-color: #fde2e2;
      }

      .file-info-left {
        display: flex;
        align-items: center;
        gap: 15px;

        .file-icon {
          font-size: 24px;
          color: var(--el-color-primary);
          &.error-icon { color: var(--el-color-danger); }
        }

        .file-details {
          display: flex;
          flex-direction: column;
          .file-name { font-weight: 500; color: var(--el-text-color-primary); }
          .file-meta { font-size: 0.85rem; color: var(--el-text-color-secondary); margin-top: 4px; }
        }
      }
    }
  }
}

// Mobile Adaptation
@media only screen and (max-width: 768px) {
  .step-check {
    &__analysis {
      padding: 15px;

      .analysis-header {
        flex-direction: column;
        align-items: flex-start;
        gap: 10px;
      }
    }

    &__file-list {
      .check-item {
        flex-direction: column;
        align-items: flex-start;
        gap: 10px;

        .check-status-right {
          width: 100%;
          text-align: right;
        }
      }
    }
  }
}
</style>
