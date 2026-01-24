<script setup>
import { CircleCheckFilled } from '@element-plus/icons-vue'
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'
import { ref, watch } from 'vue'
import StepBaseLayout from './StepBaseLayout.vue'

const props = defineProps({
  data: Object,
})

const emit = defineEmits(['download', 'retry', 'refresh'])

// 预览相关状态
const showPreview = ref(false)
const filterStatus = ref(-1)
const currentPage = ref(1)
const pageSize = ref(20)

// 监听 data 变化，更新分页信息（如果是外部刷新导致的数据变化）
watch(() => props.data, (newVal) => {
  if (newVal) {
    if (newVal.pageIndex)
      currentPage.value = newVal.pageIndex
    if (newVal.pageSize)
      pageSize.value = newVal.pageSize
    if (newVal.status !== undefined)
      filterStatus.value = newVal.status
  }
}, { immediate: true })

function handleFilterChange() {
  currentPage.value = 1 // 重置到第一页
  triggerRefresh()
}

function handlePageChange() {
  triggerRefresh()
}

function triggerRefresh() {
  emit('refresh', {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    status: filterStatus.value,
  })
}
</script>

<template>
  <el-config-provider :locale="zhCn">
    <StepBaseLayout>
      <div class="step-result">
        <div class="step-result__module">
          <!-- Success icon area -->
          <div class="step-result__success-icon">
            <el-icon class="icon-success">
              <CircleCheckFilled />
            </el-icon>
            <h2 class="result-title">
              数据整理完成
            </h2>
            <p class="result-desc">
              您的数据已成功整理并生成标准格式，请下载确认。
            </p>
          </div>

          <!-- Statistics (Optional) -->
          <div v-if="data" class="step-result__stats">
            <div class="stat-item">
              <span class="value">{{ data.success || 0 }}</span>
              <span class="label">成功条数</span>
            </div>
            <div class="stat-item">
              <span class="value error">{{ data.failed || 0 }}</span>
              <span class="label">失败条数</span>
            </div>
            <div class="stat-item">
              <span class="value">{{ data.total || 0 }}</span>
              <span class="label">总条数</span>
            </div>
          </div>
        </div>
      </div>

      <!-- 数据预览弹窗 -->
      <el-dialog
        v-model="showPreview"
        title="数据整理结果预览"
        width="85%"
        top="5vh"
        class="preview-dialog"
        destroy-on-close
        append-to-body
      >
        <div v-if="data && data.rows" class="preview-table-container">
          <div class="table-header-toolbar">
            <el-radio-group v-model="filterStatus" size="default" @change="handleFilterChange">
              <el-radio-button :value="-1">
                全部数据
              </el-radio-button>
              <el-radio-button :value="2">
                仅看成功
              </el-radio-button>
              <el-radio-button :value="3">
                仅看失败
              </el-radio-button>
            </el-radio-group>
          </div>
          <el-table
            :data="data.rows"
            border
            stripe
            height="550px"
            style="width: 100%"
            class="custom-table"
            size="small"
            :header-cell-style="{ background: '#f5f7fa', color: '#606266' }"
          >
            <el-table-column
              v-for="col in data.columns"
              :key="col.prop"
              :prop="col.prop"
              :label="col.label"
              min-width="150"
              show-overflow-tooltip
            />
          </el-table>
          <div class="pagination-bar">
            <el-pagination
              v-model:current-page="currentPage"
              v-model:page-size="pageSize"
              :total="data.pagedTotal || data.total"
              :page-sizes="[10, 20, 50, 100]"
              layout="total, sizes, prev, pager, next, jumper"
              background
              @current-change="handlePageChange"
              @size-change="handlePageChange"
            />
          </div>
        </div>
      </el-dialog>

      <template #footer>
        <el-button @click="showPreview = true">
          预览结果
        </el-button>
        <el-button @click="$emit('retry')">
          返回首页
        </el-button>
        <el-button type="primary" size="large" @click="$emit('download')">
          下载结果文件
        </el-button>
      </template>
    </StepBaseLayout>
  </el-config-provider>
</template>

<style lang="scss">
// Global override for dialog (Non-scoped)
.preview-dialog {
  border-radius: 8px;
  overflow: hidden;

  .el-dialog__header {
    margin-right: 0;
    padding: 20px 24px;
    border-bottom: 1px solid #ebeef5;
  }

  .el-dialog__body {
    padding: 0 !important;
    background: #fcfcfc;
  }
}
</style>

<style scoped lang="scss">
.step-result {
  display: flex;
  justify-content: center;
  align-items: center;
  padding: 40px 40px;
  min-height: 500px;
  width: 100%;

  &__module {
    display: flex;
    flex-direction: column;
    align-items: center;
    text-align: center;
    max-width: 800px;
    width: 100%;
  }

  &__success-icon {
    margin-bottom: 50px;
    .icon-success {
      font-size: 72px;
      color: var(--el-color-success);
      margin-bottom: 24px;
    }
    .result-title {
      font-size: 26px;
      color: var(--el-text-color-primary);
      margin: 0 0 12px 0;
      font-weight: 600;
    }
    .result-desc {
      font-size: 15px;
      color: var(--el-text-color-regular);
      margin: 0;
    }
  }

  &__stats {
    display: flex;
    justify-content: space-around;
    align-items: center;
    background: #fff;
    border-radius: 8px;
    padding: 30px;
    width: 100%;
    margin-bottom: 50px;
    border: 1px solid #ebeef5;
    box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.05);

    .stat-item {
      flex: 1;
      display: flex;
      flex-direction: column;
      gap: 10px;

      .value {
        font-size: 36px;
        font-weight: bold;
        line-height: 1;
        font-family: var(--font-family-base);
      }
      .label {
        font-size: 14px;
        color: var(--el-text-color-secondary);
      }

      &.success .value { color: var(--el-color-success); }
      &.error .value { color: var(--el-color-danger); }
      &.total .value { color: var(--el-text-color-primary); }
    }
  }

  &__actions {
    display: flex;
    flex-direction: column;
    align-items: center;
    gap: 20px;
    width: 100%;

    .download-btn {
      width: 280px;
      height: 52px;
      font-size: 18px;
      border-radius: 6px;
    }
  }
}

// 预览表格容器
.preview-table-container {
    .table-header-toolbar {
        padding: 15px 0;
        display: flex;
        justify-content: flex-end;
        border-bottom: 1px solid #ebeef5;
        margin-bottom: 15px;
        padding-right: 20px;
    }
    .pagination-bar {
        padding: 20px;
        display: flex;
        justify-content: flex-end;
        background: #fff;
    }
}

// Mobile Adaptation
@media only screen and (max-width: 768px) {
  .step-result {
    padding: 20px;
    min-height: auto;

    &__stats {
      flex-direction: column;
      gap: 20px;
      padding: 20px;

      .stat-item {
        width: 100%;
        border-bottom: 1px solid #eee;
        padding-bottom: 10px;
        &:last-child { border-bottom: none; }
      }
    }
  }
}
</style>
