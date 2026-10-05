<script setup lang="ts">
import { onMounted } from 'vue'
import config from '/public/config.js'

function goSwagger() {
  window.open(`${config.baseApi}/swagger/index.html`, '_blank')
}

onMounted(() => {
  // 如需进入页面自动跳转，可取消注释
  // goSwagger()
})
</script>

<template>
  <div class="devtool-page">
    <div class="panel">
      <el-card shadow="hover" class="card">
        <div class="header">
          <div class="title">
            接口调试（Swagger）
          </div>
          <div class="subtitle">
            进入后端 Swagger 文档进行接口调试
          </div>
        </div>
        <div class="content">
          <p>点击下方按钮将在新窗口打开 Swagger 文档页面。</p>
          <div class="actions">
            <el-button type="primary" @click="goSwagger">
              进入 Swagger 文档
            </el-button>
          </div>
        </div>
      </el-card>
    </div>
  </div>
</template>

<style lang="scss" scoped>
.devtool-page {
  padding: 24px 20px; /* 页面上下留白更大 */
  background: #f6f8fb;
  min-height: calc(100vh - 64px);
}
.panel { min-width: 880px; margin: 0 auto; } /* 使用最小宽度，不限制最大宽度 */
.card { border-radius: 10px; }
:deep(.el-card__body) { padding: 24px 28px; }
.header .title { font-size: 18px; font-weight: 600; margin: 4px 0 6px; }
.header .subtitle { font-size: 13px; color: var(--el-text-color-secondary); margin-bottom: 10px; }
.content p { margin: 12px 0 18px; color: var(--el-text-color-regular); }
.actions { margin-top: 6px; }
.actions :deep(.el-button) { min-width: 160px; }
</style>
