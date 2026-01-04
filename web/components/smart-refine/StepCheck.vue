<template>
  <StepBaseLayout v-loading="loading" element-loading-text="正在智能分析模板，请耐心等待...">
    <div class="step-check">
        
        <!-- 1. 目标字段定义卡片 (核心校验区域) -->
        <div class="step-check__analysis" v-if="checkResult && checkResult.fields && checkResult.fields.length > 0">
            <div class="analysis-header">
                <div class="header-left">
                    <span class="title">目标字段定义</span>
                    <el-tag size="small" type="success" effect="plain">解析成功</el-tag>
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
                                <el-tag size="small" :type="getDataTypeTag(scope.row.dataType)">{{ scope.row.dataType || '文本' }}</el-tag>
                            </template>
                        </el-table-column>

                        <el-table-column label="必填" width="70" align="center">
                            <template #default="scope">
                                <el-icon v-if="scope.row.isRequired" color="#F56C6C"><StarFilled /></el-icon>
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
        <div class="step-check__file-list" v-if="checkResult">
          <div class="smart-section-title">原始文件检测</div>
          <div v-for="(file, index) in checkResult.files" :key="index" class="check-item" :class="{ 'is-error': !file.valid }">
            <div class="file-info-left">
              <el-icon class="file-icon" :class="{ 'error-icon': !file.valid }"><ElIconDocument /></el-icon>
              <div class="file-details">
                  <span class="file-name">{{ file.name }}</span>
                  <span class="file-meta">{{ (file.size / 1024).toFixed(1) }} KB | {{ file.pages }} 页</span>
              </div>
            </div>
            
            <div class="check-status-right">
              <el-tag type="success" v-if="file.valid" effect="dark" round>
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
        <div class="check-warnings" v-if="checkResult && checkResult.warnings && checkResult.warnings.length > 0">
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
      <el-button @click="$emit('back')" :disabled="loading">上一步</el-button>
      <el-button type="primary" @click="$emit('next')" :disabled="loading">下一步：确认任务</el-button>
    </template>
  </StepBaseLayout>
</template>

<script setup>
import { ref } from 'vue'
import StepBaseLayout from './StepBaseLayout.vue'
import { 
    Document as ElIconDocument, 
    Check as ElIconCheck,
    Close as ElIconClose,
    InfoFilled as ElIconInfoFilled,
    StarFilled
} from '@element-plus/icons-vue'

defineProps({
  checkResult: Object,
  loading: Boolean
})

defineEmits(['next', 'back', 'cancel'])

const isFieldExpand = ref(false)

const getDataTypeTag = (type) => {
    if (!type) return 'info'
    const t = type.toLowerCase()
    if (t.includes('date') || t.includes('time')) return 'success'
    if (t.includes('number') || t.includes('int') || t.includes('decimal')) return 'warning'
    if (t.includes('bool')) return 'danger'
    return 'primary' // primary
}
</script>

<style scoped lang="scss">
// 样式已迁移至 assets/scss/_smart-refine.scss
</style>
